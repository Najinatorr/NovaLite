using System;
using System.IO;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
partial class Nova {
 readonly Timer micTimer=new Timer{Interval=60};
 readonly object usbGate=new object();
 FileStream statusPort;
 volatile bool watchClosed;
 bool sampling,linkLost,windowsUnknown;
 DateTime retrySettings;
 int generation;
 bool? headsetMuted;
 bool? WindowsMuted {
 get {return windowsUnknown||micro==null||micro.button==null?(bool?)null:micro.button.Text=="Gedempt";}
 }
 string MicLabel {
 get{
 bool? w=WindowsMuted;
 if(headsetMuted==true&&w==true)return "Uit via beide";
 if(headsetMuted==true)return "Uit via headset";
 if(w==true)return "Uit via Windows";
 if(headsetMuted==null||w==null)return "Mic onbekend";
 return "Mic aan";
 }}
 void UpdateTray(){
 if(watchClosed||tray==null)return;
 string title=T("Nova Lite / BT "+BtLabel+" / "+MicLabel);
 if(tray.Text!=title){tray.Text=title;TrayIndicator();}
 }
 static string Info(byte[] a){
 return "Accu headset   "+Battery(a[6])+"       Reserve   "+Battery(a[7])+"       Fysieke mic   "+(a[9]==0?"aan":"gedempt");
 }
 void DropPort(){
 var s=statusPort;statusPort=null;
 if(s!=null)try{s.Dispose();}catch(IOException){}
 }
 Result Exclusive(int?[] edits){
 lock(usbGate){DropPort();var sw=System.Diagnostics.Stopwatch.StartNew();var result=Exchange(edits);latency=sw.ElapsedMilliseconds;return result;}
 }
 static bool Online(byte[] a){return a!=null&&(a[15]==8||a[15]==2);}
 string pollFailure;
 void UsbProblem(string detail,bool partial){
 string message=detail+(partial?" Status beschikbaar. Nieuwe poging volgt.":" Nieuwe poging volgt automatisch.");
 if(note.Text!=message){Log(message);if(extra){failures++;EventLog(message);}}
 note.Text=message;note.ForeColor=Color.Orange;
 activity.Text=partial?"Alleen status beschikbaar":"USB opnieuw verbinden";
 activity.ForeColor=Color.Orange;
 }
 void ShowStatus(byte[] a){bootResponded=true;
 bool update=linkLost||headsetMuted!=(a[9]!=0)||state.Text!=Info(a);
 linkLost=false;headsetMuted=a[9]!=0;
 if(update)state.Text=Info(a);
 Telemetry(a);
 if(update){UpdateTray();Repaint();}
 }
 byte[] StatusOnly(){
 lock(usbGate){
 if(watchClosed)return null;
 try{
 if(statusPort==null)statusPort=connect();
 try{return Query(statusPort,0xB0);}
 catch(IOException ex){
 if(!(ex.InnerException is UsbTimeout)||watchClosed)throw;
 // A late duplicate must not remain in the high-frequency polling queue.
 var sample=Query(statusPort,0xB0,2500);DropPort();return sample;
 }
 }catch(Exception e){pollFailure=e.Message;DropPort();return null;}
 finally{if(watchClosed)DropPort();}
 }}
 void CheckWindows(){
 bool stale=windowsUnknown;
 try{
 if(micro==null||micro.button==null)return;
 bool off=micro.muted();
 windowsUnknown=false;
 if(stale||off!=(micro.button.Text=="Gedempt")){
 micro.button.Text=off?"Gedempt":"Aan";Repaint();
 }
 }catch{windowsUnknown=true;if(!stale)Repaint();}
 }
 async void WatchMic(){
 if(watchClosed||closing)return;
 CheckWindows();UpdateTray();
 if(sampling||busy||maintaining)return;
 int start=generation;sampling=true;
 var a=await Task.Run(()=>StatusOnly());
 sampling=false;
 if(watchClosed||f.IsDisposed||start!=generation||busy)return;
 if(a!=null)bootResponded=true;else bootMisses++;
 bool offline=!Online(a);
 micTimer.Interval=offline?900:(!f.Visible||f.WindowState==FormWindowState.Minimized?450:110);
 if(offline){if(a==null){BootRepair();if(maintaining)return;}
 if(!linkLost){
 if(extra)Lost();linkLost=true;ResetBT();headsetMuted=null;original=null;retrySettings=DateTime.MinValue;
 if(Has(pending)){delay.Stop();pending=new int?[17];Log("Verbinding weg. Openstaande wijzigingen geannuleerd.");}
 EnableInputs();UpdateTray();
 }
 string prev=note.Text;
 UsbProblem(a==null?pollFailure:"Basisstation bereikbaar. Controleer de 2,4 GHz-verbinding.",false);
 if(note.Text!=prev)Repaint();
 return;
 }
 bool reconnect=linkLost;
 ShowStatus(a);
 if((reconnect||original==null)&&!Has(pending)&&!busy&&!closing&&DateTime.UtcNow>=retrySettings){
 if(reconnect)Mix();StartRead();
 }
 }
 void SetupWatch(){
 micTimer.Tick+=delegate{WatchMic();};
 f.Shown+=delegate{micTimer.Start();};
 f.VisibleChanged+=delegate{if(!watchClosed&&f.Visible&&micTimer.Enabled){micTimer.Interval=60;WatchMic();}};
 f.FormClosed+=delegate{
 watchClosed=true;micTimer.Stop();micTimer.Dispose();
 if(System.Threading.Monitor.TryEnter(usbGate)){
 try{DropPort();}finally{System.Threading.Monitor.Exit(usbGate);}
 }else Task.Run(()=>{lock(usbGate)DropPort();});
 };
 }
}

