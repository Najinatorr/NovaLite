using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using System.Threading;
using System.Windows.Forms;
using System.Drawing;
partial class Nova {
[DllImport("hid.dll")] static extern void HidD_GetHidGuid(out Guid g);
[DllImport("cfgmgr32.dll",CharSet=CharSet.Unicode)] static extern int CM_Get_Device_Interface_ListW(ref Guid g,string id,[Out] char[] dest,int len,int flags);
[DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)] static extern SafeFileHandle CreateFile(string path,uint access,int share,IntPtr sa,int mode,int flags,IntPtr t);
[DllImport("hid.dll")] static extern bool HidD_GetPreparsedData(SafeFileHandle h,out IntPtr p);
[DllImport("hid.dll")] static extern bool HidD_FreePreparsedData(IntPtr p);
[DllImport("hid.dll")] static extern int HidP_GetCaps(IntPtr p,[Out] ushort[] caps);
static string[] HidList(){
 Guid g; HidD_GetHidGuid(out g); char[] b=new char[65536];
 if(CM_Get_Device_Interface_ListW(ref g,null,b,b.Length,0)!=0)throw new IOException("USB-lijst niet beschikbaar.");
 return new string(b).Split('\0').Where(x=>x.Length>0).ToArray();
}
static ushort[] Caps(string path){
 using(var h=CreateFile(path,0,3,IntPtr.Zero,3,0,IntPtr.Zero)){
 if(h.IsInvalid)throw new IOException("USB-interface niet toegankelijk (Windows "+Marshal.GetLastWin32Error()+").");
 IntPtr p; ushort[] c=new ushort[64];
 if(!HidD_GetPreparsedData(h,out p))throw new IOException("Windows kan de USB-interface niet uitlezen.");
 try{HidP_GetCaps(p,c);return c;}finally{HidD_FreePreparsedData(p);}
 }}
