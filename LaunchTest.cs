using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
partial class Nova {
 public static void CheckIntro(){
 using(var image=new Bitmap(480,290))using(var g=Graphics.FromImage(image)){
 for(int i=0;i<95;i++)Intro.PaintIntro(g,i/60.0);
 image.Save("Intro.png");}
 using(var icon=Brand(256))icon.Save("Brand.png");
 using(var intro=new Intro()){intro.StartPosition=FormStartPosition.Manual;intro.Location=new Point(-10000,-10000);intro.ShowDialog();}
 Console.WriteLine("OK intro animation + close");
 }
}
class LaunchTest{[STAThread]static void Main(){Nova.CheckIntro();}}
