using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
partial class Nova {
 [DllImport("user32.dll")]static extern int GetGuiResources(IntPtr h,int kind);
 static void Verify(bool ok,string cause){if(!ok)throw new Exception(cause);}
 static long[] MemorySample(){
 Application.DoEvents();GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();
 using(var p=Process.GetCurrentProcess())return new long[]{GetGuiResources(p.Handle,0),GetGuiResources(p.Handle,1),p.HandleCount,GC.GetTotalMemory(false)/1024,p.PrivateMemorySize64/1024};
 }
 public static void CheckRelease(){
 Application.EnableVisualStyles();
 var dir=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),"NovaTest-"+Guid.NewGuid().ToString("N"))).FullName;
 string fake=Path.Combine(dir,"Login.lnk");
 Verify(OldDelay(@"""C:\Program Files\NovaLite\NovaLite.exe"" --login 20")==20,"delay");
 Verify(OldDelay(@"""C:\test\other.exe"" --login 0")==-1&&OldDelay(@"""C:\test\NovaLite.exe"" --login 0 /x")==-1,"unrelated");
 LoginShortcut(fake,Application.ExecutablePath,10);
 Verify(OwnedLink(fake)&&LoginShortcut(fake,null,0).EndsWith("--login 10"),"shortcut");
 Console.WriteLine("OK test shortcut, argument and legacy startup recognition");
 var n=new Nova();n.prefs=Path.Combine(dir,"options.txt");
 StoreLines(n.prefs,new[]{"noAlert","still","level75","hud=200,300"});
 StoreLines(n.path,new[]{"widgets=Accu,Mic","accent=-3342336","seconds=7200","samples=4","layout=2","extra101=kept","phoneAuto=0"});
 n.LoadPrefs();n.InitStudio(false);n.studioTest=true;n.f.Location=new Point(-10000,-10000);var h=n.f.Handle;
 Verify(n.rate==7200&&n.samples==4&&n.noSpin&&!n.warnLow&&n.strength==75&&n.hudPosition.Value.X==200,"read prefs");
 n.Put("wait",2);n.SavePrefs();
 Verify(File.ReadAllLines(n.path).Contains("extra101=kept")&&File.ReadAllLines(n.path).Contains("layout=2")&&File.ReadAllLines(n.prefs).Contains("still"),"saved prefs");
 Console.WriteLine("OK existing settings retained");
 string one=@"\\?\hid#vid_1038&pid_12e0&mi_04&col01#PRIVATEID#{example}";
 var all=new[]{one,one.ToUpperInvariant(),one.Replace("12e0","FFFF"),one.Replace("1038","0123"),one.Replace("col01","col02")};
 Verify(UniqueStation(StationPaths(all))==one,"station filter");
 Verify(StationPaths(new[]{all[2],all[3],all[4]}).Length==0,"unsupported");
 Verify(ModelList(all)=="1038:12E0, 1038:FFFF"&&!n.TestReport(all).Contains("PRIVATEID"),"report privacy");
 try{UniqueStation(StationPaths(new[]{one,one.Replace("PRIVATEID","SECOND")}));throw new Exception("multiple accepted");}catch(IOException){}
 Verify(IsNovaName("2- Arctis Nova Pro Wireless")&&IsNovaName("SteelSeries Arctis Nova Pro Wireless")&&!IsNovaName("Arctis Nova Pro Wireless Bluetooth")&&!IsNovaName("Nova Pro"),"audio name");
 Console.WriteLine("OK supported, multiple, unknown, report privacy and Windows audio aliases");
 Verify(Battery(3)=="37,5%"&&Battery(8)=="100%","exact levels");byte[] data=Packet(176);data[15]=8;data[6]=8;
 n.Track(data);n.step=DateTime.Now.AddHours(-2);data[6]=7;n.Track(data);
 Verify(n.samples==4&&n.fullStep,"skip partial");
 n.OpenStudio();n.Page(3);n.step=DateTime.Now.AddHours(-2);data[6]=6;n.Track(data);n.Pulse();
 Verify(n.samples==5&&n.stepsLabel.Text.Contains("5 "),"live battery label");
 data[15]=2;n.Track(data);data[15]=8;data[6]=5;n.Track(data);Verify(n.samples==5&&!n.fullStep,"charging break");
 data[6]=4;n.Track(data);n.last=DateTime.Now.AddMinutes(-3);data[6]=3;n.Track(data);Verify(n.samples==5&&!n.fullStep,"sleep break");
 data[6]=8;n.Track(data);Verify(!n.fullStep,"swap");
 Console.WriteLine("OK drop, partial, charging, sleep, swap and live result");
 n.studio.Close();n.bootResponded=false;n.ticksStudio=25;n.bootMisses=5;n.cfg["bootUSB"]="1";
 Verify(!n.RepairDue(),"test mode");
 n.studioTest=false;n.busy=true;Verify(!n.RepairDue(),"USB busy");n.busy=false;
 n.bootResponded=true;Verify(!n.RepairDue(),"reachable");n.bootResponded=false;n.bootAttempted=true;Verify(!n.RepairDue(),"one shot");
 n.cfg["bootUSB"]="0";n.studioTest=true;
 Console.WriteLine("OK recovery exclusions");
 long[] before=null,after=null;
 for(int k=0;k<=125;k++){
 n.OpenStudio();
 foreach(int i in new[]{3,5,8,9}){n.Page(i);n.studio.Update();}
 n.studio.Close();
 using(var mini=new MiniBar(n){ForeColor=Teal,Size=new Size(484,56)})using(var bmp=new Bitmap(484,56))mini.DrawToBitmap(bmp,mini.ClientRectangle);
 if(k%25==0){
 after=MemorySample();if(k==25)before=after;
 Console.WriteLine(k+" GDI USER handles managedKiB privateKiB "+string.Join(" ",after));
 }}
 Verify(after[0]-before[0]<20&&after[1]-before[1]<20&&after[2]-before[2]<40&&after[3]-before[3]<2048,"resource growth");
 Console.WriteLine("OK repeated Studio and Mini-HUD rendering");
 n.f.Dispose();
 }
}
class ReleaseTest{[STAThread]static int Main(){try{Nova.CheckRelease();return 0;}catch(Exception e){Console.WriteLine(e);return 1;}}}
