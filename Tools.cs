using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Runtime.InteropServices;
partial class Nova {
 sealed class Shell : Form {
 public Action shortcut;
 protected override void WndProc(ref Message m){
 if(m.Msg==0x312&&m.WParam.ToInt32()==4931&&shortcut!=null){shortcut();return;}
 base.WndProc(ref m);
 }}
 [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr hwnd,int id,uint mods,uint key);
 [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr hwnd,int id);
 bool warnLow=true,lowShown,keepTop,shortcutEnabled,noSpin,hotRegistered;
 string prefError="";
 bool hudPin=true;
 Point? hudPosition;
 void LoadHud(string[] lines){
 hudPin=!lines.Contains("hudFree");hudPosition=null;
 var loc=lines.FirstOrDefault(l=>l.StartsWith("hud="));
 if(loc==null)return;
 var xy=loc.Substring(4).Split(',');int x,y;
 if(xy.Length==2&&int.TryParse(xy[0],out x)&&int.TryParse(xy[1],out y))hudPosition=new Point(x,y);
 }
 string prefs=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"NovaLite","options.txt");
 void LoadPrefs(){
 try{
 if(!File.Exists(prefs))return;
 var lines=File.ReadAllLines(prefs);LoadHud(lines);autoPhone=lines.Contains("autoPhone");strength=lines.Contains("level25")?25:lines.Contains("level75")?75:50;
 warnLow=!lines.Contains("noAlert");keepTop=lines.Contains("pin");shortcutEnabled=lines.Contains("hotkey");noSpin=lines.Contains("still");
 }catch{prefError="Voorkeuren niet leesbaar.";}
 }
 void SavePrefs(){
 try{
 Directory.CreateDirectory(Path.GetDirectoryName(prefs));
 StoreLines(prefs,new[]{warnLow?"":"noAlert",keepTop?"pin":"",shortcutEnabled?"hotkey":"",noSpin?"still":"",autoPhone?"autoPhone":"","level"+strength,hudPin?"":"hudFree",hudPosition.HasValue?"hud="+hudPosition.Value.X+","+hudPosition.Value.Y:""});
 }catch{prefError="Bewaren mislukt. De verandering geldt voor deze sessie.";}
 }
 void SetShortcut(){
 if(shortcutEnabled&&!hotRegistered){
 hotRegistered=RegisterHotKey(f.Handle,4931,0x4003,0x4D);
 if(!hotRegistered){shortcutEnabled=false;prefError="Ctrl + Alt + M is niet beschikbaar. Controleer andere apps.";}
 }else if(!shortcutEnabled&&hotRegistered){
 UnregisterHotKey(f.Handle,4931);hotRegistered=false;
 }}
 void ToggleMic(){
 try{
 if(micro==null)Mix();
 if(micro==null)throw new IOException();
 micro.Toggle();windowsUnknown=false;UpdateTray();Repaint();
 }catch{Message("Windows-microfoon niet bereikbaar.",true);}
 }
 Icon redMic;
 void PrepareTools(){
 LoadPrefs();
 f.shortcut=ToggleMic;
 f.Shown+=delegate{f.TopMost=keepTop;SetShortcut();};
 f.FormClosing+=(s,e)=>{if(!e.Cancel){if(hotRegistered){UnregisterHotKey(f.Handle,4931);hotRegistered=false;}RestoreMix();}};
 
 }
 bool ReallyMuted{get{return headsetMuted==true||WindowsMuted==true;}}
 void TrayIndicator(){
 if(redMic==null){
 using(var b=new Bitmap(48,48)){
 using(var g=Graphics.FromImage(b)){
 g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;g.FillEllipse(Brushes.Crimson,0,0,47,47);
 using(var p=new Pen(Color.White,4)){g.DrawLine(p,14,14,34,34);g.DrawLine(p,14,34,34,14);}
 }
 var h=b.GetHicon();try{redMic=(Icon)Icon.FromHandle(h).Clone();}finally{ReleaseIcon(h);}
 }}
 var desired=ReallyMuted?redMic:f.Icon;
 if(tray.Icon!=desired)tray.Icon=desired;
 }
 [DllImport("user32.dll",EntryPoint="DestroyIcon")]static extern bool ReleaseIcon(IntPtr h);
 string btSample,btStart;
