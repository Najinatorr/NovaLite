using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Net.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text;
partial class Nova {
 volatile TcpListener web;X509Certificate2 cert;string code="",addr="",finger="";
 static bool LocalIP(IPAddress a){var b=a.GetAddressBytes();return b.Length==4&&(b[0]==10||b[0]==192&&b[1]==168||b[0]==172&&b[1]>=16&&b[1]<=31);}
 const string manifest=@"{""name"":""Nova Lite"",""short_name"":""Nova Lite"",""id"":""/"",""start_url"":""/"",""scope"":""/"",""display"":""standalone"",""theme_color"":""#10152e"",""background_color"":""#10152e"",""icons"":[{""src"":""/nova.png"",""sizes"":""512x512"",""type"":""image/png""}]}";
 const string worker=@"self.addEventListener('install',e=>e.waitUntil(caches.open('nova110').then(c=>c.addAll(['/','/nova.png','/app.webmanifest'])).then(()=>self.skipWaiting())));
 self.addEventListener('activate',e=>e.waitUntil(Promise.all([self.clients.claim(),caches.delete('nova17'),caches.delete('nova171'),caches.delete('nova101')])));
 self.addEventListener('fetch',e=>{
 const u=new URL(e.request.url);
 if(e.request.method!=='GET'||u.origin!==location.origin||!['/','/nova.png','/app.webmanifest'].includes(u.pathname))return;
 e.respondWith(fetch(e.request).catch(()=>caches.match(u.pathname)))})";
 static byte[] PhoneIcon(){
 using(var image=new System.Drawing.Bitmap(512,512))
 using(var g=System.Drawing.Graphics.FromImage(image))
 using(var bg=new System.Drawing.Drawing2D.LinearGradientBrush(new System.Drawing.Rectangle(0,0,512,512),System.Drawing.Color.FromArgb(46,45,103),System.Drawing.Color.FromArgb(9,17,40),60f))
 using(var ink=new System.Drawing.Drawing2D.LinearGradientBrush(new System.Drawing.Rectangle(95,90,320,330),System.Drawing.Color.FromArgb(85,255,231),System.Drawing.Color.FromArgb(166,127,255),32f))
 using(var pen=new System.Drawing.Pen(ink,48))
 using(var stream=new MemoryStream()){
 g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;g.FillRectangle(bg,0,0,512,512);
 pen.StartCap=pen.EndCap=System.Drawing.Drawing2D.LineCap.Round;pen.LineJoin=System.Drawing.Drawing2D.LineJoin.Round;
 g.DrawLines(pen,new[]{new System.Drawing.Point(152,380),new System.Drawing.Point(152,132),new System.Drawing.Point(360,380),new System.Drawing.Point(360,132)});
 pen.Width=22;g.DrawLine(pen,84,219,84,293);g.DrawLine(pen,428,219,428,293);
 image.Save(stream,System.Drawing.Imaging.ImageFormat.Png);return stream.ToArray();
 }}
 string PhoneKey(IPAddress ip){
 var entropy=Encoding.UTF8.GetBytes(ip+"-"+cert.Thumbprint);
 if(cfg.ContainsKey("pair17")&&cfg["pair17"]!="")try{
 return Encoding.ASCII.GetString(ProtectedData.Unprotect(Convert.FromBase64String(cfg["pair17"]),entropy,DataProtectionScope.CurrentUser));
 }catch(CryptographicException){}catch(FormatException){}
 var bytes=new byte[12];using(var rng=RandomNumberGenerator.Create())rng.GetBytes(bytes);
 var token=BitConverter.ToString(bytes).Replace("-","");
 Put("pair17",Convert.ToBase64String(ProtectedData.Protect(Encoding.ASCII.GetBytes(token),entropy,DataProtectionScope.CurrentUser)));
 return token;
 }
 void ForgetPhone(){StopRemote();phonePaused=false;phoneError="";Put("pair17","");Put("phoneBoot","");Put("phoneAuto",0);}
 bool phonePaused;string phoneError="",expiryNotice="";
 void PhoneTick(){
 if(web==null){RestorePhone();return;}
 if(cert!=null&&cert.NotAfter>DateTime.Now&&cert.NotAfter<=DateTime.Now.AddDays(30)&&cert.Subject!=cert.Issuer&&expiryNotice!=cert.Thumbprint&&tray!=null&&!studioTest){
 expiryNotice=cert.Thumbprint;
 ShowLocalizedTip(4500,"Nova Lite","Het iPhone-certificaat verloopt op "+cert.NotAfter.ToString("dd-MM-yyyy")+". Vernieuw het via Studio > Telefoon.",ToolTipIcon.Info);
 }
 if(cert!=null&&DateTime.Now>=cert.NotAfter){
 StopRemote();PhoneError("Certificaat verlopen. Open Studio > Telefoon om het te vernieuwen.");
 if(page==7&&studio!=null&&!studio.IsDisposed)Page(7);
 }
 }
 void PhoneError(string reason){
 if(reason==phoneError)return;
 phoneError=reason;EventLog("Telefoon: "+reason);
 if(tray!=null&&!studioTest)ShowLocalizedTip(4500,"Nova Lite",reason,ToolTipIcon.Warning);
 }
 string CertSummary(IPAddress ip){
 if(!File.Exists(KeyFile(ip)))return "Maak een certificaat voor dit adres en controleer de vingerafdruk voordat je het vertrouwt.";
 try{using(var leaf=LocalCert(ip,false))return ExpiryInfo(leaf);}
 catch{return "Certificaat verlopen of onleesbaar. Kies Certificaat maken of tonen en daarna Vervangen.";}
 }
 static string ExpiryInfo(X509Certificate2 c){
 int days=(int)Math.Ceiling((c.NotAfter-DateTime.Now).TotalDays);
 return "Geldig tot "+c.NotAfter.ToString("dd-MM-yyyy")+(days<=30?"   ·   Binnenkort vernieuwen":"");
 }
 void RestorePhone(){
 if(web!=null||phonePaused||watchClosed||closing||studioTest||Num("phoneAuto")!=1||!cfg.ContainsKey("phoneBoot"))return;
 var host=cfg["phoneBoot"];if(String.IsNullOrEmpty(host))return;
 try{if(!Adapters().Contains(host))return;
 var ip=IPAddress.Parse(host);if(!File.Exists(KeyFile(ip))){PhoneError("Geen certificaat voor dit adres. Open Studio > Telefoon.");return;}
 StartRemote(ip);
 if(page==7&&studio!=null&&!studio.IsDisposed)Page(7);
 }catch(Exception e){PhoneError(e.Message);}
 }
 void RemotePage(){
 Labelled("TELEFOON    /    LOKAAL HTTPS");
 if(web!=null){
 Pair();Labelled("Open "+addr+" op dezelfde wifi.\r\nToegangscode   "+code+"\r\nActief zolang Nova draait.   "+ExpiryInfo(cert),75);
 Labelled("Controleer bij de certificaatwaarschuwing eerst de SHA-256-vingerafdruk. Ga alleen verder bij een exacte match.\r\n"+finger,103);
 Btn("Pauzeren en certificaat beheren",()=>{StopRemote();phonePaused=true;Page(7);});
 Btn("Bediening stoppen en toegang intrekken",()=>{ForgetPhone();Page(7);});return;
 }
 Labelled("Alleen gebruiken op je vertrouwde privénetwerk. Actief zolang Nova draait. Houd de toegangscode privé. Sta uitsluitend privétoegang toe als Windows hierom vraagt.",99);
 var ips=Adapters();
 if(ips.Length==0){Labelled("Geen lokaal IPv4-adres gevonden.");
 Btn("Opnieuw zoeken",()=>Page(7));
 if(Get("pair17")!="")Btn("Toegang intrekken",()=>{ForgetPhone();Page(7);});return;}
 var ip=Pick("lan",ips);ip.SelectedIndex=Math.Max(0,Array.IndexOf(ips,(cfg.ContainsKey("phoneIP")?cfg["phoneIP"]:"")));ip.SelectedIndexChanged+=delegate{Put("phoneIP",ips[ip.SelectedIndex]);};
 Check("Automatisch starten met Nova op dit vaste thuisadres","phoneAuto");
 Btn("Bediening starten",()=>{var chosen=ips[ip.SelectedIndex];if(Num("phoneAuto")==1&&!File.Exists(KeyFile(IPAddress.Parse(chosen))))throw new Exception("Maak eerst een vast certificaat voor dit adres.");StartRemote(IPAddress.Parse(chosen));Put("phoneIP",chosen);Put("phoneBoot",Num("phoneAuto")==1?chosen:"");Page(7);});
 if(Get("pair17")!=""||Get("phoneBoot")!="")Btn("Toegang intrekken en automatisch starten uitschakelen",()=>{ForgetPhone();Page(7);});
 Labelled("IPHONE    /    OPTIONEEL");
 Label info=null;
 Btn("Certificaat maken of tonen",()=>ExportRoot(IPAddress.Parse(ips[ip.SelectedIndex]),info));
 info=Labelled(CertSummary(IPAddress.Parse(ips[ip.SelectedIndex]))+"\r\n"+phoneError,110);
 ip.SelectedIndexChanged+=delegate{info.Text=CertSummary(IPAddress.Parse(ips[ip.SelectedIndex]));};
 }
 void StopRemote(){var w=web;web=null;code="";if(w!=null)w.Stop();if(cert!=null){cert.Dispose();cert=null;}}
 void StartRemote(IPAddress ip){
 StopRemote();
 if(!IPAddress.IsLoopback(ip)&&!LocalIP(ip))throw new Exception("Kies een lokaal IPv4-adres.");
 if(File.Exists(KeyFile(ip)))cert=LocalCert(ip,false);
 else using(var rsa=new RSACryptoServiceProvider(2048)){
 rsa.PersistKeyInCsp=false;
 var req=new CertificateRequest("CN="+ip,rsa,HashAlgorithmName.SHA256,RSASignaturePadding.Pkcs1);
 var san=new SubjectAlternativeNameBuilder();san.AddIpAddress(ip);req.CertificateExtensions.Add(san.Build());
 using(var c=req.CreateSelfSigned(DateTimeOffset.Now.AddMinutes(-3),DateTimeOffset.Now.AddDays(365)))
 cert=new X509Certificate2(c.Export(X509ContentType.Pfx));
 }
 using(var hash=SHA256.Create())finger=BitConverter.ToString(hash.ComputeHash(cert.RawData));
 var listener=new TcpListener(ip,8443);listener.ExclusiveAddressUse=true;
 try{listener.Start(4);code=PhoneKey(ip);}
 catch{listener.Stop();StopRemote();throw;}
 phoneError="";phonePaused=false;web=listener;addr="https://"+web.LocalEndpoint;
 var c2=cert;string secret=code;
 Task.Run(()=>Serve(listener,c2,secret));
 }
 void Serve(TcpListener w,X509Certificate2 c,string secret){
 int bad=0;
 while(w==web&&bad<8){
 try{using(var client=w.AcceptTcpClient()){
 client.ReceiveTimeout=4000;client.SendTimeout=4000;
 var peer=((IPEndPoint)client.Client.RemoteEndPoint).Address;
 if(!LocalIP(peer)&&!IPAddress.IsLoopback(peer))continue;
 using(var ssl=new SslStream(client.GetStream(),false)){
 ssl.AuthenticateAsServer(c,false,System.Security.Authentication.SslProtocols.Tls12,false);
 var h=new StringBuilder();int tail=0;var elapsed=System.Diagnostics.Stopwatch.StartNew();
 while(elapsed.ElapsedMilliseconds<5000&&h.Length<8192&&tail!=0x0d0a0d0a){int v=ssl.ReadByte();if(v<0)break;tail=(tail<<8)|v;h.Append((char)v);}
 if(tail!=0x0d0a0d0a)continue;
 var lines=h.ToString().Split(new[]{"\r\n"},StringSplitOptions.None);
 string extraHeader="";byte[] binary=null;string body="Geen toegang";string type="text/plain";
 if(lines[0].StartsWith("GET / HTTP/")){body=english?mobile.Replace("lang=\"nl\"","lang=\"en\""):mobile;type="text/html";}
 else if(lines[0].StartsWith("GET /app.webmanifest HTTP/")){body=manifest;type="application/manifest+json";}
 else if(lines[0].StartsWith("GET /nova.png HTTP/")){binary=PhoneIcon();type="image/png";}
 else if(lines[0].StartsWith("GET /sw.js HTTP/")){body=worker;type="text/javascript";}
 else if(lines[0].StartsWith("POST /api HTTP/")){
 bool saved=lines.Any(l=>l.StartsWith("Cookie: ",StringComparison.OrdinalIgnoreCase)&&l.Substring(8).Split(';').Any(v=>v.Trim()=="__Host-Nova="+secret));
 bool resume=lines.Contains("X-Key: resume",StringComparer.OrdinalIgnoreCase);
 if(!lines.Any(x=>x.StartsWith("X-Key: ",StringComparison.OrdinalIgnoreCase)))continue;
 if(lines.Any(x=>x.StartsWith("Origin:",StringComparison.OrdinalIgnoreCase)&&!x.Equals("Origin: https://"+w.LocalEndpoint,StringComparison.OrdinalIgnoreCase)))continue;
 if(!(resume?saved:lines.Contains("X-Key: "+secret,StringComparer.OrdinalIgnoreCase))){
 if(!resume)bad++;body="Controleer je code.";}
 else if(web==w){
 bad=0;
 if(lines.Contains("X-Save: yes",StringComparer.OrdinalIgnoreCase))
 extraHeader="Set-Cookie: __Host-Nova="+secret+"; Path=/; Secure; HttpOnly; SameSite=Strict; Max-Age=34560000\r\n";
 string cmd=lines.FirstOrDefault(x=>x.StartsWith("X-Do: ",StringComparison.OrdinalIgnoreCase))??"X-Do: info";
 bool englishPhone=lines.Contains("X-Lang: en",StringComparer.OrdinalIgnoreCase)||(!lines.Contains("X-Lang: nl",StringComparer.OrdinalIgnoreCase)&&english);
 body=(string)f.Invoke(new Func<string>(()=>web==w?RemoteCommand(cmd.Substring(6),englishPhone):"Gestopt"));
 }}
 var data=binary??Encoding.UTF8.GetBytes(body);
 var header=Encoding.ASCII.GetBytes("HTTP/1.1 200 OK\r\n"+extraHeader+"X-Content-Type-Options: nosniff\r\nContent-Type: "+type+"; charset=utf-8\r\nX-Frame-Options: DENY\r\nCache-Control: no-store\r\nConnection: close\r\nContent-Length: "+data.Length+"\r\n\r\n");
 ssl.Write(header);ssl.Write(data);
 }}}
 catch{if(w!=web)return;}
 }
 if(web==w&&!watchClosed)try{f.BeginInvoke(new Action(()=>{if(web==w){ForgetPhone();if(page==7&&studio!=null&&!studio.IsDisposed)Page(7);}}));}catch{}
 }
 Channel[] remoteRows;
 string Thumb(Channel c){
 if(c.art==null)return null;
 try{using(var b=new System.Drawing.Bitmap(c.art,32,32))using(var stream=new MemoryStream()){
 b.Save(stream,System.Drawing.Imaging.ImageFormat.Png);return Convert.ToBase64String(stream.ToArray());}}catch{return null;}
 }
 string RemoteCommand(string cmd,bool? language=null){
 bool useEn=language??english;
 Func<string,string> translate=sourceText=>Translate(sourceText,useEn);
 if(cmd=="mic"){Message("",false);ToggleMic();}
 if(cmd=="duck")ManualMix();
 string[] p=cmd.Split('.');int v,i;
 if(p.Length==3&&int.TryParse(p[1],out i)&&int.TryParse(p[2],out v)&&v>=0&&v<=100){
 if(p[0]=="vol"&&i>=0&&i<apps.Count&&remoteRows!=null&&i<remoteRows.Length&&apps[i]==remoteRows[i])Volume(apps[i],v);
 if(p[0]=="set"&&i>=0&&i<7&&boxes[i].Enabled&&v<boxes[i].Items.Count)boxes[i].SelectedIndex=v;
 if(p[0]=="eq"&&i>=0&&i<10&&v<=40&&bands[i].Enabled)bands[i].Value=(v-20)/2m;
 }
 bool fresh=remoteRows==null||!apps.SequenceEqual(remoteRows)||cmd=="icons";remoteRows=apps.ToArray();return new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{pcLang=LanguageCode,lang=useEn?"en":"nl",pending=busy||Has(pending),status=translate(note.ForeColor==System.Drawing.Color.Orange?note.Text:activity.Text),audio=feedback.ForeColor==System.Drawing.Color.Orange?translate(feedback.Text):"",info=translate(Battery(bat)+" • reserve "+Battery(reserve)+" • "+MicLabel+" • BT "+BtLabel),apps=apps.Select(x=>new{name=x.name.StartsWith("Systeemgeluiden",StringComparison.Ordinal)?translate(x.name):x.name,v=x.bar.Value,art=fresh?Thumb(x):null}).ToArray(),settings=boxes.Select((x,k)=>new{name=translate(labels[k]),items=x.Items.Cast<string>().Select(translate).ToArray(),v=x.SelectedIndex,on=x.Enabled}).ToArray(),eq=bands[0].Enabled?bands.Select((x,k)=>new{name=names[k],v=20+2*x.Value}).ToArray():null});
 }
 const string mobile=@"<!doctype html><html lang=""nl""><meta charset=""utf-8""><meta name=""viewport"" content=""width=device-width, initial-scale=1, viewport-fit=cover""><meta name=""referrer"" content=""no-referrer""><title>Nova Lite</title><meta name=""color-scheme"" content=""dark"">
