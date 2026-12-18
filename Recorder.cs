using System;
using System.IO;
using System.Drawing;
using System.Media;
using System.Runtime.InteropServices;
using System.Windows.Forms;
partial class Nova {
 [StructLayout(LayoutKind.Sequential,Pack=2)]struct Format{public ushort tag,channels;public uint hz,bytes;public ushort align,bits,extra;}
 [StructLayout(LayoutKind.Sequential)]struct Header{public IntPtr data;public uint size,used;public IntPtr user;public uint flags,loops;public IntPtr next,reserved;}
 [DllImport("winmm.dll")]static extern int waveInGetNumDevs();
 [DllImport("winmm.dll")]static extern int waveInGetDevCapsW(IntPtr id,IntPtr caps,int size);
 [DllImport("winmm.dll")]static extern int waveInOpen(out IntPtr h,int id,ref Format fmt,IntPtr cb,IntPtr ctx,int flags);
 [DllImport("winmm.dll")]static extern int waveInPrepareHeader(IntPtr h,IntPtr b,int size);
 [DllImport("winmm.dll")]static extern int waveInAddBuffer(IntPtr h,IntPtr b,int size);
 [DllImport("winmm.dll")]static extern int waveInStart(IntPtr h);
 [DllImport("winmm.dll")]static extern int waveInReset(IntPtr h);
 [DllImport("winmm.dll")]static extern int waveInUnprepareHeader(IntPtr h,IntPtr b,int size);
 [DllImport("winmm.dll")]static extern int waveInClose(IntPtr h);
 IntPtr input,buf,hdr;int hs=Marshal.SizeOf(typeof(Header));Timer monitor;MemoryStream wav;SoundPlayer player;PeakMeter meter;
 void FinishInput(bool save){
 if(input!=IntPtr.Zero){
 waveInReset(input);
 if(hdr!=IntPtr.Zero){
 var header=(Header)Marshal.PtrToStructure(hdr,typeof(Header));
 if(save&&header.used>0){
 var a=new byte[header.used];Marshal.Copy(buf,a,0,a.Length);wav=new MemoryStream();var w=new BinaryWriter(wav);
 w.Write(0x46464952);w.Write(36+a.Length);w.Write(0x45564157);w.Write(0x20746d66);w.Write(16);w.Write((short)1);w.Write((short)1);w.Write(48000);w.Write(96000);w.Write((short)2);w.Write((short)16);w.Write(0x61746164);w.Write(a.Length);w.Write(a);wav.Position=0;
 }
 waveInUnprepareHeader(input,hdr,hs);
 }
 waveInClose(input);input=IntPtr.Zero;
 }
 if(buf!=IntPtr.Zero)Marshal.FreeHGlobal(buf);if(hdr!=IntPtr.Zero)Marshal.FreeHGlobal(hdr);buf=hdr=IntPtr.Zero;
 }
 void EndTest(){
 if(monitor!=null){monitor.Dispose();monitor=null;}
 FinishInput(false);meter=null;ClearWav();
 }
 void ClearWav(){if(player!=null){player.Stop();player.Dispose();player=null;}if(wav!=null){wav.Dispose();wav=null;}}
 bool measuring;float livePeak;
 void Record(int seconds){
 if(input!=IntPtr.Zero){if(!measuring)return;FinishInput(false);}
 measuring=seconds==0;if(!measuring)ClearWav();
 int id=-1;var caps=Marshal.AllocHGlobal(80);
 try{for(int j=0;j<waveInGetNumDevs();j++)if(waveInGetDevCapsW((IntPtr)j,caps,80)==0&&Marshal.PtrToStringUni(IntPtr.Add(caps,8),32).IndexOf("Nova Pro",StringComparison.OrdinalIgnoreCase)>=0){if(id!=-1)throw new IOException("Meer dan één Nova-microfoon gevonden.");id=j;}}finally{Marshal.FreeHGlobal(caps);}
 if(id<0)throw new IOException("Geen herkenbare Nova-microfoon gevonden.");
 Format fmt=new Format{tag=1,channels=1,hz=48000,bytes=96000,align=2,bits=16};
 if(waveInOpen(out input,id,ref fmt,IntPtr.Zero,IntPtr.Zero,0)!=0){input=IntPtr.Zero;throw new IOException("Controleer microfoontoegang en beschikbaarheid.");}
 int length=measuring?7680:seconds*96000;buf=Marshal.AllocHGlobal(length);hdr=Marshal.AllocHGlobal(hs);
 Marshal.StructureToPtr(new Header{data=buf,size=(uint)length},hdr,false);
 if(waveInPrepareHeader(input,hdr,hs)!=0||waveInAddBuffer(input,hdr,hs)!=0||waveInStart(input)!=0){FinishInput(false);throw new IOException("Opnemen mislukt.");}
 if(!measuring)display.Text="●  Opname loopt…";
 }
 void MicPage(){
 Labelled("NOVA    /    MICROFOON");var reading=Labelled("Spreek om het niveau te controleren.");
 var p=Add(new Panel(),24);var bar=new Panel{Dock=DockStyle.Left,Width=0};p.Controls.Add(bar);bar.Paint+=(o,e)=>{if(bar.Width>1)using(var br=new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(0,0,p.Width,p.Height),ice,bar.BackColor,0f))e.Graphics.FillRectangle(br,bar.ClientRectangle);};
 display=Labelled("Live meting actief zolang deze pagina open is. Alleen een handmatige opname kun je terugluisteren.",55);
 Btn("5 seconden opnemen",()=>Record(5));Btn("10 seconden opnemen",()=>Record(10));
 Btn("Terugluisteren via standaarduitvoer",()=>{if(wav!=null){if(player==null)player=new SoundPlayer(wav);player.Play();}});
 Btn("Stoppen en wissen",()=>{FinishInput(false);ClearWav();display.Text="Gewist";Record(0);});
 if(!studioTest)try{Record(0);}catch(Exception e){display.Text=e.Message;}
 try{meter=Activate<PeakMeter>(Find(true));}catch{}
 float peak=0;monitor=new Timer{Interval=80};monitor.Tick+=delegate{
 if(hdr!=IntPtr.Zero&&(((Header)Marshal.PtrToStructure(hdr,typeof(Header))).flags&1)!=0){if(measuring){
 var block=(Header)Marshal.PtrToStructure(hdr,typeof(Header));int max=0;
 for(int k=0;k+1<block.used;k+=2)max=Math.Max(max,Math.Abs((int)Marshal.ReadInt16(buf,k)));
 livePeak=max/32768f;
 if(waveInAddBuffer(input,hdr,hs)!=0){FinishInput(false);display.Text="Meting gestopt.";}
 }else{FinishInput(true);display.Text="Opname klaar. Je kunt nu terugluisteren.";try{Record(0);}catch{}}
 }
 try{float v=0;if(meter!=null)meter.GetPeak(out v);if(measuring&&input!=IntPtr.Zero)v=Math.Max(v,livePeak);peak=Math.Max(peak,v);reading.Text="Niveau   "+v.ToString("P0")+"       Piek   "+peak.ToString("P0");bar.Width=(int)(v*p.Width);bar.BackColor=v>.94?Color.Salmon:v>.75?Color.Orange:ice;}catch{reading.Text="Geen live meting beschikbaar.";}
 };monitor.Start();
 }
}