enum RadioState { Unknown, Off, Unlinked, Connected, Playing }
RadioState btRadio;
bool pendingRadio;
bool AwaitingRadio {get{return pendingRadio&&!linkLost&&btRadio==RadioState.Unknown;}}
void MarkRadioGap(){
 if(btRadio==RadioState.Playing||btRadio==RadioState.Connected)pendingRadio=true;
}
RadioState ReportedRadio(byte[] packet){
 var next=DecodeBT(packet[4],packet[5]);
 if(pendingRadio&&next==RadioState.Off)return RadioState.Unknown;
 return next;
}
RadioState LiveBT{get{return linkLost||btSample==null?RadioState.Unknown:btRadio;}}
static RadioState DecodeBT(byte mode,byte link){
 // Only combinations measured on this base station are mapped.
 if(mode==4&&link==4)return RadioState.Playing;
 if(mode==4&&link==1)return RadioState.Connected;
 if(mode==4&&link==2)return RadioState.Unlinked;
 if(mode==1&&link==0)return RadioState.Off;
 return RadioState.Unknown;
}
string BtLabel {get{switch(LiveBT){case RadioState.Playing:return "Speelt af";case RadioState.Connected:return "Verbonden";case RadioState.Unlinked:return "Niet verbonden";case RadioState.Off:return "Uit";default:return "Onbekend";}}}
void ResetBT(){
 MarkRadioGap();
 btRadio=RadioState.Unknown;btSample=null;btStart=null;FollowPlayback();
}
 void Telemetry(byte[] a){
 string sample=BitConverter.ToString(a,2,4);
 var next=ReportedRadio(a);
 if(next!=RadioState.Unknown)pendingRadio=false;
 if(sample!=btSample||next!=btRadio){btSample=sample;btRadio=next;Repaint();UpdateTray();}
 if(extra)Track(a);
 FollowPlayback();if(a[6]>2&&a[6]<=8)lowShown=false;
 if(a[6]>=1&&a[6]<=2&&a[15]==8&&warnLow&&!lowShown&&tray!=null){
 lowShown=true;ShowLocalizedTip(4500,"Nova Lite / Accu bijna leeg","Headset "+Battery(a[6])+"   |   Reserve "+Battery(a[7])+(a[7]>=7?" • Wissel de accu":a[7]<=2?" • Controleer de reserveaccu":""),ToolTipIcon.Warning);
 }}
 sealed class Level {public Channel ch;public float before,after;}
 readonly List<Level> lowered=new List<Level>();
 int strength=50;
 string mixReport="";
 bool autoPhone,autoOwns,previousPlaying;
 void FollowPlayback(){
 bool playing=autoPhone&&LiveBT==RadioState.Playing;
 if(previousPlaying==playing)return;
 previousPlaying=playing;
 if(!playing){
 if(autoOwns){autoOwns=false;RestoreMix();}
 return;
 }
 if(lowered.Count!=0)return;
 // Refresh stale app sessions when playback starts with the window in the tray.
 if(!f.Visible&&source!=null)try{Mix();poll.Stop();}catch{Message("Mixer niet beschikbaar.",true);return;}
 PhoneMix();autoOwns=lowered.Count>0;
 }
 void ToggleAutomatic(){
 autoPhone=!autoPhone;SavePrefs();FollowPlayback();Repaint();
 }
 void ManualMix(){autoOwns=false;PhoneMix();}
 void PhoneMix(){
 if(lowered.Count!=0){RestoreMix();return;}
 int failed=0;
 foreach(var ch in apps.ToArray()){
 if(ch.key=="Discord"||ch.name.StartsWith("Discord (",StringComparison.OrdinalIgnoreCase))continue;
 try{
 if(ch.alive!=null&&!ch.alive())continue;
 float v=ch.read();if(v<=.001f||ch.muted())continue;
 float target=v*strength/100f;
 ch.write(target);float actual=ch.read();
 if(actual<v-.0001f)lowered.Add(new Level{ch=ch,before=v,after=actual});else failed++;
 ch.Refresh();
 }catch{failed++;}
 }
 mixReport=lowered.Count==0?"Geen andere actieve pc-app gevonden.":lowered.Count+" pc-sessie(s) zachter. Discord blijft gelijk.";
 if(failed>0)mixReport+=" Overgeslagen: "+failed+".";
 try{Balance();}catch{}Repaint();
 }
 void RestoreMix(){
 if(lowered.Count==0)return;
 int kept=0,restored=0;
 foreach(var item in lowered){
 try{
 var ch=item.ch;
 if(ch.alive!=null&&!ch.alive()){kept++;continue;}
 if(Math.Abs(ch.read()-item.after)>.0005f){kept++;continue;}
 ch.write(item.before);
 if(Math.Abs(ch.read()-item.before)>.016f){kept++;continue;}
 restored++;
 }catch{kept++;}
 }
 lowered.Clear();
 mixReport=restored+" hersteld."+(kept==0?"":" "+kept+" gewijzigd of niet beschikbaar.");
 foreach(var ch in apps)try{ch.Refresh();}catch{}
 try{Balance();}catch{}Repaint();
 }
 sealed partial class Glass {
 public bool phone;
 bool prefsPage;
 void SetSpin(bool off){paused=off;n.noSpin=off;SpinState();n.SavePrefs();Invalidate();}
 void MenuButton(string id,string title,int x,int y,int w,bool selected,Action action,bool enabled=true){
 bool on=hover==id&&enabled;
 Box(x,y,w,36,10,selected?A(blue,on?82:54):A(white,on?31:10),selected?A(blue,130):edge);
 TextAt(title,x+3,y+6,w-6,14,!enabled?dim:selected?white:sub,true,1,24);
 if(enabled)Hot(id,x,y,w,36,title,action);
 }
 void Tabs(){
 MenuButton("pc","2,4 GHz",285,20,115,!phone,()=>phone=false);
 var btColor=n.LiveBT==RadioState.Playing?cyan:n.LiveBT==RadioState.Connected?green:n.LiveBT==RadioState.Off?dim:C(0xffc293);
 Box(406,20,255,36,10,phone?A(blue,54):A(white,hover=="bt"?31:10),phone?A(blue,130):edge);
 TextAt("Bluetooth",419,27,90,14,phone?white:sub,true);
 Dot(515,38,4,btColor);
 TextAt(n.BtLabel,525,27,129,14,btColor,true);
 Hot("bt",406,20,255,36,"Bluetooth en telefoonmix",()=>phone=true);
 if(n.lowered.Count>0)Dot(650,25,3,cyan);
 MenuButton("studio","Studio",668,20,72,false,n.OpenStudio);
 MenuButton("prefs","Opties",746,20,81,false,()=>{prefsPage=true;SpinState();});
 }
 void Switch(string id,int y,string title,string hint,bool enabled,Action action){
 TextAt(title,240,y,505,16,white,true);TextAt(hint,240,y+24,554,14,sub);
 Box(847,y+7,51,27,14,enabled?A(cyan,175):C(0x42496b),hover==id?white:edge);
 Dot(enabled?884:861,y+20.5f,9,white);
 Hot(id,233,y-5,677,58,title,()=>{n.prefError="";action();n.SavePrefs();});
 }
 void PrefsPage(){
 hits.Clear();Box(0,0,W,H,22,C(0x030615,178),clear);Box(203,112,754,536,23,C(0x1c2442),A(blue,82));
 Heading("settings","Algemene instellingen",232,139,blue);
 TextAt("Taal",590,141,100,14,sub,true,2);
 MenuButton("langNL","NL",706,131,84,!english,()=>n.SetLanguage(false));
 MenuButton("langEN","EN",798,131,84,english,()=>n.SetLanguage(true));
 IconButton("exitPrefs","close",922,150,"Terug",()=>{prefsPage=false;SpinState();});
 TextAt("Voorkeuren op deze pc",234,177,500,14,sub);
 Switch("pin",220,"Altijd op de voorgrond","Houd Nova Lite boven andere vensters.",n.keepTop,()=>{n.keepTop=!n.keepTop;win.TopMost=n.keepTop;});
 Switch("spinPref",300,"Draaiend 3D-model","Pauzeert automatisch in het systeemvak.",!paused,()=>SetSpin(!paused));
 Switch("alert",380,"Accuwaarschuwing","Een melding zodra de accu op 25% of lager staat.",n.warnLow,()=>n.warnLow=!n.warnLow);
 Switch("hot",460,"Ctrl + Alt + M","Demp de Windows-microfoon of zet hem weer aan, ook tijdens het gamen.",n.shortcutEnabled,()=>{n.shortcutEnabled=!n.shortcutEnabled;n.SetShortcut();});
 Line(edge,1,234,548,918,548);
 TextAt(n.prefError!=""?n.prefError:"De fysieke dempknop blijft onafhankelijk van Windows en Discord.",234,565,675,14,n.prefError==""?sub:pink,false,0,48);
 }
 void Phone(){
 Heading("bars","Telefoonmix",48,258,cyan);
  MenuButton("autoPhone",n.autoPhone?"Automatisch aan":"Automatisch uit",509,254,200,n.autoPhone,n.ToggleAutomatic);
 TextAt(n.autoPhone?"Bij telefoonaudio gaan pc-apps zachter. Discord blijft gelijk.":"Kies hoeveel volume pc-apps behouden. Discord blijft gelijk.",47,295,655,15,sub);
 bool active=n.lowered.Count>0;
 for(int i=1;i<=3;i++){int level=25*i;MenuButton("mix"+i,level+"%",48+(i-1)*86,334,78,n.strength==level,()=>{n.strength=level;n.SavePrefs();},!active);}
 MenuButton("duck",active?"Volume herstellen":"Pc zachter zetten",467,334,242,true,n.ManualMix);
 TextAt(n.mixReport==""?"Automatisch volgt het starten en stoppen van Bluetooth-audio.":n.mixReport,47,377,667,14,sub,false,0,43);
 Heading("head","Bluetooth op je telefoon",48,471,violet);
 TextAt("Laat 2,4 GHz aan voor Discord. Kies de Nova als audio-uitvoer op je telefoon.",47,510,664,15,white);
 TextAt("Bluetoothknop: 1 seconde voor aan of uit. Koppelen: vanuit Bluetooth uit 4 seconden vasthouden.",47,533,662,14,sub,false,0,44);
 TextAt("Een druk voor afspelen of pauze, twee voor het volgende nummer, drie voor het vorige.",47,574,662,14,sub);
 Line(edge,1,48,605,711,605);
 bool valid=!n.linkLost&&n.btSample!=null;
 string value=!valid?"Geen actuele USB-meting":"Bluetooth   /   "+n.BtLabel;
 TextAt(value,47,614,410,15,n.LiveBT==RadioState.Connected?green:n.LiveBT==RadioState.Playing?cyan:sub,true);
 TextAt(n.btStart==null?"Live USB   "+(valid?n.btSample:"-"):"Eerst "+n.btStart+"   /   Nu "+(valid?n.btSample:"onbekend"),47,642,472,14,sub);
 MenuButton("measure",n.btStart==null?"Waarde vastleggen":"Meting wissen",528,622,182,false,()=>n.btStart=n.btStart==null?n.btSample:null,valid||n.btStart!=null);
 string detail;
 switch(n.LiveBT){
 case RadioState.Playing:detail="De headset ontvangt Bluetooth-audio. Regel het volume op je telefoon.";break;
 case RadioState.Connected:detail="Er is een apparaat verbonden. Er speelt geen Bluetooth-audio.";break;
 case RadioState.Unlinked:detail="Bluetooth staat aan, maar er is geen apparaat verbonden.";break;
 case RadioState.Off:detail="Bluetooth staat uit op de headset.";break;
 default:detail=n.AwaitingRadio?"Na USB-herstel nog geen bevestiging. Pauzeer en hervat je muziek op de telefoon.":"Geen herkenbare afspeelstatus ontvangen.";break;
 }
 TextAt(detail,47,667,665,13,dim);
 }
 }
}

