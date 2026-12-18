using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Drawing;
using System.Diagnostics;using System.Linq;
using Microsoft.Win32;
using System.Collections.Generic;
[ComImport,Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")] class Enumerator{}
[ComImport,Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface Devices {void Skip();void Default();void Get([MarshalAs(UnmanagedType.LPWStr)]string id,out Device d);}
[ComImport,Guid("D666063F-1587-4E43-81F1-B948E807363F"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface Device {void Activate(ref Guid id,int ctx,IntPtr p,[MarshalAs(UnmanagedType.IUnknown)]out object obj);}
[ComImport,Guid("5CDF2C82-841E-4546-9722-0CF74078229A"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface Endpoint {void A();void B();void C();void D();void Set(float v,IntPtr p);void F();void Get(out float v);void H();void I();void J();void K();void Mute(int v,ref Guid p);void Muted(out int v);}
[ComImport,Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface Manager {void A();void B();void List(out Sessions s);}
[ComImport,Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface Sessions {void Count(out int n);void Get(int i,[MarshalAs(UnmanagedType.IUnknown)]out object c);}
[ComImport,Guid("bfb7ff88-7239-4fc9-8fa2-07c950be9c6d"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface Session {void State(out int n);void B();void C();void D();void E();void F();void G();void H();void I();void Identifier([MarshalAs(UnmanagedType.LPWStr)]out string id);void Instance([MarshalAs(UnmanagedType.LPWStr)]out string id);void Pid(out int id);}
[ComImport,Guid("87CE5498-68D6-44E5-9215-6DA47EF883D8"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface Simple {void Set(float v,IntPtr p);void Get(out float v);void Mute(bool v,IntPtr p);void Muted(out bool v);}
partial class Nova {
 NotifyIcon tray; Panel mixer;
 static Device Find(bool mic){
 string root=@"SOFTWARE\Microsoft\Windows\CurrentVersion\MMDevices\Audio\"+(mic?"Capture":"Render");
 string selected=null;
 using(var key=Registry.LocalMachine.OpenSubKey(root)){
 foreach(var name in key.GetSubKeyNames())using(var d=key.OpenSubKey(name)){
 if(d==null||(int)d.GetValue("DeviceState",0)!=1)continue;
 using(var props=d.OpenSubKey("Properties")){
 if(props==null||!IsNovaName(props.GetValue("{b3f8fa53-0004-438e-9003-51a46e139bfc},6") as string))continue;
 if(selected!=null)throw new System.IO.IOException("Meerdere Nova-audioapparaten actief. Kies één basisstation.");
 selected=name;
 }}}
 if(selected!=null){Device found;((Devices)new Enumerator()).Get((mic?"{0.0.1.00000000}.":"{0.0.0.00000000}.")+selected,out found);return found;}
 throw new Exception("Nova niet actief");
 }
 static T Activate<T>(Device d){object o;Guid g=typeof(T).GUID;d.Activate(ref g,23,IntPtr.Zero,out o);return (T)o;}
 static string AppName(string n){
 if(n.StartsWith("Discord",StringComparison.OrdinalIgnoreCase))return "Discord";
 if(n.StartsWith("FiveM",StringComparison.OrdinalIgnoreCase))return "FiveM";
 return null;
 }
 sealed class Channel {
 public Bitmap art;public string name;public Action<float> groupWrite;public string key;public Func<bool> signal;
 public Func<float> read;
 public Action<float> write;
 public Func<bool> muted;
 public Action<bool> mute;
 public Func<bool> alive;
 public float value,ratio;
 public TrackBar bar;public Button button;public Label label;
 public bool Refresh(){
 float v=read();bool changed=Math.Abs(value-v)>.0001f;value=v;
 if(bar!=null){
 int pct=Math.Max(0,Math.Min(100,(int)Math.Round(v*100)));
 bar.Value=pct;label.Text=name+"    "+pct+"%";if(signal!=null){bool sound=signal();label.ForeColor=sound?Color.FromArgb(95,235,195):Color.White;if(sound)label.Text+="  •";}
 bool off=muted();button.Text=off?"Gedempt":"Aan";button.ForeColor=off?Color.Orange:Color.FromArgb(95,235,195);
 }
 return changed;
 }
 public void Set(float v){
 write(v);Refresh();
 if(Math.Abs(value-v)>.016f)throw new InvalidOperationException(name+" bleef op "+Math.Round(value*100)+"%.");
 }
 public void Toggle(){
 bool wish=!muted();mute(wish);Refresh();
 if(muted()!=wish)throw new InvalidOperationException(name+" demping geweigerd.");
 }
 }
 List<Channel> apps=new List<Channel>();
 Channel group,micro;Label feedback;
 Timer poll=new Timer{Interval=800};
 static Channel EndpointRow(bool mic){
 var e=Activate<Endpoint>(Find(mic));
 return new Channel{name=mic?"Windows-microfoon":"Nova / alle apps",
 read=()=>{float v;e.Get(out v);return v;},write=x=>e.Set(x,IntPtr.Zero),
 muted=()=>{int m;e.Muted(out m);return m!=0;},mute=x=>{Guid id=Guid.Empty;e.Mute(x?1:0,ref id);}};
 }
 void Message(string text,bool error){
 feedback.Text=text;feedback.ForeColor=error?Color.Orange:gray;Repaint();
 }
 float Highest(){return apps.Count==0?0:apps.Max(a=>a.value);}
 void Balance(){
 float top=Highest();
 if(top>0)foreach(var a in apps)a.ratio=a.value/top;
 if(group!=null){group.bar.Enabled=top>0||apps.Any(a=>a.ratio>0);group.Refresh();}
 }
 void Scale(float target){
 bool changed=false;
 foreach(var a in apps){
 if(a.alive!=null&&!a.alive())throw new InvalidOperationException("App gesloten. Vernieuw de mixer.");
 changed|=a.Refresh();
 }
 if(changed)Balance();
 var failed=new List<string>();
 foreach(var a in apps)try{float value=Math.Min(1,target*a.ratio);if(a.groupWrite==null)a.Set(value);else{a.groupWrite(value);a.Refresh();if(Math.Abs(a.value-value)>.016f)failed.Add(a.name);}}catch{failed.Add(a.name);}
 if(failed.Count>0){Balance();throw new InvalidOperationException("Niet bevestigd bij "+string.Join(", ",failed)+".");}
 }
 void Row(Channel c){
 c.label=new Label();c.button=new Button();c.bar=new TrackBar{Maximum=100};
 c.Refresh();mixer.Controls.AddRange(new Control[]{c.label,c.button,c.bar});
 }
 void Volume(Channel c,int value){
 if(!c.bar.Enabled)return;
 try{c.Set(Math.Min(100,Math.Max(0,value))/100f);if(c!=group&&c!=micro)Balance();
 Message(c.name+"   "+c.bar.Value+"%",false);}
 catch(Exception ex){try{c.Refresh();Balance();}catch{c.bar.Enabled=false;}Message(ex.Message+" Vernieuw de mixer.",true);}
 Repaint();
 }
 void Mute(Channel c){
 try{c.Toggle();if(c==micro){windowsUnknown=false;UpdateTray();}Message(c.name+" / "+c.button.Text,false);}catch(Exception ex){Message(ex.Message,true);}
 Repaint();
 }
 void Sync(){
 if(!f.Visible||f.WindowState==FormWindowState.Minimized||Control.MouseButtons!=MouseButtons.None)return;
 try{
 if(++ticks%2==0&&source!=null&&ChangedSessions()){Mix();return;}if(micro!=null)micro.Refresh();
 bool changed=false;
 foreach(var a in apps){if(!a.alive()){Mix();return;}changed|=a.Refresh();}
 if(changed)Balance();else if(group!=null)group.Refresh();
 }catch{poll.Stop();Message("Audioverbinding gewijzigd. Vernieuw de mixer.",true);}
 }
 void Mix(){
 poll.Stop();foreach(var old in apps)if(old.art!=null)old.art.Dispose();source=null;var ratios=apps.Where(a=>a.key!=null).GroupBy(a=>a.key).ToDictionary(a=>a.Key,a=>a.First().ratio);apps.Clear();group=micro=null;
 while(mixer.Controls.Count>0)mixer.Controls[0].Dispose();
 var warnings=new List<string>();
 try{group=EndpointRow(false);group.read=Highest;group.write=Scale;Row(group);group.bar.Enabled=false;}
 catch{group=null;warnings.Add("Nova-uitvoer niet beschikbaar.");}
 try{micro=EndpointRow(true);Row(micro);windowsUnknown=false;}catch{micro=null;warnings.Add("Microfoon niet beschikbaar.");}
 try{
 source=Activate<Manager>(Find(false));
 var inputs=Scan(warnings);known=SessionKeys(inputs);
 foreach(var ch in Combine(inputs,warnings))try{
 if(ratios.ContainsKey(ch.key))ch.ratio=ratios[ch.key];
 Row(ch);apps.Add(ch);
 }catch{warnings.Add("Een app is niet toegankelijk.");}
 }catch{warnings.Add("Geen toegang tot audiosessies.");}
 try{Balance();}catch{warnings.Add("Vernieuw de mixer.");}
 if(apps.Count>0&&Highest()==0)warnings.Add("Alle apps staan op nul. Verhoog eerst een losse app.");Message(warnings.Count>0?string.Join(" ",warnings.Distinct()):apps.Count==0?"Speel geluid af via de Nova en klik op Mixer vernieuwen.":"Groen geeft geluid aan. Discord bundelt video en spraak op de Nova. Alle apps behoudt de verhoudingen.",warnings.Count>0);
 poll.Start();UpdateTray();Repaint();
 }
 void SetupMixer(){
 mixer=new Panel();feedback=new Label();
 poll.Tick+=delegate{var before=skin.MeterState();Sync();if(before!=skin.MeterState())Repaint();};
 f.Shown+=delegate{
 Mix();var menu=new ContextMenuStrip();
 tray=new NotifyIcon{Icon=f.Icon,Text="Nova Lite",ContextMenuStrip=menu,Visible=true};
 Action show=()=>{f.Show();f.WindowState=FormWindowState.Normal;f.Activate();Mix();};
 menu.Items.Add("Nova Lite openen",null,delegate{show();});
 menu.Items.Add("Microfoon aan / uit",null,delegate{ToggleMic();});
 menu.Items.Add("Afsluiten",null,delegate{f.Close();});
 LocalMenu(menu);tray.MouseClick+=(s,e)=>{if(e.Button==MouseButtons.Left)show();};
 f.Resize+=delegate{if(f.WindowState==FormWindowState.Minimized){poll.Stop();f.Hide();}};
 f.FormClosed+=delegate{poll.Dispose();foreach(var old in apps)if(old.art!=null)old.art.Dispose();tray.Visible=false;tray.Dispose();menu.Dispose();if(redMic!=null)redMic.Dispose();};
 };
 }
}











