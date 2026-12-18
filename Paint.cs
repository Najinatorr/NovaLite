using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
partial class Nova {
 sealed partial class Glass {
 Graphics g;
 static Color C(int rgb,int alpha=255){return Color.FromArgb(alpha,(rgb>>16)&255,(rgb>>8)&255,rgb&255);}
 static Color A(Color c,int a){return Color.FromArgb(a,c);}
 static Color white=C(0xf4f6ff),sub=C(0xb9c2de),dim=C(0x929dbf),cyan=C(0x68e4ed),blue=C(0x8eabff),violet=C(0xb098ff),green=C(0x68ebc1),pink=C(0xff95b8),edge=C(0xe4eeff,32),clear=Color.Transparent;
 readonly Dictionary<float,Font> fonts=new Dictionary<float,Font>();
 static GraphicsPath Round(float x,float y,float w,float h,float r){
 var path=new GraphicsPath();float d=Math.Min(Math.Min(w,h),r*2);
 path.AddArc(x,y,d,d,180,90);path.AddArc(x+w-d,y,d,d,270,90);path.AddArc(x+w-d,y+h-d,d,d,0,90);path.AddArc(x,y+h-d,d,d,90,90);path.CloseFigure();return path;
 }
 void Box(float x,float y,float w,float h,float r,Color fill,Color border){
 using(var path=Round(x,y,w,h,r)){
 if(fill.A>0)using(var b=new SolidBrush(fill))g.FillPath(b,path);
 if(border.A>0)using(var p=new Pen(border,1))g.DrawPath(p,path);
 }}
 void Fade(float x,float y,float w,float h,float r,Color a,Color b,float angle=0){
 if(w<.1f||h<.1f)return;
 using(var path=Round(x,y,w,h,r))using(var bsh=new LinearGradientBrush(new RectangleF(x,y,w,h),a,b,angle))g.FillPath(bsh,path);
 }
 void TextAt(string text,float x,float y,float w,float size,Color c,bool bold=false,int align=0,float height=22){
  var savedFont=g.Save();
 float fx=sx/z,fy=sy/z;
 g.ScaleTransform(1/fx,1/fy);x*=fx;y*=fy;w*=fx;height*=fy;
 size=Math.Max(size<=13?11.5f:12f,size*textScale);
 var k=bold?-size:size;
 if(!fonts.ContainsKey(k))fonts[k]=new Font(bold?"Segoe UI Semibold":"Segoe UI",size,FontStyle.Regular,GraphicsUnit.Pixel);
 using(var fmt=new StringFormat{Alignment=(StringAlignment)align,LineAlignment=StringAlignment.Center,Trimming=StringTrimming.EllipsisCharacter,FormatFlags=height<32||size>22?StringFormatFlags.NoWrap:0})
 using(var brush=new SolidBrush(c))g.DrawString(T(text),fonts[k],brush,new RectangleF(x,y,w,height),fmt);g.Restore(savedFont);
 }
 void Line(Color c,float width,params float[] xy){
 using(var pen=new Pen(c,width){StartCap=LineCap.Round,EndCap=LineCap.Round,LineJoin=LineJoin.Round}){
 for(int i=2;i<xy.Length;i+=2)g.DrawLine(pen,xy[i-2],xy[i-1],xy[i],xy[i+1]);}
 }
 void Dot(float x,float y,float r,Color c){using(var b=new SolidBrush(c))g.FillEllipse(b,x-r*z/sx,y-r*z/sy,2*r*z/sx,2*r*z/sy);}
 void Glow(float x,float y,float w,float h,Color c){
 using(var p=new GraphicsPath()){p.AddEllipse(x-w,y-h,2*w,2*h);
 using(var b=new PathGradientBrush(p)){b.CenterColor=c;b.SurroundColors=new[]{A(c,0)};b.FocusScales=new PointF(.04f,.04f);g.FillPath(b,p);}}
 }
 void Card(int x,int y,int w,int h){
 for(int i=1;i<=8;i++)Box(x-i*.5f,y+i,w+i,h,22,C(0x000010,5),clear);
 Fade(x,y,w,h,22,C(0x9caee4,40),C(0x6e77b0,23),72);
 Box(x,y,w,h,22,C(0x10162e,75),edge);
 using(var p=Round(x,y,w,h,22))using(var br=new LinearGradientBrush(new Rectangle(x,y,w,h),C(0xffffff,55),clear,65))using(var pen=new Pen(br,1))g.DrawPath(pen,p);
 }
 static Bitmap LogoBitmap(){return (Bitmap)brand.Value.Clone();}
 void Backdrop(){
 g.Clear(C(0x0b1021));Glow(90,-45,670,530,C(0x353c8c,182));Glow(1100,110,550,619,C(0x602fa0,137));
 Glow(760,776,640,460,C(0x146689,125));Glow(-40,730,490,450,C(0x613a9c,136));
 Card(24,76,712,149);Card(24,241,712,196);Card(24,453,712,248);Card(752,76,384,625);
 var save=g.Save();using(var mask=Round(24,76,712,149,22))g.SetClip(mask);
 Glow(610,147,320,190,C(0x6656e3,160));Glow(730,170,135,161,C(0x38cfe8,115));
 for(int line=0;line<54;line++){
 double t=line/53.0;var pts=new PointF[181];
 for(int j=0;j<=180;j++){
 double u=j/180.0;
 double h=151+Math.Sin(6.7*u+1.6*t-1.6)*Math.Sin(5.5*u-1.6*t)*43+Math.Sin(12*u+2.6*t)*19+36*(t-.5);
 pts[j]=new PointF(386+j*2.14f,(float)h);
 }
 using(var br=new LinearGradientBrush(new Point(372,0),new Point(792,0),clear,cyan)){
 br.InterpolationColors=new ColorBlend{Positions=new float[]{0,.14f,.38f,.69f,1},Colors=new[]{clear,C(0xa388ff,12),C(0xd195ff,79),C(0x939bff,51),C(0x72ffff,134)}};
 using(var pen=new Pen(br,line%6==0?1.15f:.65f))g.DrawLines(pen,pts);}
 }
 Glow(600,150,126,118,C(0x9ea9ff,158));
 Glow(602,213,74,10,C(0x0b102b,120));
 g.Restore(save);
 if(!large)Box(.6f,.6f,W-1.5f,H-1.5f,22,clear,C(0xe6eaff,58));
 using(var logoImage=LogoBitmap())g.DrawImage(logoImage,46-19*z/sx,38-19*z/sy,38*z/sx,38*z/sy);
 }
 void IconAt(string id,float x,float y,Color c,float scale=1){
 var s=g.Save();g.TranslateTransform(x,y);g.ScaleTransform(scale*z/sx,scale*z/sy);
 using(var pen=new Pen(c,1.65f){StartCap=LineCap.Round,EndCap=LineCap.Round,LineJoin=LineJoin.Round}){
 switch(id){
 case "close":Line(c,1.6f,-6,-6,6,6);Line(c,1.6f,-6,6,6,-6);break;
 case "min":Line(c,1.6f,-6,0,6,0);break;
 case "max":Box(-6,-6,12,12,2,clear,c);break;
 case "down":Line(c,1.7f,-4,-2,0,2,4,-2);break;
 case "up":Line(c,1.7f,-4,2,0,-2,4,2);break;
 case "check":Line(c,1.9f,-6,0,-2,4,6,-5);break;
 case "time":g.DrawArc(pen,-8,-8,16,16,205,302);Line(c,1.6f,-9,-8,-8,-3,-4,-4);Line(c,1.6f,0,-4,0,0,3,2);break;
 case "sync":g.DrawArc(pen,-7,-7,14,14,35,284);Line(c,1.7f,6,-9,6,-4,1,-4);break;
 case "head":g.DrawArc(pen,-8,-8,16,16,180,180);Box(-9,-1,5,9,2,clear,c);Box(4,-1,5,9,2,clear,c);break;
 case "mic":case "micOff":Box(-3.4f,-10,6.8f,12,3,clear,c);g.DrawArc(pen,-7,-8,14,14,0,180);Line(c,1.5f,0,6,0,9);if(id=="micOff")Line(c,2,-9,-9,9,9);break;
 case "speaker":case "muted":Line(c,1.6f,-9,-3,-5,-3,0,-8,0,8,-5,3,-9,3,-9,-3);
 if(id=="speaker"){g.DrawArc(pen,-3,-5,8,10,-48,96);g.DrawArc(pen,-7,-9,16,18,-44,88);}
 else{Line(c,1.6f,4,-3,10,3);Line(c,1.6f,4,3,10,-3);}break;
 case "eq":for(int i=-1;i<=1;i++){float a=i*6;float b=i==0?4:-3;Line(c,1.6f,a,-8,a,8);Dot(a,b,2.4f,c);}break;
 case "settings":for(int i=-1;i<=1;i++){float a=i*6;float b=i==0?4:-3;Line(c,1.6f,-8,a,8,a);Dot(b,a,2.5f,c);}break;
 case "battery":Box(-10,-5,18,10,2,clear,c);Line(c,2,10,-1,10,1);break;
 case "bars":for(int i=-2;i<3;i++){float a=i*4;float b=i==0?9:i==-1?4:i==1?6:2;Line(c,2,a,-b,a,b);}break;
 }}
 g.Restore(s);
 }
 void IconButton(string id,string icon,int x,int y,string hint,Action act,bool enabled=true){
 bool on=hover==id;Box(x-17,y-17,34,34,10,on&&enabled?(id=="close"?C(0xbb405e):C(0xffffff,28)):clear,clear);
 IconAt(icon,x,y,enabled?(on?white:sub):dim);
 if(enabled)Hot(id,x-17,y-17,34,34,hint,act);
 }
 void Header(){
 TextAt("Nova Lite",73,21,122,23,white,true,0,31);
 TextAt("v1.1.0",73+106*textScale*z/sx,28,49,12,sub,true);
 Box(215,20,61,36,10,A(cyan,hover=="hud"?48:19),A(cyan,80));
 TextAt("HUD",215,27,61,14,cyan,true,1);
 Hot("hud",215,20,61,36,"Compacte HUD (Ctrl + H)",ToggleHud);
 Box(834,19,145,37,12,hover=="log"?A(white,31):A(white,10),edge);
 IconAt("time",856,38,sub);TextAt("Wijzigingen",874,26,101,14,white,true);
 Hot("log",834,19,145,37,"Recente wijzigingen",()=>{journal=true;histOff=0;SpinState();});
 Line(edge,1,996,25,996,51);
 IconButton("min","min",1024,38,"Minimaliseren naar systeemvak",()=>win.WindowState=FormWindowState.Minimized);
 IconButton("max","max",1069,38,large?"Herstellen":"Vergroten",Zoom);
 IconButton("close","close",1114,38,"Afsluiten",()=>win.Close());
 }
 void DeviceInfo(){
 Model();
 bool show=hover=="spin"||focus=="spin"||paused;
 if(show){
 Dot(710,101,12,C(0x0c1539,165));
 if(paused){Line(white,1.5f,707,96,714,101,707,106,707,96);}
 else{Line(white,2,708,97,708,105);Line(white,2,712,97,712,105);}
 }
 Hot("spin",502,80,221,141,paused?"Draaien hervatten":"Draaien pauzeren",()=>{SetSpin(!paused);});
 bool ok=n.headsetMuted.HasValue&&!n.linkLost;var color=ok?green:pink;
 Dot(54,105,8,A(color,25));Dot(54,105,4,color);
 TextAt(ok?(n.original==null?"USB   /   ALLEEN STATUS":"VERBONDEN   /   USB"):n.busy?"VERBINDEN...":"GEEN VERBINDING",67,94,260,12,color,true);
 TextAt("Arctis Nova Pro Wireless",46,122,421,30,white,true,0,42);
 string[] fields=n.state.Text.Split(new[]{"   "},StringSplitOptions.RemoveEmptyEntries);
 for(int i=0;i<2;i++){
 float x=i==0?59:209;string value=ok&&fields.Length>=4?fields[1+2*i].Trim():"–";int pct;
 IconAt("battery",x,190,i==0?cyan:violet);
 if(int.TryParse(value.TrimEnd('%'),out pct)&&pct>0)Box(x-8,187,14*pct/100f,6,1,i==0?cyan:violet,clear);
 TextAt((i==0?"Headset  ":"Reserve  ")+value,x+17,179,128,14,white,true);
 }
 bool muted=n.headsetMuted==true||n.WindowsMuted==true;Color mc=muted?pink:n.MicLabel=="Mic aan"?green:sub;IconAt(muted?"micOff":"mic",354,190,mc,.9f);
 TextAt(ok?(muted?"Mic gedempt":n.MicLabel):"Mic  –",369,179,124,14,white,true);
 }
 void Heading(string icon,string title,float x,float y,Color color){
 IconAt(icon,x+10,y+13,color,1.05f);TextAt(title,x+31,y-2,250,20,white,true,0,29);
 }
 RectangleF Field(int i){
 if(hud)return i==6?new RectangleF(145,119,197,32):new RectangleF(17+(i%2)*168,144+(i/2)*68,158,32);
 return i==6?new RectangleF(517,470,195,37):new RectangleF(48+(i%3)*227,310+(i/3)*69,210,35);}
 void FieldDraw(int i){
 var b=n.boxes[i];var r=Field(i);bool active=b.Enabled;string id="field"+i;
 if(i<6)TextAt(labels[i],r.X,r.Y-24,r.Width,13,active?sub:dim,true);
 Box(r.X,r.Y,r.Width,r.Height,10,active?(hover==id||popup==i?C(0x62699e,120):C(0x0b1128,109)):C(0x080f22,60),popup==i?blue:hover==id?A(blue,130):edge);
 string v=b.SelectedIndex<0?"–":b.Items[b.SelectedIndex].ToString();
 TextAt(v,r.X+13,r.Y+6,r.Width-40,15,active?white:dim,true);
 IconAt("down",r.Right-18,r.Y+r.Height/2,active?sub:dim);
 if(active)Hot(id,r.X,r.Y,r.Width,r.Height,labels[i],()=>{popup=i;choice=Math.Max(0,b.SelectedIndex);hover="";},null,d=>b.SelectedIndex=Math.Max(0,Math.Min(b.Items.Count-1,b.SelectedIndex+d)));
 }
 void Settings(){
 Heading("settings","Headset",48,257,blue);
 IconButton("read","sync",697,270,"Headset opnieuw uitlezen",n.StartRead,n.refresh.Enabled);
 for(int i=0;i<6;i++)FieldDraw(i);
 }
 void Equalizer(){
 Heading("eq","Equalizer",48,474,violet);FieldDraw(6);
 bool edit=n.bands[0].Enabled;
 TextAt(edit?"Sleep een punt om de band aan te passen.":"Kies Eigen curve om de banden te wijzigen.",47,509,462,13,sub);
 TextAt("dB",657,509,52,13,dim,true,2);
 for(int j=0;j<3;j++){
 int y=552+44*j;TextAt(new[]{"+10","0","−10"}[j],42,y-11,28,12,dim,true,2);
 Line(j==1?A(white,45):A(white,19),1,86,y,709,y);
 }
 if(edit){
 var pts=n.bands.Select((v,i)=>new PointF(111+i*63.5f,596-(float)v.Value*4.4f)).ToArray();
 using(var path=new GraphicsPath()){
 path.AddCurve(pts,.36f);
 using(var penBrush=new LinearGradientBrush(new Point(98,0),new Point(697,0),cyan,violet))
 using(var pen=new Pen(penBrush,2))g.DrawPath(pen,path);
 path.AddLine(pts[9],new PointF(pts[9].X,644));path.AddLine(pts[9].X,644,pts[0].X,644);path.CloseFigure();
 using(var fill=new LinearGradientBrush(new Point(0,539),new Point(0,645),C(0x8dbbff,73),C(0x7062ff,0)))g.FillPath(fill,path);
 }}
 for(int i=0;i<10;i++){
 int k=i;float x=111+63.5f*i;
 decimal value=n.bands[i].Value;float y=596-(float)value*4.4f;
 string id="eq"+i;bool over=hover==id||focus==id;
 Color color=edit?Blend(cyan,violet,i/9f):C(0x949fc9);
 Box(x-2.5f,550,5,92,2.5f,C(0x090d20,128),clear);
 if(Math.Abs(y-596)>1)Box(x-2.5f,Math.Min(y,596),5,Math.Abs(y-596),2.5f,color,clear);
 Dot(x,y,over?14:10,A(color,edit?38:22));Dot(x,y,over?7:6,color);Dot(x,y,2.6f,C(0x1e2341));
 TextAt(names[i],x-27,649,54,13,white,true,1);
 TextAt(value.ToString("+0.#;-0.#;0",System.Globalization.CultureInfo.GetCultureInfo(english?"en-US":"nl-NL")),x-28,669,56,12,color,true,1);
 if(edit)Hot(id,x-23,541,46,109,names[k]+" Hz",null,(mx,my)=>n.bands[k].Value=Math.Max(-10m,Math.Min(10m,Math.Round((decimal)((596-my)/2.2f))/2m)),d=>n.bands[k].Value=Math.Max(-10m,Math.Min(10m,n.bands[k].Value+d*.5m)));
 }
 }
 static Color Blend(Color a,Color b,float t){return Color.FromArgb((int)(a.R+(b.R-a.R)*t),(int)(a.G+(b.G-a.G)*t),(int)(a.B+(b.B-a.B)*t));}
 void Options(){
 hits.Clear();int i=popup;var r=Field(i);var box=n.boxes[i];
 int count=box.Items.Count;float step=hud?26:30;float h=count*step+12;
 float y=hud?Math.Min(HH-h-9,Math.Max(9,r.Y-choice*step)):r.Bottom+6+h>H-8?r.Y-h-6:r.Bottom+6;
 if(hud)Box(0,0,HW,HH,17,C(0x040614,139),clear);
 Box(r.X-3,y+3,r.Width+6,h+5,14,C(0x040614,100),clear);
 Box(r.X,y,r.Width,h,12,C(0x252b49),C(0x67739e));
 for(int j=0;j<count;j++){
 int idx=j;float top=y+6+step*j;string id="opt"+j;
 if(hover==id||j==choice)Box(r.X+5,top,r.Width-10,step,7,A(blue,hover==id?60:34),clear);
 TextAt(box.Items[j].ToString(),r.X+10,top+step/2-11,r.Width-34,14,j==box.SelectedIndex?cyan:white,true);
 if(j==box.SelectedIndex)IconAt("check",r.Right-18,top+step/2,cyan);
 Hot(id,r.X+5,top,r.Width-10,step,"",()=>SelectOption(idx));
 }
 }
 void ChannelRow(Channel ch,int y,int index){
 if(ch==null||ch.bar==null){TextAt(index==-2?"Geen Nova-uitvoer":"Geen microfoon",782,y,265,14,dim);return;}
 bool main=index<0;bool off=ch.button.Text=="Gedempt";int val=ch.bar.Value;
 bool signal=ch.label.ForeColor.ToArgb()==green.ToArgb()||ch.label.ForeColor.ToArgb()==n.mint.ToArgb();
 string title=index==-2?"Alle apps":index==-1?"Windows-microfoon":ch.name;
 string id="vol"+index;string mute="mute"+index;
 string full=title;int cut=title.IndexOf(" / ");if(cut>0)title=title.Substring(0,cut);if(title.Length>0)title=char.ToUpper(title[0])+title.Substring(1);string key=title.ToLowerInvariant();
 Color a=index==-2?cyan:index==-1?violet:key.StartsWith("discord")?C(0x9ca5ff):key.StartsWith("firefox")?C(0xffad81):key.StartsWith("steam")?C(0x75b8ff):key.StartsWith("fivem")?C(0xff9166):blue;
 if(off)a=pink;
 Box(775,y+2,40,40,13,A(a,hover==mute?65:26),A(a,45));
 if(off||main||hover==mute)IconAt(off?(index==-1?"micOff":"muted"):index==-1?"mic":index==-2?"head":"speaker",795,y+22,a);
 else if(ch.art!=null)g.DrawImage(ch.art,795-12*z/sx,y+22-12*z/sy,24*z/sx,24*z/sy);else TextAt(title.Substring(0,1).ToUpperInvariant(),775,y+10,40,18,a,true,1,24);
 Hot(mute,775,y+1,40,43,index==-1?"Windows-microfoon aan of uit":off?"Demping opheffen":"Dempen",()=>n.Mute(ch));
 if(signal&&!off){Dot(812,y+39,6,C(0x1e2343));Dot(812,y+39,4,green);}
 if(index==-1&&n.headsetMuted==true)title="Headset gedempt";TextAt(title,829,y-3,208,15,index==-1&&n.headsetMuted==true?pink:off?dim:white,true);
 TextAt(off?"Uit":val+"%",1041,y-3,68,14,off?pink:sub,true,2);
 int start=831;float end=start+val*2.75f;float cy=y+33;
 Box(start,cy-3,275,6,3,C(0x080b1b,164),clear);
 Fade(start,cy-3,end-start,6,3,A(a,off?75:237),A(main?blue:violet,off?60:225));
 Dot(end,cy,hover==id?11:8,A(a,45));Dot(end,cy,hover==id?6.7f:5.7f,off?dim:white);
 if(ch.bar.Enabled)Hot(id,start-5,cy-12,285,26,full,null,(x,my)=>n.Volume(ch,(int)Math.Round((x-start)/2.75)),d=>n.Volume(ch,ch.bar.Value+d));
 }
 void Mixer(){
 Heading("bars",phone?"Pc-volume":"Volumemixer",776,98,cyan);
 IconButton("mix","sync",1099,111,"Mixer vernieuwen",n.Mix);
 ChannelRow(n.group,150,-2);ChannelRow(n.micro,217,-1);
 Line(edge,1,776,285,1111,285);
 TextAt("APPS",776,300,63,12,dim,true);
 TextAt(n.apps.Count.ToString(),820,300,26,12,sub,true);
 offset=Math.Max(0,Math.Min(offset,n.apps.Count-5));
 if(n.apps.Count>5){
 TextAt((offset+1)+" – "+(offset+5)+" / "+n.apps.Count,926,300,104,13,sub,true,2);
 IconButton("prev","up",1059,311,"Omhoog",()=>Scroll(-1),offset>0);
 IconButton("next","down",1099,311,"Omlaag",()=>Scroll(1),offset+5<n.apps.Count);
 }
 for(int i=0;i<5&&i+offset<n.apps.Count;i++)ChannelRow(n.apps[i+offset],339+i*65,i+offset);
 if(n.apps.Count==0)TextAt("Start een app en speel geluid af via de Nova.",785,356,312,15,sub,false,1,83);
 if(n.feedback.ForeColor==Color.Orange)TextAt(n.feedback.Text,774,649,340,12,C(0xffc293),false,0,46);
 else{Dot(783,671,3.7f,green);TextAt("Geluid actief",795,660,115,13,sub);TextAt("Klik op een icoon om te dempen",904,660,206,12,dim,false,2);}
 }
 void Footer(){
 bool warn=n.note.ForeColor==Color.Orange;
 var c=warn?C(0xffbe8a):green;
 Dot(39,730,11,A(c,24));if(warn)TextAt("!",29,719,20,14,c,true,1);else IconAt("check",39,730,c,.8f);
 TextAt(n.activity.Text,58,719,252,13,c,true);
 if(warn||n.history.Count>0&&n.history[0].Contains("Waarden bevestigd"))TextAt(n.note.Text,315,709,811,13,warn?c:sub,false,2,43);
 else TextAt(n.lowered.Count>0?"Telefoonmix actief   /   Herstel het volume via Bluetooth":phone?"De pc-mixer regelt alleen audio via de Nova op Windows.":"Wijzigingen worden op de headset opgeslagen.",424,719,708,13,n.lowered.Count>0?cyan:dim,false,2);
 }
 void Journal(){
 hits.Clear();Box(0,0,W,H,22,C(0x030615,178),clear);Box(203,112,754,536,23,C(0x1c2442),A(blue,82));
 Heading("time","Wijzigingen",232,137,blue);IconButton("back","close",922,150,"Terug",()=>{journal=false;SpinState();});
 TextAt("Deze sessie    /    gevraagd → teruggelezen",232,174,573,14,sub);
 if(n.history.Count==0)TextAt("Nog geen wijzigingen",230,225,484,15,sub);
 for(int i=0;i<7&&histOff+i<n.history.Count;i++){
 string msg=n.history[i+histOff].Replace("->","→");int y=210+i*54;
 Line(edge,1,232,y,930,y);TextAt(msg,234,y+2,690,14,msg.Contains("Afwijking")?C(0xffc093):white,false,0,50);
 }
 TextAt(n.history.Count+" vermeldingen",233,605,240,13,sub);
 IconButton("older","down",919,616,"Ouder",()=>Scroll(1),histOff+7<n.history.Count);
 IconButton("newer","up",872,616,"Nieuwer",()=>Scroll(-1),histOff>0);
 }
 }
}