<meta name=""apple-mobile-web-app-status-bar-style"" content=""black-translucent"">
<link rel=""manifest"" href=""/app.webmanifest""><link rel=""apple-touch-icon"" href=""/nova.png"">
<meta name=""apple-mobile-web-app-capable"" content=""yes""><meta name=""theme-color"" content=""#10152e"">
<style>
*{box-sizing:border-box}body{margin:0 auto;padding:24px 16px 76px;max-width:560px;background:radial-gradient(ellipse at 98% 20%,#512b7755,transparent 58%),linear-gradient(145deg,#222958,#101530 65%,#102d44) fixed;color:#eef3ff;font:15px system-ui;min-height:100vh}
header,nav,.line{display:flex;align-items:center;gap:8px}header{justify-content:space-between}strong{font-size:23px}i{font-style:normal;color:#74ede4}#info,#status{font-size:13px;color:#c5cfee;line-height:1.55}input,button,select{min-width:0;background:#ffffff0d;border:1px solid #ffffff24;color:inherit;padding:12px;border-radius:13px;font:inherit}button{font-weight:550;cursor:pointer}button:active,.active{background:#68ede322;color:#77f2e7;border-color:#76dfde66}section{margin:12px 0;padding:16px;background:linear-gradient(135deg,#fff1,#d0e4ff07);border:1px solid #ffffff22;border-radius:22px;box-shadow:0 6px 16px #05092029}nav button,.line>*{flex:1}select{width:100%;margin-top:8px;background:#1a203e;font-size:16px}label{display:block;color:#cad3ee;margin:15px 0}input[type=range]{appearance:none;display:block;width:100%;padding:0;margin:20px auto 10px;height:7px;border:0;background:linear-gradient(90deg,#6de1ed,#aa91ff var(--p),#0b122c var(--p));border-radius:8px}input::-webkit-slider-thumb{appearance:none;width:19px;height:19px;background:white;border-radius:50%;box-shadow:0 0 0 4px #80f7ff28}output{float:right;color:#7ceae4}small{color:#adbadd}#key{width:100%;margin-bottom:10px;font-size:16px}button:disabled,select:disabled{opacity:.5}[hidden]{display:none!important}
html{color-scheme:dark;background:#10152e}
body{background:none;min-height:100dvh;padding:calc(env(safe-area-inset-top,0px) + 14px) max(16px,env(safe-area-inset-right,0px)) calc(30px + env(safe-area-inset-bottom,0px)) max(16px,env(safe-area-inset-left,0px))}
body:before{content:'';position:fixed;inset:0;z-index:-1;background:radial-gradient(ellipse at 100% 32%,#58369550,transparent 58%),radial-gradient(ellipse at 10% 100%,#15516a55,transparent 60%),linear-gradient(#10152e,#181e42 32%,#0d1126)}
strong{display:flex;align-items:center;gap:10px;font-size:22px;letter-spacing:-.6px}
strong img{width:37px;height:37px;border-radius:12px}
#refresh{border-radius:50%;width:44px;height:44px;padding:10px;color:#99ecee}
#info{display:flex;flex-wrap:wrap;gap:8px;margin:17px 0}
#info span{flex:1 0 42%;display:flex;align-items:center;gap:7px;min-height:24px;color:#dae4ff;font-size:13px;font-weight:500}
svg{display:block;width:21px;height:21px;stroke:currentColor;fill:none;stroke-width:1.8;stroke-linecap:round;stroke-linejoin:round}
#info svg{color:#74e4e6;width:18px;height:18px}
.line button{background:#ffffff09;font-size:14px;min-height:44px}
nav{padding:4px;background:#080e269c;border-radius:16px;gap:2px;margin-top:18px}
nav button{background:transparent;border:none;color:#b1badb;min-height:44px;padding:9px;font-size:14px}
nav .active{background:linear-gradient(115deg,#29536a,#41447a);color:white}
#status{font-size:12px;color:#acbadc;margin:12px 4px;min-height:18px}
section{margin:10px 0;border-radius:19px;border-color:#c5d6ff21;background:linear-gradient(110deg,#ffffff10,#ffffff07)}
output{font-variant-numeric:tabular-nums;font-weight:600}
main section span{display:inline-block;max-width:65%;overflow:hidden;white-space:nowrap;text-overflow:ellipsis;vertical-align:middle}
input[type=range]{margin:21px 0 10px}
#language{width:auto;margin:0 0 0 auto;padding:8px 10px;font-size:14px;min-height:42px}
@media(max-width:355px){strong{font-size:18px;gap:6px}strong img{width:30px;height:30px}#language{max-width:84px}}
</style><header><strong><img src=""/nova.png"" alt="""">Nova Lite</strong><select id=""language"" aria-label=""Taal / Language""><option value=""auto"">PC</option><option value=""nl"">NL</option><option value=""en"">EN</option></select><button id=""refresh"" aria-label=""Vernieuwen"" hidden><svg viewBox=""0 0 24 24""><path d=""M20 11a8 8 0 1 0-2 7M20 4v7h-7""/></svg></button></header>
<section id=""login""><p>Controleer het certificaat in Studio voordat je verbinding maakt.</p><input type=""password"" id=""key"" placeholder=""Toegangscode""><button id=""go"">Verbinden</button><p><label><input id=""keep"" type=""checkbox"" style=""width:auto""><span id=""remember""> Onthoud deze privételefoon</span></label></p></section>
<p id=""info""></p><div id=""dashboard"" hidden><div class=""line""><button id=""mic"">Windows-mic</button><button id=""duck"">Telefoonmix</button></div><p></p><nav><button>Mixer</button><button>Headset</button><button>EQ</button></nav></div><p id=""status""></p><main></main>
<script>
const $=s=>document.querySelector(s),root=$('main'),key=$('#key'),statusLine=$('#status');
if('serviceWorker' in navigator)navigator.serviceWorker.register('/sw.js').catch(()=>{});
key.value=location.hash.slice(1);if(location.hash)history.replaceState(null,'','/');
let page=0,latest,account='',ticket=0,touch=false,busy=false,follow;
function add(tag,p,t){let e=document.createElement(tag);e.textContent=t||'';p.append(e);return e}
const selector=$('#language');
try{selector.value=localStorage.getItem('novaLanguage')||'auto'}catch{}
if(!selector.value)selector.value='auto';
let pcLang=document.documentElement.lang;
let en=false;
function localize(language){
 en=language==='en';document.documentElement.lang=en?'en':'nl';
 $('#login p').textContent=en?'Check the certificate in Studio before connecting.':'Controleer het certificaat in Studio voordat je verbinding maakt.';
 key.placeholder=en?'Access code':'Toegangscode';
 $('#go').textContent=en?'Connect':'Verbinden';
 $('#remember').textContent=en?' Remember this private phone':' Onthoud deze privételefoon';
 $('#mic').textContent=en?'Windows mic':'Windows-mic';$('#duck').textContent=en?'Phone mix':'Telefoonmix';
 $('#refresh').setAttribute('aria-label',en?'Refresh':'Vernieuwen');
 selector.options[0].textContent=en?'Follow PC':'Volg pc';
}
localize(selector.value==='auto'?pcLang:selector.value);
selector.onchange=()=>{
 try{localStorage.setItem('novaLanguage',selector.value)}catch{}
 selector.blur();localize(selector.value==='auto'?pcLang:selector.value);statusLine.textContent='';
 if(account)send('icons');
};
const icons=new Map();function draw(d){
 root.replaceChildren();document.querySelectorAll('nav button').forEach((el,i)=>el.className=page===i?'active':'');
 function slide(a,type,max){a.forEach((v,i)=>{let r=add('section',root),l=add('output',r);if(v.art)icons.set(v.name,v.art);if(type==='vol'&&icons.has(v.name)){let icon=add('img',r);icon.src='data:image/png;base64,'+icons.get(v.name);icon.style.cssText='width:21px;height:21px;vertical-align:middle;margin-right:8px'}else add('i',r,type==='eq'?'≋  ':v.name.startsWith('Discord')?'◉  ':'♫  ');add('span',r,v.name.split(' / ')[0]+(type==='eq'?' Hz':''));let x=add('input',r);x.type='range';x.max=max;x.value=v.v;x.oninput=()=>{l.textContent=max===100?x.value+'%':(x.value-20)/2+' dB';x.style.setProperty('--p',x.value*100/max+'%')};x.oninput();x.onchange=()=>send(type+'.'+i+'.'+x.value)})}
 function select(v,i,p){let x=add('select',add('label',p,v.name));v.items.forEach((t,j)=>x.add(new Option(t,String(j))));x.selectedIndex=v.v;x.disabled=!v.on;x.onchange=()=>{touch=false;send('set.'+i+'.'+x.selectedIndex)}}
 if(page===0)slide(d.apps,'vol',100);
 else if(page===1){let p=add('section',root);d.settings.slice(0,6).forEach((v,i)=>select(v,i,p))}
 else{select(d.settings[6],6,add('section',root));if(d.eq)slide(d.eq,'eq',40);else add('small',root,en?'Choose Custom to edit EQ bands.':'Kies Eigen curve om de banden te wijzigen.')}
}
document.querySelectorAll('nav button').forEach((b,i)=>b.onclick=()=>{page=i;draw(latest)});
function overview(value){
 const box=$('#info');if(box.dataset.last===value&&box.childElementCount)return;
 box.dataset.last=value;box.replaceChildren();
 const paths=['M3 14v-3a9 9 0 0 1 18 0v3M3 13h4v7H5a2 2 0 0 1-2-2zM21 13h-4v7h2a2 2 0 0 0 2-2z','M2 6h17v12H2zM22 10v4M6 12h9','M9 5a3 3 0 0 1 6 0v6a3 3 0 0 1-6 0zM5 10a7 7 0 0 0 14 0M12 17v5M9 22h6','M6 6l12 11-6 5V2l6 5L6 18'];
 value.split('\u2022').forEach((v,i)=>{const a=document.createElement('span');const svg=document.createElementNS('http://www.w3.org/2000/svg','svg'),p=document.createElementNS(svg.namespaceURI,'path');svg.setAttribute('viewBox','0 0 24 24');p.setAttribute('d',paths[i]||'');svg.append(p);a.append(svg,(i===0?'Headset ':'')+v.trim().replace(/^reserve/,'Reserve').replace(/^spare/,'Spare').replace(/^BT /,''));box.append(a)});
}
async function send(c='info',auto=false){
 if(auto&&(busy||touch||document.hidden||document.activeElement?.tagName==='SELECT'))return;
 const id=++ticket;busy=true;
 const token=account||key.value.trim().toUpperCase();
 if(!token){busy=false;return}
 try{const r=await fetch('/api',{method:'POST',headers:{'X-Key':token,'X-Lang':selector.value,'X-Save':$('#keep').checked?'yes':'no','X-Do':c},signal:AbortSignal.timeout(6000)});const body=await r.text();if(id!==ticket)return;
 if(body.startsWith('Controleer')||body==='Gestopt'){
 account='';latest=null;$('#login').hidden=false;$('#dashboard').hidden=$('#refresh').hidden=true;root.replaceChildren();$('#info').textContent='';
 statusLine.textContent=token==='resume'?(en?'Enter the code from Studio.':'Voer de code uit Studio in.'):(en?'Check your code.':'Controleer je code.');return}
 let d=JSON.parse(body);
 if(d.pcLang)pcLang=d.pcLang;
 if(d.lang&&document.documentElement.lang!==d.lang)localize(d.lang);
 if(!account||$('#dashboard').hidden){account=token;key.value='';$('#login').hidden=true;$('#dashboard').hidden=$('#refresh').hidden=false}
 overview(d.info);statusLine.textContent=d.pending?'Wijziging wordt gecontroleerd…':c==='mic'?d.audio:d.status;
 if(!latest||!auto||(!touch&&document.activeElement?.tagName!=='SELECT'&&JSON.stringify(latest)!==JSON.stringify(d)))draw(d);latest=d;
 clearTimeout(follow);if(d.pending)follow=setTimeout(()=>send('info',true),650);
 }catch(e){if(id!==ticket)return;statusLine.textContent=en?'Nova Lite offline. Reconnecting…':'Nova Lite offline. Opnieuw verbinden…';if(!account)account=token;
 $('#dashboard').hidden=true;$('#refresh').hidden=true;root.replaceChildren();latest=null;}
 finally{if(id===ticket)busy=false}
}
$('#go').onclick=()=>{account='';send('icons')};$('#refresh').onclick=()=>send('icons');$('#mic').onclick=()=>send('mic');$('#duck').onclick=()=>send('duck');root.onpointerdown=()=>touch=true;window.onpointerup=window.onpointercancel=()=>touch=false;
if(!key.value){account='resume';send('icons')}
document.addEventListener('visibilitychange',()=>{touch=false;if(!document.hidden&&account)send('icons',true)});
setInterval(()=>{if(account)send('info',true)},4000);
</script></html>
";
}