[DllImport("kernel32.dll")] static extern bool CancelIoEx(SafeFileHandle h,IntPtr p);
static FileStream Open(){
 var p=UniqueStation(Paths());
 var c=Caps(p); if(c[1]!=0xffc0)throw new IOException("Onbekend USB-profiel. Geen wijzigingen gedaan."); if(c[2]!=64 || c[3]!=64)throw new IOException("Afwijkende USB-rapportlengte. Invoer "+c[2]+", uitvoer "+c[3]+". Geen wijzigingen gedaan.");
 var h=CreateFile(p,0xc0000000,3,IntPtr.Zero,3,0x40000000,IntPtr.Zero);
 if(h.IsInvalid) throw new IOException("USB bezet of toegang geweigerd. Sluit GG en probeer opnieuw.");
 return new FileStream(h,FileAccess.ReadWrite,64,true);
}
static void IO(FileStream s,byte[] b,bool read,int waitMs=1300){
 var ar=read?s.BeginRead(b,0,64,null,null):s.BeginWrite(b,0,64,null,null);
 // FileStream.EndRead/EndWrite still use the wait handle after WaitOne.
 bool timeout=!ar.AsyncWaitHandle.WaitOne(waitMs);
 if(timeout)CancelIoEx(s.SafeFileHandle,IntPtr.Zero);
 try{
 if(read){if(s.EndRead(ar)!=64)throw new IOException("Onvolledig antwoord.");}
 else s.EndWrite(ar);
 }catch(IOException){if(!timeout)throw;}catch(OperationCanceledException){if(!timeout)throw;}
 if(timeout)throw new UsbTimeout(read);
}
static byte[] Packet(int cmd,params byte[] data){
 byte[] b=new byte[64];b[0]=6;b[1]=(byte)cmd;data.CopyTo(b,2);return b;
}
static void Send(FileStream s,int cmd,params byte[] data){IO(s,Packet(cmd,data),false);}
sealed class UsbTimeout:IOException {
 public UsbTimeout(bool read):base("Geen USB-antwoord bij "+(read?"lezen":"verzenden")+"."){}
 }
 static byte[] Query(FileStream s,int cmd,int waitMs=1300){
 try{return RequestReport(s,cmd,waitMs);}
 catch(UsbTimeout ex){
 throw new IOException(ex.Message+" ("+(cmd==176?"Status B0":"Instellingen 20")+")",ex);
 }}
 static byte[] RequestReport(FileStream s,int cmd,int waitMs){
 Send(s,cmd);byte[] b=new byte[64];
 var clock=System.Diagnostics.Stopwatch.StartNew();
 for(int n=0;n<32;n++){IO(s,b,true,Math.Max(1,waitMs-(int)clock.ElapsedMilliseconds));if(b[0]==6&&b[1]==cmd)return b;}
 throw new IOException("Onbekend antwoord. Controleer de firmwareversie.");
}
static int[] cmds={0xbd,0xb9,0x39,0x37,0xbf,0xc3,0x2e};
static int[] presets={0,1,2,3,4,12,13};
static int[] Decode(byte[] a,byte[] b){
 if(a[15]!=8&&a[15]!=2)throw new IOException("Basisstation gevonden. Headset offline of onbekende status (0x"+a[15].ToString("X2")+").");
 return new int[]{a[10],a[8],b[18],b[17],a[11],a[13],b[6]}.Concat(b.Skip(7).Take(10).Select(x=>(int)x)).ToArray();
}
static int[] Read(FileStream s,out string info){
 var a=Query(s,176);info=Info(a);
 if(!Online(a))throw new IOException("Basisstation bereikbaar. Controleer de 2,4 GHz-verbinding van de headset.");
 var b=Query(s,32);
 return Decode(a,b);
}
static string Battery(int b){return b>8||b==0?"—":(b*12.5).ToString("0.#",System.Globalization.CultureInfo.GetCultureInfo("nl-NL"))+"%";}
Shell f=new Shell();
ComboBox[] boxes=new ComboBox[7]; NumericUpDown[] bands=new NumericUpDown[10];
Button refresh;Label state,note;int[] original;
Color mint=Color.FromArgb(95,235,195),gray=Color.FromArgb(173,190,207);
Glass skin;
void Repaint(){if(skin!=null&&!skin.IsDisposed)skin.Invalidate();}
Nova(){
 f.Text="Nova Lite 1.1.0   /   Arctis Nova Pro Wireless";
 f.FormBorderStyle=FormBorderStyle.None;f.AutoScaleMode=AutoScaleMode.None;
 f.StartPosition=FormStartPosition.CenterScreen;f.BackColor=Color.FromArgb(16,18,37);
 state=new Label{Text="Verbinding controleren..."};
 note=new Label();activity=new Label();refresh=new Button();
 string[] levels=Enumerable.Range(0,11).Select(i=>i.ToString()).ToArray();
 string[][] options={new[]{"Uit","Transparant","ANC"},levels,new[]{"Uit","Laag","Midden","Hoog"},levels.Skip(1).ToArray(),levels,new[]{"Snelheid","Bereik"},new[]{"Flat","Bass Boost","Focus","Smiley","Eigen curve","FPS Footsteps","GTA V"}};
 for(int i=0;i<7;i++){
 int index=i;
 var box=boxes[i]=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList};
 box.Items.AddRange(options[i]);box.SelectedIndexChanged+=delegate{Edited(index);};
 }
 for(int i=0;i<10;i++){
 int index=i+7;
 var n=bands[i]=new NumericUpDown{Minimum=-10,Maximum=10,Increment=.5m,DecimalPlaces=1};
 n.ValueChanged+=delegate{Edited(index);};
 }
 delay.Tick+=delegate{delay.Stop();ProcessQueue();};
 f.Shown+=delegate{StartRead();};
 SetupMixer();SetupWatch();skin=new Glass(this);f.Controls.Add(skin);
 f.FormClosing+=(sender,e)=>{
 if(e.CloseReason==CloseReason.UserClosing&&((busy&&writing)||pending.Any(x=>x.HasValue))){
 e.Cancel=true;closing=true;EnableInputs();delay.Stop();ProcessQueue();
 }};
 PrepareTools();f.FormClosed+=delegate{delay.Dispose();foreach(var c in boxes)c.Dispose();foreach(var n in bands)n.Dispose();state.Dispose();note.Dispose();refresh.Dispose();activity.Dispose();feedback.Dispose();mixer.Dispose();};
 EnableInputs();
}
[STAThread] static int Main(string[] args){
 Glass.Dpi();Application.EnableVisualStyles();
 if(args.Contains("--test")){
 var a=new byte[64];var b=new byte[64];a[15]=8;a[10]=2;b[17]=5;b[18]=3;b[6]=4;b[7]=20;
 var v=Decode(a,b);var ui=new Nova();ui.Mix();Console.WriteLine(string.Join(" | ",ui.mixer.Controls.OfType<Label>().Select(l=>l.Text)));if(AppName("FiveM_b3500_GTAProcess")!="FiveM"||AppName("Discord")!="Discord"||AppName("chrome")!=null)return 4;
 if(v.Length!=17||v[0]!=2||v[2]!=3||v[3]!=5||v[7]!=20||Packet(57,3)[2]!=3||ui.boxes[0].Enabled)return 1;
 ui.Render(v);ui.bands[0].Value=2.5m;
 if(ui.pending[7]!=25||!ui.boxes[0].Enabled)return 2;ui.delay.Stop();
 a[15]=1;try{Decode(a,b);return 3;}catch(IOException){}
 return 0;}
 ReadLanguage(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"NovaLite","options.txt"));
 bool first;
 using(var guard=new Mutex(true,@"Local\NovaLite014",out first)){
 if(!first){if(!args.Contains("--login"))Notice("Nova Lite draait al. Open de app via het systeemvak.");return 0;}
 int delaySec;
 if(args.Length==2&&args[0]=="--login"&&int.TryParse(args[1],out delaySec)&&delaySec>0&&delaySec<=20)Thread.Sleep(delaySec*1000);
 if(!args.Contains("--login")&&!args.Contains("--no-splash"))using(var intro=new Intro())intro.ShowDialog();
 var app=new Nova();app.MigrateLogin();app.InitStudio(args.Contains("--login"));Application.Run(app.f);
 }return 0;
}
}



