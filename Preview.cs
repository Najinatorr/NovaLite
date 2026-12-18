using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
partial class Nova {
 sealed partial class Glass {
 public void Shot(string file){
 using(var b=new Bitmap(W,H)){
 Size=new Size(W,H);z=1;
 using(var g=Graphics.FromImage(b))OnPaint(new PaintEventArgs(g,ClientRectangle));b.Save(file+".png");}
 }
 public void Scenes(){
 using(var b=new Bitmap(Width,Height)){using(var p=Graphics.FromImage(b))OnPaint(new PaintEventArgs(p,ClientRectangle));b.Save("NovaLite-1.1.0.png");phone=true;n.btStart="00-00-04-01";n.btSample="00-00-04-04";n.btRadio=RadioState.Playing;using(var p=Graphics.FromImage(b))OnPaint(new PaintEventArgs(p,ClientRectangle));b.Save("Bluetooth-1.1.0.png");prefsPage=true;using(var p=Graphics.FromImage(b))OnPaint(new PaintEventArgs(p,ClientRectangle));b.Save("Settings.png");prefsPage=false;}
 n.hudPin=true;ToggleHud();win.ClientSize=new Size(360,360);Size=win.ClientSize;
 for(int page=0;page<6;page++){
 hudPage=page;prefsPage=page==4;popup=page==5?4:-1;
 if(page==5)hudPage=1;
 using(var b=new Bitmap(Width,Height)){using(var p=Graphics.FromImage(b))OnPaint(new PaintEventArgs(p,ClientRectangle));b.Save("Hud"+page+".png");}
 }
 }
 }
 public static void Preview(){
 Glass.Dpi();Application.EnableVisualStyles();english=Environment.GetEnvironmentVariable("NOVA_PREVIEW")=="en";
 var ui=new Nova();ui.f.ClientSize=new Size(1160,760);
 ui.state.Text="Accu headset   100%       Reserve   62,5%       Fysieke mic   gedempt";
 ui.Render(new[]{2,8,3,10,10,0,4,26,25,22,18,16,19,23,26,24,21});
 ui.activity.Text="Automatisch toepassen aan";ui.activity.ForeColor=ui.mint;
 var vals=new[]{.86f,.78f,.62f,.72f,.31f,.86f,.54f};int i=0;
 foreach(string s in new[]{"Nova / alle apps","Windows-microfoon","Discord (2)","firefox / 10522","steam / 20544","FiveM / 7612","Spotify / 3320"}){
 var a=Fake(s,vals[i]);ui.Row(a);if(i==0)ui.group=a;else if(i==1)ui.micro=a;else ui.apps.Add(a);
 if(i==2)a.label.ForeColor=ui.mint;i++;}
 ui.headsetMuted=false;ui.state.Text=ui.state.Text.Replace("gedempt","aan");ui.extra=true;ui.skin.Scenes();
 }
}
class Preview{[STAThread]static void Main(){Nova.Preview();}}


