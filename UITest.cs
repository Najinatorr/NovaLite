using System;
using System.Drawing;
using System.Windows.Forms;
partial class Nova {
 sealed partial class Glass {
 public void Frame(){using(var b=new Bitmap(Width,Height))using(var p=Graphics.FromImage(b))OnPaint(new PaintEventArgs(p,ClientRectangle));}
 public void Tap(int x,int y){
 Frame();int a=(int)Math.Round(x*sx),b=(int)Math.Round(y*sy);
 var e=new MouseEventArgs(MouseButtons.Left,1,a,b,0);
 OnMouseDown(e);OnMouseUp(e);Application.DoEvents();
 }
 void TapId(string id){
 Frame();var h=hits.Find(t=>t.id==id);Assert(h!=null,"missing "+id);
 Tap((int)(h.rect.X+h.rect.Width/2),(int)(h.rect.Y+h.rect.Height/2));
 }
 void TestHud(Station station,Action finish){
 var area=Screen.FromControl(win).WorkingArea;
 win.Location=new Point(area.Left+14,area.Top+14);
 Rectangle saved=win.Bounds;
 n.hudPosition=new Point(-120000,500);n.hudPin=true;offset=0;
 TapId("hud");Frame();
 Assert(hud&&win.TopMost&&!spin.Enabled&&area.Contains(win.Bounds)&&Width<saved.Width,"enter HUD");
 TapId("hPin");Assert(!win.TopMost,"unpin");
 var down=new MouseEventArgs(MouseButtons.Left,1,80,20,0);
 OnMouseDown(down);Assert(dragHud,"drag");
 MoveHud(new Point(area.Left+80,area.Bottom-win.Height+20));OnMouseUp(down);
 var pos=win.Location;Assert(area.Contains(win.Bounds)&&pos.X-area.Left<=30,"snap");
 n.hudPosition=null;n.hudPin=true;n.LoadPrefs();Assert(n.hudPosition==pos&&!n.hudPin,"saved position");
 Tap(222,201);Assert(n.apps[0].bar.Value==50,"HUD app volume");
 bool old=n.apps[0].muted();TapId("mute0");Assert(n.apps[0].muted()!=old,"app mute");
 TapId("next");Assert(offset==1,"HUD scroll");TapId("prev");
 bool m=n.micro.muted();TapId("hMic");Assert(n.micro.muted()!=m,"mic");TapId("hMic");
 TapId("page1");TapId("field4");TapId("opt7");finish();Assert(station.a[11]==7,"LED");
 TapId("page2");TapId("field6");TapId("opt4");finish();Tap(36,217);finish();Assert(station.b[7]==24,"HUD EQ");
 TapId("page3");TapId("mix2");Assert(n.strength==50,"phone strength");
 TapId("duck");Assert(n.lowered.Count>0,"phone");TapId("duck");Assert(n.lowered.Count==0,"restore");
 TapId("hPrefs");TapId("hlog");Assert(journal,"history");TapId("back");
 TapId("hFull");Assert(!hud&&win.Bounds==saved&&win.TopMost==n.keepTop&&spin.Enabled,"back to full");
 Zoom();Frame();TapId("hud");Assert(win.Location==pos&&win.Region!=null,"from fullscreen");
 TapId("hFull");Assert(large&&win.Region==null&&win.Bounds==area,"return fullscreen");Zoom();
 Console.WriteLine("OK HUD drag, snap, pin, saved position, mic, mute, mixer, scroll, LED, EQ, phone, history, normal/large");
 n.micTimer.Stop();WaitFor(()=>!n.sampling,"end sample");
 int commits=station.commits,sends=station.sends;
 station.skipFirst=1;n.StartRead();finish();Assert(n.original!=null&&!n.linkLost,"USB first timeout");
 station.ignoreSettings=2;station.a[6]=6;station.a[5]=1;n.StartRead();finish();
 Assert(n.original==null&&!n.linkLost&&n.state.Text.Contains("75%")&&!n.boxes[4].Enabled&&n.BtLabel=="Verbonden"&&n.note.Text.Contains("20"),"partial USB");
 station.a[9]=1;n.WatchMic();WaitFor(()=>!n.sampling,"status only");
 Assert(n.headsetMuted==true&&n.original==null,"keep telemetry alive");
 n.retrySettings=DateTime.MinValue;n.WatchMic();WaitFor(()=>n.original!=null&&!n.busy,"USB restored");
 Assert(n.boxes[4].Enabled&&station.commits==commits&&station.sends==sends,"read-only recovery");
 station.a[9]=0;n.WatchMic();WaitFor(()=>!n.sampling,"unmute");
 station.skipFirst=3;n.StartRead();finish();
 Assert(n.linkLost&&n.original==null&&!n.boxes[0].Enabled&&n.note.Text.Contains("B0"),"B0 unavailable");
 n.micTimer.Start();
 WaitFor(()=>!n.linkLost&&!n.busy&&n.original!=null,"boot reconnect");
 Assert(station.commits==commits&&station.sends==sends&&n.boxes[0].Enabled,"timed auto reconnect");
 Console.WriteLine("OK complete status outage + automatic timer reconnect, no writes");
 Console.WriteLine("OK dropped B0, lost settings twice, battery + BT + mic during partial mode, auto recovery, no writes");
 }
 public void RunUITests(Station station){
 Action finish=()=>WaitFor(()=>!n.busy&&!Has(n.pending)&&!n.delay.Enabled,"apply");
 finish();n.poll.Stop();
 Assert(win.FormBorderStyle==FormBorderStyle.None&&n.original!=null,"connection");
 var m=Fake("Windows",.75f);n.micro=m;n.Row(m);n.windowsUnknown=false;
 int count=n.history.Count;
 var watch=System.Diagnostics.Stopwatch.StartNew();
 station.a[9]=1;WaitFor(()=>n.MicLabel=="Uit via headset","button mute");
 Console.WriteLine("Physical mute (simulated) "+watch.ElapsedMilliseconds+" ms");
 Assert(n.tray.Text.EndsWith("Uit via headset"),"tray status");
 m.mute(true);WaitFor(()=>n.MicLabel=="Uit via beide","both");
 station.a[9]=0;WaitFor(()=>n.MicLabel=="Uit via Windows","Windows mute");
 m.mute(false);WaitFor(()=>n.MicLabel=="Mic aan","Windows unmute");
 Assert(station.commits==0&&station.sends==0&&n.history.Count==count,"live read only");
 station.a[15]=1;WaitFor(()=>n.MicLabel=="Mic onbekend","offline");
 station.a[15]=8;station.a[9]=1;WaitFor(()=>!n.busy&&!n.linkLost&&n.original!=null,"reconnect");n.poll.Stop();
 n.micro=m;n.windowsUnknown=false;
 Assert(n.MicLabel=="Uit via headset","restore physical state");
 station.a[9]=0;WaitFor(()=>n.MicLabel=="Mic aan","button unmute");
 Console.WriteLine("OK mute, combined state, Windows, reconnect, unmute, no writes");
 Tap(313,390);Assert(popup==4,"popup");Tap(309,49);finish();Assert(n.original[4]==0,"led selection");
 Tap(540,494);Tap(551,650);finish();Assert(n.bands[0].Enabled,"curve selection");
 Tap(111,574);finish();Assert(n.bands[0].Value==5,"EQ");
 Tap(896,38);Assert(journal,"history");Tap(922,150);Assert(!journal,"exit");
 n.apps.Clear();n.group=Fake("Group",1);n.Row(n.group);n.micro=Fake("Mic",.7f);n.Row(n.micro);
 for(int i=0;i<7;i++){var a=Fake("App"+i,1);n.Row(a);n.apps.Add(a);}
 station.a[4]=4;station.a[5]=4;
 WaitFor(()=>n.BtLabel=="Speelt af","live BT on main");
 Assert(n.btSample=="00-00-04-04","screenshot connected");
 Tap(484,39);Assert(phone,"bt page");
 Tap(600,638);station.a[4]=1;station.a[5]=0;
 WaitFor(()=>n.BtLabel=="Uit","BT off");
 Assert(n.btSample=="00-00-01-00"&&n.btStart=="00-00-04-04","screenshot pair");
 Tap(600,638);
 station.a[4]=4;
 WaitFor(()=>n.BtLabel=="Onbekend","no false positive");
 int oldSends=station.sends;
 station.a[5]=1;
 WaitFor(()=>n.btSample=="00-00-04-01"&&n.BtLabel=="Verbonden","BT connected 01");
 Tap(600,638);station.a[5]=2;
 WaitFor(()=>n.btSample=="00-00-04-02"&&n.BtLabel=="Niet verbonden","BT unlinked 02");
 Assert(n.btStart=="00-00-04-01"&&n.tray.Text.Contains("BT Niet verbonden")&&station.sends==oldSends,"read-only + tray");
 Tap(600,638);station.a[5]=8;WaitFor(()=>n.BtLabel=="Onbekend","unmapped state");
 Console.WriteLine("OK 04-01 connected and 04-02 unlinked, snapshot + tray, no write, unrecognized state");
 station.a[5]=4;station.a[2]=1;
 WaitFor(()=>n.BtLabel=="Speelt af","bt on again");
 station.a[15]=1;
 WaitFor(()=>n.linkLost&&n.BtLabel=="Onbekend"&&n.btSample==null,"USB disconnected");
 station.a[4]=1;station.a[5]=0;station.a[15]=8;
 WaitFor(()=>!n.linkLost&&!n.busy&&n.AwaitingRadio&&n.BtLabel=="Onbekend","stale BT after USB");
 Assert(n.tray.Text.Contains("BT Onbekend")&&!n.autoOwns,"uncertain USB in tray");
 station.a[4]=4;station.a[5]=1;
 WaitFor(()=>n.BtLabel=="Verbonden"&&!n.AwaitingRadio,"pause confirms BT");
 station.a[5]=4;
 WaitFor(()=>!n.linkLost&&!n.busy&&n.BtLabel=="Speelt af","usb back");
 Console.WriteLine("OK USB reconnect with stale 01-00, pause, resume");
 n.poll.Stop();n.micro=Fake("Mic",.7f);n.Row(n.micro);n.windowsUnknown=false;
 n.apps.Clear();n.group=Fake("Group",1);n.Row(n.group);
 for(int j=0;j<7;j++){var app=Fake("App"+j,1);n.Row(app);n.apps.Add(app);}
 Console.WriteLine("OK recorded pair 00-00-04-04 / 00-00-01-00, unknown, reconnect, no stale link");
 n.apps[0].key="Discord";n.apps[1].key="game";n.apps[2].key="browser";
 Tap(78,350);Tap(545,351);
 Assert(n.apps[0].read()==1&&n.apps[1].read()==.25f&&n.lowered.Count==6,"pc mix");
 n.apps[2].Set(.6f);Tap(545,351);
 Assert(n.apps[1].read()==1&&n.apps[2].read()==.6f&&n.lowered.Count==0,"restore, keep changes");
 Tap(600,638);Assert(n.btStart!=null,"baseline");station.a[5]=1;
 WaitFor(()=>n.btStart!=n.btSample,"bt change");
 Tap(600,638);Assert(n.btStart==null,"clear");
 Assert(n.BtLabel=="Verbonden"&&!n.autoPhone,"connected, defaults");
 Tap(582,271);Assert(n.autoPhone&&n.lowered.Count==0,"idle auto");
 station.a[5]=4;WaitFor(()=>n.autoOwns,"auto on");
 Assert(n.apps[0].read()==1&&n.apps[1].read()==.25f&&Math.Abs(n.apps[2].read()-.15f)<.001f,"playing, Discord excluded");
 n.apps[2].Set(.33f);station.a[5]=1;
 WaitFor(()=>!n.autoOwns,"pause");Assert(n.apps[1].read()==1&&n.apps[2].read()==.33f,"auto restore, manual preserved");
 station.a[5]=4;WaitFor(()=>n.autoOwns,"resume");
 Tap(545,351);Assert(!n.autoOwns&&n.lowered.Count==0,"manual override");
 n.FollowPlayback();Assert(n.lowered.Count==0,"no double attenuation");
 station.a[5]=2;WaitFor(()=>n.BtLabel=="Niet verbonden","unlinked");
 station.a[5]=4;WaitFor(()=>n.autoOwns,"start again");
 Tap(582,271);Assert(!n.autoPhone&&!n.autoOwns&&n.lowered.Count==0,"disable restores");
 Console.WriteLine("OK automatic playback, pause, Discord, manual override, unlinked, disable");
 Tap(785,36);Assert(prefsPage,"settings");Tap(870,400);Assert(n.warnLow&&System.IO.File.ReadAllText(n.prefs).IndexOf("noAlert")<0,"battery");
 Tap(871,319);Assert(paused&&n.noSpin,"stop");Tap(871,319);Assert(!paused,"start");
 Tap(923,149);Tap(332,38);Assert(!phone&&!prefsPage,"main");
 Console.WriteLine("OK tabs, alert, saved settings, model, BT comparison, Discord excluded, custom volume preserved");
 Tap(968,371);Assert(Math.Abs(n.apps[0].read()-.5f)<.03,"volume");
 Tap(795,360);Assert(n.apps[0].muted(),"mute");Tap(1099,311);Assert(offset==1,"scroll");
 win.ClientSize=new Size(928,608);Application.DoEvents();Tap(795,360);Assert(n.apps[1].muted(),"scale");
 Tap(600,150);Assert(paused&&!spin.Enabled,"pause");
 int before=frame;TickModel();Assert(frame==before,"paused");
 Tap(600,150);TickModel();Assert(!paused&&frame!=before,"resume");
 var old=win.Bounds;
 win.Opacity=0;Zoom();Frame();
 Assert(win.Bounds==Screen.FromControl(win).WorkingArea&&win.Region==null,"fill");
 Tap(795,360);Assert(!n.apps[1].muted(),"scaled hit");
 Zoom();Assert(win.Bounds==old,"restore");
 TestHud(station,finish);
 n.poll.Stop();win.Hide();Assert(!spin.Enabled,"hidden");station.a[9]=1;WaitFor(()=>n.tray.Text.EndsWith("Uit via headset"),"hidden status");Console.WriteLine("OK tray mute while hidden");
 Console.WriteLine("OK full work area, restore, pause, resume, wide hit, background stop");
 Console.WriteLine("OK borderless, USB, popup, EQ, history, volume, mute, scroll, 80% scale");
 }
 }
 public static void UITest(){
 Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);Glass.Dpi();Application.EnableVisualStyles();var ui=new Nova();ui.autoPhone=false;ui.strength=50;ui.noSpin=false;ui.shortcutEnabled=false;ui.keepTop=false;ui.warnLow=false;ui.prefs=System.IO.Path.GetTempFileName();var station=new Station();ui.connect=station.Connect;
 ui.f.StartPosition=FormStartPosition.Manual;ui.f.Location=new Point(-10000,-10000);ui.f.ShowInTaskbar=false;
 try{ui.f.Show();ui.skin.RunUITests(station);}finally{ui.f.Close();Console.WriteLine("Closed");System.IO.File.Delete(ui.prefs);}
 }
}
class UiVerify{[STAThread]static int Main(){try{Nova.UITest();return 0;}catch(Exception e){Console.WriteLine(e);return 1;}}}

