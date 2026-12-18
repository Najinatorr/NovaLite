using System;
using System.IO;
using System.IO.Pipes;
using System.Threading.Tasks;
partial class Nova {
 public static void Check(){
 string id="NovaTest"+Guid.NewGuid().ToString("N");
 using(var pipe=new NamedPipeServerStream(id,PipeDirection.InOut,1,PipeTransmissionMode.Byte,PipeOptions.Asynchronous)){
 var task=Task.Run(()=>{pipe.WaitForConnection();for(int i=0;i<100;i++){
 var b=new byte[64]; if(pipe.Read(b,0,64)!=64)return;
 b[15]=8;b[6]=4;b[7]=3;b[17]=5;b[18]=2;
 pipe.Write(b,0,64);
 }});
 using(var h=CreateFile(@"\\.\pipe\"+id,0xc0000000,3,IntPtr.Zero,3,0x40000000,IntPtr.Zero))
 using(var s=new FileStream(h,FileAccess.ReadWrite,64,true)){
 for(int i=0;i<50;i++){string info;var v=Read(s,out info);if(v[3]!=5||!info.Contains("50%"))throw new Exception("decode");}
 task.Wait();Console.WriteLine("OK 50 cycles");
 try{Query(s,176);throw new Exception("timeout missed");}catch(IOException e){Console.WriteLine(e.Message);if(!e.Message.Contains("Geen USB"))throw;}
 }}}
}
class Test {static int Main(){try{Nova.Check();Nova.Check();return 0;}catch(Exception e){Console.WriteLine(e);return 1;}}}

