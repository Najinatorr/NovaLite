using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Microsoft.Win32;
partial class Nova {
 readonly Dictionary<string,string> cfg=new Dictionary<string,string>();
 string path {get{return Path.Combine(Path.GetDirectoryName(prefs),"studio.ini");}}
 int Num(string k,int d=0){int i;return cfg.ContainsKey(k)&&int.TryParse(cfg[k],out i)?i:d;}
 string Get(string k,string d=""){return cfg.ContainsKey(k)?cfg[k]:d;}
 void Put(string k,object v){cfg[k]=v.ToString();try{Directory.CreateDirectory(Path.GetDirectoryName(path));StoreLines(path,cfg.Select(x=>x.Key+"="+x.Value).ToArray());}catch{Message("Voorkeur niet opgeslagen.",true);}}
 bool extra,maintaining,hearing;long latency;int failures,bat,reserve,autoOff=-1,drop=-1,ancBefore=-1;
 DateTime last,connected,played,step;double rate,playSec;int breaks;
 string lastBT="",report="";int ticksStudio;
 Form studio,mini;Label display,strip;Panel content;Timer beat=new Timer{Interval=1000},hold=new Timer{Interval=65};
 int page,yy;Color ink=Color.FromArgb(21,27,51),ice=Color.FromArgb(104,228,237);
 string eta{get{return rate>0&&bat>0?"≈ "+(rate*bat/3600).ToString("0.#")+" uur":"Nog aan het leren";}}
 void EventLog(string msg){
 try{var log=path+".log";if(File.Exists(log)&&new FileInfo(log).Length>64000)File.WriteAllText(log,"");
 File.AppendAllText(log,DateTime.Now+"  "+msg+Environment.NewLine);}catch{}
 }
 void Lost(){fullStep=false;drop=-1;bat=reserve=0;last=DateTime.MinValue;lastBT="";connected=DateTime.MinValue;played=DateTime.MinValue;}
 void Track(byte[] a){
 var now=DateTime.Now;
 if(now<last||(now-last).TotalSeconds>10)Lost();
 last=now;bat=a[6]<=8?a[6]:0;reserve=a[7]<=8?a[7]:0;autoOff=a[12];
 if(bat==0||a[15]!=8){drop=-1;fullStep=false;}
 else if(drop!=bat){
 double sec=(now-step).TotalSeconds;
 if(fullStep&&drop==bat+1&&sec>300&&sec<28800){
 int weight=Math.Min(5,samples);
 rate=(weight*rate+sec)/(weight+1);samples++;Put("samples",samples);Put("seconds",(int)rate);
 }
 fullStep=drop==bat+1;
 drop=bat;step=now;
 }
 string bt=ReportedRadio(a).ToString();
 if(lastBT==bt)return;
 if(played!=DateTime.MinValue){playSec+=(now-played).TotalSeconds;played=DateTime.MinValue;}
 if(bt=="Playing")played=now;
 if(bt=="Playing"||bt=="Connected"){if(connected==DateTime.MinValue)connected=now;}
 else if(connected!=DateTime.MinValue){breaks++;connected=DateTime.MinValue;}
 lastBT=bt;
 }
 [DllImport("user32.dll")]static extern short GetAsyncKeyState(int key);
 void InitStudio(bool login){
 extra=true;
 try{foreach(var line in File.ReadAllLines(path)){int j=line.IndexOf('=');if(j>0)cfg[line.Substring(0,j)]=line.Substring(j+1);}}catch{}
 if(cfg.ContainsKey("fx")){var loc=new Point(Num("fx"),Num("fy"));if(Screen.AllScreens.Any(s=>s.WorkingArea.Contains(loc))){f.StartPosition=FormStartPosition.Manual;f.Location=loc;}}
 samples=Math.Max(0,Num("samples"));rate=samples>0?Num("seconds"):0;hold.Tick+=delegate{Hear(GetAsyncKeyState(119)<0);};
 beat.Tick+=delegate{BootTick();if(ticksStudio%15==0)PhoneTick();Pulse();};
 f.VisibleChanged+=delegate{if(!f.Visible&&studio!=null&&!studio.IsDisposed&&page==2){EndTest();if(display!=null&&!display.IsDisposed)display.Text="Meting gestopt. Open Microfoontest opnieuw.";}};
 f.Shown+=delegate{
 hold.Enabled=Num("hold")==1;beat.Start();RestorePhone();
 if(login||Num("layout")>0){
 if(Num("layout")==1)skin.ToggleHud();
 if(Num("layout")==2)ShowMini();
 if(Num("layout")==3)f.WindowState=FormWindowState.Minimized;
 }
 };
 SystemEvents.PowerModeChanged+=Resume;
 f.FormClosing+=(s,e)=>{if(hearing){Hear(false);if(Has(pending)){e.Cancel=true;closing=true;delay.Stop();ProcessQueue();}}if(maintaining)e.Cancel=true;};
 f.FormClosed+=delegate{SystemEvents.PowerModeChanged-=Resume;beat.Dispose();hold.Dispose();StopRemote();if(studio!=null)studio.Dispose();if(mini!=null)mini.Dispose();};
 }
 void Resume(object sender,PowerModeChangedEventArgs e){if(e.Mode==PowerModes.Resume&&!watchClosed)try{f.BeginInvoke(new Action(()=>{if(!watchClosed){MarkRadioGap();Lost();Mix();StartRead();RestorePhone();}}));}catch{}}
 readonly List<Level> quiet=new List<Level>();
 void Hear(bool on){
 if(on==hearing)return;hearing=on;
 if(on){
 if(!f.Visible&&source==null&&apps.Count==0)Mix();
 foreach(var c in apps)try{var v=c.read();if(v>0){c.Set(v*.2f);quiet.Add(new Level{ch=c,before=v,after=c.value});}}catch{}
 ancBefore=-1;
 if(!maintaining&&Num("hearANC")==1&&boxes[0].Enabled&&boxes[0].SelectedIndex!=1){ancBefore=boxes[0].SelectedIndex;boxes[0].SelectedIndex=1;}
 }else{
 foreach(var l in quiet)try{if(Math.Abs(l.ch.read()-l.after)<.001)l.ch.Set(l.before);}catch{}
 quiet.Clear();
 if(ancBefore>=0&&boxes[0].Enabled&&boxes[0].SelectedIndex==1)boxes[0].SelectedIndex=ancBefore;
 }
 try{Balance();}catch{}Repaint();
 }
 bool Chat(Channel c){return Get("chat","Discord").Split(',').Any(x=>x.Trim()!=""&&c.name.StartsWith(x.Trim(),StringComparison.OrdinalIgnoreCase));}
 readonly Dictionary<string,float> baseline=new Dictionary<string,float>();
 int balancePoint=100;
 void ChatMix(int v){balancePoint=v;
 foreach(var a in apps)try{
 string id=a.key??a.name;if(!baseline.ContainsKey(id))baseline[id]=a.read();
 a.Set(baseline[id]*(Chat(a)?Math.Min(100,v):Math.Min(100,200-v))/100f);
 }catch{Message("Niet alle apps bereikbaar.",true);}
 if(v==100)baseline.Clear();try{Balance();}catch{}Repaint();
 }
 string[] triggers={"FiveM actief","Discord actief","Bluetooth speelt","Microfoon gedempt","Accu ≤ 25%","Vanaf tijdstip","USB beschikbaar"};
 string[] actions={"Toon mini-HUD","Toon groot venster","Pc zachter","Volume herstellen","Windows-mic dempen","Melding","Equalizer","Ruisonderdrukking"};
 bool[] previous=new bool[8];
 void Rules(){
 for(int i=0;i<8;i++){
 string k="r"+i;if(Num(k)!=1)continue;
 bool active=false;
 switch(Num(k+"t")){
 case 0:case 1:active=apps.Any(a=>a.name.StartsWith(Num(k+"t")==0?"FiveM":"Discord",StringComparison.OrdinalIgnoreCase));break;
 case 2:active=LiveBT==RadioState.Playing;break;
 case 3:active=ReallyMuted;break;
 case 4:active=bat>0&&bat<=2;break;
 case 5:active=DateTime.Now.Hour>=Num(k+"time");break;
 case 6:active=!linkLost&&original!=null;break;
 }
 if(Num(k+"inv")==1)active=!active;
 bool run=active&&!previous[i];previous[i]=active;if(!run)continue;
 int v=Num(k+(Num(k+"a")==6?"eq":"anc"));
 try{switch(Num(k+"a")){
 case 0:ShowMini();break;
 case 1:ShowFull();break;
 case 2:if(lowered.Count==0)ManualMix();break;
 case 3:if(lowered.Count>0)ManualMix();break;
 case 4:if(micro!=null&&!micro.muted())Mute(micro);break;
 case 5:ShowLocalizedTip(2200,"Nova Lite",triggers[Num(k+"t")]+(Num(k+"inv")==1?" • omgekeerd":""),ToolTipIcon.Info);break;
 case 6:case 7:var b=boxes[Num(k+"a")==6?6:0];if(b.Enabled&&v<b.Items.Count)b.SelectedIndex=v;break;
 }Log("Regel "+(i+1)+" / "+actions[Num(k+"a")]);}catch{Log("Regel mislukt");}
 }}
 string WidgetText(){return string.Join(Num("vertical")==1?"\r\n\r\n":"    ",Get("widgets","Accu,Mic,BT,Volume").Split(',').Take(4).Select(w=>w.Trim()=="Accu"?Battery(bat):w.Trim()=="Mic"?MicLabel:w.Trim()=="BT"?"BT "+BtLabel:w.Trim()=="Reserve"?"R "+Battery(reserve):w.Trim()=="Tijd"?eta:"Vol "+(group==null?"–":group.bar.Value+"%")));}
 void Pulse(){
 if(watchClosed)return;
 
 if(!f.Visible&&ticksStudio%3==0&&(web!=null||Num("hold")==1||mini!=null&&mini.Visible||cfg.Any(x=>x.Key.StartsWith("r")&&x.Value=="1"))){
 try{if(source==null||ChangedSessions()){Mix();poll.Stop();}else{foreach(var c in apps)c.Refresh();Balance();}}catch{}
 }
 if((studio==null||studio.IsDisposed||page!=6)&&cfg.Any(x=>x.Key.Length==2&&x.Key[0]=='r'&&x.Value=="1"))Rules();
 if(mini!=null&&mini.Visible){
 if(f.Visible){mini.Hide();return;}
 strip.Text=WidgetText();
 }
 if(studio==null||!studio.Visible||display==null||display.IsDisposed)return;
 if(page==9&&f.Visible&&f.WindowState!=FormWindowState.Minimized)Meter();
 if(page==0)display.Text=(!linkLost&&original!=null?"●  USB verbonden":"○  "+activity.Text)+"     /     "+latency+" ms per uitlezing\r\n"+failures+" storingsmeldingen     •     "+apps.Count+" apps     •     "+MicLabel+"\r\n"+(note.ForeColor==Color.Orange?note.Text:usbResult);
 if(page==3&&stepsLabel!=null&&!stepsLabel.IsDisposed)stepsLabel.Text="Volledig gemeten stappen   "+samples+"     /     "+LearnState();
 if(page==3&&btHelp!=null&&!btHelp.IsDisposed)btHelp.Text=AwaitingRadio?RadioHint:BatteryHint;
 if(page==3)display.Text="Headset   "+Battery(bat)+"     •     Reserve   "+Battery(reserve)+"     •     "+eta+"\r\nBluetooth   "+BtLabel+"     •     Verbonden sinds "+(connected==DateTime.MinValue?"–":connected.ToShortTimeString())+"\r\nAfgespeeld   "+TimeSpan.FromSeconds(playSec+(played==DateTime.MinValue?0:(DateTime.Now-played).TotalSeconds)).ToString(@"hh\:mm\:ss")+"     •     "+breaks+(breaks==1?" onderbreking":" onderbrekingen");
 if(page==4)display.Text=report;
 }
 void ShowFull(){
 if(mini!=null)mini.Hide();f.Show();f.WindowState=FormWindowState.Normal;if(skin.IsHud)skin.ToggleHud();f.Activate();Mix();
 }
 sealed partial class Glass {bool studioActive;public void PauseStudio(){studioActive=true;spin.Stop();ReleaseDashboard();hits.Clear();Invalidate();}public void ResumeStudio(){studioActive=false;SpinState();Invalidate();}public Rectangle MainBounds{get{return hud?fullBounds:win.Bounds;}}public bool IsHud{get{return hud;}}}
 void ShowMini(){
 if(studio!=null&&!studio.IsDisposed)studio.Close();
 if(mini!=null)mini.Dispose();
 bool vertical=Num("vertical")==1;
 mini=new Form{FormBorderStyle=FormBorderStyle.None,ShowInTaskbar=false,StartPosition=FormStartPosition.Manual,BackColor=ink,TopMost=hudPin,Opacity=Math.Max(.2,Math.Min(1,Num("opacity",100)/100d)),Size=vertical?new Size(164*Num("size",100)/100,182*Num("size",100)/100):new Size(484*Num("size",100)/100,56*Num("size",100)/100)};
 strip=new MiniBar(this){Dock=DockStyle.Fill,ForeColor=Color.FromArgb(Num("accent",ice.ToArgb()))};
 using(var mask=Curve(new Rectangle(0,0,mini.Width,mini.Height),34))mini.Region=new Region(mask);
  mini.Controls.Add(strip);
 var area=Screen.FromControl(f).WorkingArea;
 mini.Location=new Point(Num("mx",area.Right-mini.Width-15),Num("my",area.Top+15));
 if(!Screen.AllScreens.Any(s=>s.WorkingArea.Contains(mini.Bounds)))mini.Location=area.Location;
 Point grab=Point.Empty;bool moving=false;
 var click=new Timer{Interval=SystemInformation.DoubleClickTime};var menu=new ContextMenuStrip{BackColor=Night,ForeColor=Mist};
 mini.Disposed+=delegate{click.Dispose();menu.Dispose();};
 strip.MouseDown+=(s,e)=>{grab=e.Location;moving=false;};
 strip.MouseMove+=(s,e)=>{if(e.Button==MouseButtons.Left&&(moving||Math.Abs(e.X-grab.X)+Math.Abs(e.Y-grab.Y)>4)){moving=true;mini.Location=new Point(Cursor.Position.X-grab.X,Cursor.Position.Y-grab.Y);}};
 Action expand=()=>{mini.Hide();f.Show();f.WindowState=FormWindowState.Normal;if(!skin.IsHud)skin.ToggleHud();f.Activate();Mix();};
 click.Tick+=delegate{click.Stop();expand();};
 menu.Items.Add("HUD",null,delegate{expand();});menu.Items.Add("Dashboard",null,delegate{ShowFull();});menu.Items.Add("Studio",null,delegate{ShowFull();OpenStudio();});
 menu.Items.Add("Microfoon aan / uit",null,delegate{ToggleMic();});menu.Items.Add("Afsluiten",null,delegate{f.Close();});
 menu.Opening+=delegate{LocalMenu(menu);};
 strip.MouseUp+=(s,e)=>{if(e.Button==MouseButtons.Right){click.Stop();menu.Show(Cursor.Position);return;}if(moving){var a=Screen.FromControl(mini).WorkingArea;mini.Location=new Point(Math.Max(a.Left,Math.Min(a.Right-mini.Width,mini.Left)),Math.Max(a.Top,Math.Min(a.Bottom-mini.Height,mini.Top)));Put("mx",mini.Left);Put("my",mini.Top);}else if(click.Enabled){click.Stop();ShowFull();}else click.Start();};
 strip.MouseHover+=delegate{if(!menu.Visible&&!click.Enabled&&Num("hover")==1&&Control.MouseButtons==MouseButtons.None)expand();};
 mini.FormClosing+=(s,e)=>{if(!watchClosed){e.Cancel=true;expand();}};
 f.Hide();mini.Show();PulseMini();
 }
 void PulseMini(){strip.Text="Nova Lite    •    "+MicLabel;}

