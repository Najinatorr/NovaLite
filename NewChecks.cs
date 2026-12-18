using System;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Collections.Generic;
partial class Nova {
 class Station{
  public byte[] a=Packet(176),b=Packet(32);
  public int sends,commits,ledReads,lag,opens;
  public bool reject,external;
  public int skipFirst,ignoreSettings;
  public byte target;
  public Station(){a[15]=8;a[11]=10;a[8]=8;b[6]=1;b[17]=10;for(int j=7;j<17;j++)b[j]=20;}
  public FileStream Connect(){
   opens++;
   var id="NL"+Guid.NewGuid().ToString("N");var pipe=new NamedPipeServerStream(id,PipeDirection.InOut,1,PipeTransmissionMode.Byte,PipeOptions.Asynchronous);
   Task.Run(()=>{using(pipe){pipe.WaitForConnection();for(;;){
   var p=new byte[64];if(pipe.Read(p,0,64)!=64)break;
   if(p[1]==176){
    if(skipFirst>0){skipFirst--;continue;}
    if(ledReads>0&&!reject&&--ledReads==0)a[11]=target;
    pipe.Write(a,0,64);continue;
   }
   if(p[1]==32){if(ignoreSettings>0){ignoreSettings--;continue;}pipe.Write(b,0,64);continue;}
   if(p[1]==9){commits++;if(external){b[17]=7;external=false;}continue;}
   sends++;
   switch(p[1]){
    case 191:target=p[2];ledReads=lag+1;break;
    case 189:a[10]=p[2];break;
    case 185:a[8]=p[2];break;
    case 57:b[18]=p[2];break;
    case 55:b[17]=p[2];break;
    case 195:a[13]=p[2];break;
    case 46:b[6]=p[2];break;
    case 51:Array.Copy(p,2,b,7,10);break;
   }
   }}});
   return new FileStream(CreateFile(@"\\.\pipe\"+id,0xc0000000,3,IntPtr.Zero,3,0x40000000,IntPtr.Zero),FileAccess.ReadWrite,64,true);
  }
 }
 static void WaitFor(Func<bool> done,string msg){
  var until=DateTime.UtcNow.AddSeconds(12);
  do{Application.DoEvents();System.Threading.Thread.Sleep(10);if(DateTime.UtcNow>until)throw new Exception("Timeout "+msg);}while(!done());
 }
 public static void NewChecks(){
  var ui=new Nova();var station=new Station();ui.connect=station.Connect;
  var handle=ui.f.Handle;
  Action finish=()=>WaitFor(()=>!ui.busy&&!Has(ui.pending)&&!ui.delay.Enabled,"queue");
  ui.StartRead();finish();Assert(station.sends==0&&station.commits==0&&ui.boxes[4].SelectedIndex==10,"load");
  station.reject=true;ui.boxes[4].SelectedIndex=0;finish();
  Console.WriteLine(ui.note.Text);
  Assert(ui.boxes[0].Enabled&&ui.boxes[4].Enabled&&ui.boxes[4].SelectedIndex==10&&ui.note.Text.Contains("Microfoonled")&&station.commits==1,"LED refusal");
  station.reject=false;station.ledReads=0;station.lag=2;station.external=true;
  ui.boxes[4].SelectedIndex=0;WaitFor(()=>ui.busy,"auto start");ui.boxes[2].SelectedIndex=3;finish();
  Assert(station.a[11]==0&&ui.boxes[4].SelectedIndex==0&&station.commits==3&&station.b[18]==3&&ui.boxes[3].SelectedIndex==6,"delayed + queued");
  Console.WriteLine(string.Join(Environment.NewLine,ui.history));
  ui.boxes[0].SelectedIndex=1;ui.boxes[1].SelectedIndex=5;
  ui.boxes[6].SelectedIndex=4;ui.bands[0].Value=1;ui.bands[0].Value=2;ui.bands[0].Value=3;
  finish();Assert(station.commits==4&&station.b[7]==26&&station.a[8]==5,"batch EQ");
  ui.StartRead();finish();Assert(station.commits==4,"no write on reread");
  ui.boxes[0].SelectedIndex=2;ui.boxes[6].SelectedIndex=1;finish();
  Assert(!ui.boxes[1].Enabled&&!ui.bands[0].Enabled&&ui.boxes[4].Enabled,"dependent controls");
  Console.WriteLine("OK automatic, LED 0 rejected/delayed, external, queued, grouped EQ, read-only refresh");
  var d=Fake("Discord",1);d.key="voice";var v=Fake("Discord",1);v.key="video";var firefox=Fake("Firefox",.75f);firefox.key="web";
  var inputs=new List<Channel>{d,v,firefox};var warnings=new List<string>();
  var joined=ui.Combine(inputs,warnings);Assert(joined.Count==2,"discord grouping");var discord=joined[0];
  d.Set(.5f);discord.groupWrite(.4f);Assert(d.read()==.2f&&v.read()==.4f,"master ratio");discord.groupWrite(0);discord.groupWrite(.4f);Assert(d.read()==.2f&&v.read()==.4f,"master after silent");discord.Set(.2f);Assert(d.read()==.2f&&v.read()==.2f&&firefox.read()==.75f,"video");
  discord.Toggle();var late=Fake("Discord",1);late.key="late";inputs.Add(late);
  var final=ui.Combine(inputs,warnings)[0];Assert(late.read()==.2f&&late.muted()&&warnings.Count==0,"late");
  final.Toggle();Assert(!late.muted()&&!d.muted()&&!v.muted(),"unmute");
  Assert(DiscordId(@"a|\Device\HarddiskVolume4\Discord.exe%b")&&!DiscordId(@"a|\Device\Discord\firefox.exe%b"),"match");
  Console.WriteLine("OK Discord 3 streams incl late video, mute and Firefox isolation");
  ui.f.Dispose();
 }
}
