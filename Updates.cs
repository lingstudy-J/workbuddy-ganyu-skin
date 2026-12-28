using System;
using System.IO;
using System.Net;
using System.Text;
using System.Linq;
using System.Reflection;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
[assembly: AssemblyVersion("1.1.2.0")]

internal static class Updates {
    const string Repo="lingstudy-J/workbuddy-ganyu-skin";
    const int MaxSize=64*1024*1024;
    public static readonly Version Current=Assembly.GetExecutingAssembly().GetName().Version;
    public static readonly string Flag=Path.Combine(Config.Folder,"auto-update.enabled");
    public sealed class Asset {
        public string name{get;set;} public string state{get;set;} public string digest{get;set;}
        public long size{get;set;}
    }
    public sealed class Release {
        public string tag_name{get;set;}
        public bool draft{get;set;} public bool prerelease{get;set;}
        public Asset[] assets{get;set;}
        public Version Version;
        public Asset File;
    }
    // 只从固定仓库获取稳定版，不执行发布说明或 API 返回的任意下载地址。
    static byte[] Get(string address,int limit,int seconds){
        var url=new Uri(address);
        using(var deadline=new CancellationTokenSource(TimeSpan.FromSeconds(seconds))){
            for(int i=0;i<4;i++){
                if(url.Scheme!="https"||!url.IsDefaultPort||
                   !(url.Host=="api.github.com"||url.Host=="github.com"||url.Host=="release-assets.githubusercontent.com"||url.Host=="objects.githubusercontent.com"))
                    throw new IOException("下载地址不属于允许的 GitHub 服务。");
                var req=(HttpWebRequest)WebRequest.Create(url);
                req.UserAgent="CloudNap/"+Current.ToString(3);
                req.Timeout=seconds*1000;req.ReadWriteTimeout=15000;req.AllowAutoRedirect=false;
                using(deadline.Token.Register(req.Abort))
                using(var response=(HttpWebResponse)req.GetResponse()){
                    if((int)response.StatusCode>=300&&(int)response.StatusCode<400){
                        url=new Uri(url,response.Headers["Location"]);continue;
                    }
                    if(response.StatusCode!=HttpStatusCode.OK||response.ContentLength>limit)
                        throw new IOException("响应异常或文件过大。");
                    using(var input=response.GetResponseStream())
                    using(var output=new MemoryStream()){
                        byte[] buf=new byte[65536];int n;
                        while((n=input.Read(buf,0,buf.Length))>0){
                            deadline.Token.ThrowIfCancellationRequested();
                            if(output.Length+n>limit)throw new IOException("文件超过长度限制。");
                            output.Write(buf,0,n);
                        }
                        return output.ToArray();
                    }
                }
            }
        }
        throw new IOException("下载重定向次数过多。");
    }
    public static Release Latest(){
        ServicePointManager.SecurityProtocol|=SecurityProtocolType.Tls12;
        var data=Get("https://api.github.com/repos/"+Repo+"/releases/latest",1024*1024,18);
        var r=Config.Json.Deserialize<Release>(Encoding.UTF8.GetString(data));
        if(r==null||r.draft||r.prerelease||!Regex.IsMatch(r.tag_name??"",@"^v\d+\.\d+\.\d+$"))
            throw new InvalidDataException("未找到有效的正式版本。");
        r.Version=new Version(r.tag_name.Substring(1)+".0");
        r.File=(r.assets??new Asset[0]).SingleOrDefault(a=>a.name=="CloudNap.exe"&&a.state=="uploaded");
        if(r.File==null||r.File.size<1||r.File.size>MaxSize||!Regex.IsMatch(r.File.digest??"","^sha256:[0-9a-f]{64}$"))
            throw new IOException("发布文件或 SHA-256 摘要不完整。");
        return r;
    }
    public static byte[] Download(Release r){
        return Get("https://github.com/"+Repo+"/releases/download/"+r.tag_name+"/CloudNap.exe",(int)r.File.size,120);
    }
    // 在同一目录完成换名。Windows 允许移动运行中的程序，但不能覆盖正在使用的映像。
    public static void Install(Release r,byte[] bytes,string exe,Action<string> start){
        if(r.Version<=Current||bytes.LongLength!=r.File.size)throw new IOException("版本或文件大小不匹配。");
        var tmp=exe+"."+Guid.NewGuid().ToString("N")+".tmp";
        var backup=exe+"."+Current.ToString(3)+"."+Guid.NewGuid().ToString("N").Substring(0,8)+".bak";
        try{using(var writer=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
            writer.Write(bytes,0,bytes.Length);
        }
            using(var locked=new FileStream(tmp,FileMode.Open,FileAccess.Read,FileShare.Read|FileShare.Delete))
            using(var sha=SHA256.Create()){
                if("sha256:"+BitConverter.ToString(sha.ComputeHash(locked)).Replace("-","").ToLowerInvariant()!=r.File.digest)
                    throw new IOException("SHA-256 校验失败，已取消安装。");
                var id=AssemblyName.GetAssemblyName(tmp);
                if(id.Name!="CloudNap"||id.Version!=r.Version)throw new IOException("程序标识或版本与发布标签不一致。");
                File.Move(exe,backup);
                bool replaced=false;
                try{File.Move(tmp,exe);replaced=true;start(exe);}
                catch(Exception original){
                    try{if(replaced)File.Move(exe,tmp);File.Move(backup,exe);}
                    catch(Exception restore){throw new IOException("恢复失败，旧程序保存在 "+backup+"。"+restore.Message,original);}
                    throw;
                }
            }
        }finally{if(File.Exists(tmp))File.Delete(tmp);}
    }
}

