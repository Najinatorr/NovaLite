using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
partial class Nova {
 sealed partial class Glass {
 const int HW=360,HH=360;
 bool hud,dragHud;
 Point hudGrab;
 Rectangle fullBounds;
 int hudPage;
 static Rectangle FitHud(Rectangle r,Rectangle area,int gap){
 int x=Math.Max(area.Left+gap,Math.Min(r.X,area.Right-r.Width-gap));
 int y=Math.Max(area.Top+gap,Math.Min(r.Y,area.Bottom-r.Height-gap));
 if(x-area.Left<gap*2)x=area.Left+gap;
 if(area.Right-x-r.Width<gap*2)x=area.Right-gap-r.Width;
 if(y-area.Top<gap*2)y=area.Top+gap;
 if(area.Bottom-y-r.Height<gap*2)y=area.Bottom-gap-r.Height;
 return new Rectangle(x,y,r.Width,r.Height);
 }
 void MoveHud(Point cursor){win.Location=new Point(cursor.X-hudGrab.X,cursor.Y-hudGrab.Y);}
 void EndHudDrag(){
 dragHud=false;
 if(!hud||win.IsDisposed||win.WindowState!=FormWindowState.Normal)return;
 win.Bounds=FitHud(win.Bounds,Screen.FromRectangle(win.Bounds).WorkingArea,(int)Math.Round(10*z));
 n.hudPosition=win.Location;n.SavePrefs();
 }
 public void ToggleHud(){
 if(dragHud)EndHudDrag();
 held=null;Capture=false;popup=-1;focus=hover="";journal=prefsPage=false;
 hits.Clear();tips.SetToolTip(this,"");Cursor=Cursors.Default;
 if(!hud){
 fullBounds=win.Bounds;
 var area=Screen.FromControl(win).WorkingArea;
 if(n.hudPosition.HasValue){
 var pt=n.hudPosition.Value;
 var screen=Screen.AllScreens.FirstOrDefault(t=>t.WorkingArea.Contains(pt));
 if(screen!=null)area=screen.WorkingArea;
 }
 float scale;
 using(var dc=win.CreateGraphics())scale=Math.Min(dc.DpiX/96f,Math.Min((area.Width-24f)/HW,(area.Height-24f)/HH));
 scale=Math.Min(scale*n.Num("size",100)/100f,Math.Min((area.Width-24f)/HW,(area.Height-24f)/HH));
 int d=(int)Math.Round(HW*scale),gap=(int)Math.Round(10*scale);
 var loc=n.hudPosition??new Point(area.Right-d-gap,area.Top+gap);
 if(!area.Contains(loc))loc=new Point(area.Right-d-gap,area.Top+gap);
 hud=true;SpinState();CleanFrames();
 win.Bounds=FitHud(new Rectangle(loc,new Size(d,d)),area,gap);
 win.TopMost=n.hudPin;if(n.extra)win.Opacity=n.Num("opacity",100)/100.0;
 }else{
 hud=false;if(n.extra)win.Opacity=1;
 if(!Screen.AllScreens.Any(s=>s.WorkingArea.IntersectsWith(new Rectangle(fullBounds.Location,new Size(fullBounds.Width,35))))){
 var work=Screen.FromControl(win).WorkingArea;
 fullBounds.Location=work.Location;
 if(large)fullBounds=work;
 }
 win.Bounds=fullBounds;win.TopMost=n.keepTop;
 }
 SpinState();Invalidate();
 }
 void HudBackground(){
 g.Clear(C(0x0e142b));Glow(12,5,338,303,C(0x464eaa,146));
 Glow(359,39,212,190,C(0x703bbb,120));Glow(298,365,286,180,C(0x156c84,106));
 Box(.6f,.6f,HW-1.4f,HH-1.4f,17,clear,A(white,68));
 Box(9,43,342,32,10,C(0x090d20,94),edge);
 Fade(9,114,342,237,13,C(0x8292c3,36),C(0x717da5,16),55);
 Box(9,114,342,237,13,C(0x10162e,85),edge);
 using(var icon=LogoBitmap())g.DrawImage(icon,13,9,24,24);
 }
 void DrawHud(){
 TextAt("Nova Lite",44,10,78,15,white,true);
 TextAt("HUD",122,10,40,12,cyan,true);
 IconButton("mini","down",174,21,"Mini-HUD",n.ShowMini);
 var pc=n.hudPin?cyan:sub;
 Box(198,6,31,30,9,A(pc,n.hudPin?30:hover=="hPin"?20:0),clear);
 var saved=g.Save();g.TranslateTransform(214,21);g.RotateTransform(35);
 Line(pc,1.55f,-5,-7,5,-7);Line(pc,1.55f,-3,-7,-3,-1,-6,3,6,3,3,-1,3,-7);Line(pc,1.55f,0,3,0,9);g.Restore(saved);
 Hot("hPin",198,5,31,32,n.hudPin?"HUD losmaken":"HUD op de voorgrond houden",()=>{n.hudPin=!n.hudPin;win.TopMost=n.hudPin;if(n.extra)win.Opacity=n.Num("opacity",100)/100.0;n.SavePrefs();});
 IconButton("hPrefs","settings",252,21,"Algemene instellingen",()=>{prefsPage=!prefsPage;journal=false;});
 IconButton("min","min",293,21,"Naar systeemvak",()=>win.WindowState=FormWindowState.Minimized);
 IconButton("hFull","max",333,21,"Terug naar groot venster (Ctrl + H)",ToggleHud);
 var fields=n.state.Text.Split(new[]{"   "},StringSplitOptions.RemoveEmptyEntries);
 if(!n.linkLost&&fields.Length>=4){
 for(int i=0;i<2;i++){
 int x=i==0?31:105;Color c=i==0?cyan:violet;
 string value=fields[1+2*i].Trim();int pct;
 IconAt("battery",x,59,c,.91f);
 if(int.TryParse(value.TrimEnd('%'),out pct)&&pct>0)Box(x-7,56.5f,12*pct/100f,5,1,c,clear);
 TextAt((i==0?"":"Reserve ")+value,x+13,48,i==0?47:95,12,white,true);
 }}else{
 TextAt(n.busy?"Verbinden...":"USB opnieuw verbinden",21,48,180,13,pink,true);
 if(n.refresh.Enabled)Hot("retry",15,44,178,30,n.note.Text,n.StartRead);
 }
 var mc=n.ReallyMuted?pink:n.MicLabel=="Mic aan"?green:sub;
 IconAt(n.ReallyMuted?"micOff":"mic",222,59,mc,.8f);
 TextAt(n.MicLabel,233,48,114,12,mc,true);
 Hot("hMic",209,44,138,30,"Windows-microfoon aan of uit",n.ToggleMic);
 string[] pages={"Mixer","Headset","EQ","Bluetooth"};
 int[] xPos={10,89,181,237,350};
 for(int j=0;j<4;j++){
 int k=j,x=xPos[j],w=xPos[j+1]-x-2;string id="page"+j;
 bool on=hudPage==j&&!prefsPage&&!journal;
 Box(x,81,w,27,9,A(blue,on?59:hover==id?29:0),on?A(blue,106):clear);
 TextAt(pages[j],x+(j==3?6:0),83,w,13,on?white:sub,true,1);
 if(j==3)Dot(x+16,95,3.3f,n.LiveBT==RadioState.Playing?cyan:n.LiveBT==RadioState.Connected?green:dim);
 Hot(id,x,81,w,27,j==3?"Bluetooth / "+n.BtLabel:pages[j],()=>{hudPage=k;prefsPage=journal=false;});
 }
 if(journal)HudHistory();
 else if(prefsPage)HudPrefs();
 else if(hudPage==0)HudMixer();
 else if(hudPage==1){for(int i=0;i<6;i++)FieldDraw(i);HudFeedback();}
 else if(hudPage==2){HudEqualizer();HudFeedback();}
 else HudPhone();
 if(popup>=0)Options();
 }
 void HudRow(Channel ch,int y,int index){
 if(ch==null||ch.bar==null){TextAt(index==-2?"Geen Nova-uitvoer":"Geen microfoon",23,y-11,265,13,dim);return;}
 bool off=ch.button.Text=="Gedempt";int val=ch.bar.Value;
 string title=index==-2?"Alle apps":index==-1?"Mic Windows":ch.name;
 int cut=title.IndexOf(" / ");if(cut>0)title=title.Substring(0,cut);
 if(title.Length>0)title=char.ToUpper(title[0])+title.Substring(1);
 string id="vol"+index,mute="mute"+index;
 Color a=off?pink:index==-2?cyan:index==-1?violet:title.StartsWith("Firefox")?C(0xffad81):title.StartsWith("FiveM")?C(0xff906e):blue;
 Box(17,y-13,27,26,8,A(a,hover==mute?64:24),A(a,38));
 if(off||index<0||ch.art==null||hover==mute)IconAt(off?(index==-1?"micOff":"muted"):index==-1?"mic":index==-2?"head":"speaker",30.5f,y,a,.79f);
 else g.DrawImage(ch.art,22,y-9,18,18);
 if(ch.label.ForeColor.ToArgb()==n.mint.ToArgb()&&!off)Dot(43,y+10,3,green);
 TextAt(title,49,y-11,93,12.5f,off?dim:white,true);
 Hot(mute,16,y-14,126,28,(off?"Demping opheffen / ":"Dempen / ")+title,()=>n.Mute(ch));
 float end=150+val*1.43f;
 Box(150,y-2.5f,143,5,2.5f,C(0x060919,183),clear);
 Fade(150,y-2.5f,end-150,5,2.5f,A(a,off?74:255),A(index==-2?blue:violet,off?64:235));
 Dot(end,y,hover==id?9:7,A(a,46));Dot(end,y,hover==id?5.5f:4.5f,off?dim:white);
 TextAt(off?"Uit":val+"%",299,y-11,44,12,off?pink:sub,true,2);
 if(ch.bar.Enabled)Hot(id,144,y-14,156,28,title+" / volume",null,(x,my)=>n.Volume(ch,(int)Math.Round((x-150)/1.43)),d=>n.Volume(ch,ch.bar.Value+d));
 }
 void HudMixer(){
 HudRow(n.group,134,-2);HudRow(n.micro,166,-1);
 Line(edge,1,19,183,341,183);
 offset=Math.Max(0,Math.Min(offset,n.apps.Count-4));
 for(int i=0;i<4&&offset+i<n.apps.Count;i++)HudRow(n.apps[offset+i],201+32*i,offset+i);
 if(n.apps.Count==0)TextAt("Speel geluid af via de Nova om hier apps te zien.",35,200,290,13,sub,false,1,81);
 Line(edge,1,19,314,341,314);
 bool warn=n.feedback.ForeColor==Color.Orange;
 string summary=n.apps.Count>4?(offset+1)+" – "+(offset+4)+" van "+n.apps.Count+" apps":n.apps.Count+" apps";
 if(!n.extra||warn)TextAt(warn?n.feedback.Text:summary,19,321,199,12,warn?pink:sub,true);
 else{
 TextAt("Game",16,321,42,12,sub,true);TextAt("Chat",178,321,39,12,sub,true);
 Fade(60,330,112,4,2,cyan,violet);Dot(116,332,3,sub);Dot(60+n.balancePoint*.56f,332,5,white);
 Hot("chat",53,317,125,30,summary+" / ChatMix",null,(x,y)=>{int v=Math.Min(200,Math.Max(0,(int)Math.Round((x-60)/.56)));n.ChatMix(Math.Abs(v-100)<5?100:v);},d=>n.ChatMix(Math.Max(0,Math.Min(200,n.balancePoint+d))));
 }
 if(warn)Hot("hWarn",18,317,195,30,n.feedback.Text,()=>{});
 IconButton("prev","up",238,332,"Omhoog",()=>Scroll(-1),offset>0);
 IconButton("next","down",281,332,"Omlaag",()=>Scroll(1),offset+4<n.apps.Count);
 IconButton("mix","sync",325,332,"Mixer vernieuwen",n.Mix);
 }
 void HudFeedback(){
 bool warn=n.note.ForeColor==Color.Orange;
 TextAt(warn?n.note.Text:n.activity.Text,17,318,242,12,warn?pink:green,true);
 Hot("details",17,318,242,26,n.note.Text,()=>{journal=true;histOff=0;});
 IconButton("hlog","time",281,331,"Wijzigingen",()=>{journal=true;histOff=0;});
 IconButton("read","sync",325,331,"USB opnieuw uitlezen",n.StartRead,n.refresh.Enabled);
 }
 void HudEqualizer(){
 FieldDraw(6);TextAt("Equalizer",21,124,113,15,white,true);
 bool edit=n.bands[0].Enabled;
 TextAt(edit?"Sleep of scroll per band  /  ±10 dB":"Kies Eigen curve om de banden te wijzigen.",18,155,323,12,sub);
 for(int i=0;i<10;i++){
 int k=i;float x=36+i*32;
 decimal v=n.bands[i].Value;float y=225-4*(float)v;
 var color=edit?Blend(cyan,violet,i/9f):dim;
 string id="eq"+i;
 Box(x-2,184,4,82,2,C(0x080d20,180),clear);
 if(y!=225)Box(x-2,Math.Min(225,y),4,Math.Abs(y-225),2,color,clear);
 Dot(x,y,hover==id?10:8,A(color,55));Dot(x,y,5,color);Dot(x,y,2,C(0x15213c));
 TextAt(names[i],x-16,271,32,12,white,true,1);
 TextAt(v.ToString("0.#",System.Globalization.CultureInfo.GetCultureInfo(english?"en-US":"nl-NL")),x-20,290,40,12,color,true,1);
 if(edit)Hot(id,x-15,178,30,94,names[k]+" Hz",null,(mx,my)=>n.bands[k].Value=Math.Max(-10m,Math.Min(10m,Math.Round((decimal)((225-my)/2f))/2m)),d=>n.bands[k].Value=Math.Max(-10m,Math.Min(10m,n.bands[k].Value+d*.5m)));
 }}
 void HudPhone(){
 TextAt("Bluetooth",18,121,119,15,white,true);TextAt(n.BtLabel,149,121,190,14,cyan,true,2);
 bool active=n.lowered.Count>0;
 TextAt("Resterend pc-volume  /  Discord blijft gelijk",17,150,324,13,sub);
 for(int i=0;i<3;i++){int level=25*(1+i);MenuButton("mix"+(i+1),level+"%",18+i*110,178,103,n.strength==level,()=>{n.strength=level;n.SavePrefs();},!active);}
 MenuButton("autoPhone",n.autoPhone?"Automatisch aan":"Automatisch uit",18,222,155,n.autoPhone,n.ToggleAutomatic);
 MenuButton("duck",active?"Volume herstellen":"Pc zachter zetten",181,222,160,true,n.ManualMix);
 TextAt(n.AwaitingRadio?"Bluetooth onzeker. Pauzeer en hervat de muziek.":n.mixReport==""?"Automatisch volgt de Bluetooth-audio.":n.mixReport,18,259,323,12,sub,false,0,40);
 TextAt("Nu   "+(n.btSample??"–"),18,299,159,12,white);
 if(n.btStart!=null)TextAt("Eerst   "+n.btStart,18,319,165,12,dim);
 MenuButton("measure",n.btStart==null?"Waarde vastleggen":"Meting wissen",181,304,160,false,()=>n.btStart=n.btStart==null?n.btSample:null,n.btSample!=null||n.btStart!=null);
 }
 void HudPref(int y,string id,string title,bool on,Action act){
 TextAt(title,20,y-11,265,13,white,true);
 Box(298,y-10,38,20,10,on?A(cyan,175):C(0x42496b),hover==id?white:edge);
 Dot(on?326:308,y,7,white);
 Hot(id,18,y-16,322,32,title,()=>{n.prefError="";act();n.SavePrefs();});
 }
 void HudPrefs(){
 HudPref(136,"pin","Groot venster op voorgrond",n.keepTop,()=>n.keepTop=!n.keepTop);
 HudPref(171,"spinPref","3D-model in groot venster",!paused,()=>SetSpin(!paused));
 HudPref(206,"alert","Accuwaarschuwing",n.warnLow,()=>n.warnLow=!n.warnLow);
 HudPref(241,"hot","Microfoon via Ctrl + Alt + M",n.shortcutEnabled,()=>{n.shortcutEnabled=!n.shortcutEnabled;n.SetShortcut();});
 TextAt(n.prefError==""?"De punaise bovenin geldt alleen voor de HUD.":n.prefError,19,257,320,12,n.prefError==""?sub:pink,false,0,43);
 MenuButton("hlog","Wijzigingen",18,304,155,false,()=>{prefsPage=false;journal=true;histOff=0;});
 MenuButton("studio","Studio",181,304,160,true,n.OpenStudio);
 }
 void HudHistory(){
 TextAt("Wijzigingen",19,120,190,14,white,true);
 IconButton("back","close",326,134,"Terug",()=>journal=false);
 for(int i=0;i<4&&i+histOff<n.history.Count;i++){
 string msg=n.history[i+histOff];int y=151+40*i;
 Line(edge,1,18,y,339,y);TextAt(msg,17,y,325,12,sub,false,0,40);
 Hot("msg"+i,17,y,325,40,msg,()=>{});
 }
 TextAt(n.history.Count+" vermeldingen",19,320,184,12,dim);
 IconButton("newer","up",281,331,"Nieuwer",()=>Scroll(-1),histOff>0);
 IconButton("older","down",325,331,"Ouder",()=>Scroll(1),histOff+4<n.history.Count);
 }
 }
}


