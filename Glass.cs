using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
partial class Nova {
 sealed partial class Glass:Control {
 const int W=1160,H=760;
 readonly Nova n; readonly Form win;
 [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
 [DllImport("user32.dll")] static extern bool ReleaseCapture();
 [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h,int m,IntPtr w,IntPtr l);
 [DllImport("user32.dll")] static extern bool DestroyIcon(IntPtr h);
 public static void Dpi(){try{SetProcessDPIAware();}catch{}}
 class Hit{
 public string id,tip;public RectangleF rect;public Action act;public Action<float,float> move;public Action<int> adjust;
 }
 readonly List<Hit> hits=new List<Hit>();
 readonly ToolTip tips=new ToolTip{InitialDelay=450,ReshowDelay=200};
 int popup=-1,offset,histOff,choice;
 bool journal,large;
 Rectangle normal;
 string hover="",focus="";
 Hit held;
 float z=1,sx=1,sy=1,textScale=1;
 const int frames=96;
 readonly Bitmap[] turn=new Bitmap[frames];
 readonly Timer spin=new Timer{Interval=83};
 Headset mesh;
 int frame,quality;
 bool paused;
 Rectangle ModelArea(){
 int d=(int)Math.Round(149*z);
 return new Rectangle((int)Math.Round(600*sx)-d/2,(int)Math.Round(151*sy)-d/2,d,d);
 }
 void CleanFrames(){for(int i=0;i<frames;i++){if(turn[i]!=null)turn[i].Dispose();turn[i]=null;}}
 void ReleaseDashboard(){
 CleanFrames();if(mesh!=null){mesh.Dispose();mesh=null;}
 if(bg!=null){bg.Dispose();bg=null;}
 }
 void SpinState(){if(!win.Visible||win.WindowState==FormWindowState.Minimized||hud||studioActive)ReleaseDashboard();spin.Enabled=!studioActive&&!hud&&!paused&&win.Visible&&!journal&&!prefsPage&&win.WindowState!=FormWindowState.Minimized;}
 void TickModel(){
 if(hud||paused||journal||prefsPage||!win.Visible||win.WindowState==FormWindowState.Minimized){spin.Stop();return;}
 if(popup>=0)return;
 frame=(frame+1)%frames;Invalidate(ModelArea());
 }
 void Model(){
 var r=ModelArea();int d=Math.Max(120,Math.Min(184,r.Width));
 if(d!=quality){CleanFrames();quality=d;}
 if(mesh==null)mesh=new Headset();if(turn[frame]==null)turn[frame]=mesh.Render(.886+frame*(Math.PI*2/frames),d);
 var prev=g.Save();g.ResetTransform();g.InterpolationMode=InterpolationMode.HighQualityBilinear;
 g.DrawImage(turn[frame],r);g.Restore(prev);
 }
 Bitmap bg;
 Icon logo;
 public Glass(Nova owner){
 n=owner;win=n.f;
 DoubleBuffered=true;ResizeRedraw=true;TabStop=true;Dock=DockStyle.Fill;
 BackColor=win.BackColor;
 using(var g=Graphics.FromHwnd(IntPtr.Zero)){
 var work=Screen.FromPoint(Cursor.Position).WorkingArea;
 float k=Math.Min(g.DpiX/96f,Math.Min((work.Width-32f)/W,(work.Height-24f)/H));
 win.ClientSize=new Size((int)(W*k),(int)(H*k));
 }
 using(var b=LogoBitmap()){IntPtr ptr=b.GetHicon();try{logo=(Icon)Icon.FromHandle(ptr).Clone();win.Icon=logo;}finally{DestroyIcon(ptr);}}
 win.Deactivate+=delegate{popup=-1;hover="";Invalidate();};
 win.Shown+=delegate{paused=n.noSpin;Focus();SpinState();};win.VisibleChanged+=delegate{SpinState();};win.Resize+=delegate{SpinState();};spin.Tick+=delegate{TickModel();};
 win.MouseCaptureChanged+=delegate{held=null;};
 }
 protected override void Dispose(bool disposing){
 if(disposing){spin.Dispose();ReleaseDashboard();tips.Dispose();if(bg!=null)bg.Dispose();if(logo!=null)logo.Dispose();foreach(var p in fonts.Values)p.Dispose();}
 base.Dispose(disposing);
 }
 protected override void OnSizeChanged(EventArgs e){
 base.OnSizeChanged(e);
 if(win==null||Width<10||Height<10||win.WindowState==FormWindowState.Minimized)return;
 sx=Width/(float)(hud?HW:W);sy=Height/(float)(hud?HH:H);z=Math.Min(sx,sy);textScale=hud?1f:z<.94f?.96f:z<1.17f?.90f:.81f;
 if(bg!=null){bg.Dispose();bg=null;}
 if(large&&!hud)win.Region=null;else using(var path=Round(0,0,Width,Height,(hud?17:23)*z)){win.Region=new Region(path);}
 }
 void Zoom(){
 if(large){large=false;win.Bounds=normal;}
 else{normal=win.Bounds;var area=Screen.FromControl(win).WorkingArea;
 large=true;win.Bounds=area;}
 }
 public string MeterState(){
 return string.Join(";",n.apps.Concat(new[]{n.group,n.micro}).Where(c=>c!=null&&c.bar!=null).Select(c=>c.bar.Value+c.button.Text+c.label.ForeColor.ToArgb().ToString()));
 }
 void Hot(string id,float x,float y,float w,float h,string hint,Action act,Action<float,float> move=null,Action<int> adjust=null){
 var rect=new RectangleF(x,y,w,h);
 hits.Add(new Hit{id=id,rect=rect,tip=hint,act=act,move=move,adjust=adjust});
 if(focus==id)Box(x,y,w,h,7,Color.Transparent,cyan);
 }
 Hit At(float x,float y){return hits.LastOrDefault(t=>t.rect.Contains(x,y));}
 protected override void OnMouseMove(MouseEventArgs e){
 if(dragHud){MoveHud(PointToScreen(e.Location));return;}
 if(held!=null){held.move(e.X/sx,e.Y/sy);return;}
 var h=At(e.X/sx,e.Y/sy);string id=h==null?"":h.id;
 if(id==hover)return;hover=id;
 Cursor=h==null?Cursors.Default:Cursors.Hand;tips.SetToolTip(this,h==null?"":T(h.tip));Invalidate();
 }
 protected override void OnMouseLeave(EventArgs e){hover="";Invalidate();}
 protected override void OnMouseDown(MouseEventArgs e){
 if(studioActive||e.Button!=MouseButtons.Left)return;
 Focus();focus="";var x=e.X/sx;var y=e.Y/sy;var h=At(x,y);
 if(h!=null){
 if(h.move!=null){held=h;Capture=true;h.move(x,y);}else h.act();
 }else if(hud&&popup<0&&y<42){
 if(e.Clicks==2)ToggleHud();else{hudGrab=e.Location;dragHud=true;Capture=true;}
 }else if(popup>=0||journal||prefsPage){popup=-1;journal=false;prefsPage=false;SpinState();}
 else if(!hud&&y<74){
 if(e.Clicks==2)Zoom();
 else if(!large){ReleaseCapture();SendMessage(win.Handle,0xA1,(IntPtr)2,IntPtr.Zero);}
 }
 if(!IsDisposed)Invalidate();
 }
 protected override void OnMouseUp(MouseEventArgs e){if(dragHud)EndHudDrag();held=null;Capture=false;}
 protected override void OnMouseCaptureChanged(EventArgs e){if(!Capture){held=null;if(dragHud)EndHudDrag();}}
 void Scroll(int d){if(journal)histOff=Math.Max(0,Math.Min(Math.Max(0,n.history.Count-(hud?4:7)),histOff+d));
 else offset=Math.Max(0,Math.Min(Math.Max(0,n.apps.Count-(hud?4:5)),offset+d));Invalidate();}
 protected override void OnMouseWheel(MouseEventArgs e){
 int d=Math.Sign(e.Delta);var h=At(e.X/sx,e.Y/sy);
 if(popup>=0)Pick(-d);
 else if(hud&&!prefsPage&&(journal||hudPage==0))Scroll(-d);
 else if(journal||e.X/sx>750)Scroll(-d);
 else if(h!=null&&h.adjust!=null)h.adjust(d);
 Invalidate();
 }
 void Pick(int d){choice=Math.Max(0,Math.Min(n.boxes[popup].Items.Count-1,choice+d));Invalidate();}
 void SelectOption(int j){int i=popup;popup=-1;hover="";if(i>=0&&n.boxes[i].Enabled)n.boxes[i].SelectedIndex=j;Invalidate();}
 protected override bool ProcessCmdKey(ref Message m,Keys keys){
 if(studioActive)return base.ProcessCmdKey(ref m,keys);
 Keys k=keys&Keys.KeyCode;
 if(keys==(Keys.Control|Keys.H)){ToggleHud();return true;}
 if(k==Keys.Escape){journal=false;prefsPage=false;popup=-1;focus="";SpinState();Invalidate();return true;}
 if(k==Keys.F5){if(n.refresh.Enabled)n.StartRead();n.Mix();return true;}
 if(k==Keys.PageDown||k==Keys.PageUp){Scroll(k==Keys.PageDown?1:-1);return true;}
 if(popup>=0){
 if(k==Keys.Up||k==Keys.Down){Pick(k==Keys.Up?-1:1);return true;}
 if(k==Keys.Return||k==Keys.Space){SelectOption(choice);return true;}
 }
 if(k==Keys.Tab&&hits.Count>0){
 int i=hits.FindIndex(t=>t.id==focus);bool back=(keys&Keys.Shift)!=0;
 focus=hits[(i<0?(back?hits.Count-1:0):(i+(back?-1:1)+hits.Count)%hits.Count)].id;Invalidate();return true;
 }
 var h=hits.FirstOrDefault(t=>t.id==focus);
 if(h!=null){
 if(h.act!=null&&(k==Keys.Space||k==Keys.Return)){h.act();if(!IsDisposed)Invalidate();return true;}
 if(h.adjust!=null&&(k==Keys.Left||k==Keys.Right||k==Keys.Up||k==Keys.Down)){h.adjust(k==Keys.Up||k==Keys.Right?1:-1);Invalidate();return true;}
 }
 return base.ProcessCmdKey(ref m,keys);
 }
 protected override void OnPaintBackground(PaintEventArgs e){}
 protected override void OnPaint(PaintEventArgs e){
 if(Width<10||Height<10)return;
 if(studioActive){Prep(e.Graphics);g.Clear(C(0x10142b));Glow(0,0,W,H,C(0x354699,167));Glow(W,120,650,H,C(0x6a319c,140));Glow(850,H,650,430,C(0x146689,139));return;}
 if(bg==null){
 bg=new Bitmap(Width,Height);using(var p=Graphics.FromImage(bg)){Prep(p);if(hud)HudBackground();else Backdrop();}
 }
  if(hud){e.Graphics.DrawImageUnscaled(bg,0,0);Prep(e.Graphics);hits.Clear();DrawHud();return;}
 if(!journal&&!prefsPage&&popup<0&&ModelArea().Contains(e.ClipRectangle)){
 var r=e.ClipRectangle;e.Graphics.DrawImage(bg,r,r,GraphicsUnit.Pixel);Prep(e.Graphics);Model();return;
 }
 e.Graphics.DrawImageUnscaled(bg,0,0);Prep(e.Graphics);hits.Clear();
 Header();Tabs();DeviceInfo();if(phone)Phone();else{Settings();Equalizer();}Mixer();Footer();
 if(popup>=0)Options();
 if(journal)Journal();if(prefsPage)PrefsPage();
 }
 void Prep(Graphics p){
 g=p;g.ScaleTransform(sx,sy);g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
 }
 }
}
