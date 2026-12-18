using System;
using System.IO;
using System.Diagnostics;
using System.Net;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Windows.Forms;

partial class Nova {
 bool fullStep,bootResponded,bootAttempted;
 int samples,bootMisses;
 void BootTick(){
 ticksStudio++;
 if(watchClosed||closing||studioTest||bootResponded||original!=null)return;
 if(ticksStudio==12&&(Num("check")==1||Num("bootUSB")==1)&&!maintaining)StartRead();
 if(ticksStudio==36&&Num("check")==1&&!busy&&!maintaining&&tray!=null)
 ShowLocalizedTip(5000,"Nova Lite","Basisstation reageert niet. Open Studio en kies Verbinding voor USB-herstel.",ToolTipIcon.Warning);
 BootRepair();
 }
 bool RepairDue(){
 return extra&&!studioTest&&!watchClosed&&!closing&&!bootResponded&&!bootAttempted&&!usbBlocked&&
 ticksStudio>=24&&ticksStudio<=45&&bootMisses>=3&&original==null&&Num("bootUSB")==1&&
 !busy&&!maintaining&&!sampling&&!hearing&&!Has(pending);
 }
 void BootRepair(){
 if(!RepairDue())return;
 bootAttempted=true;RestartUsb(true);
 }
 long meterAt;
 double cpuAt,peakRam,meanRam,meanCpu;
 int readings;
 void ResetMeter(){meterAt=0;peakRam=meanRam=meanCpu=0;readings=0;}
 void Meter(){
 using(var p=Process.GetCurrentProcess()){
 double cpu=p.TotalProcessorTime.TotalSeconds,ram=p.WorkingSet64/1048576d;
 long at=Stopwatch.GetTimestamp();
 double dt=(at-meterAt)/(double)Stopwatch.Frequency;
 if(meterAt!=0&&dt<.5)return;
 if(dt>2.5)ResetMeter();
 double value=meterAt==0?0:Math.Max(0,cpu-cpuAt)*100/(dt*Environment.ProcessorCount);
 if(meterAt!=0)meanCpu+=(value-meanCpu)/readings;
 meanRam+=(ram-meanRam)/++readings;peakRam=Math.Max(peakRam,ram);
 display.Text="CPU nu                         "+(meterAt==0?"Meten…":value.ToString("0.000")+" %")+
 "\r\nCPU gemiddeld           "+(meterAt==0?"—":meanCpu.ToString("0.000")+" %")+
 "\r\n\r\nRAM nu                        "+ram.ToString("0.0")+" MiB"+
 "\r\nRAM gemiddeld          "+meanRam.ToString("0.0")+" MiB"+
 "\r\nHoogste meting         "+peakRam.ToString("0.0")+" MiB";
 meterAt=at;cpuAt=cpu;
 }}
 string KeyFile(IPAddress ip){return Path.Combine(Path.GetDirectoryName(path),"https-"+ip+".bin");}
 static CertificateRequest RequestKey(string cn,RSA key,bool root){
 var request=new CertificateRequest("CN="+cn,key,HashAlgorithmName.SHA256,RSASignaturePadding.Pkcs1);
 request.CertificateExtensions.Add(new X509BasicConstraintsExtension(root,root,0,true));
 request.CertificateExtensions.Add(new X509KeyUsageExtension(root?X509KeyUsageFlags.KeyCertSign:X509KeyUsageFlags.DigitalSignature|X509KeyUsageFlags.KeyEncipherment,true));
 request.CertificateExtensions.Add(new X509SubjectKeyIdentifierExtension(request.PublicKey,false));
 return request;
 }
 void IssueLocal(IPAddress ip){
 string dest=KeyFile(ip);
 Directory.CreateDirectory(Path.GetDirectoryName(dest));
 using(var ca=new RSACng(2048))
 using(var server=new RSACng(2048)){
 var now=DateTimeOffset.UtcNow;
 var req=RequestKey(ip.ToString(),server,false);
 var names=new SubjectAlternativeNameBuilder();names.AddIpAddress(ip);req.CertificateExtensions.Add(names.Build());
 req.CertificateExtensions.Add(new X509EnhancedKeyUsageExtension(new OidCollection{new Oid("1.3.6.1.5.5.7.3.1")},false));
 using(var root=RequestKey("Nova Lite "+Guid.NewGuid().ToString("N").Substring(0,12),ca,true).CreateSelfSigned(now.AddMinutes(-10),now.AddDays(366)))
 using(var leaf=req.Create(root,now.AddMinutes(-5),now.AddDays(365),Guid.NewGuid().ToByteArray()))
 using(var full=leaf.CopyWithPrivateKey(server)){
 var bundle=new X509Certificate2Collection();
 using(var pub=new X509Certificate2(root.RawData)){
 bundle.Add(pub);bundle.Add(full);
 byte[] tmp=bundle.Export(X509ContentType.Pfx);
 try{
 var encrypted=ProtectedData.Protect(tmp,null,DataProtectionScope.CurrentUser);
 string stage=dest+"."+Guid.NewGuid().ToString("N");
 File.WriteAllBytes(stage,encrypted);
 if(File.Exists(dest))File.Replace(stage,dest,null);else File.Move(stage,dest);
 }finally{Array.Clear(tmp,0,tmp.Length);}
 }
 }}}
 X509Certificate2 LocalCert(IPAddress ip,bool root){
 byte[] raw=ProtectedData.Unprotect(File.ReadAllBytes(KeyFile(ip)),null,DataProtectionScope.CurrentUser);
 var bundle=new X509Certificate2Collection();
 X509Certificate2 result=null;
 try{
 bundle.Import(raw,(string)null,X509KeyStorageFlags.DefaultKeySet);
 foreach(var c in bundle){
 if(c.HasPrivateKey==root)continue;
 if(!root&&(c.GetNameInfo(X509NameType.SimpleName,false)!=ip.ToString()||c.NotAfter<=DateTime.Now))
 throw new Exception("Maak een nieuw iPhone-certificaat voor dit adres.");
 result=c;return result;
 }
 throw new Exception("Onvolledig certificaat.");
 }finally{Array.Clear(raw,0,raw.Length);foreach(var c in bundle)if(c!=result)c.Dispose();}
 }
 void ExportRoot(IPAddress ip,Label info){
 bool exists=File.Exists(KeyFile(ip));
 if(exists){
 var choice=Notice("Toon het huidige certificaat om het op je iPhone te installeren. Vervangen vereist een nieuw profiel op je iPhone.","iPhone-certificaat","Tonen","Vervangen","Annuleren");
 if(choice==DialogResult.No&&Notice("Je huidige certificaat en telefoonkoppeling worden vervangen. Verwijder na afloop het oude Nova-profiel van je iPhone.","Certificaat vernieuwen","Vervangen","Annuleren")!=DialogResult.Yes)return;
 if(choice!=DialogResult.Yes&&choice!=DialogResult.No)return;
 exists=choice==DialogResult.Yes;
 }
 if(!exists){IssueLocal(ip);if(Get("phoneBoot")==ip.ToString())ForgetPhone();}
 using(var root=LocalCert(ip,true))
 using(var hash=SHA256.Create()){
 var dir=Path.Combine(Path.GetDirectoryName(path),"iPhone");
 Directory.CreateDirectory(dir);
 string file=Path.Combine(dir,"NovaLite-"+ip+".cer");
 File.WriteAllBytes(file,root.RawData);
 info.Text="Controleer vóór installatie de SHA-256 van "+root.GetNameInfo(X509NameType.SimpleName,false)+"\r\n"+BitConverter.ToString(hash.ComputeHash(root.RawData))+"\r\nZie Leesmij.txt voor installatie. Deel alleen dit .cer-bestand.";
 if(studioTest)return;
 try{Process.Start(new ProcessStartInfo(ExplorerPath(),"/select,\""+file+"\""){UseShellExecute=true});}
 catch(System.ComponentModel.Win32Exception){Notice("Certificaat opgeslagen. Open deze map via Win + R\n%LOCALAPPDATA%\\NovaLite\\iPhone\n\n"+Path.GetFileName(file),"Nova Lite");}
 }}
 static string ExplorerPath(){return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),"explorer.exe");}
}
