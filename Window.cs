using System;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;
using System.Threading.Tasks;
using System.IO;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Net.WebSockets;

partial class CloudNap : Form {
    Config cfg=new Config();
    static Color Ink=Color.FromArgb(61,54,82), Muted=Color.FromArgb(100,92,125), Tint=Color.FromArgb(237,235,250), Accent=Color.FromArgb(81,91,160);
    PictureBox banner;
    readonly TrackBar[] ranges=new TrackBar[5];
    readonly Label[] values=new Label[5];
    readonly Button[] modes=new Button[3];
    Label status;
    CheckBox petals;
    Button run;
    Panel controls;
    Live live;
    NotifyIcon tray;
    bool busy,allowClose,sync,exitRequested;
    readonly System.Windows.Forms.Timer tick=new System.Windows.Forms.Timer{Interval=850};
    [DllImport("user32.dll")]static extern bool SetProcessDPIAware();
    [STAThread]static void Main(string[] args){
        bool first;
        using(var mutex=new Mutex(true,@"Local\WorkBuddy.CloudNap.UI",out first)){
            SetProcessDPIAware();Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
            if(!first&&args.Length==1&&args[0]=="--updated"){try{first=mutex.WaitOne(10000);}catch(AbandonedMutexException){first=true;}}if(!first){MessageBox.Show("绵云已运行，请点击任务栏或托盘中的花朵图标。","甘雨 · 绵云");return;}
            Application.Run(new CloudNap());
        }
    }
    T Place<T>(Control p,T c,int x,int y,int w,int h) where T:Control{c.SetBounds(x,y,w,h);p.Controls.Add(c);return c;}
    Label Txt(Control p,string s,int x,int y,int w,int h,bool bold=false){
        return Place(p,new Label{Text=s,TextAlign=ContentAlignment.MiddleLeft,ForeColor=bold?Ink:Muted,Font=new Font("Microsoft YaHei UI",bold?10:9,bold?FontStyle.Bold:FontStyle.Regular)},x,y,w,h);
    }
    Button Btn(Control p,string text,int x,int y,int w,int h,Action a,bool main=false){
        var b=Place(p,new Button{Text=text,BackColor=main?Accent:Tint,ForeColor=main?Color.White:Ink,FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand},x,y,w,h);
        b.FlatAppearance.BorderSize=0;b.Click+=(s,e)=>{try{a();}catch(Exception error){Error(error);}};return b;
    }
    void Error(Exception ex){MessageBox.Show(this,ex.Message,"绵云 · 操作未完成",MessageBoxButtons.OK,MessageBoxIcon.Warning);}
    public CloudNap(){
        SuspendLayout();
        AutoScaleDimensions=new SizeF(96,96);AutoScaleMode=AutoScaleMode.Dpi;
        Font=new Font("Microsoft YaHei UI",9);Text="甘雨 · 绵云    |    WorkBuddy AI";BackColor=Color.FromArgb(254,252,250);
        ForeColor=Ink;StartPosition=FormStartPosition.CenterScreen;FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;
        ClientSize=new Size(512,654);Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        controls=Place(this,new Panel(),0,0,512,531);
        banner=Place(controls,new PictureBox{SizeMode=PictureBoxSizeMode.Zoom},0,0,512,148);
        banner.Paint+=DrawPreview;
        Txt(controls,"甘雨 · 绵云",22,156,174,34,true).Font=new Font("Microsoft YaHei UI",15,FontStyle.Bold);
        Btn(controls,"选择壁纸",308,158,100,32,()=>{var path=Config.Choose(this);if(path!=null)SetFile(path);});
        Btn(controls,"原图",416,158,72,32,()=>SetFile(""));
        for(int i=0;i<3;i++){
            int mode=i+1;modes[i]=Btn(controls,new[]{"午后","星夜","跟随系统"}[i],24+157*i,202,150,34,()=>{cfg.prefs.mode=mode;RefreshView();});
        }
        for(int i=0;i<5;i++){
            int y=244+i*32;
            Txt(controls,new[]{"壁纸浓度","对话浓度","壁纸模糊","左右位置","上下位置"}[i],26,y,90,30);
            values[i]=Txt(controls,"",436,y,62,30);
            ranges[i]=Place(controls,new TrackBar{AutoSize=false,TickStyle=TickStyle.None,Maximum=new[]{100,100,18,100,100}[i],SmallChange=1,LargeChange=5},110,y+3,310,27);
            ranges[i].ValueChanged+=(s,e)=>{if(!sync)UpdatePrefs();};
        }
        petals=Place(controls,new CheckBox{Text="飘动花瓣",ForeColor=Ink},26,410,112,30);
        petals.CheckedChanged+=(s,e)=>{if(!sync)cfg.prefs.petals=petals.Checked;};
        Btn(controls,"重置参数",384,408,104,30,()=>{cfg.prefs=new Preferences();RefreshView();});
        Btn(controls,"保存为官方直启",24,453,282,39,()=>CacheMode(false),true);
        Btn(controls,"还原同心圆",316,453,172,39,()=>CacheMode(true));
        Txt(controls,"直启写入「同心圆」缓存并自动切换主题。保存前请从托盘完全退出 WorkBuddy。",24,496,476,28);
        run=Btn(this,"开启实时模式",24,534,464,38,Toggle);
        status=Txt(this,"实时模式使用本机调试连接，可在标题栏切换，不写入主题缓存。",24,576,472,40);
        tray=new NotifyIcon{Text="甘雨 · 绵云",Icon=Icon};
        tray.MouseClick+=(s,e)=>{if(e.Button==MouseButtons.Left)Reveal();};
        var menu=new ContextMenuStrip();menu.Items.Add("打开绵云",null,(s,e)=>Reveal());menu.Items.Add("退出并撤销实时样式",null,(s,e)=>RequestExit());tray.ContextMenuStrip=menu;
        tick.Tick+=Poll;
        Resize+=(s,e)=>{if(WindowState==FormWindowState.Minimized&&live!=null){tray.Visible=true;Hide();}};
        FormClosing+=ClosingWindow;
        FormClosed+=(s,e)=>{tray.Visible=false;tray.Dispose();tick.Dispose();if(preview!=null)preview.Dispose();};
        InitUpdates();ResumeLayout();
        Shown+=(s,e)=>{
            try{cfg=Config.Read();SetFile(cfg.file);}
            catch(Exception ex){Error(ex);cfg=new Config();SetFile("");}
            if(cfg.prefs.mode==0)cfg.prefs.mode=1;
            RefreshView();
        };
    }
    Bitmap preview;
    void SetFile(string path){
        var next=new Config{file=path};
        using(var ms=new MemoryStream(next.ImageBytes()))
        using(var img=Image.FromStream(ms)){
            var resized=new Bitmap(img,Math.Max(1,(int)(img.Width*Math.Min(1.0,1100.0/Math.Max(img.Width,img.Height)))),Math.Max(1,(int)(img.Height*Math.Min(1.0,1100.0/Math.Max(img.Width,img.Height)))));
            if(preview!=null)preview.Dispose();
            preview=resized;
        }
        cfg.file=path;banner.Invalidate();
    }
    void DrawPreview(object sender,PaintEventArgs e){
        if(preview==null)return;
        int w=banner.Width,h=banner.Height;
        bool night=cfg.prefs.mode==2;
        var p=cfg.prefs;
        float scale=Math.Max((float)w/preview.Width,(float)h/preview.Height)*1.08f;
        float a=scale*preview.Width,b=scale*preview.Height;
        e.Graphics.DrawImage(preview,(w-a)*p.x/100f,(h-b)*(0.94f-p.y*.0048f),a,b);
        using(var wash=new SolidBrush(Color.FromArgb(255-(int)(p.opacity*(night?1.65:2.55)),night?Ink:Color.FloralWhite)))e.Graphics.FillRectangle(wash,0,0,w,h);
    }
    void RefreshView(){
        sync=true;var p=cfg.prefs;var n=new[]{p.opacity,p.chat,p.blur,p.x,p.y};
        for(int i=0;i<3;i++){bool on=i+1==p.mode;modes[i].BackColor=on?Accent:Tint;modes[i].ForeColor=on?Color.White:Ink;}
        for(int i=0;i<5;i++){ranges[i].Value=n[i];values[i].Text=n[i]+(i==2?" px":"%");}
        petals.Checked=p.petals;sync=false;banner.Invalidate();
    }
    void UpdatePrefs(){
        var p=cfg.prefs;
        p.opacity=ranges[0].Value;p.chat=ranges[1].Value;p.blur=ranges[2].Value;p.x=ranges[3].Value;p.y=ranges[4].Value;
        for(int i=0;i<5;i++)values[i].Text=ranges[i].Value+(i==2?" px":"%");
        banner.Invalidate();
    }
    async void CacheMode(bool restore){
        if(busy)return;
        try{
        if(Live.Running())throw new IOException("请先从托盘完全退出 WorkBuddy AI，然后重试。");
        if(MessageBox.Show(this,restore?"将临时启动并退出 WorkBuddy，恢复同心圆主题包和本地样式。继续吗？":"将临时启动并退出 WorkBuddy，同步主题包。将备份原版「同心圆」，把当前皮肤保存到它的本地缓存，如检测到已知甘雨覆盖，会先保留其样式备份。将 WorkBuddy 的主题切换为「同心圆」，下次启动直接生效。官方应用升级或清理缓存后可能失效。继续吗？","官方直启",MessageBoxButtons.OKCancel,MessageBoxIcon.Information)!=DialogResult.OK)return;
        var store=new Cache(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));
        busy=true;controls.Enabled=run.Enabled=false;
        status.Text="正在同步直启主题，请勿操作临时打开的 WorkBuddy…";
        if(!restore)cfg.Save();
        using(var client=new Live())await client.SyncDirect(restore?null:cfg,()=>{
            status.Text="请从托盘退出 WorkBuddy，绵云将自动继续。";
            if(tray.Visible)tray.ShowBalloonTip(5000,"绵云",status.Text,ToolTipIcon.Info);
            else MessageBox.Show(this,status.Text,"同步直启主题");
        });
        try{store.Write(restore?null:cfg);}
        catch(Exception ex){throw new IOException("已同步主题包，但桌面样式或偏好未完成。"+ex.Message,ex);}
        MessageBox.Show(this,restore?(store.ThemeRestored?"已恢复原版「同心圆」，并还原了之前的主题选择。":"已恢复原版「同心圆」。"):store.ThemeSwitched?"已保存，并把 WorkBuddy 的主题设为「同心圆」。直接打开官方 WorkBuddy AI 即为绵云皮肤，之后无需启动绵云。":"已保存。未找到可写的 WorkBuddy 偏好设置，请打开 WorkBuddy 后在 设置 → 外观 → 全部主题 选择「同心圆」。","甘雨 · 绵云");
        }catch(Exception ex){Error(ex);}
        finally{if(busy){controls.Enabled=run.Enabled=true;status.Text="";FinishOperation();}}
    }
    void Reveal(){Show();WindowState=FormWindowState.Normal;Activate();if(live==null)tray.Visible=false;}
    // WorkBuddy 升级、重启或主动退出都可能结束旧进程，不能因此关闭控制器。
    void SessionEnded(){
        ResetState();
        status.Text="WorkBuddy 已退出或重启。点击开启实时模式可重新连接。";
        if(tray.Visible)tray.ShowBalloonTip(4000,"绵云仍在运行",status.Text,ToolTipIcon.Info);
    }
    void ResetState(){
        check.Enabled=!checking;tick.Stop();if(live!=null)live.Dispose();live=null;
        tray.Visible=!Visible||WindowState==FormWindowState.Minimized;
        controls.Enabled=true;run.Text="开启实时模式";run.Enabled=true;
        status.Text="实时样式已撤销。完全退出 WorkBuddy 后，本机调试连接随之关闭。";
        if(cfg.prefs.mode==0)cfg.prefs.mode=1;RefreshView();
    }
    async void Toggle(){
        if(busy)return;
        busy=true;run.Enabled=false;controls.Enabled=false;Exception failure=null;try{
        try{
            if(live!=null){await Stop();return;}
            status.Text="正在连接 WorkBuddy 主窗口…";
            check.Enabled=false;live=new Live();await live.Start();await live.Apply(cfg);cfg.Save();
            run.Text="停止实时模式";tray.Visible=true;
            status.Text="请点 WorkBuddy 标题栏的「绵云」调节。最小化后可从托盘返回。";
            tick.Start();WindowState=FormWindowState.Minimized;
        }catch(Exception ex){failure=ex;} if(failure!=null)await Fail(failure);}
        finally{run.Enabled=true;FinishOperation();}
    }
    async Task Stop(){
        tick.Stop();
        if(live!=null&&live.Connected&&!live.Ended){
            if(await live.Remove()!="True")throw new IOException("样式移除未确认，请重新打开 WorkBuddy。");
        }
        ResetState();if(!exitRequested)Reveal();
    }
    async Task Fail(Exception ex){
        string issue=ex.Message;
        try{await Stop();}catch(Exception remove){issue+="\n"+remove.Message;ResetState();if(!exitRequested)Reveal();}
        status.Text="实时连接未完成。若仍有残留样式，请退出并重开 WorkBuddy。";
        Error(new IOException(issue));
    }
    async void Poll(object sender,EventArgs e){
        if(busy||live==null)return;busy=true;Exception failure=null;try{
        try{
            if(live.Ended){SessionEnded();return;}
            Live.Reply reply=null;bool reconnect=false;
            try{reply=await live.Poll();}
            catch(WebSocketException){reconnect=true;}
            catch(OperationCanceledException){reconnect=true;}
            catch(IOException){if(live.Connected&&!live.Ended)throw;reconnect=true;}
            if(reconnect){
                if(live.Ended){SessionEnded();return;}
                status.Text="主窗口连接中断，正在重新连接…";
                await live.Connect();
                status.Text="已经重新连接 WorkBuddy。";
            }
            if(reply==null){await live.Apply(cfg);return;}
            if(Config.Json.Serialize(cfg.prefs)!=Config.Json.Serialize(reply.prefs)){cfg.prefs=reply.prefs;cfg.Save();}
            if(reply.action=="pick"||reply.action=="default"){
                string path=reply.action=="pick"?Config.Choose(null):"";
                if(path!=null){
                    var next=new Config{file=path,prefs=cfg.prefs};
                    try{next.ImageBytes();}catch(Exception err){MessageBox.Show(err.Message,"无法载入壁纸");return;}
                    if(!live.Connected)throw new IOException("窗口连接已关闭。");if(await live.Wallpaper(next)!="True")throw new IOException("无法更换壁纸。");
                    SetFile(path);cfg.Save();
                }
            }
        }catch(Exception ex){failure=ex;}
        if(failure!=null){
            if(live!=null&&live.Ended)SessionEnded();
            else await Fail(failure);
        }}
        finally{FinishOperation();}
    }
    // 托盘退出与普通关窗分开处理。轮询未结束时等待当前操作完成，避免并发操作连接。
    void RequestExit(){
        exitRequested=true;
        if(!busy)Close();
    }
    void FinishOperation(){
        busy=false;
        if(exitRequested&&!IsDisposed)BeginInvoke(new Action(Close));
    }
    async void ClosingWindow(object sender,FormClosingEventArgs e){
        if(allowClose||e.CloseReason==CloseReason.WindowsShutDown)return;
        if(!exitRequested&&e.CloseReason==CloseReason.UserClosing){
            e.Cancel=true;
            tray.Visible=true;
            Hide();
            return;
        }
        if(busy){e.Cancel=true;return;}
        if(live==null)return;
        e.Cancel=true;busy=true;
        try{await Stop();}
        catch(Exception ex){Error(ex);ResetState();}
        allowClose=true;
        BeginInvoke(new Action(Close));
    }
}
