using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Reflection;
using System.Globalization;
using System.Security.Cryptography;
using System.Web.Script.Serialization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

public class Preferences {
    public int mode=1, opacity=100, chat=35, blur=0, x=50, y=50;
    public bool petals=true;
    public void Validate(){
        if(mode<0||mode>3||opacity<0||opacity>100||chat<0||chat>100||blur<0||blur>18||x<0||x>100||y<0||y>100)
            throw new InvalidDataException("主题设置超出范围，请重置。");
    }
}
public class Config {
    public Preferences prefs=new Preferences();
    public string file="";
    public static readonly string Folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"CloudNap");
    static readonly string Store=Path.Combine(Folder,"appearance.json");
    public static readonly JavaScriptSerializer Json=new JavaScriptSerializer{MaxJsonLength=50000000};
    public static Config Read(){
        if(!File.Exists(Store))return new Config();
        var c=Json.Deserialize<Config>(File.ReadAllText(Store)); c.prefs.Validate(); return c;
    }
    public void Save(){
        prefs.Validate(); Directory.CreateDirectory(Folder);
        Atomic(Store,Json.Serialize(this),null);
    }
    public static void Atomic(string file,string text,string backup){
        string temp=file+"."+Guid.NewGuid().ToString("N")+".tmp";
        try{
            File.WriteAllText(temp,text,new UTF8Encoding(false));
            if(File.Exists(file))File.Replace(temp,file,backup);else File.Move(temp,file);
        }finally{if(File.Exists(temp))File.Delete(temp);}
    }
    public static byte[] Asset(string id){
        using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream(id))
        using(var m=new MemoryStream()){s.CopyTo(m);return m.ToArray();}
    }
    public static string Text(string id){return Encoding.UTF8.GetString(Asset(id)).TrimStart('\uFEFF');}
    public static string Choose(IWin32Window owner){
        using(var pick=new OpenFileDialog{Title="选择本机壁纸",Filter="壁纸 (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg",CheckFileExists=true}){
            return pick.ShowDialog(owner)==DialogResult.OK?pick.FileName:null;
        }
    }
    public byte[] ImageBytes(){
        if(String.IsNullOrEmpty(file))return Asset("original");
        var path=new Uri(file);
        if(!path.IsFile||path.IsUnc||new DriveInfo(Path.GetPathRoot(file)).DriveType!=DriveType.Fixed)
            throw new IOException("请选择本地磁盘上的 PNG 或 JPG。");
        var f=new FileInfo(file);
        if(!f.Exists||f.Length>12*1024*1024||f.Length<20)throw new IOException("图片不存在或超过 12 MB，请重新选择。");
        var bytes=File.ReadAllBytes(file);
        using(var ms=new MemoryStream(bytes))
        using(var img=Image.FromStream(ms,false,true)){
            if((long)img.Width*img.Height>25000000||!(img.RawFormat.Guid==ImageFormat.Png.Guid||img.RawFormat.Guid==ImageFormat.Jpeg.Guid))
                throw new IOException("仅支持不超过 2500 万像素的 PNG 或 JPG。");
        }
        return bytes;
    }
    public static string Data(byte[] b){return (b[0]==137?"data:image/png;base64,":"data:image/jpeg;base64,")+Convert.ToBase64String(b);}
    public string Render(string url){
        var p=prefs;p.Validate();if(p.mode==0)throw new InvalidOperationException("请选择午后、星夜或随系统。");
        var night=p.mode==1?"@media not all {":p.mode==3?"@media(prefers-color-scheme:dark){":"";
        return Text("css").Replace("@NIGHT_OPEN@",night).Replace("@NIGHT_CLOSE@",p.mode==2?"":"}")+
            String.Format(CultureInfo.InvariantCulture,"\n:root{{--cn-art:url(\"{0}\");--cn-opacity:{1}%;--cn-chat:{2}%;--cn-blur:{3}px;--cn-x:{4}%;--cn-offset:{5}%;--cn-petals:{6}}}\n",url,p.opacity,p.chat,p.blur,p.x,p.y*.50-8,p.petals?"\"\"":"none");
    }
}
public class ThemeState {
    public string file="";
    public bool hasTheme,hasMode,hasSelection;
    public object theme,mode,selection;
}
public class Cache {
    const string stock="496354B0A2BCB17CDB7210AA6CDD731146044F19704030767F64F30496F12C63";
    const string marker="/* CloudNap-Preset 1 ";
    const string theme="theme-tpbfrv";
    public readonly string dir,target,backup,state,root;
    public bool ThemeSwitched,ThemeRestored;
    static string Digest(byte[] raw){
        using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(raw)).Replace("-","");
    }
    static string Digest(string text){return Digest(Encoding.UTF8.GetBytes(text));}
    static string Url(string path){
        return "local-file://local/"+String.Join("/",Array.ConvertAll(path.Replace('\\','/').Split('/'),s=>Uri.EscapeDataString(s)));
    }
    public Cache(string profile){
        root=Path.Combine(profile,".workbuddy-ai");
        dir=Path.Combine(root,"appearance-resources","theme-tpbfrv-1796733431000");
        target=Path.Combine(dir,"skin.v2.css");backup=target+".cloudnap-safe";
        state=Path.Combine(dir,"cloudnap-theme.json");
    }
    static void Regular(string path){
        if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new IOException("遇到链接路径，已停止写入。");
    }
    bool Stock(string contents){return Digest(contents.Replace(Url(dir)+"/",""))==stock;}
    string ImagePath(string id){return Path.Combine(dir,"cloudnap-"+id);}
    // 浅色是内置主题，样式编译在应用包内，没有可占用的皮肤缓存；这里改为把官方已选主题切到被占用的同心圆，启动即生效。
    string PrefsFile(){
        var storage=Path.Combine(root,"storage");
        if(!Directory.Exists(storage))return null;
        var files=new List<string>();
        foreach(var d in Directory.GetDirectories(storage,"user-*")){
            var f=Path.Combine(d,"global","preferences.json");
            if(File.Exists(f))files.Add(f);
        }
        if(files.Count==0)return null;
        if(files.Count==1)return files[0];
        var marked=files.FindAll(f=>{var t=File.ReadAllText(f);return t.Contains("\"appearanceTheme\"")||t.Contains("\"appearance.themeSelection\"");});
        if(marked.Count==1)return marked[0];
        return null; // 无法确定当前账号时只写皮肤，不猜测用户。
    }
    static string UidOf(string file,ThemeState prev){
        if(prev!=null&&prev.hasSelection){
            var d=prev.selection as Dictionary<string,object>;
            object uid;
            if(d!=null&&d.TryGetValue("uid",out uid)&&uid is string)return (string)uid;
        }
        var name=Path.GetFileName(Path.GetDirectoryName(Path.GetDirectoryName(file)));
        if(name!=null&&name.StartsWith("user-")){
            var s=name.Substring(5);
            if(s.EndsWith("-personal"))s=s.Substring(0,s.Length-9);
            return s;
        }
        return "";
    }
    static void Restore(Dictionary<string,object> d,string key,bool had,object value){
        if(had)d[key]=value;else d.Remove(key);
    }
    void SwitchTheme(){
        var file=PrefsFile();
        if(file==null)return;
        Regular(file);
        var dict=Config.Json.Deserialize<Dictionary<string,object>>(File.ReadAllText(file));
        if(dict==null)throw new InvalidDataException("WorkBuddy 偏好文件为空。");
        object current,selection,key;
        dict.TryGetValue("appearance.themeSelection",out selection);
        var selected=selection as Dictionary<string,object>;
        if(dict.TryGetValue("appearanceTheme",out current)&&theme.Equals(current)&&selected!=null&&selected.TryGetValue("resourceKey",out key)&&theme.Equals(key)){
            ThemeSwitched=true;return;
        }
        ThemeState prev=null;
        if(File.Exists(state)){Regular(state);prev=Config.Json.Deserialize<ThemeState>(File.ReadAllText(state));}
        if(prev!=null&&!String.Equals(file,prev.file,StringComparison.OrdinalIgnoreCase))throw new IOException("主题备份属于其他账号，请手动选择同心圆。");
        if(prev==null){
            prev=new ThemeState{file=file,hasTheme=dict.ContainsKey("appearanceTheme"),hasMode=dict.ContainsKey("theme"),hasSelection=dict.ContainsKey("appearance.themeSelection")};
            if(prev.hasTheme)prev.theme=dict["appearanceTheme"];
            if(prev.hasMode)prev.mode=dict["theme"];
            if(prev.hasSelection)prev.selection=dict["appearance.themeSelection"];
            Config.Atomic(state,Config.Json.Serialize(prev),null);
        }
        dict["appearanceTheme"]=theme;
        dict["theme"]="light";
        dict["appearance.themeSelection"]=new Dictionary<string,object>{{"resourceKey",theme},{"uid",UidOf(file,prev)},{"source","cloudnap"},{"revision",(long)(DateTime.UtcNow-new DateTime(1970,1,1)).TotalMilliseconds}};
        Config.Atomic(file,Config.Json.Serialize(dict),null);
        ThemeSwitched=true;
    }
    void RestoreTheme(){
        if(!File.Exists(state))return;
        Regular(state);
        var prev=Config.Json.Deserialize<ThemeState>(File.ReadAllText(state));
        if(prev!=null&&!String.IsNullOrEmpty(prev.file)&&File.Exists(prev.file)){
            Regular(prev.file);
            var dict=Config.Json.Deserialize<Dictionary<string,object>>(File.ReadAllText(prev.file));
            if(dict!=null){
                object cur,sel;
                dict.TryGetValue("appearanceTheme",out cur);
                dict.TryGetValue("appearance.themeSelection",out sel);
                var sd=sel as Dictionary<string,object>;object src=null;
                // 只在主题仍是我们切过去的那份时还原，不覆盖用户之后自己做的选择。
                if(String.Equals(cur as string,theme)&&sd!=null&&sd.TryGetValue("source",out src)&&String.Equals(src as string,"cloudnap")){
                    Restore(dict,"appearanceTheme",prev.hasTheme,prev.theme);
                    Restore(dict,"theme",prev.hasMode,prev.mode);
                    Restore(dict,"appearance.themeSelection",prev.hasSelection,prev.selection);
                    Config.Atomic(prev.file,Config.Json.Serialize(dict),null);
                    ThemeRestored=true;
                }
            }
        }
        File.Delete(state);
    }
    // 仅识别已核对的官方文件或带有完整内容摘要的本工具预设。
    string Check(string text){
        if(Stock(text)){
            if(File.Exists(backup))throw new IOException("同心圆已是原版，但仍有旧备份。已保留两份文件。");
            return null;
        }
        int newline=text.IndexOf('\n');
        if(newline<0||!text.StartsWith(marker))throw new IOException("同心圆并非匹配的原版。若装过旧版皮肤，请先用旧版还原；如已更新，请勿强制替换。");
        var fields=text.Substring(marker.Length,newline-marker.Length).Split(' ');
        if(fields.Length!=3||!Regex.IsMatch(fields[0],@"^[A-F0-9]{64}\.(png|jpg)$")||fields[1]!=Digest(text.Substring(newline+1)))
            throw new IOException("现有皮肤被修改，已停止覆盖。");
        Regular(backup);
        if(!Stock(File.ReadAllText(backup)))throw new IOException("原版备份校验失败。");
        var art=ImagePath(fields[0]);
        if(File.Exists(art)){
            Regular(art);if(Digest(File.ReadAllBytes(art))!=fields[0].Substring(0,64))throw new IOException("缓存的图片被修改，已保留。");
        }
        return fields[0];
    }
    public void Write(Config cfg){
        ThemeSwitched=false;ThemeRestored=false;
        if(!File.Exists(target))throw new IOException("找不到对应版本的「同心圆」。请在 WorkBuddy 设置 → 外观中选择一次，然后从托盘退出再试。");
        for(var d=new DirectoryInfo(dir);d!=null&&d.Name!="";d=d.Parent){Regular(d.FullName);if(d.Name==".workbuddy-ai")break;}
        Regular(target);
        var before=File.ReadAllText(target);
        string overlayBackup=null;
        var baseline=before;
        // 仅接受已知覆盖工具留下的完整备份链。其他第三方样式继续拒绝覆盖。
        if(before.StartsWith("/* ganyu-skin-slot v1.2.0 */",StringComparison.Ordinal)){
            var nested=target+".ganyu-backup";
            var meta=Path.Combine(dir,"ganyu-slot.json");
            Regular(nested);Regular(meta);
            var info=Config.Json.Deserialize<Dictionary<string,object>>(File.ReadAllText(meta));
            baseline=File.ReadAllText(nested);
            if(info==null||!theme.Equals(info["themeKey"])||!"skin.v2.css.ganyu-backup".Equals(info["backup"])||
                !before.StartsWith(Convert.ToString(info["marker"]),StringComparison.Ordinal)||
                Convert.ToInt64(info["bytes"])!=new FileInfo(target).Length||!baseline.StartsWith(marker,StringComparison.Ordinal))
                throw new IOException("甘雨皮肤备份链不匹配，已停止覆盖。");
            overlayBackup=target+".ganyu-preserved-"+Guid.NewGuid().ToString("N")+".bak";
        }
        var previous=Check(baseline);
        if(cfg==null){
            if(previous!=null){
                if(File.ReadAllText(target)!=before)throw new IOException("主题已变化，请重试。");
                File.Replace(backup,target,overlayBackup);
                if(!Stock(File.ReadAllText(target)))throw new IOException("还原后原版校验失败。");
                File.Delete(ImagePath(previous));
            }
            RestoreTheme();
            return;
        }
        var bytes=cfg.ImageBytes();string id=Digest(bytes)+(bytes[0]==137?".png":".jpg"),image=ImagePath(id);
        var style=cfg.Render(Url(image));
        var next=marker+id+" "+Digest(style)+" */\n"+style;
        if(File.Exists(image)){
            Regular(image);
            if(previous!=id||Digest(File.ReadAllBytes(image))!=Digest(bytes))throw new IOException("壁纸文件名已被占用。");
        }else{
            using(var stream=new FileStream(image,FileMode.CreateNew,FileAccess.Write,FileShare.None))stream.Write(bytes,0,bytes.Length);
        }
        try{
            if(File.ReadAllText(target)!=before)throw new IOException("官方主题已变化，请重试。");
            Config.Atomic(target,next,previous==null?backup:overlayBackup);
        }catch{
            if(previous!=id&&File.ReadAllText(target)==before)File.Delete(image);
            throw;
        }
        if(Check(File.ReadAllText(target))!=id)throw new IOException("写入后校验失败。");
        if(previous!=null&&previous!=id)File.Delete(ImagePath(previous));
        try{SwitchTheme();}catch(Exception ex){throw new IOException("皮肤已写入，自动切换失败。请在外观中选择同心圆。"+ex.Message,ex);}
    }
}
