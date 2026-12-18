using System;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
[ComImport,Guid("C02216F6-8C67-4B5B-9D00-D008E73E0064"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface PeakMeter {void GetPeak(out float value);}
partial class Nova {
 Manager source;
 string known="";
 int ticks;
 float? discordLimit;readonly Dictionary<string,float> voiceRatios=new Dictionary<string,float>();
 bool? discordMuted;
 HashSet<string> lastDiscord=new HashSet<string>();
 static string SessionKeys(List<Channel> channels){return string.Join("|",channels.Select(x=>x.key).OrderBy(x=>x));}
 static string Key(Session sess,int pid,int index){
 string id;try{sess.Instance(out id);if(!string.IsNullOrEmpty(id))return id;}catch{}
 return pid+"-"+index;
 }
 bool ChangedSessions(){
 Sessions list;source.List(out list);
 try{int count;list.Count(out count);var ids=new List<string>();
 for(int i=0;i<count;i++)try{
 object o;list.Get(i,out o);int pid,st;var sess=(Session)o;sess.State(out st);if(st==2)continue;
 sess.Pid(out pid);ids.Add(Key(sess,pid,i));
 }catch{}
 return known!=string.Join("|",ids.OrderBy(x=>x));
 }finally{Marshal.ReleaseComObject(list);}
 }
 static bool DiscordProcess(string name){
 return new[]{"Discord","DiscordPTB","DiscordCanary","DiscordDevelopment","DiscordHelper"}.Contains(name,StringComparer.OrdinalIgnoreCase);
 }
 static bool DiscordId(string id){
 string path=(id??"").Split('|').Last().Split('%')[0];
 return DiscordProcess(System.IO.Path.GetFileNameWithoutExtension(path));
 }
 static System.Drawing.Bitmap AppArt(int pid){
 if(pid<=0)return null;
 try{using(var proc=Process.GetProcessById(pid)){
 string file=proc.MainModule.FileName;
 if(file.Length<4||file[1]!=':'||new System.IO.DriveInfo(file.Substring(0,3)).DriveType!=System.IO.DriveType.Fixed)return null;
 using(var icon=System.Drawing.Icon.ExtractAssociatedIcon(file))return icon==null?null:icon.ToBitmap();
 }}catch{return null;}
 }
 List<Channel> Scan(List<string> warnings){
 var output=new List<Channel>();
 Sessions list;source.List(out list);
 try{int count;list.Count(out count);
 for(int i=0;i<count;i++)try{
 object o;list.Get(i,out o);int pid,status;var session=(Session)o;session.State(out status);if(status==2)continue;
 session.Pid(out pid);string name=pid==0?"Systeemgeluiden":"App";
 if(pid!=0)try{using(var proc=Process.GetProcessById(pid))name=proc.ProcessName;}catch{}
 bool discord=DiscordProcess(name);
 if(!discord&&pid!=0)try{string id;session.Identifier(out id);discord=DiscordId(id);}catch{}
 if(name.StartsWith("FiveM",StringComparison.OrdinalIgnoreCase))name="FiveM";
 if(name.Length>15)name=name.Substring(0,15);
 var vol=(Simple)o;var meter=o as PeakMeter;
 output.Add(new Channel{art=AppArt(pid),name=discord?"Discord":name+" / "+pid,key=Key(session,pid,i),
 read=()=>{float v;vol.Get(out v);return v;},write=x=>vol.Set(x,IntPtr.Zero),
 muted=()=>{bool m;vol.Muted(out m);return m;},mute=x=>vol.Mute(x,IntPtr.Zero),
 signal=()=>{try{float peak;if(meter!=null){meter.GetPeak(out peak);return peak>.00001f;}}catch{}return false;},
 alive=()=>{int st;session.State(out st);return st!=2;}});
 }catch{warnings.Add("Een app is niet toegankelijk.");}
 }finally{Marshal.ReleaseComObject(list);}
 return output;
 }
 static void ForDiscord(Channel[] list,Action<Channel> change){
 int errors=0;
 foreach(var member in list)try{change(member);}catch{errors++;}
 if(errors>0)throw new InvalidOperationException("Discord: "+errors+" van "+list.Length+" sessies niet bevestigd.");
 }
 List<Channel> Combine(List<Channel> input,List<string> warnings){
 var result=input.Where(x=>x.name!="Discord").ToList();
 var parts=input.Where(x=>x.name=="Discord").ToArray();
 foreach(var part in parts.Where(p=>!lastDiscord.Contains(p.key))){
 try{
 // Explicit user choices follow newly opened video streams, never raise or unmute on discovery.
 if(discordLimit.HasValue&&part.read()>discordLimit.Value)part.Set(discordLimit.Value);
 if(discordMuted==true&&!part.muted())part.Toggle();
 }catch{warnings.Add("Nieuwe Discord-sessie niet bevestigd.");}
 }
 lastDiscord=new HashSet<string>(parts.Select(p=>p.key));foreach(string old in voiceRatios.Keys.Where(k=>!lastDiscord.Contains(k)).ToArray())voiceRatios.Remove(old);
 foreach(var other in parts.Skip(1))if(other.art!=null)other.art.Dispose();if(parts.Length>0)result.Insert(0,new Channel{art=parts[0].art,
 name="Discord ("+parts.Length+")",key="Discord",
 read=()=>parts.Max(p=>p.read()),
 write=x=>{ForDiscord(parts,p=>p.Set(x));foreach(var part in parts)voiceRatios[part.key]=1;discordLimit=x;},
 groupWrite=x=>{
 float highest=parts.Max(p=>p.read());
 if(highest>0)foreach(var part in parts)voiceRatios[part.key]=Math.Min(1,part.read()/highest);
 ForDiscord(parts,p=>p.Set(x*(voiceRatios.ContainsKey(p.key)?voiceRatios[p.key]:0)));
 discordLimit=x;
 },
 muted=()=>parts.All(p=>p.muted()),
 mute=x=>{ForDiscord(parts,p=>{if(p.muted()!=x)p.Toggle();});discordMuted=x;},
 signal=()=>parts.Any(p=>p.signal!=null&&p.signal()),
 alive=()=>parts.All(p=>p.alive==null||p.alive())
 });
 return result;
 }
}



