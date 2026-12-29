using System;
using System.IO;
using System.Text;
using System.Net;
using System.Net.WebSockets;
using System.Net.Sockets;
using System.Management;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Windows.Forms;

public sealed partial class Live : IDisposable {
    static readonly string Root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Programs","WorkBuddyAI");
    static readonly string Entry=Path.Combine(Root,"WorkBuddyAI.exe");
    public static bool Running(){return Process.GetProcessesByName("WorkBuddyAI-app").Length>0||Process.GetProcessesByName("WorkBuddyAI").Length>0;}
    Process app;
    ClientWebSocket socket;
    int port,seq;
    string renderer;
    public bool Ended{get{return app!=null&&app.HasExited;}}
    public bool Connected{get{return socket!=null&&socket.State==WebSocketState.Open;}}
    // 只接受官方安装目录的指定进程及其本机调试会话，排除子渲染器和其他应用。
    bool Find(int expected){
        using(var query=new ManagementObjectSearcher("SELECT ProcessId,ExecutablePath,CommandLine FROM Win32_Process WHERE Name='WorkBuddyAI-app.exe'")){
            foreach(ManagementObject w in query.Get()){
                string path=w["ExecutablePath"] as string, line=w["CommandLine"] as string;
                if(path==null||line==null||line.Contains("--type="))continue;
                if(!Regex.IsMatch(path,"^"+Regex.Escape(Path.Combine(Root,"versions"))+@"\\[0-9.]+\\WorkBuddyAI-app\.exe$",RegexOptions.IgnoreCase))continue;
                var m=Regex.Match(line.Replace("\"",""),@"(?:^|\s)--remote-debugging-port=(\d+)(?:\s|$)");
                int found;
                if(!m.Success||!Int32.TryParse(m.Groups[1].Value,out found)||found<1024||found>65535||(expected>0&&expected!=found))continue;
                if(!line.Contains("--remote-debugging-address=127.0.0.1"))continue;
                app=Process.GetProcessById(Convert.ToInt32(w["ProcessId"]));port=found;
                renderer=Path.Combine(Path.GetDirectoryName(path),"resources","app.asar","renderer","index.html");
                return true;
            }
        }
        return false;
    }
    public Task Start(){return Start(false);}
    async Task Start(bool direct){
        if(!File.Exists(Entry))throw new IOException("未找到当前用户安装的 WorkBuddy AI。");
        if(Running()){
            if(direct)throw new IOException("请先完全退出 WorkBuddy。");
            if(!await Task.Run(()=>Find(0)))throw new IOException("WorkBuddy 正在普通模式运行。请从系统托盘完全退出后再开启实时模式。不会强制关闭你的任务。");
        }else{
            var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();int p=((IPEndPoint)listener.LocalEndpoint).Port;listener.Stop();
            Process.Start(new ProcessStartInfo(Entry,"--remote-debugging-address=127.0.0.1 --remote-debugging-port="+p){UseShellExecute=false,WorkingDirectory=Root});
            for(int i=0;i<25;i++){await Task.Delay(700);if(await Task.Run(()=>Find(p)))break;}
            if(app==null)throw new IOException("客户端未建立本机主题会话。请检查版本或使用官方直启模式。");
        }
        await Connect();
    }
    sealed class Target {public string type{get;set;} public string id{get;set;} public string url{get;set;}}
    public async Task Connect(){
        Dispose();
        string why="未找到主窗口";
        for(int step=0;step<35&&!Ended;step++){
            try{
                var req=(HttpWebRequest)WebRequest.Create("http://127.0.0.1:"+port+"/json/list");
                req.Proxy=null;req.AllowAutoRedirect=false;req.KeepAlive=false;
                using(var timer=new CancellationTokenSource(1800))
                using(timer.Token.Register(req.Abort))
                using(var res=await req.GetResponseAsync())
                using(var reader=new StreamReader(res.GetResponseStream())){
                    var list=Config.Json.Deserialize<Target[]>(await reader.ReadToEndAsync());
                    foreach(var t in list){
                        Uri u;
                        if(t.type!="page"||!Uri.TryCreate(t.url.Split('?','#')[0],UriKind.Absolute,out u)||!u.IsFile||!String.Equals(u.LocalPath,renderer,StringComparison.OrdinalIgnoreCase)||!Regex.IsMatch(t.id,"^[a-zA-Z0-9-]+$"))continue;
                        socket=new ClientWebSocket();socket.Options.Proxy=null;
                        using(var limit=new CancellationTokenSource(3000))await socket.ConnectAsync(new Uri("ws://127.0.0.1:"+port+"/devtools/page/"+t.id),limit.Token);
                        if(Ended)throw new IOException("WorkBuddy 已退出。");
                        if(await Eval("!!document.body && !!document.querySelector('.wb-home-route,.conversation-list,.titlebar-row,.main-content--chat')")=="True")return;
                        Dispose();
                    }
                }
            }catch(WebException e){why=e.Status.ToString();}catch(WebSocketException e){why=e.Message;Dispose();}catch(OperationCanceledException){why="连接超时";Dispose();}
            await Task.Delay(650);
        }
        throw new IOException("未找到可用的 WorkBuddy 主界面，请登录后重试。"+why);
    }
    // 串行调用，只读取本扩展的设置与挂载状态，不订阅网络、键盘、会话消息等事件。
    async Task<string> Eval(string js){
        if(!Connected||Ended)throw new IOException("主题会话已断开。");
        var id=++seq;
        var payload=Encoding.UTF8.GetBytes(Config.Json.Serialize(new{id=id,method="Runtime.evaluate",@params=new{expression=js,awaitPromise=true,returnByValue=true}}));
        using(var token=new CancellationTokenSource(12000)){
            await socket.SendAsync(new ArraySegment<byte>(payload),WebSocketMessageType.Text,true,token.Token);
            var chunk=new ArraySegment<byte>(new byte[8192]);
            while(true){
                using(var buf=new MemoryStream()){
                    WebSocketReceiveResult r;
                    do{
                        r=await socket.ReceiveAsync(chunk,token.Token);
                        if(r.MessageType==WebSocketMessageType.Close)throw new WebSocketException("窗口已关闭。");
                        buf.Write(chunk.Array,0,r.Count);
                        if(buf.Length>1048576)throw new IOException("返回内容超过限制。");
                    }while(!r.EndOfMessage);
                    var obj=Config.Json.Deserialize<Dictionary<string,object>>(Encoding.UTF8.GetString(buf.ToArray()));
                    if(!obj.ContainsKey("id")||Convert.ToInt32(obj["id"])!=id)continue;
                    if(obj.ContainsKey("error"))throw new IOException("客户端拒绝加载皮肤。");
                    var result=(Dictionary<string,object>)obj["result"];
                    if(result.ContainsKey("exceptionDetails"))throw new IOException("皮肤脚本未能执行，可能与当前窗口版本不兼容。");
                    var value=(Dictionary<string,object>)result["result"];
                    return value.ContainsKey("value")?Convert.ToString(value["value"]):"";
                }
            }
        }
    }
    public async Task Apply(Config c){
        c.prefs.Validate();
        var args=Config.Json.Serialize(new object[]{Config.Text("css"),Config.Data(c.ImageBytes()),c.prefs});
        var check="location.protocol==='file:' && decodeURIComponent(location.pathname).toLowerCase()==="+Config.Json.Serialize("/"+renderer.Replace('\\','/').ToLowerInvariant());
        if(await Eval("("+check+") && "+Config.Text("panel")+"(..."+args+")")!="ready")throw new IOException("目标窗口已改变，未挂载皮肤。");
    }
    public class Reply {public string action;public Preferences prefs;}
    public async Task<Reply> Poll(){
        var s=await Eval("window.__cloudNapV1?.poll()||''");
        if(s=="")return null;
        var r=Config.Json.Deserialize<Reply>(s);r.prefs.Validate();return r;
    }
    public Task<string> Show(){return Eval("window.__cloudNapV1?.open();true");}
    public Task<string> Remove(){return Eval("window.__cloudNapV1?.stop();!document.querySelector('#cloudnap-switch')");}
    public Task<string> Wallpaper(Config c){return Eval("window.__cloudNapV1.picture("+Config.Json.Serialize(Config.Data(c.ImageBytes()))+")");}
    public void Dispose(){if(socket!=null){socket.Dispose();socket=null;}}
}
