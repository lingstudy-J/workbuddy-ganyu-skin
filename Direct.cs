using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Threading.Tasks;

public partial class Live {
    // 渲染端从 ZIP 创建图片 URL。与桌面端 CSS 缓存分开保存，避免引用上一次进程的 blob URL。
    static string Package(Config cfg){
        var image=cfg.ImageBytes();
        if(image.Length>10485760)throw new IOException("直启主题单张图片不能超过 10 MB。");
        string name=image[0]==137?"cloudnap.png":"cloudnap.jpg";
        using(var output=new MemoryStream()){
            using(var zip=new ZipArchive(output,ZipArchiveMode.Create,true)){
                using(var writer=new StreamWriter(zip.CreateEntry("skin.css").Open(),new UTF8Encoding(false)))
                    writer.Write("/* CloudNap */\n"+cfg.Render(name));
                using(var stream=zip.CreateEntry(name,CompressionLevel.NoCompression).Open())
                    stream.Write(image,0,image.Length);
            }
            return Convert.ToBase64String(output.ToArray());
        }
    }
    public async Task SyncDirect(Config cfg,Action waiting){
        if(Running())throw new IOException("请先完全退出 WorkBuddy。");
        string data=cfg==null?"":Package(cfg);
        Exception error=null;
        try{
            await Start(true);
            var result=await Eval(Config.Text("direct")+"("+Config.Json.Serialize(data)+")");
            if(result!="ok")throw new IOException("主题包同步失败："+result);
        }catch(Exception ex){error=ex;}
        try{
            // 仅结束本次新开的临时客户端。
            if(Connected&&!Ended){
                var msg=Encoding.UTF8.GetBytes("{\"id\":99999,\"method\":\"Browser.close\"}");
                using(var timeout=new System.Threading.CancellationTokenSource(4000))
                    await socket.SendAsync(new ArraySegment<byte>(msg),System.Net.WebSockets.WebSocketMessageType.Text,true,timeout.Token);
            }
            if(app!=null){
                for(int i=0;i<600&&Running();i++){
                    if(i==20)waiting();
                    await Task.Delay(200);
                }
            }
            if(app!=null&&Running())throw new IOException("等待退出超时，请从托盘退出临时 WorkBuddy 后重试。");
        }catch(Exception close){
            throw new IOException((error==null?"主题包已同步。":error.Message)+" 临时客户端未正常退出。"+close.Message,close);
        }
        if(error!=null)throw error;
    }
}
