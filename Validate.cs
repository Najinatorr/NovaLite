using System;
using System.IO;
using System.IO.Pipes;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Linq;
partial class Nova {
static Channel Fake(string title,float val){
 bool off=false;return new Channel{name=title,read=()=>val,write=x=>val=x,muted=()=>off,mute=x=>off=x,alive=()=>true};
}
static void Assert(bool ok,string msg){if(!ok)throw new Exception(msg);}
public static void Verify(){
 var ui=new Nova();var g=ui.group=Fake("Group",1);g.read=ui.Highest;g.write=ui.Scale;ui.Row(g);
 var a=Fake("FiveM",1);var b=Fake("Discord",.5f);var c=Fake("Browser",0);
 foreach(var ch in new[]{a,b,c}){ui.apps.Add(ch);ui.Row(ch);}
 ui.Balance();
 foreach(int pct in new[]{10,0,50,100,27,0,3,80}){
 g.Set(pct/100f);Assert(a.bar.Value==pct&&Math.Abs(b.read()-pct/200f)<.001f&&c.read()==0,"scale");}
 a.Toggle();Assert(a.muted()&&!b.muted(),"mute");a.Toggle();
 b.Set(.2f);ui.Balance();g.Set(.4f);Assert(b.bar.Value==10,"rebalance");
 b.write=x=>{};try{g.Set(.8f);throw new Exception("false success");}catch(InvalidOperationException){Assert(b.bar.Value==10,"readback");}
 Console.WriteLine("Mixer OK: ratios, zero, mute, per app, refusal");
 string id="Nova"+Guid.NewGuid().ToString("N");
 using(var pipe=new NamedPipeServerStream(id,PipeDirection.InOut,1,PipeTransmissionMode.Byte,PipeOptions.Asynchronous)){
 var task=Task.Run(()=>{pipe.WaitForConnection();byte[] status=Packet(176);status[15]=8;var settings=Packet(32);settings[17]=5;
 for(;;){var p=new byte[64]; if(pipe.Read(p,0,64)!=64)return;
 switch(p[1]){
 case 176:pipe.Write(status,0,64);break;
 case 32:pipe.Write(settings,0,64);break;
 case 189:status[10]=p[2];break;
 case 185:status[8]=p[2];break;
 case 57:settings[18]=p[2];break;
 case 55:settings[17]=p[2];break;
 case 191:status[11]=p[2];break;
 case 195:status[13]=p[2];break;
 case 46:settings[6]=p[2];break;
 case 51:Array.Copy(p,2,settings,7,10);break;
 case 9:break;default:throw new Exception("cmd");}
 }});
 using(var h=CreateFile(@"\\.\pipe\"+id,0xc0000000,3,IntPtr.Zero,3,0x40000000,IntPtr.Zero))
 using(var s=new FileStream(h,FileAccess.ReadWrite,64,true)){
 string result;var v=Read(s,out result);var n=new int[]{1,8,2,9,7,1,4,0,2,4,6,8,10,20,25,30,40};
 Assert(ApplyChanges(s,n.Select(x=>(int?)x).ToArray()).actual.SequenceEqual(n),"settings");var next=(int[])n.Clone();next[6]=13;next[0]=2;
 Assert(ApplyChanges(s,next.Select(x=>(int?)x).ToArray()).actual.SequenceEqual(next),"preset");
 Console.WriteLine("USB simulation OK: 7 settings, EQ bands, preset and verification");
 }
 task.Wait();
 }
}
}
class Validation{[STAThread]static void Main(){Nova.Verify();Nova.Check();Nova.NewChecks();}}

