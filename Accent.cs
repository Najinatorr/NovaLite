using System;
using System.Linq;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Globalization;
partial class Nova {
 static Color Night=Color.FromArgb(22,28,54),Teal=Color.FromArgb(105,230,233),Mist=Color.FromArgb(192,202,233);
 static GraphicsPath Curve(Rectangle r,int d=22){
 var p=new GraphicsPath();p.AddArc(r.X,r.Y,d,d,180,90);p.AddArc(r.Right-d,r.Top,d,d,270,90);p.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);p.AddArc(r.Left,r.Bottom-d,d,d,90,90);p.CloseFigure();return p;
 }
 static void Tile(Graphics g,Rectangle r,Color a,Color b,int d=22){
 g.SmoothingMode=SmoothingMode.AntiAlias;
 using(var p=Curve(r,d))using(var br=new LinearGradientBrush(r,a,b,28f))using(var pen=new Pen(Color.FromArgb(55,202,223,255))){g.FillPath(br,p);g.DrawPath(pen,p);}
 }
 static void Txt(Graphics g,string s,int x,int y,int w,int h,Color c,int size=13,bool bold=false,bool center=false){
 using(var font=new Font(bold?"Segoe UI Semibold":"Segoe UI",size,GraphicsUnit.Pixel))
 TextRenderer.DrawText(g,T(s),font,new Rectangle(x,y,w,h),c,TextFormatFlags.NoPadding|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix|(center?TextFormatFlags.HorizontalCenter:0));
 }
 static void Orb(Graphics g,int x,int y,int r,Color c){using(var b=new SolidBrush(c))g.FillEllipse(b,x-r,y-r,2*r,2*r);}
 static string Hex(Color c){return "#"+(c.ToArgb()&0xffffff).ToString("X6");}
 class MiniBar:Label{
 readonly Nova n;
 readonly Timer glow=new Timer{Interval=45};int glowFrames;
 public MiniBar(Nova owner){n=owner;DoubleBuffered=true;Cursor=Cursors.Hand;glow.Tick+=delegate{if(--glowFrames<=0)glow.Stop();Invalidate();};}
 protected override void OnTextChanged(EventArgs e){base.OnTextChanged(e);if(Visible&&glow!=null){glowFrames=5;glow.Start();}}
 protected override void Dispose(bool disposing){if(disposing)glow.Dispose();base.Dispose(disposing);}
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;bool vert=n.Num("vertical")==1;
 float zoom=vert?Width/164f:Width/484f;g.ScaleTransform(zoom,zoom);
 int w=vert?164:484,h=vert?182:56;
 Tile(g,new Rectangle(1,1,w-3,h-3),Color.FromArgb(35,47,85),Color.FromArgb(48,33,83),32);
 if(glowFrames>0)using(var frame=Curve(new Rectangle(2,2,w-5,h-5),31))using(var pen=new Pen(Color.FromArgb(30*glowFrames,ForeColor),2))g.DrawPath(pen,frame);
 var keys=n.Get("widgets","Accu,Mic,BT,Volume").Split(',').Take(4).ToArray();
 var values=n.WidgetText().Replace("\r\n\r\n","    ").Split(new[]{"    "},StringSplitOptions.RemoveEmptyEntries);
 for(int j=0;j<Math.Min(keys.Length,values.Length);j++){
 int cell=(vert?172:472)/keys.Length,x=vert?24:24+cell*j,y=vert?5+cell*j+cell/2:28;
 string id=keys[j].Trim(),value=values[j];Color c=ForeColor;
 if(id=="Mic"&&n.ReallyMuted){value="Gedempt";c=Color.LightPink;}
 if(id=="BT")value=n.BtLabel;
 if(id=="Volume")value=value.Replace("Vol ","");
 if(j>0){using(var line=new Pen(Color.FromArgb(42,Mist)))if(vert)g.DrawLine(line,16,y-cell/2,147,y-cell/2);else g.DrawLine(line,x-18,14,x-18,42);}
 using(var pen=new Pen(c,1.6f)){
 if(id=="Reserve"||id=="Accu"){
 int pct=id=="Reserve"?n.reserve:n.bat;
 if(pct<=2&&pct>0)c=Color.LightSalmon;
 using(var mask=Curve(new Rectangle(x-10,y-5,18,10),4))g.DrawPath(pen,mask);
 g.DrawLine(pen,x+10,y-2,x+10,y+2);
 using(var brush=new SolidBrush(c))g.FillRectangle(brush,x-8,y-3,14*pct/8,6);
 }else if(id=="BT"){g.DrawLines(pen,new[]{new Point(x-6,y-5),new Point(x+5,y+5),new Point(x,y+10),new Point(x,y-10),new Point(x+5,y-5),new Point(x-6,y+5)});}
 else if(id=="Mic"){using(var mask=Curve(new Rectangle(x-3,y-9,6,11),6))g.DrawPath(pen,mask);g.DrawArc(pen,x-7,y-7,14,13,0,180);g.DrawLine(pen,x,y+6,x,y+10);if(n.ReallyMuted)g.DrawLine(pen,x-8,y-8,x+8,y+8);}
 else if(id=="Tijd"){g.DrawEllipse(pen,x-8,y-8,16,16);g.DrawLine(pen,x,y,x,y-5);g.DrawLine(pen,x,y,x+4,y+2);}
 else for(int t=-2;t<=2;t++){int r=9-Math.Abs(t)*3;g.DrawLine(pen,x+t*4,y-r,x+t*4,y+r);}
 }
 using(var font=new Font("Segoe UI Semibold",value.Length>12?11:13,GraphicsUnit.Pixel))using(var b=new SolidBrush(c))using(var fmt=new StringFormat{LineAlignment=StringAlignment.Center,FormatFlags=StringFormatFlags.NoWrap,Trimming=StringTrimming.EllipsisCharacter})g.DrawString(T(value),font,b,new RectangleF(x+15,y-14,vert?119:cell-36,28),fmt);
 }
 }}
 class Soft:Button{
 public bool nav;public Soft(){FlatStyle=FlatStyle.Flat;Cursor=Cursors.Hand;DoubleBuffered=true;}
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;g.Clear(Parent.BackColor);bool over=ClientRectangle.Contains(PointToClient(Cursor.Position));
 bool on=nav&&ForeColor==Color.White;
 Tile(g,new Rectangle(1,1,Width-3,Height-3),on?Color.FromArgb(54,91,136):over?Color.FromArgb(62,74,121):Color.FromArgb(38,48,80),on?Color.FromArgb(81,63,142):Color.FromArgb(41,40,78));
 if(nav){
 string[] marks={"↻","≋","◉","⌁","▣","▤","⇄","▯","◷","\u223F"};
 Txt(g,marks[Math.Max(0,Math.Min(9,(Top-62)/49))],6,0,22,Height,on?Teal:Mist,17,true,true);
 }
 Txt(g,Text,nav?29:0,0,Width-(nav?34:0),Height,nav&&!on?Mist:Color.White,14,true,!nav);
 if(Focused)ControlPaint.DrawFocusRectangle(g,new Rectangle(6,5,Width-13,Height-11));
 }}
 class Switcher:CheckBox{
 public Switcher(){DoubleBuffered=true;Cursor=Cursors.Hand;}
 protected override void OnPaint(PaintEventArgs e){var g=e.Graphics;g.Clear(Parent.BackColor);
 Tile(g,new Rectangle(2,5,43,23),Checked?Teal:Color.SlateGray,Checked?Color.MediumSlateBlue:Color.DarkSlateBlue);
 Orb(g,Checked?33:14,17,8,Color.White);Txt(g,Text,57,0,Width-62,Height,Focused?Teal:Color.White,13,true);}
 }
 class Rail:Control{
 public int Minimum,Maximum;public TickStyle TickStyle;int v;
 public event EventHandler ValueChanged;
 public int Value{get{return v;}set{v=Math.Max(Minimum,Math.Min(Maximum,value));Invalidate();if(ValueChanged!=null)ValueChanged(this,EventArgs.Empty);}}
 public Rail(){DoubleBuffered=true;Cursor=Cursors.Hand;TabStop=true;}
 void Change(int x){Value=Minimum+(int)Math.Round((Maximum-Minimum)*(x-12.0)/(Width-24));}
 protected override void OnMouseDown(MouseEventArgs e){Focus();Change(e.X);}
 protected override void OnMouseMove(MouseEventArgs e){if(e.Button==MouseButtons.Left)Change(e.X);}
 protected override bool IsInputKey(Keys k){return k==Keys.Left||k==Keys.Right||base.IsInputKey(k);}
 protected override void OnKeyDown(KeyEventArgs e){if(e.KeyCode==Keys.Left)Value--;if(e.KeyCode==Keys.Right)Value++;}
 protected override void OnPaint(PaintEventArgs e){var g=e.Graphics;g.Clear(Parent.BackColor);
 int x=12+(Width-24)*(v-Minimum)/Math.Max(1,Maximum-Minimum);
 Tile(g,new Rectangle(11,11,Width-22,6),Night,Night,6);
 if(x>17)Tile(g,new Rectangle(11,11,x-11,6),Teal,Color.MediumSlateBlue,6);
 Orb(g,x,14,10,Color.FromArgb(55,Teal));Orb(g,x,14,6,Color.White);}
 }
 class Choice:Soft{
 public string[] choices;int index=-1;public event EventHandler SelectedIndexChanged;
 public int SelectedIndex{get{return index;}set{if(value==index)return;index=value;Text=choices[value]+"     ▾";if(SelectedIndexChanged!=null)SelectedIndexChanged(this,EventArgs.Empty);}}
 protected override void OnClick(EventArgs e){
 var list=new ContextMenuStrip{ShowImageMargin=false,BackColor=Night,ForeColor=Color.White,Font=Font};
 for(int i=0;i<choices.Length;i++){int j=i;var item=list.Items.Add((j==index?"✓   ":"     ")+T(choices[j]),null,(o,a)=>SelectedIndex=j);item.ForeColor=j==index?Teal:Mist;item.MouseEnter+=delegate{item.ForeColor=Night;};item.MouseLeave+=delegate{item.ForeColor=j==index?Teal:Mist;};}
 list.Closed+=delegate{if(!IsDisposed&&IsHandleCreated)BeginInvoke(new Action(list.Dispose));};list.Show(this,0,Height);
 }}
 class ColorLink:Soft{
 Nova n;public ColorLink(Nova owner){n=owner;Text="Accentkleur kiezen";}
 protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);Color c=Color.FromArgb(n.Num("accent",Teal.ToArgb()));Orb(e.Graphics,28,21,10,c);Txt(e.Graphics,Hex(c),Width-87,0,86,Height,Mist,14,true);}
 protected override void OnClick(EventArgs e){var p=new Palette(n,this);foreach(Control c in n.studio.Controls)if(c.Top>=46)c.Hide();n.studio.Controls.Add(p);p.BringToFront();p.Focus();}
 }
 class Palette:Panel{
 Nova n;Control origin;TextBox hex;Color current,start;double h,s,v;bool writing,valid;int drag;
 Rectangle plane=new Rectangle(32,105,374,223),hue=new Rectangle(33,349,372,16);
 int[] colors={0x68e4ed,0x65efbd,0x77aeff,0xa18aff,0xd78add,0xff85ab,0xff937a,0xffd268,0xeaf0ff};
 public Palette(Nova owner,Control source){
 n=owner;origin=source;Bounds=new Rectangle(0,46,714,524);DoubleBuffered=true;BackColor=Night;TabStop=true;
 hex=new TextBox{Bounds=new Rectangle(464,315,137,27),BorderStyle=BorderStyle.None,Font=new Font("Consolas",13),BackColor=Night,ForeColor=Color.White,MaxLength=7};
 Controls.Add(hex);
 hex.TextChanged+=delegate{if(writing)return;int rgb;string a=hex.Text.TrimStart('#');valid=false;if(a.Length==6&&int.TryParse(a,NumberStyles.HexNumber,CultureInfo.InvariantCulture,out rgb))SetColor(Color.FromArgb(rgb|unchecked((int)0xff000000)),false);Invalidate();};
 start=Color.FromArgb(n.Num("accent",Teal.ToArgb()));SetColor(start);
 }
 public static Color HSV(double hue,double sat,double val){
 double chroma=sat*val,q=hue/60,x=chroma*(1-Math.Abs(q%2-1)),m=val-chroma;
 int i=(int)q%6;double[] r={chroma,x,0,0,x,chroma},g={x,chroma,chroma,x,0,0},b={0,0,x,chroma,chroma,x};
 return Color.FromArgb((int)Math.Round(255*(r[i]+m)),(int)Math.Round(255*(g[i]+m)),(int)Math.Round(255*(b[i]+m)));
 }
 void SetColor(Color c,bool sync=true){current=c;h=c.GetHue();int top=Math.Max(c.R,Math.Max(c.G,c.B));v=top/255d;s=top==0?0:1-Math.Min(c.R,Math.Min(c.G,c.B))/(double)top;Sync(sync);}
 void Sync(bool write=true){valid=true;if(write){writing=true;hex.Text=Hex(current);writing=false;}Invalidate();}
 void Finish(bool ok){if(ok&&!valid)return;if(ok){n.Put("accent",current.ToArgb());if(n.strip!=null&&!n.strip.IsDisposed)n.strip.ForeColor=current;}Dispose();foreach(Control c in n.studio.Controls)c.Show();origin.Invalidate();origin.Focus();}
 protected override bool ProcessCmdKey(ref Message m,Keys k){if(k==Keys.Escape||k==Keys.Enter){Finish(k==Keys.Enter);return true;}return base.ProcessCmdKey(ref m,k);}
 void MoveTo(Point p){if(drag==1){s=Math.Max(0,Math.Min(1,(p.X-32)/373d));v=1-Math.Max(0,Math.Min(1,(p.Y-105)/222d));}else if(drag==2)h=Math.Max(0,Math.Min(359.99,(p.X-33)*360/371d));else return;current=HSV(h,s,v);Sync();}
 protected override void OnMouseDown(MouseEventArgs e){
 if(e.Button!=MouseButtons.Left)return;
 if(plane.Contains(e.Location)||new Rectangle(26,340,388,34).Contains(e.Location)){Capture=true;drag=plane.Contains(e.Location)?1:2;MoveTo(e.Location);return;}
 if(e.Y>=459&&e.Y<501){if(e.X>=529&&e.X<683)Finish(true);else if(e.X>=391&&e.X<521)Finish(false);else if(e.X<192)SetColor(Teal);return;}
 if(e.Y>=395&&e.Y<=438)for(int j=0;j<colors.Length;j++)if(Math.Abs(e.X-47-43*j)<19)SetColor(Color.FromArgb(colors[j]|unchecked((int)0xff000000)));
 if(new Rectangle(452,248,99,36).Contains(e.Location))SetColor(start);
 if(new Rectangle(451,303,213,43).Contains(e.Location)){hex.Focus();hex.SelectAll();}
 }
 protected override void OnMouseMove(MouseEventArgs e){if(Capture&&e.Button==MouseButtons.Left)MoveTo(e.Location);}
 protected override void OnMouseUp(MouseEventArgs e){drag=0;Capture=false;}
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;Tile(g,new Rectangle(1,1,711,521),Color.FromArgb(30,44,82),Color.FromArgb(38,26,68),36);
 Txt(g,"Accentkleur",29,17,345,40,Color.White,26,true);
 Txt(g,"Mini-HUD    /    Kies een tint en sleep in het kleurvlak",31,57,520,26,Mist,14);
 using(var mask=Curve(plane,22))using(var a=new LinearGradientBrush(plane,Color.White,HSV(h,1,1),0f))using(var b=new LinearGradientBrush(plane,Color.Transparent,Color.Black,90f)){g.FillPath(a,mask);g.FillPath(b,mask);}
 using(var br=new LinearGradientBrush(hue,Color.Red,Color.Red,0f)){
 br.InterpolationColors=new ColorBlend{Positions=Enumerable.Range(0,7).Select(i=>i/6f).ToArray(),Colors=Enumerable.Range(0,7).Select(i=>HSV(i*60,1,1)).ToArray()};using(var p=Curve(hue,16))g.FillPath(br,p);}
 int x=32+(int)(373*s),y=105+(int)(222*(1-v)),t=33+(int)(371*h/360);
 Orb(g,x,y,10,Color.FromArgb(115,0,0,0));Orb(g,x,y,9,Color.White);Orb(g,x,y,6,current);
 Orb(g,t,357,12,Color.White);Orb(g,t,357,9,HSV(h,1,1));
 for(int j=0;j<colors.Length;j++){int a=47+j*43;var c=Color.FromArgb(colors[j]|unchecked((int)0xff000000));if(c==current)Orb(g,a,414,18,Color.White);Orb(g,a,414,15,c);}
 Tile(g,new Rectangle(431,105,251,328),Color.FromArgb(44,55,94),Color.FromArgb(34,35,67));
 Txt(g,"VOORBEELD",452,118,200,26,Mist,12,true);
 Tile(g,new Rectangle(451,153,211,62),Night,Night);
 var items=n.WidgetText().Replace("\r\n\r\n","    ").Split(new[]{"    "},StringSplitOptions.RemoveEmptyEntries);
 for(int j=0;j<items.Length;j++)Txt(g,items[j],455+101*(j%2),159+24*(j/2),98,22,current,13,true,true);
 Txt(g,"Huidig",453,220,93,26,Mist);Txt(g,"Nieuw",562,220,93,26,Mist);
 Tile(g,new Rectangle(452,249,99,35),start,start);Tile(g,new Rectangle(562,249,99,35),current,current);
 Tile(g,new Rectangle(452,304,209,42),Night,Night);Txt(g,"HEX",617,308,40,33,Mist,12,true);
 Txt(g,valid?"RGB    "+current.R+"   /   "+current.G+"   /   "+current.B:"Voer zes hextekens in",453,352,219,32,valid?Mist:Color.LightSalmon,14);
 Txt(g,valid&&current.GetBrightness()<.32?"Laag contrast op donker":"",453,384,215,29,Color.PeachPuff);
 Txt(g,"↺   Nova-standaard",31,459,190,42,Teal,14,true);
 Tile(g,new Rectangle(392,459,128,42),Night,Night);Txt(g,"Annuleren",392,459,128,42,Mist,14,true,true);
 Tile(g,new Rectangle(529,459,153,42),valid?Teal:Mist,Color.FromArgb(154,169,255));Txt(g,"Toepassen",529,459,153,42,Night,15,true,true);
 }
 }
}

