using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

partial class Nova {
 const string BatteryHint="De schatting leert van volledige stappen van 12,5% tijdens gebruik. Bluetooth-tijden gelden voor deze sessie.";
 const string RadioHint="De Bluetooth-status is na USB-herstel nog onzeker. Pauzeer en hervat je muziek op de telefoon om een nieuwe meting uit te lokken.";
 Label btHelp;
 static bool IsNovaName(string value){
 if(String.IsNullOrWhiteSpace(value))return false;
 return Regex.IsMatch(value.Trim(),@"^(?:[0-9]{1,3}\s*-\s*)?(?:SteelSeries\s+)?Arctis\s+Nova\s+Pro\s+Wireless$",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
 }
 static string InterfacePart(string path){
 var parts=path.Split('#');
 return parts.Length==4&&String.Equals(parts[0],@"\\?\HID",StringComparison.OrdinalIgnoreCase)?parts[1].ToUpperInvariant():"";
 }
 static string[] StationPaths(string[] all){
 return all.Where(p=>InterfacePart(p)=="VID_1038&PID_12E0&MI_04&COL01").Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
 }
 static string[] Paths(){return StationPaths(HidList());}
 static string UniqueStation(string[] paths){
 if(paths.Length==0)throw new IOException("Geen passend basisstation. Open Studio > Verbinding > Apparaatcontrole.");
 if(paths.Length!=1)throw new IOException("Meerdere basisstations. Sluit één Nova aan.");
 return paths[0];
 }
 static string ModelList(string[] all){
 var productIds=all.Select(p=>Regex.Match(InterfacePart(p),@"^VID_1038&PID_([0-9A-F]{4})(?:&|$)"))
 .Where(m=>m.Success).Select(m=>"1038:"+m.Groups[1].Value).Distinct().OrderBy(v=>v).Take(12).ToArray();
 return productIds.Length==0?"—":String.Join(", ",productIds);
 }
 string TestReport(string[] all){
 int count=StationPaths(all).Length;
 return "Nova Lite "+Release+"   ·   "+(Environment.Is64BitOperatingSystem?"Windows x64":"Windows x86")+
 "\r\nSteelSeries USB   "+ModelList(all)+
 "\r\nNova Pro Wireless   "+(count==0?"Geen bekende USB-interface":count>1?"Meerdere interfaces, bediening geblokkeerd":!linkLost&&original!=null?"Verbonden":"Gevonden, wacht op antwoord")+
 "\r\nWindows-uitvoer   "+(group!=null?"Gevonden":"Niet beschikbaar")+"     ·     Microfoon   "+(micro!=null?"Gevonden":"Niet beschikbaar")+
 "\r\nBluetooth   "+BtLabel+(AwaitingRadio?" (onbevestigd na USB-herstel)":"")+
 "\r\nBT-statusbytes   "+(btSample!=null&&Regex.IsMatch(btSample,@"^[A-F0-9]{2}(-[A-F0-9]{2}){3}$")?btSample.Substring(6):"—");
 }
 void DeviceReport(){
 string report;
 try{report=TestReport(HidList());}catch{report="Windows kon de USB-apparaten niet uitlezen. Probeer het opnieuw.";}
 if(Notice(report+"\r\n\r\nJe kunt dit rapport zelf delen. Het bevat alleen modelcodes en statusgegevens. Nova verstuurt het niet.","Apparaatcontrole","Kopiëren","Sluiten")==DialogResult.Yes)Clipboard.SetText(T(report));
 }
}
