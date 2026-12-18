using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using System.Reflection;
[assembly:AssemblyTitle("Nova Lite")]
[assembly:AssemblyProduct("Nova Lite")]
[assembly:AssemblyVersion("1.1.0.0")]
[assembly:AssemblyFileVersion("1.1.0.0")]
[assembly:AssemblyInformationalVersion("1.1.0")]
partial class Nova {
 sealed class Intro:Form {
 readonly Stopwatch clock=new Stopwatch();
 readonly Timer timer=new Timer{Interval=16};
 public Intro(){
 FormBorderStyle=FormBorderStyle.None;StartPosition=FormStartPosition.CenterScreen;
 ShowInTaskbar=false;DoubleBuffered=true;BackColor=Color.FromArgb(15,19,43);Text="Nova Lite";
 float scale;using(var g=CreateGraphics())scale=Math.Min(g.DpiX/96f,Screen.FromControl(this).WorkingArea.Width/520f);
 ClientSize=new Size((int)(480*scale),(int)(290*scale));
 using(var shape=new GraphicsPath()){
 int d=(int)(48*scale);
 shape.AddArc(0,0,d,d,180,90);shape.AddArc(Width-d,0,d,d,270,90);shape.AddArc(Width-d,Height-d,d,d,0,90);shape.AddArc(0,Height-d,d,d,90,90);shape.CloseFigure();Region=new Region(shape);}
 Shown+=delegate{clock.Start();timer.Start();};
 timer.Tick+=delegate{if(clock.ElapsedMilliseconds>=1550){timer.Stop();Close();return;}Invalidate();};
 MouseDown+=delegate{Close();};KeyDown+=delegate{Close();};
 }
 protected override void Dispose(bool disposing){if(disposing)timer.Dispose();base.Dispose(disposing);}
 static float E(double x){x=Math.Min(1,Math.Max(0,x));return (float)(1-Math.Pow(1-x,3));}
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;g.ScaleTransform(Width/480f,Height/290f);
 PaintIntro(g,clock.Elapsed.TotalSeconds);
 }
 public static void PaintIntro(Graphics g,double t){
 g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
 using(var bg=new LinearGradientBrush(new Rectangle(0,0,480,290),Color.FromArgb(16,26,54),Color.FromArgb(30,21,62),32f))g.FillRectangle(bg,0,0,480,290);
 using(var path=new GraphicsPath()){
 path.AddEllipse(18,-78,444,400);
 using(var glow=new PathGradientBrush(path)){glow.CenterColor=Color.FromArgb(74,70,105,209);glow.SurroundColors=new[]{Color.Transparent};g.FillPath(glow,path);}}
 var reveal=E((t-.35)/.56);var state=g.Save();
 g.TranslateTransform(240,145-39*reveal);
 using(var ink=new LinearGradientBrush(new Point(-47,-38),new Point(47,38),Color.FromArgb(82,248,235),Color.FromArgb(168,132,255)))
 using(var pen=new Pen(ink,12){StartCap=LineCap.Round,EndCap=LineCap.Round,LineJoin=LineJoin.Round}){
 var pts=new[]{new PointF(-26,37),new PointF(-26,-37),new PointF(26,37),new PointF(26,-37)};
 var progress=3*E(t/.93);
 for(int i=0;i<3&&i<progress;i++){var a=pts[i];var b=pts[i+1];var v=Math.Min(1,progress-i);g.DrawLine(pen,a.X,a.Y,a.X+v*(b.X-a.X),a.Y+v*(b.Y-a.Y));}
 pen.Width=5;
 for(int k=-1;k<=1;k+=2)for(int j=0;j<4;j++){
 double phase=t-.15-.075*j;
 if(phase<=0)continue;
 float x=k*(45+10*j),h=E(phase/.22)*(1-E((t-.84-.035*j)/.47))*(float)(6+18*Math.Pow(Math.Sin(phase*8),2));
 if(j==0)h+=9*E((t-.86)/.4);
 if(h>.3)g.DrawLine(pen,x,-h,x,h);
 }}
 g.Restore(state);
 using(var fmt=new StringFormat{Alignment=StringAlignment.Center})
 using(var font=new Font("Segoe UI",34,FontStyle.Bold,GraphicsUnit.Pixel))
 using(var small=new Font("Segoe UI",12,FontStyle.Regular,GraphicsUnit.Pixel))
 using(var white=new SolidBrush(Color.FromArgb((int)(255*reveal),242,248,255)))
 using(var teal=new SolidBrush(Color.FromArgb((int)(255*E((t-.63)/.4)),128,229,233))){
 g.DrawString("Nova Lite",font,white,240,167+13*(1-reveal),fmt);
 g.DrawString(T("V E R S I E    1 . 1"),small,teal,240,220,fmt);}
 }
 }
 static Bitmap Brand(int size){
 using(var stream=new MemoryStream(PhoneIcon()))using(var src=new Bitmap(stream)){
 var b=new Bitmap(size,size);using(var g=Graphics.FromImage(b))using(var path=new GraphicsPath()){
 int d=Math.Max(4,size*7/16);
 path.AddArc(0,0,d,d,180,90);path.AddArc(size-d,0,d,d,270,90);path.AddArc(size-d,size-d,d,d,0,90);path.AddArc(0,size-d,d,d,90,90);path.CloseFigure();
 g.SetClip(path);g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.DrawImage(src,0,0,size,size);}
 return b;}
 }
 static readonly Lazy<Bitmap> brand=new Lazy<Bitmap>(()=>Brand(96));
}
