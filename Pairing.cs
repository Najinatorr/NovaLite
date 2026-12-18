using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Net;
using System.Net.NetworkInformation;
partial class Nova {
 static string[] Adapters(){
 var all=NetworkInterface.GetAllNetworkInterfaces().Where(i=>i.OperationalStatus==OperationalStatus.Up)
 .OrderByDescending(i=>i.GetIPProperties().GatewayAddresses.Any(x=>LocalIP(x.Address)))
 .ThenBy(i=>i.Name.StartsWith("vEthernet")).SelectMany(i=>i.GetIPProperties().UnicastAddresses.Select(a=>a.Address)).Where(LocalIP);
 return all.Select(a=>a.ToString()).Distinct().ToArray();
 }
 // QR model 2, version 3-L, byte mode, one block, mask 0.
 static int Product(int x,int y){int r=0;for(;y>0;y>>=1){if((y&1)!=0)r^=x;x=(x<<1)^((x&128)==0?0:285);}return r;}
 static Bitmap QR(string url){
 byte[] a=Encoding.ASCII.GetBytes(url);if(a.Length>53)throw new ArgumentException();
 var bits=new List<int>();Action<int,int> write=(v,k)=>{while(k-->0)bits.Add(v>>k&1);};
 write(4,4);write(a.Length,8);foreach(byte t in a)write(t,8);write(0,4);
 int pad=236;while(bits.Count<440){write(pad,8);pad^=253;}
 int[] gen={1};int root=1;
 for(int k=0;k<15;k++){var next=new int[gen.Length+1];for(int i=0;i<gen.Length;i++){next[i]^=gen[i];next[i+1]^=Product(gen[i],root);}root=Product(root,2);gen=next;}
 int[] block=new int[70];for(int i=0;i<440;i++)block[i/8]=block[i/8]*2+bits[i];
 for(int i=0;i<55;i++){int lead=block[i];for(int j=0;j<16;j++)block[i+j]^=Product(gen[j],lead);}
 for(int i=55;i<70;i++)write(block[i],8);write(0,7);
 bool[,] locked=new bool[29,29],dark=new bool[29,29];
 Action<int,int,bool> set=(x,y,b)=>{if(x>=0&&x<29&&y>=0&&y<29){locked[x,y]=true;dark[x,y]=b;}};
 for(int i=0;i<29;i++){set(6,i,i%2==0);set(i,6,i%2==0);}
 for(int i=-4;i<=4;i++)for(int j=-4;j<=4;j++){
 int d=Math.Max(Math.Abs(i),Math.Abs(j));bool b=d!=2&&d!=4;set(3+i,3+j,b);set(25+i,3+j,b);set(3+i,25+j,b);if(d<=2)set(22+i,22+j,d!=1);}
 for(int i=0;i<15;i++){bool b=(0x77c4>>i&1)!=0;
 if(i<8)set(8,i==7?8:i==6?7:i,b);else set(i==8?7:14-i,8,b);
 if(i<8)set(28-i,8,b);else set(8,14+i,b);}
 set(8,21,true);
 int at=0;bool up=true;
 for(int x=28;x>=1;x-=2){if(x==6)x--;for(int i=0;i<29;i++){int y=up?28-i:i;for(int u=x;u>=x-1;u--)if(!locked[u,y])dark[u,y]=(bits[at++]==1)^((u+y)%2==0);}up=!up;}
 if(at!=bits.Count)throw new Exception("QR-indeling");
 var bmp=new Bitmap(185,185);using(var g=Graphics.FromImage(bmp)){g.Clear(Color.White);for(int x=0;x<29;x++)for(int y=0;y<29;y++)if(dark[x,y])g.FillRectangle(Brushes.Black,20+5*x,20+5*y,5,5);}return bmp;
 }
 void Pair(){
 var bmp=QR(addr+"#"+code);var view=new PictureBox{Image=bmp,SizeMode=PictureBoxSizeMode.CenterImage};view.Disposed+=delegate{bmp.Dispose();};Add(view,190);
 }
}
