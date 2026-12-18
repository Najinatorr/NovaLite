using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using System.Text;
partial class Nova {
 // Internal labels, persisted choices, comparison keys and USB values remain language independent.
 static volatile bool english;
 static string LanguageCode {get{return english?"en":"nl";}}
 static string LanguageFile(string options){return Path.Combine(Path.GetDirectoryName(options),"language.txt");}
 static void ReadLanguage(string options){
 english=false;
 try{
 var file=LanguageFile(options);
 if(File.Exists(file)){english=File.ReadAllText(file).Trim()=="en";return;}
 if(!File.Exists(options)&&!File.Exists(Path.Combine(Path.GetDirectoryName(options),"studio.ini")))
 english=CultureInfo.CurrentUICulture.TwoLetterISOLanguageName!="nl";
 }catch(IOException){}catch(UnauthorizedAccessException){}
 }
 static class Lexicon {
 internal static readonly Dictionary<string,string> en=new Dictionary<string,string>(StringComparer.Ordinal);
 internal static readonly Dictionary<char,string[]> phrases;
 static Lexicon(){
 using(var stream=typeof(Nova).Assembly.GetManifestResourceStream("English.tsv"))
 using(var reader=new StreamReader(stream)){
 string row;
 while((row=reader.ReadLine())!=null){
 if(row.Length==0)continue;
 string[] pair=row.Replace(@"\r","\r").Replace(@"\n","\n").Split('\t');
 en.Add(pair[0],pair[1]);
 }}
 phrases=en.Keys.GroupBy(k=>k[0]).ToDictionary(g=>g.Key,g=>g.OrderByDescending(k=>k.Length).ToArray());
 }}
 static string T(string s){return Translate(s,english);}
 static string Translate(string s,bool en){
 if(!en||string.IsNullOrEmpty(s))return s;
 string exact;if(Lexicon.en.TryGetValue(s,out exact))return exact;
 // Status lines combine several labels and live data. Match whole phrases only, longest first.
 StringBuilder result=null;int copied=0;
 for(int i=0;i<s.Length;i++){
 string found=null;int end=i+1;
 if(s[i]==','&&i>0&&end<s.Length&&Char.IsDigit(s[i-1])&&Char.IsDigit(s[end])&&
 (s.IndexOf('%',end)>=0||s.IndexOf(" MiB",end,StringComparison.Ordinal)>=0||s.IndexOf(" uur",end,StringComparison.Ordinal)>=0||s.IndexOf(" dB",end,StringComparison.Ordinal)>=0))found=".";
 else{
 string[] choices;
 if(i>0&&Char.IsLetterOrDigit(s[i-1])&&Char.IsLetterOrDigit(s[i]))continue;
 if(!Lexicon.phrases.TryGetValue(s[i],out choices))continue;
 foreach(var k in choices){
 end=i+k.Length;
 if(end>s.Length||string.CompareOrdinal(s,i,k,0,k.Length)!=0)continue;
 if(end<s.Length&&Char.IsLetterOrDigit(k[k.Length-1])&&Char.IsLetterOrDigit(s[end]))continue;
 found=Lexicon.en[k];break;
 }}
 if(found==null)continue;
 if(result==null)result=new StringBuilder(s.Length+10);
 result.Append(s,copied,i-copied).Append(found);copied=end;i=end-1;
 }
 return result==null?s:result.Append(s,copied,s.Length-copied).ToString();
 }
 sealed class UiLabel:Label{
 string source="";
 public override string Text{get{return base.Text;}set{source=value??"";base.Text=T(source);}}
 public void Relabel(){base.Text=T(source);}
 }
 static string WidgetNames(string fields,bool en){
 return string.Join(",",fields.Split(',').Select(v=>{
 switch(v.Trim().ToLowerInvariant()){
 case "accu":case "battery":return en?"Battery":"Accu";
 case "reserve":case "spare":return en?"Spare":"Reserve";
 case "tijd":case "time":return en?"Time":"Tijd";
 case "mic":return "Mic";case "bt":return "BT";case "volume":return "Volume";
 default:return v.Trim();
 }}));
 }
 static void LocalMenu(ContextMenuStrip menu){
 if(menu==null||menu.IsDisposed)return;
 foreach(ToolStripItem item in menu.Items){if(item.Tag==null)item.Tag=item.Text;item.Text=T((string)item.Tag);}
 }
 void ShowLocalizedTip(int ms,string title,string text,ToolTipIcon icon){tray.ShowBalloonTip(ms,T(title),T(text),icon);}
 Soft languageSwitch;
 void SetLanguage(bool en){
 try{StoreLines(LanguageFile(prefs),new[]{en?"en":"nl"});}
 catch(Exception){Notice("Taalkeuze niet opgeslagen.");return;}
 english=en;
 if(tray!=null&&!watchClosed){LocalMenu(tray.ContextMenuStrip);UpdateTray();}
 if(studio!=null&&!studio.IsDisposed){
 if(languageSwitch!=null)languageSwitch.Text=en?"Nederlands":"English";
 foreach(var l in content.Controls.OfType<UiLabel>())l.Relabel();
 foreach(var field in content.Controls.OfType<TextBox>())if((string)field.Tag=="widgets")field.Text=WidgetNames(field.Text,en);
 studio.Invalidate(true);
 }
 if(mini!=null&&!mini.IsDisposed)mini.Invalidate(true);
 skin.Invalidate();if(!watchClosed)f.Invalidate(true);
 }
}