 Control Add(Control c,int h){
 c.SetBounds(18,yy,478,h);yy+=h+9;c.ForeColor=Color.White;c.BackColor=Color.FromArgb(38,46,76);
 content.Controls.Add(c);return c;
 }
 Label Labelled(string s,int h=30){var l=(Label)Add(new UiLabel{Text=s,TextAlign=ContentAlignment.MiddleLeft,Padding=new Padding(8,0,0,0)},h);l.BackColor=ink;l.ForeColor=ice;return l;}
 Button Btn(string t,Action act){var b=(Button)Add(new Soft{FlatStyle=FlatStyle.Flat,Text=t},36);b.FlatAppearance.BorderColor=Color.FromArgb(70,87,129);b.Click+=delegate{try{act();}catch(Exception e){Notice(e.Message);}};return b;}
 void Check(string title,string key){var c=(CheckBox)Add(new Switcher{Text=title,Checked=Num(key)==1,Padding=new Padding(9,0,0,0)},34);c.CheckedChanged+=delegate{Put(key,c.Checked?1:0);hold.Enabled=Num("hold")==1;if(!hold.Enabled)Hear(false);};}
 Choice Pick(string k,string[] items,int d=0){
 var c=(Choice)Add(new Choice{choices=items},34);
 if(items.Length>0)c.SelectedIndex=Math.Max(0,Math.Min(items.Length-1,Num(k,d)));c.SelectedIndexChanged+=delegate{Put(k,c.SelectedIndex);};return c;
 }
 TextBox Input(string k,string d){var t=(TextBox)Add(new TextBox{Text=k=="widgets"?WidgetNames(Get(k,d),english):Get(k,d),Tag=k},30);t.Leave+=delegate{Put(k,k=="widgets"?WidgetNames(t.Text,false):t.Text);};return t;}
 void Slider(string title,string k,int lo,int hi,int value,Action<int> change){
 var l=Labelled(title+"   "+value);var t=(Rail)Add(new Rail{Minimum=lo,Maximum=hi,Value=Math.Max(lo,Math.Min(hi,value)),TickStyle=TickStyle.None,AutoSize=false},28);
 t.ValueChanged+=delegate{l.Text=title+"   "+t.Value;change(t.Value);};t.MouseUp+=delegate{if(k!="")Put(k,t.Value);};t.KeyUp+=delegate{if(k!="")Put(k,t.Value);};
 }
 bool studioTest=false;
 void OpenStudio(){
 if(studio!=null&&!studio.IsDisposed){studio.Show();studio.BringToFront();return;}
 studio=new Form{Text="Nova Lite    /    Studio",StartPosition=FormStartPosition.CenterScreen,ClientSize=new Size(714,570),BackColor=ink,Font=new Font("Segoe UI",10),MaximizeBox=false,FormBorderStyle=FormBorderStyle.None,TopMost=f.TopMost};
 var title=new Label{Text="    NOVA    /    Studio",Bounds=new Rectangle(0,0,660,46),ForeColor=ice,Font=new Font("Segoe UI Semibold",13),TextAlign=ContentAlignment.MiddleLeft,BackColor=Color.FromArgb(36,43,78)};
 Point anchor=Point.Empty;title.MouseDown+=(s,e)=>anchor=e.Location;title.MouseMove+=(s,e)=>{if(e.Button==MouseButtons.Left&&!studio.TopLevel)f.Location=new Point(Cursor.Position.X-anchor.X-studio.Left,Cursor.Position.Y-anchor.Y-studio.Top);};
 var close=new Soft{Bounds=new Rectangle(660,0,54,46),Text="×",Font=title.Font,FlatStyle=FlatStyle.Flat,ForeColor=Color.White};close.FlatAppearance.BorderSize=0;close.Click+=delegate{studio.Close();};languageSwitch=new Soft{Bounds=new Rectangle(515,5,135,36),Text=english?"Nederlands":"English",ForeColor=ice};
 languageSwitch.Click+=delegate{SetLanguage(!english);};
 title.Width=510;
 studio.Controls.AddRange(new Control[]{title,languageSwitch,close});
 content=new Panel{Bounds=new Rectangle(173,52,537,510),AutoScroll=true,BackColor=ink};studio.Controls.Add(content);
 string[] pages={"Verbinding","ChatMix","Microfoontest","Activiteit","Basisstation","Mini-HUD","Regels","Telefoon","Opstarten","Prestaties"};
 for(int i=0;i<pages.Length;i++){
 int id=i;var bt=new Soft{nav=true,Text=pages[i],Bounds=new Rectangle(12,62+i*49,152,44),FlatStyle=FlatStyle.Flat,ForeColor=ice,BackColor=Color.FromArgb(32,42,73)};
 bt.FlatAppearance.BorderSize=0;bt.Click+=delegate{Page(id);};studio.Controls.Add(bt);
 }
 studio.FormClosed+=delegate{EndTest();};
 var studioFont=studio.Font;var titleFont=title.Font;studio.Disposed+=delegate{studioFont.Dispose();titleFont.Dispose();};
 if(!studioTest){
 if(skin.IsHud)skin.ToggleHud();
 studio.TopMost=false;studio.TopLevel=false;studio.AutoScaleMode=AutoScaleMode.None;
 f.Controls.Add(studio);studio.Location=new Point((f.ClientSize.Width-studio.Width)/2,(f.ClientSize.Height-studio.Height)/2);
 studio.Anchor=AnchorStyles.None;studio.BringToFront();skin.PauseStudio();using(var mask=Curve(new Rectangle(0,0,714,570),34))studio.Region=new Region(mask);
 studio.FormClosed+=delegate{if(!watchClosed){skin.Visible=true;skin.Focus();skin.ResumeStudio();}};
 }else{studio.ShowInTaskbar=false;studio.StartPosition=FormStartPosition.Manual;studio.Location=f.Location;}
 studio.Show();Page(0);
 }
 int rule=0;
 void Page(int id){
 EndTest();page=id;display=null;
 foreach(var button in studio.Controls.OfType<Button>()){
 bool active=button.Top==62+id*49;button.BackColor=active?Color.FromArgb(62,78,138):Color.FromArgb(32,42,73);button.ForeColor=active?Color.White:ice;
 }content.AutoScrollPosition=Point.Empty;while(content.Controls.Count>0)content.Controls[0].Dispose();yy=10;
 switch(id){
 case 0:
 Labelled("NOVA    /    DIAGNOSE");display=Labelled("",78);
 Btn("Apparaatcontrole en testrapport",DeviceReport);
 Btn("Opnieuw verbinden",()=>{StartRead();Mix();});
 Btn("USB-bediening herstellen…",RestartUsb);
 Labelled("Bij aanhoudende fouten. Windows kan om toestemming vragen. Audio en microfoon kunnen kort wegvallen.",44);
 Check("USB bij opstartfout één keer herstellen (Windows-toestemming)","bootUSB");
 Check("Extra opstartcontrole en melding bij aanhoudende storing","check");
 Btn("Controleer actieve SteelSeries-processen",()=>{
 var list=Process.GetProcesses();try{var names=list.Select(p=>{try{return p.ProcessName;}catch{return "";}}).Where(s=>s.StartsWith("SteelSeries",StringComparison.OrdinalIgnoreCase)).Distinct().ToArray();
 Notice(names.Length==0?"Geen SteelSeries-processen gevonden.":string.Join(", ",names)+"\nActief betekent niet dat USB geblokkeerd wordt.");}finally{foreach(var p in list)p.Dispose();}
 });
 Btn("Lokaal foutenlogboek bekijken",()=>{if(File.Exists(path+".log"))Process.Start("notepad.exe","\""+path+".log\"");else Notice("Nog geen meldingen.");});
 break;
 case 1:
 Labelled("GAME     ←     100 = oorspronkelijke mix     →     CHAT");
 Slider("ChatMix","",0,200,balancePoint,ChatMix);
 Btn("Oorspronkelijke mix herstellen",()=>{ChatMix(100);Page(1);});
 Labelled("Chat-apps, gescheiden door komma’s. Overige apps zijn game.");
 Input("chat","Discord");
 Check("F8 ingedrukt houden om pc-apps zachter te zetten","hold");
 Check("Ook tijdelijk Transparant kiezen via de headset","hearANC");
 Labelled("F8 blijft beschikbaar voor andere apps. Transparantie gebruikt de normale opslag van het basisstation. Bij kort of vaak indrukken liever uit laten. Bij verbindingsverlies kan handmatig herstel nodig zijn.",95);
 break;
 case 2:MicPage();break;
 case 3:Labelled("ACCU    /    BLUETOOTH");display=Labelled("",110);
 btHelp=Labelled(BatteryHint,75);
 stepsLabel=Labelled("",46);Btn("Verbruiksmodel wissen",()=>{rate=0;samples=0;fullStep=false;drop=-1;Put("samples",0);Put("seconds",0);Page(3);});break;
 case 4:
 Labelled("BASISSTATION    /    EXPERIMENTEEL");
 Labelled("Automatisch uitschakelen");var off=Pick("off",new[]{"Nooit","1 minuut","5 minuten","10 minuten","15 minuten","30 minuten","60 minuten"},autoOff);
 Btn("Timer toepassen",()=>Hardware(193,off.SelectedIndex));
 Labelled("OLED-helderheid");var oled=Pick("oled",Enumerable.Range(1,10).Select(x=>x.ToString()).ToArray(),4);
 Btn("Helderheid verzenden",()=>Hardware(133,oled.SelectedIndex+1));
 var screen=Pick("screen",new[]{"Volledig scherm","Eenvoudig scherm"});Btn("Schermmodus verzenden",()=>Hardware(137,screen.SelectedIndex));
 display=Labelled("",60);Labelled("Schermkeuzes zijn gewenste waarden. Controleer het scherm op het basisstation.",50);break;
 case 5:
 Btn("Mini-HUD openen",ShowMini);
 Slider("HUD-formaat (%)","size",80,140,Num("size",100),v=>{});
 Slider("Dekking (%)","opacity",20,100,Num("opacity",100),v=>{});
 Check("Verticale mini-HUD","vertical");Check("Uitklappen bij aanwijzen","hover");
 Labelled("Kies en orden maximaal vier velden uit Accu, Reserve, Mic, BT, Tijd en Volume. Gebruik komma’s.",54);
 Input("widgets","Accu,Mic,BT,Volume");
 Add(new ColorLink(this),42);
 Labelled("Wijzigingen gelden bij opnieuw openen.");break;
 case 6:
 string r="r"+rule;
 var slot=Pick("slot",Enumerable.Range(1,8).Select(j=>"Regel "+j).ToArray(),rule);
 slot.SelectedIndex=rule;slot.SelectedIndexChanged+=delegate{rule=slot.SelectedIndex;Page(6);};
 Check("Regel actief",r);Labelled("Wanneer");Pick(r+"t",triggers);Check("Voorwaarde omkeren",r+"inv");
 Labelled("Eenmalig uitvoeren zodra de voorwaarde geldt");Pick(r+"a",actions);
 Labelled("Beginuur (0–23)");Pick(r+"time",Enumerable.Range(0,24).Select(j=>j+":00").ToArray());
 Labelled("Keuze bij EQ of ruisonderdrukking");Pick(r+"eq",boxes[6].Items.Cast<string>().ToArray());Pick(r+"anc",boxes[0].Items.Cast<string>().ToArray());
 Labelled("Actief betekent een aanwezige audiosessie. Maak voor herstel een tweede regel. De regel werkt ook bij opstarten.",64);break;
 case 7:RemotePage();break;
 case 9:
 Labelled("NOVA LITE    /    PRESTATIES");
 display=Labelled("",162);
 Btn("Nieuwe meting",()=>{ResetMeter();Meter();});
 Labelled("Meting per seconde zolang deze pagina zichtbaar is. CPU is het aandeel van Nova Lite op de hele pc. RAM is het fysieke werkgeheugen van de app.",85);
 ResetMeter();break;
 case 8:
 Labelled("STARTWEERGAVE");Pick("layout",new[]{"Normaal","HUD","Mini-HUD","Systeemvak"});
 Labelled("Vertraging bij aanmelden");var wait=Pick("wait",new[]{"Direct","5 seconden","10 seconden","20 seconden"});
 Btn("Starten met Windows inschakelen",()=>{Startup(true,wait.SelectedIndex);});
 Btn("Starten met Windows uitschakelen",()=>Startup(false,0));
 Btn("Positie van groot venster onthouden",()=>{var b=skin.MainBounds;Put("fx",b.X);Put("fy",b.Y);});
 Labelled(LoginStatus(),54);Labelled("Kies na het wijzigen van de vertraging opnieuw Inschakelen. Windows kan deze opdracht apart blokkeren.",55);break;
 }
 Pulse();
 }
 [DllImport("cfgmgr32.dll",CharSet=CharSet.Unicode)]static extern int CM_Locate_DevNodeW(out uint node,string id,int flags);
 bool usbBlocked;string usbResult="";
 void RestartUsb(){RestartUsb(false);}
 async void RestartUsb(bool automatic){
 if(usbBlocked){Notice(usbResult);return;}
 if(busy||maintaining||Has(pending)||hearing){Notice("Wacht tot de uitlezing klaar is.");return;}
 try{
 var ids=Paths().Select(p=>p.Split('#')).Where(x=>x.Length==4&&x[1].Equals("vid_1038&pid_12e0&mi_04&col01",StringComparison.OrdinalIgnoreCase)&&System.Text.RegularExpressions.Regex.IsMatch(x[2],@"^[a-zA-Z0-9&_-]+$")).Select(x=>"HID\\"+x[1]+"\\"+x[2]).Distinct().ToArray();
  if(ids.Length!=1)throw new Exception("Geen uniek actief Nova-basisstation gevonden.");
 if((!automatic&&Notice("Alleen de USB-bediening van de Nova herstarten?\n"+ids[0]+"\nGeluid en microfoon kunnen kort wegvallen.","USB-bediening herstellen","Herstellen","Annuleren")!=DialogResult.Yes)||busy||Has(pending)||maintaining||watchClosed||closing||hearing)return;
 MarkRadioGap();maintaining=true;EnableInputs();
 await Task.Run(()=>{lock(usbGate)DropPort();});
 using(var p=Process.Start(new ProcessStartInfo(Path.Combine(Environment.SystemDirectory,"pnputil.exe"),"/restart-device \""+ids[0]+"\""){UseShellExecute=true,Verb="runas",WindowStyle=ProcessWindowStyle.Hidden})){
 await Task.Run(()=>p.WaitForExit());usbBlocked=p.ExitCode!=0;
 usbResult=p.ExitCode==3010?"Windows vraagt om een pc-herstart.":p.ExitCode==50?"Windows ondersteunt deze herstart niet.":p.ExitCode==0?"Herstart aangevraagd. Verbinding controleren…":"Windows-code "+p.ExitCode;
 EventLog(usbResult+" ("+p.ExitCode+")");if(usbBlocked&&!automatic)Notice(usbResult);}
 await Task.Delay(1800);
 }catch(Exception e){usbResult=e.Message;EventLog(usbResult);if(!automatic)Notice(usbResult);}
 finally{maintaining=false;EnableInputs();StartRead();}
 }
 async void Hardware(int cmd,int value){
 if(maintaining||busy||Has(pending)||linkLost||original==null||hearing){report="Wacht op de USB-verbinding.";return;}
 maintaining=true;EnableInputs();report="Bezig…";
 try{report=await Task.Run(()=>{lock(usbGate){DropPort();using(var s=connect()){
 if(!Online(Query(s,176)))throw new IOException("Headset offline.");
 Send(s,cmd,(byte)value);System.Threading.Thread.Sleep(60);Send(s,9);System.Threading.Thread.Sleep(250);
 if(cmd==193)return Query(s,176)[12]==value?"Timer bevestigd.":"Timer niet bevestigd.";
 return "Verzonden. Controleer het OLED-scherm.";}}});}
 catch(Exception e){report=e.Message;}finally{maintaining=false;EnableInputs();Log(report);}
 }
}







