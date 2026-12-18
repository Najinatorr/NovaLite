using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Net.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Linq;
partial class Nova {
 static string Req(int port,string key,string route=null){
 using(var c=new TcpClient("127.0.0.1",port))
 using(var s=new SslStream(c.GetStream(),false,(o,x,y,z)=>true)){
 s.AuthenticateAsClient("127.0.0.1",null,System.Security.Authentication.SslProtocols.Tls12,false);
 var b=Encoding.ASCII.GetBytes(route!=null?"GET "+route+" HTTP/1.1\r\nHost: localhost\r\n\r\n":"POST /api HTTP/1.1\r\nHost: localhost\r\nX-Key: "+key+"\r\nX-Save: yes\r\nX-Do: info\r\n\r\n");
 s.Write(b);return new StreamReader(s).ReadToEnd();}
 }
 [STAThread]public static int TestStudio(){
 try{
 Application.EnableVisualStyles();
 var n=new Nova();var dir=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString())).FullName;
 n.prefs=Path.Combine(dir,"opts");n.InitStudio(false);
 n.ticksStudio=25;n.bootMisses=3;Assert(!n.RepairDue(),"disabled");
 n.cfg["bootUSB"]="1";Assert(n.RepairDue(),"eligible");
 n.bootResponded=true;Assert(!n.RepairDue(),"station online");
 n.bootResponded=false;n.bootAttempted=true;Assert(!n.RepairDue(),"once");
 n.cfg.Remove("bootUSB");n.ticksStudio=0;
 var h=n.f.Handle;
 n.group=Fake("Group",1);n.Row(n.group);n.micro=Fake("Mic",1);n.Row(n.micro);
 foreach(var name in new[]{"Discord","FiveM"}){var a=Fake(name,.8f);n.apps.Add(a);n.Row(a);}
 n.ChatMix(50);Assert(n.apps[0].read()==.4f&&n.apps[1].read()==.8f,"chat");
 n.ChatMix(100);Assert(n.apps[0].read()==.8f,"restore");
 n.Hear(true);Assert(n.apps[1].read()<.2f,"hear");n.Hear(false);Assert(n.apps[1].read()==.8f,"release");
 n.cfg["r0"]="1";n.cfg["r0a"]="4";n.Rules();Assert(n.micro.muted(),"rule");n.cfg.Clear();
 var a1=Packet(176);a1[15]=8;a1[6]=8;n.Track(a1);n.step=DateTime.Now.AddHours(-2);a1[6]=7;n.Track(a1);Assert(n.rate==0,"skip partial");n.step=DateTime.Now.AddHours(-2);a1[6]=6;n.Track(a1);Assert(n.rate>7100,"battery");
 n.f.Location=new System.Drawing.Point(-10000,-10000);n.studioTest=true;n.OpenStudio();
 n.content.Size=new System.Drawing.Size(537,510);for(int i=0;i<10;i++){n.Page(i);if(i==9){n.Meter();System.Threading.Thread.Sleep(540);n.Meter();Assert(n.readings==2&&n.peakRam>0&&n.display.Text.Contains("MiB"),"meter");}if(i==8||i==3||i==9||i==1||i==0||i==5){using(var bmp=new System.Drawing.Bitmap(n.studio.Width,n.studio.Height)){n.studio.DrawToBitmap(bmp,new System.Drawing.Rectangle(0,0,bmp.Width,bmp.Height));bmp.Save("studio"+i+".png");}}}
 n.Page(5);
 var fields=n.content.Controls.OfType<TextBox>().Single();
 string initial=fields.Text;
 n.languageSwitch.PerformClick();
 Assert(english&&fields.Text=="Battery,Mic,BT,Volume"&&WidgetNames(fields.Text,false)==initial,"widget translation");
 Assert(File.ReadAllText(LanguageFile(n.prefs)).Trim()=="en","English persisted");
 english=false;ReadLanguage(n.prefs);
 Assert(english&&T("Microfoontest")=="Mic test"&&T("Mic aan")=="Mic on","restart English");
 Assert(T("Headset   62,5%   •   Reserve   100%")=="Headset   62.5%   •   Spare   100%","composed value");
 for(int k=0;k<10;k++){
 n.Page(k);
 using(var shot=new System.Drawing.Bitmap(n.studio.Width,n.studio.Height)){n.studio.DrawToBitmap(shot,n.studio.ClientRectangle);shot.Save("English"+k+".png");}
 }
 n.languageSwitch.PerformClick();Assert(!english&&File.ReadAllText(LanguageFile(n.prefs)).Trim()=="nl","Dutch persisted");
 n.Page(5);n.content.Controls.OfType<ColorLink>().Single().PerformClick();
 var color=n.studio.Controls.OfType<Palette>().Single();
 using(var b=new System.Drawing.Bitmap(714,570)){n.studio.DrawToBitmap(b,new System.Drawing.Rectangle(0,0,714,570));b.Save("Accent.png");}
 using(var q=QR("https://192.168.100.100:53331#12345678ABCD"))q.Save("CheckQR.png");
 n.studio.Dispose();
 n.studioTest=false;n.OpenStudio();Assert(n.studio.Parent==n.f,"embedded");n.studio.Close();n.studioTest=true;
 using(var mini=new MiniBar(n){ForeColor=Teal,Size=new System.Drawing.Size(484,56)})using(var b=new System.Drawing.Bitmap(484,56)){mini.DrawToBitmap(b,mini.ClientRectangle);b.Save("Mini.png");}
 
