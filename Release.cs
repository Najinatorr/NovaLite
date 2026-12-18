using System;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.Win32;

partial class Nova {
 const string Release="1.1.0";
 static void StoreLines(string file,string[] values){
 string temp=file+"."+Guid.NewGuid().ToString("N")+".tmp";
 Directory.CreateDirectory(Path.GetDirectoryName(file));
 try{
 File.WriteAllLines(temp,values);
 if(File.Exists(file))File.Replace(temp,file,null);
 else File.Move(temp,file);
 }finally{if(File.Exists(temp))File.Delete(temp);}
 }
 static DialogResult Notice(string body,string title="Nova Lite",string yes="Sluiten",string no=null,string cancel=null){
 title=T(title);body=T(body);
 using(var box=new Form{Text=title,FormBorderStyle=FormBorderStyle.None,ShowInTaskbar=false,BackColor=Night,StartPosition=FormStartPosition.CenterParent,AutoScaleMode=AutoScaleMode.None})
 using(var face=new Font("Segoe UI",10))
 using(var head=new Font("Segoe UI Semibold",14)){
 int height=Math.Min(240,Math.Max(66,TextRenderer.MeasureText(body,face,new Size(434,0),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix).Height+15));
 box.ClientSize=new Size(490,height+126);
 using(var edge=Curve(box.ClientRectangle,34))box.Region=new Region(edge);
 box.Controls.Add(new Label{Text=title,Font=head,ForeColor=Teal,Bounds=new Rectangle(22,16,450,36)});
 var panel=new Panel{AutoScroll=true,Bounds=new Rectangle(22,54,450,height)};
 panel.Controls.Add(new Label{Font=face,ForeColor=Mist,UseMnemonic=false,MaximumSize=new Size(425,0),AutoSize=true,Text=body});
 box.Controls.Add(panel);
 var answers=new[]{yes,no,cancel};
 int x=466;
 for(int k=0;k<answers.Length;k++){
 if(answers[k]==null)continue;
 x-=138;
 var b=new Soft{Text=answers[k],Bounds=new Rectangle(x,height+67,138,39),DialogResult=k==0?DialogResult.Yes:k==1?DialogResult.No:DialogResult.Cancel};
 box.Controls.Add(b);x-=10;
 if(k==0)box.AcceptButton=b;box.CancelButton=b;
 }
 var owner=Form.ActiveForm;
 if(owner==null){box.StartPosition=FormStartPosition.CenterScreen;box.ShowInTaskbar=true;return box.ShowDialog();}
 return box.ShowDialog(owner);
 }}
 const string RunKey=@"Software\Microsoft\Windows\CurrentVersion\Run";
 static string LoginLink {get{return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Startup),"NovaLite-Login.lnk");}}
 static bool InstalledApp {get{return string.Equals(Application.ExecutablePath,Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Programs","NovaLite","NovaLite.exe"),StringComparison.OrdinalIgnoreCase);}}
 static int OldDelay(string value){
 var match=System.Text.RegularExpressions.Regex.Match(value??"", @"^""[A-Za-z]:\\[^""]*\\NovaLite\.exe"" --login (0|5|10|20)$",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
 return match.Success?int.Parse(match.Groups[1].Value):-1;
 }
 static string ReadRun(){return Registry.GetValue(@"HKEY_CURRENT_USER\"+RunKey,"NovaLite","") as string??"";}
 static string LoginShortcut(string file,string target,int seconds){
 dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell",true));
 try{dynamic link=shell.CreateShortcut(file);
 try{
 if(target!=null){
 link.TargetPath=target;link.WorkingDirectory=Path.GetDirectoryName(target);
 link.Arguments="--login "+seconds;link.Description="Nova Lite starten bij aanmelden";link.Save();
 }
 return (string)link.TargetPath+" "+(string)link.Arguments;
 }finally{Marshal.FinalReleaseComObject(link);}
 }finally{Marshal.FinalReleaseComObject(shell);}
 }
 static bool OwnedLink(string file){
 if(!File.Exists(file))return false;
 string data=LoginShortcut(file,null,0);
 return data.StartsWith(Application.ExecutablePath+" --login ",StringComparison.OrdinalIgnoreCase);
 }
 static void SetLogin(bool enabled,int seconds){
 string old;
 try{old=ReadRun();}catch(UnauthorizedAccessException){if(!InstalledApp)throw;old="";}catch(System.Security.SecurityException){if(!InstalledApp)throw;old="";}
 if(old.Length>0&&OldDelay(old)<0)throw new IOException("De bestaande Windows-opdracht is onbekend en blijft ongewijzigd.");
 if(InstalledApp){
 string file=LoginLink;
 if(File.Exists(file)&&!OwnedLink(file))throw new IOException("De bestaande snelkoppeling is van een ander programma.");
 if(enabled){
 Directory.CreateDirectory(Path.GetDirectoryName(file));
 LoginShortcut(file,Application.ExecutablePath,seconds);
 if(!OwnedLink(file))throw new IOException("Windows kon de snelkoppeling niet opslaan.");
 }else if(File.Exists(file))File.Delete(file);
 if(old.Length>0)using(var k=Registry.CurrentUser.OpenSubKey(RunKey,true))if(k!=null)k.DeleteValue("NovaLite",false);
 }else{
 using(var k=Registry.CurrentUser.CreateSubKey(RunKey)){
 if(enabled)k.SetValue("NovaLite","\""+Application.ExecutablePath+"\" --login "+seconds);
 else k.DeleteValue("NovaLite",false);
 }}
 }
 void MigrateLogin(){
 if(!InstalledApp)return;
 try{
 int secs=OldDelay(ReadRun());
 if(secs<0)return;
 var flags=Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run","NovaLite",null) as byte[];
 if(flags!=null&&flags.Length>0&&flags[0]!=2)return;
 SetLogin(true,secs);EventLog("Bestaande opstartopdracht overgezet naar de geïnstalleerde versie.");
 }catch(Exception e){EventLog("Controleer Opstarten. "+e.Message);}
 }
 string LoginStatus(){
 try{
 if(InstalledApp&&OwnedLink(LoginLink))return "Nova Lite "+Release+"   ·   Opstartopdracht ingesteld voor deze installatie.";
 if(OldDelay(ReadRun())>=0)return "Bestaande opdracht gevonden. Klik op Inschakelen om het huidige pad te gebruiken.";
 return "Nova Lite "+Release+"   ·   Starten met Windows staat uit.";
 }catch{return "Windows kon de bestaande opstartopdracht niet uitlezen.";}
 }
 void Startup(bool on,int delay){
 SetLogin(on,new[]{0,5,10,20}[delay]);
 Page(8);
 }
 Label stepsLabel;
 string LearnState(){
 if(bat==0)return "Wacht op accugegevens";
 if(drop<0)return "Meting gepauzeerd";
 if(!fullStep)return "Wacht op de volgende daling";
 return "Meet nu een volledige stap van 12,5%";
 }
}