partial class CloudNap {
    Button check;
    CheckBox automatic;
    Label updateStatus;
    bool checking;
    void InitUpdates(){
        automatic=Place(this,new CheckBox{Text="启动绵云时自动更新",Checked=File.Exists(Updates.Flag)},24,612,190,30);
        automatic.CheckedChanged+=(s,e)=>{
            try{
                if(automatic.Checked){Directory.CreateDirectory(Config.Folder);File.WriteAllText(Updates.Flag,"1");}
                else File.Delete(Updates.Flag);
            }catch(Exception ex){automatic.Checked=File.Exists(Updates.Flag);Error(ex);}
        };
        updateStatus=Txt(this,"当前 v"+Updates.Current.ToString(3),213,612,162,30);
        check=Btn(this,"检查更新",378,612,110,30,()=>CheckRelease(false));
        Shown+=(s,e)=>{if(automatic.Checked)BeginInvoke(new Action(()=>CheckRelease(true)));};
    }
    async void CheckRelease(bool auto){
        if(checking||busy||live!=null)return;
        checking=true;check.Enabled=false;automatic.Enabled=false;
        updateStatus.Text="正在检查更新…";
        try{
            var r=await System.Threading.Tasks.Task.Run(()=>Updates.Latest());
            if(IsDisposed)return;
            if(r.Version<=Updates.Current){updateStatus.Text="已是最新 v"+Updates.Current.ToString(3);return;}
            updateStatus.Text="发现 "+r.tag_name;
            if(busy||live!=null){updateStatus.Text="停止实时模式后更新";return;}
            if(!auto&&MessageBox.Show(this,"发现 "+r.tag_name+"，现在下载并重启绵云吗？旧版会保留在同一目录。","检查更新",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
            run.Enabled=false;controls.Enabled=false;
            updateStatus.Text="下载 "+r.tag_name+"…";
            var bytes=await System.Threading.Tasks.Task.Run(()=>Updates.Download(r));
            if(IsDisposed)return;
            cfg.Save();
            Updates.Install(r,bytes,Application.ExecutablePath,path=>{
                if(Process.Start(new ProcessStartInfo(path,"--updated"){UseShellExecute=false})==null)
                    throw new IOException("启动新版失败。");
            });
            allowClose=true;Close();
        }catch(Exception ex){
            if(!IsDisposed){
                updateStatus.Text="更新失败，可重试";
                if(!auto)Error(ex);else status.Text="自动更新失败。"+ex.Message;
            }
        }finally{
            checking=false;
            if(!IsDisposed){
                automatic.Enabled=true;check.Enabled=live==null;
                if(!busy&&live==null){run.Enabled=true;controls.Enabled=true;}
            }
        }
    }
}