 var hw=new Station();n.connect=hw.Connect;n.StartRead();WaitFor(()=>!n.busy,"connect");
 n.RemoteCommand("set.0.1");n.RemoteCommand("set.2.3");n.RemoteCommand("set.6.4");n.RemoteCommand("eq.0.30");
 WaitFor(()=>!n.busy&&!Has(n.pending),"remote apply");
 Assert(hw.a[10]==1&&hw.b[18]==3&&hw.b[7]==30,"mobile EQ + ANC + voice");
 string englishResponse=n.RemoteCommand("info",true),dutchResponse=n.RemoteCommand("info",false);
 Assert(englishResponse.Contains("Noise control")&&englishResponse.Contains("Sidetone")&&dutchResponse.Contains("Ruisonderdrukking")&&!english,"phone language independence");
 Console.WriteLine("OK English, Dutch, switching, persistence, Mini HUD and phone language override");
 Console.WriteLine("OK mobile ANC, sidetone, EQ");
 var bt=Packet(176);bt[15]=8;bt[6]=6;bt[4]=4;bt[5]=4;
 n.autoPhone=true;n.Telemetry(bt);n.ResetBT();n.Lost();bt[4]=1;bt[5]=0;
 for(int k=0;k<200;k++)n.Telemetry(bt);
 Assert(n.BtLabel=="Onbekend"&&n.lastBT=="Unknown"&&!n.autoOwns&&n.lowered.Count==0&&n.played==DateTime.MinValue,"unconfirmed after USB");
 n.ResetBT();n.Telemetry(bt);Assert(n.AwaitingRadio,"duplicate gap");
 bt[4]=4;bt[5]=1;n.Telemetry(bt);Assert(n.BtLabel=="Verbonden","status restored");
 bt[5]=4;n.Telemetry(bt);Assert(n.autoOwns&&n.lastBT=="Playing","auto mix resumes");
 bt[4]=1;bt[5]=0;n.Telemetry(bt);Assert(n.BtLabel=="Uit"&&!n.autoOwns,"real off during session");n.autoPhone=false;
 Console.WriteLine("OK BT gap, repeated stale reports, activity time, automatic mix, genuine off");
 Console.WriteLine("OK mixer, F8, rules, battery and ten pages");
 n.StartRemote(IPAddress.Loopback);n.StopRemote();
 n.studioTest=true;
 Assert(File.Exists(ExplorerPath()),"Explorer path");
 using(var label=new Label()){
 n.ExportRoot(IPAddress.Loopback,label);
 using(var c=new System.Security.Cryptography.X509Certificates.X509Certificate2(Path.Combine(dir,"iPhone","NovaLite-127.0.0.1.cer")))
 using(var sha=System.Security.Cryptography.SHA256.Create())
 Assert(!c.HasPrivateKey&&label.Text.Contains(BitConverter.ToString(sha.ComputeHash(c.RawData))),"public export");
 }
 Console.WriteLine("OK public certificate, SHA256 and Explorer path");
 using(var root=n.LocalCert(IPAddress.Loopback,true))
 using(var leaf=n.LocalCert(IPAddress.Loopback,false)){
 Assert(!root.HasPrivateKey&&leaf.HasPrivateKey&&leaf.Issuer==root.Subject,"cert");
 n.StartRemote(IPAddress.Loopback);Assert(n.cert.Thumbprint==leaf.Thumbprint,"reuse");}
 
 string first=n.code;var pair=n.Get("pair17");Assert(!pair.Contains(first),"protected access code");
 n.StopRemote();n.cfg.Clear();
 foreach(var line in File.ReadAllLines(n.path)){var kv=line.Split(new[]{'='},2);n.cfg[kv[0]]=kv[1];}
 Assert(n.Get("pair17")==pair,"persisted pairing");
 n.StopRemote();n.StartRemote(IPAddress.Loopback);
 Assert(first==n.code&&n.addr=="https://127.0.0.1:8443","persistent");
 using(var qr=QR("https://192.168.100.100:8443#"+first))Assert(qr.Width>0,"QR");
 int port=((IPEndPoint)n.web.LocalEndpoint).Port;
 var task=Task.Run(()=>{Assert(Req(port,"bad").Contains("Controleer"),"unauth");var response=Req(port,n.code);Assert(response.Contains("FiveM")&&response.Contains("HttpOnly"),"auth");
 Assert(Req(port,"resume").Contains("Controleer"),"no cookie");
 Assert(Req(port,"resume\r\nCookie: __Host-Nova="+first).Contains("FiveM"),"resume");
 Assert(Req(port,"","/app.webmanifest").Contains("standalone")&&Req(port,"","/nova.png").Contains("image/png")&&Req(port,"","/sw.js").Contains("caches.open"),"app assets");});
 WaitFor(()=>task.IsCompleted,"HTTPS");task.Wait();n.ForgetPhone();n.StartRemote(IPAddress.Loopback);Assert(first!=n.code,"revoke");n.StopRemote();Console.WriteLine("OK QR, reconnect, cookie, assets, revoke");
 Console.WriteLine("OK HTTPS denied + accepted");
 return 0;
 }catch(Exception e){Console.WriteLine(e);return 1;}}
}
class RunStudio{[STAThread]static int Main(){return Nova.TestStudio();}}




