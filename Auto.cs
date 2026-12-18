using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;
using System.Threading.Tasks;
partial class Nova {
 static readonly string[] labels={"Ruisonderdrukking","Transparantie","Eigen stem","Microfoonvolume","Microfoonled","Draadloos","Equalizer"};
 static readonly string[] names={"31","62","125","250","500","1k","2k","4k","8k","16k"};
 readonly Timer delay=new Timer();
 Label activity;
 bool rendering,busy,closing,writing;
 int?[] pending=new int?[17];
 readonly List<string> history=new List<string>();
 Func<FileStream> connect=Open;
 static bool Has(int?[] edits){return edits.Any(v=>v.HasValue);}
 static string Title(int i){return i<7?labels[i]:names[i-7]+" Hz";}
 string TextValue(int i,int v){
 if(i>=7)return ((v-20)*.5m).ToString("0.0")+" dB";
 int j=Index(i,v);return j<0||j>=boxes[i].Items.Count?v.ToString():boxes[i].Items[j].ToString();
 }
 static int Index(int i,int v){return i==6?Array.IndexOf(presets,v):i==3?v-1:v;}
 void Log(string message){
 history.Insert(0,DateTime.Now.ToString("HH:mm:ss")+"   "+message);
 if(history.Count>40)history.RemoveAt(40);
 }
 void EnableInputs(){
 bool ok=original!=null&&!linkLost&&!closing&&!maintaining;
 for(int i=0;i<7;i++)boxes[i].Enabled=ok&&(i!=1||boxes[0].SelectedIndex==1);
 foreach(var n in bands)n.Enabled=ok&&boxes[6].SelectedIndex==4&&original.Skip(7).All(x=>x<=40);
 refresh.Enabled=!maintaining&&!busy&&!Has(pending)&&!closing;Repaint();
 }
 void Edited(int i){
 if(rendering||original==null||closing)return;
 if(i<7){
 int j=boxes[i].SelectedIndex;if(j<0)return;
 pending[i]=i==6?presets[j]:i==3?j+1:j;
 if(i==6&&j!=4)Array.Clear(pending,7,10);
 if(i==0&&j!=1)pending[1]=null;
 }else{if(boxes[6].SelectedIndex!=4)return;pending[i]=20+(int)(bands[i-7].Value*2);}
 activity.Text="Automatisch toepassen...";activity.ForeColor=mint;
 delay.Stop();delay.Interval=i<7?120:280;delay.Start();EnableInputs();
 }
 // Ignore model-driven changes and preserve newer edits while an earlier batch finishes.
 void Render(int[] values){
 rendering=true;
 try{
 original=values;
 for(int i=0;i<7;i++){
 if(pending[i]!=null)continue;
 int j=Index(i,values[i]);j=j<0||j>=boxes[i].Items.Count?-1:j;
 if(boxes[i].SelectedIndex!=j)boxes[i].SelectedIndex=j;
 }
 for(int i=0;i<10;i++){
 if(pending[i+7]!=null)continue;
 decimal db=values[i+7]<=40?(values[i+7]-20)*.5m:0;
 if(bands[i].Value!=db)bands[i].Value=db;
 }
 }finally{rendering=false;EnableInputs();}
 }
 sealed class Result{
 public bool responded;public int[] actual;public byte[] status;public string info;public int attempts;
 public string error;
 }
 static bool Matches(int[] v,int?[] edits){
 for(int i=0;i<17;i++)if(edits[i].HasValue&&edits[i].Value!=v[i])return false;
 return true;
 }
 static Result ApplyChanges(FileStream s,int?[] edits){
 var r=new Result();var current=Read(s,out r.info);r.actual=current;
 if(!Has(edits)||Matches(current,edits))return r;
 var goal=(int[])current.Clone();
 for(int i=0;i<17;i++)if(edits[i].HasValue)goal[i]=edits[i].Value;
 bool eq=edits.Skip(7).Any(x=>x.HasValue)&&goal[6]==4&&goal.Skip(7).All(x=>x<=40)&&!goal.Skip(7).SequenceEqual(current.Skip(7));
 bool changed=false;
 for(int i=0;i<7;i++){
 if(i==1&&goal[0]!=1)continue;
 if(goal[i]==current[i]&&!(i==6&&eq))continue;
 Send(s,cmds[i],(byte)goal[i]);changed=true;System.Threading.Thread.Sleep(35);
 }
 if(eq){Send(s,51,goal.Skip(7).Select(x=>(byte)x).ToArray());System.Threading.Thread.Sleep(35);}
 if(!changed)return r;
 Send(s,9);
 // A delayed reply only triggers another read. Never repeat a flash write.
 foreach(int ms in new[]{125,200,350,525}){
 System.Threading.Thread.Sleep(ms);r.attempts++;
 r.actual=Read(s,out r.info);if(Matches(r.actual,edits))break;
 }
 return r;
 }
 // Retry reads on a fresh handle. Never replay a settings write.
 Result LoadStation(){
 var r=new Result();
 for(int attempt=0;attempt<2;attempt++){
 try{
 r.status=null;
 using(var s=connect()){
 if(attempt>0)System.Threading.Thread.Sleep(120);
 byte[] a;
 try{a=Query(s,176,attempt==0?1300:3000);}
 catch(IOException e){
 if(attempt!=0||!(e.InnerException is UsbTimeout))throw;
 // Some stations need time to wake up. Keep the handle open for one more status request.
 a=Query(s,176);
 }
 r.responded=true;if(!Online(a))return new Result{responded=true,error="Basisstation bereikbaar. Controleer de 2,4 GHz-verbinding."};
 r.status=a;r.info=Info(a);
 if(attempt>0)System.Threading.Thread.Sleep(80);
 var b=Query(s,32,attempt==0?1300:3000);
 r.actual=Decode(a,b);r.error=null;return r;
 }
 }catch(Exception e){
 r.error=e.Message;
 if(watchClosed)break;
 if(attempt==0)System.Threading.Thread.Sleep(350);
 }
 }
 return r;
 }
 Result Exchange(int?[] edits){
 if(!Has(edits))return LoadStation();
 try{using(var s=connect())return ApplyChanges(s,edits);}
 catch(Exception e){
 System.Threading.Thread.Sleep(180);
 var r=LoadStation();if(r.actual!=null)r.error=e.Message;return r;
 }}
 void StartRead(){if(!busy&&!Has(pending))ProcessQueue(true);}
 async void ProcessQueue(bool readOnly=false){
 if(maintaining||busy||(!readOnly&&!Has(pending)))return;
 generation++;busy=true;writing=!readOnly;var edits=pending;pending=new int?[17];EnableInputs();
 activity.Text=readOnly?"Headset uitlezen...":"Wijzigingen controleren...";
 var r=await Task.Run(()=>Exclusive(edits));
 if(watchClosed||f.IsDisposed)return;
 busy=false;writing=false;if(r.responded||r.status!=null||r.actual!=null)bootResponded=true;
 if(usbResult.StartsWith("Herstart aangevraagd")){usbResult=r.actual==null?"USB reageert nog niet.":"USB reageert na de opdracht.";EventLog(usbResult);}
 if(r.actual==null){
 original=null;delay.Stop();pending=new int?[17];
 if(r.status!=null){
 ShowStatus(r.status);
 retrySettings=DateTime.UtcNow.AddSeconds(8);
 }else{
 if(extra)Lost();linkLost=true;ResetBT();headsetMuted=null;state.Text="Geen antwoord van de headset";
 retrySettings=DateTime.MinValue;
 }
 UsbProblem(r.error,r.status!=null);
 if(!readOnly)Log("Wijziging niet bevestigd. Controleer na herstel de instellingen.");
 closing=false;
 }else{
 retrySettings=DateTime.MinValue;
 linkLost=false;headsetMuted=r.info.EndsWith("gedempt");state.Text=r.info;Render(r.actual);
 if(r.status!=null)Telemetry(r.status);
 var fields=Enumerable.Range(0,17).Where(i=>edits[i].HasValue).ToArray();
 var misses=fields.Where(i=>r.actual[i]!=edits[i].Value).ToArray();
 string detail=string.Join("   /   ",fields.Select(i=>Title(i)+" "+TextValue(i,edits[i].Value)+" -> "+TextValue(i,r.actual[i])));
 string summary=readOnly?"Instellingen uitgelezen":misses.Length==0?"Waarden bevestigd":"Afwijking";
 Log(summary+"   "+detail+(r.attempts>0?"   (controle "+r.attempts+")":"")+(r.error!=null?"   "+r.error:""));
 bool warning=misses.Length>0||r.error!=null;
 note.ForeColor=warning?Color.Orange:gray;
 activity.ForeColor=warning?Color.Orange:mint;
 activity.Text=warning?"Controleer de terugmelding":readOnly?"Automatisch toepassen aan":"Toegepast en gecontroleerd";
 if(misses.Length>0){
 int i=misses[0];note.Text=Title(i)+" ingesteld op "+TextValue(i,edits[i].Value)+". De headset meldt "+TextValue(i,r.actual[i])+". De uitgelezen waarde staat in beeld."+(misses.Length>1?" Zie Wijzigingen voor de overige waarden.":"");
 }else if(r.error!=null)note.Text="USB opnieuw verbonden. Actuele waarden getoond. Zie Wijzigingen.";
 else note.Text=readOnly?"Elke wijziging wordt automatisch toegepast. Kies Transparant voor het niveau of Eigen curve voor de equalizerbanden.":string.Join("   /   ",fields.Take(3).Select(i=>Title(i)+"  "+TextValue(i,r.actual[i])))+(fields.Length>3?"   + "+(fields.Length-3)+" meer":"");
 if(warning)closing=false;
 }
 EnableInputs();
 UpdateTray();if(Has(pending)){if(!delay.Enabled||closing){delay.Stop();ProcessQueue();}}
 else if(closing)f.BeginInvoke(new Action(()=>f.Close()));
 }
}

