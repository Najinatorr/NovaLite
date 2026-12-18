using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

// Small orthographic mesh renderer. Coordinates are in millimetres, Y up, Z forward.
sealed class Headset : IDisposable {
 const double pi=Math.PI;
 struct V {
  public float x,y,z;
  public V(double x,double y,double z){this.x=(float)x;this.y=(float)y;this.z=(float)z;}
  public static V operator +(V a,V b){return new V(a.x+b.x,a.y+b.y,a.z+b.z);}
  public static V operator -(V a,V b){return new V(a.x-b.x,a.y-b.y,a.z-b.z);}
  public static V operator *(V a,double b){return new V(a.x*b,a.y*b,a.z*b);}
  public static V Cross(V a,V b){return new V(a.y*b.z-a.z*b.y,a.z*b.x-a.x*b.z,a.x*b.y-a.y*b.x);}
  public V Unit(){return this*(1/Math.Sqrt(x*x+y*y+z*z+1e-14));}
 }
 struct Vertex {public V p,n;public int mat;public float tone;}
 struct Pt {public float x,y,z,r,g,b;}
 const int polymer=0,pad=1,gun=2,silver=3,dark=4,weave=5,plate=6,ring=7;
 List<Vertex> model=new List<Vertex>();List<int> tris=new List<int>();
 Vertex[] vertices; int[] indices; Pt[] points;
 static double Sin(double t){return Math.Sin(t);}
 static double Cos(double t){return Math.Cos(t);}
 static double Soft(double t,double p){return Math.Sign(t)*Math.Pow(Math.Abs(t),p);}
 void Surface(int nu,int nv,int mat,Func<double,double,V> f,Func<double,double,double> shade=null){
 int start=model.Count;
 for(int y=0;y<=nv;y++)for(int x=0;x<=nu;x++){
 double u=(double)x/nu,v=(double)y/nv;
 V pos=f(u,v),dx=f(u+.0001,v)-f(u-.0001,v),dy=f(u,v+.0001)-f(u,v-.0001);
 V normal=V.Cross(dx,dy).Unit();
 model.Add(new Vertex{p=pos,n=normal,mat=mat,tone=(float)(shade==null?1:shade(u,v))});
 if(x==0||y==0)continue;
 int i=start+y*(nu+1)+x;
 tris.Add(i-nu-2);tris.Add(i-nu-1);tris.Add(i);tris.Add(i);tris.Add(i-1);tris.Add(i-nu-2);
 }}
 static V X=new V(1,0,0),Y=new V(0,1,0),Z=new V(0,0,1);
 void Capsule(V center,V a,V b,V c,int mat,double exp=.88,int res=16){
 Surface(res,res/2,mat,(u,v)=>{
 double t=2*pi*u,q=(v-.5)*pi;
 return center+a*(Soft(Cos(t),exp)*Soft(Cos(q),exp))+b*(Soft(Sin(t),exp)*Soft(Cos(q),exp))+c*Soft(Sin(q),exp);
 });}
 void Pipe(Func<double,V> curve,double radius,int mat,int count,V side){
 Surface(count,12,mat,(u,v)=>{
 V axis=(curve(u+.0005)-curve(u-.0005)).Unit(),p=V.Cross(axis,side).Unit(),q=V.Cross(axis,p);
 return curve(u)+(p*Cos(v*2*pi)+q*Sin(v*2*pi))*radius;});}
 void Cup(int s){
 V o=new V(s*65,-47,0),outward=new V(s,.205,0).Unit(),up=new V(-s*.205,1,0).Unit(),fwd=Z;
 Func<double,double,double,V> at=(d,h,r)=>o+outward*d+up*h+fwd*r;
 // Lathed shells, recessed seams and brushed aluminium plates
 Action<double,double,double,double,int,double> layer=(x0,r0,x1,r1,m,k)=>{
 Surface(52,1,m,(u,v)=>{
 double angle=2*pi*u,d=x0+(x1-x0)*v,r=r0+(r1-r0)*v;
 return at(d,r*Cos(angle)*k,r*Sin(angle));},
 (u,v)=>m==plate?.75+.32*Cos(u*4*pi+.92)+.05*Cos(u*8*pi):1);};
 double[] profile={-7,44,-6,45,-3,45,0,44.7,2,44,5,43.3,9,42,13,39.5,16,36.5,18,33,18.7,30};
 for(int i=0;i<profile.Length-2;i+=2)layer(profile[i],profile[i+1],profile[i+2],profile[i+3],i==4?dark:polymer,1.115);
 layer(18.7,34,19,0,dark,1);
 layer(18,33,20,33.2,dark,1);layer(20,33.2,21.5,32.4,gun,1);
 layer(21.5,32.4,22,31.7,silver,1);layer(22,31.7,22.3,30.3,gun,1);
 layer(22.3,30.3,22.5,29.8,dark,1);layer(22.5,29.8,22.7,.1,plate,1);
 // Elliptical memory foam and acoustic fabric
 Surface(56,24,pad,(u,v)=>{
 double t=2*pi*u,a=2*pi*v,r=31.5+12.9*Soft(Cos(a),.83);
 return at(-17+14*Soft(Sin(a),.78),(r+6)*Cos(t),r*Sin(t));},(u,v)=>.88+.12*Cos(2*pi*v)+.02*Cos(34*pi*u));
 layer(-9,33,-9.2,0,weave,1.32);
 Capsule(at(-6,0,0),outward*2,up*42,Z*36,dark);
 // Pivot, curved fork, perforation and volume dial
 V root=at(2,48,-3);
 Capsule(root+Y*7,Y*11,Z*8,X*7,gun,.34);
 Pipe(t=>root+new V(s*(16*Sin(t*1.6)+1),4-29*t*t,-22*t),4.4,polymer,18,Z);
 Capsule(at(7,44,8),outward*3,Z*3,up*1.8,dark);
 Capsule(at(9,43,9),outward*1.5,Z*2,up*1.7,gun);
 Capsule(at(3,5,-43),outward*5,up*9,Z*4,gun,.48);
 for(int j=-3;j<=3;j++)Capsule(at(3,5+2*j,-46),outward*4,up*.55,Z*.7,dark,.6,8);
 if(s<0){
 Func<double,V> boom=t=>at(4-48*t*t,-21-19*Sin(t*pi*.8),35+78*t-20*t*t);
 Pipe(boom,2.1,polymer,30,Y);
 V p=boom(1);V tng=(p-boom(.99)).Unit(),side=V.Cross(Y,tng).Unit();
 Capsule(p,tng*10,Y*5.2,side*4.8,polymer,.48,20);
 Capsule(p+tng*8,tng*2.7,Y*5.3,side*4.9,gun,.54);
 Capsule(p+side*4.7,tng*4,Y*3,side*.6,dark);
 }
 }
 void Build(){
 // Bent outer headband and trim
 Surface(64,24,polymer,(u,v)=>{
 double a=(u-.5)*pi,q=2*pi*v;
 return new V(76*Sin(a),11+94*Cos(a),-3)+new V(Sin(a),Cos(a),0)*(4.7*Soft(Cos(q),.42))+Z*(18*Soft(Sin(q),.42));});
 foreach(int s in new[]{-1,1}){
 Pipe(t=>new V(78*Sin((t-.5)*pi),11+96*Cos((t-.5)*pi),-3+17.35*s),.8,ring,48,Z);
 Capsule(new V(76*s,11,-3),X*4.7,Y*5,Z*17.8,polymer,.47);
 Capsule(new V(76*s,5,-3),X*5.3,Y*5,Z*8,gun,.45);
 Cup(s);
 }
 Surface(48,16,weave,(u,v)=>{
 double a=(u-.5)*2.95,q=2*pi*v;
 return new V(67*Sin(a),15+72*Cos(a),-3)+new V(Sin(a),Cos(a),0)*(2*Soft(Cos(q),.4))+Z*(14.3*Soft(Sin(q),.38));},(u,v)=>.85+.11*Sin(19*pi*u+3*v));
 foreach(int s in new[]{-1,1}){
 Capsule(new V(s*67,29,-3),X*3,Y*18,Z*9,polymer,.6);
 for(int j=0;j<3;j++)Capsule(new V(s*64,20+j*8,-3),X*2,Y*2.8,Z*2.8,dark);
 }
 vertices=model.ToArray();indices=tris.ToArray();points=new Pt[vertices.Length];model=null;tris=null;
 }
 int dim;int[] pixels;float[] depth;
 public Headset(){Build();}
 static float Sq(float x){return x*x;}
 static float Pos(float x){return x>0?x:0;}
 void Project(double angle){
 float sn=(float)Sin(angle),cs=(float)Cos(angle),cp=.985f,sp=.173f;
 float scale=dim/234f;
 for(int i=0;i<vertices.Length;i++){
 var a=vertices[i];var v=a.p;var normal=a.n;
 float xx=cs*v.x+sn*v.z,zz=cs*v.z-sn*v.x;
 float x=cs*normal.x+sn*normal.z,q=cs*normal.z-sn*normal.x;
 float y=cp*normal.y-sp*q,z=sp*normal.y+cp*q;
 if(z<0){x=-x;y=-y;z=-z;}
 float diffuse=Pos(-.46f*x+.75f*y+.47f*z);
 float hi=Sq(Sq(Sq(Pos(-.42f*x+.68f*y+.60f*z))));
 float rim=Sq(1-z),side=Pos(x*.84f+y*.34f+.29f*z);
 float light=11+23*diffuse+51*hi+18*rim;
 switch(a.mat){
 case pad:light=12+27*diffuse+31*hi+16*rim;break;
 case gun:light=23+48*diffuse+82*hi+24*rim;break;
 case dark:light=5+9*diffuse+8*hi;rim*=.3f;break;
 case weave:light=8+18*diffuse+9*hi;rim*=.5f;break;
 case silver:light=62+78*diffuse+99*hi+52*rim;break;
 case ring:light=62+86*diffuse+79*hi;break;
 case plate:light=72+41*diffuse+43*z;rim*=.3f;break;
 }
 light*=a.tone;
 float right=Sq(side)*rim*102,left=Pos(-x)*rim*70;
 points[i]=new Pt{x=dim*.5f+xx*scale,y=dim*.5f-(cp*v.y-sp*zz-2)*scale,z=sp*v.y+cp*zz,r=light+left*.54f+right*.24f,g=light*1.025f+left*.48f+right*.82f,b=light*1.08f+left+right+3};
 }}
 static int Byte(float f){return f>=255?255:(int)f;}
 void Face(int ia,int ib,int ic){
 var a=points[ia];var b=points[ib];var c=points[ic];
 float ux=b.x-a.x,uy=b.y-a.y,vx=c.x-a.x,vy=c.y-a.y,det=ux*vy-uy*vx;
 if(Math.Abs(det)<.001f)return;
 int x0=Math.Max(0,(int)Math.Min(a.x,Math.Min(b.x,c.x))),x1=Math.Min(dim-1,(int)Math.Max(a.x,Math.Max(b.x,c.x)));
 int y0=Math.Max(0,(int)Math.Min(a.y,Math.Min(b.y,c.y))),y1=Math.Min(dim-1,(int)Math.Max(a.y,Math.Max(b.y,c.y)));
 float du=vy/det,dv=-uy/det;
 for(int y=y0;y<=y1;y++){
 float u=((x0-a.x)*vy-(y-a.y)*vx)/det,v=((y-a.y)*ux-(x0-a.x)*uy)/det;
 int p=y*dim+x0;
 for(int x=x0;x<=x1;x++,p++,u+=du,v+=dv){
 if(u<-.0001f||v<-.0001f||u+v>1.0001f)continue;
 float w=1-u-v,z=w*a.z+u*b.z+v*c.z+150;
 if(z<=depth[p])continue;depth[p]=z;
 pixels[p]=unchecked((int)0xff000000)|(Byte(w*a.r+u*b.r+v*c.r)<<16)|(Byte(w*a.g+u*b.g+v*c.g)<<8)|Byte(w*a.b+u*b.b+v*c.b);
 }}}
 public Bitmap Render(double angle,int size){
 dim=size*2;
 if(pixels==null||pixels.Length!=dim*dim){pixels=new int[dim*dim];depth=new float[dim*dim];}
 else{Array.Clear(pixels,0,pixels.Length);Array.Clear(depth,0,depth.Length);}
 Project(angle);
 for(int j=0;j<indices.Length;j+=3)Face(indices[j],indices[j+1],indices[j+2]);
 // 2x supersampling. Store premultiplied colours for transparent glass.
 for(int y=0;y<size;y++)for(int x=0;x<size;x++){
 int p=y*2*dim+2*x;
 int a=pixels[p],b=pixels[p+1],c=pixels[p+dim],d=pixels[p+dim+1];
 int count=(a!=0?1:0)+(b!=0?1:0)+(c!=0?1:0)+(d!=0?1:0);
 int rb=((a&0xff00ff)+(b&0xff00ff)+(c&0xff00ff)+(d&0xff00ff))>>2;
 int g=((a&0xff00)+(b&0xff00)+(c&0xff00)+(d&0xff00))>>2;
 pixels[y*size+x]=((count*255/4)<<24)|(rb&0xff00ff)|(g&0xff00);
 }
 var img=new Bitmap(size,size,PixelFormat.Format32bppPArgb);
 var bits=img.LockBits(new Rectangle(0,0,size,size),ImageLockMode.WriteOnly,PixelFormat.Format32bppPArgb);
 try{Marshal.Copy(pixels,0,bits.Scan0,size*size);}finally{img.UnlockBits(bits);}
 return img;
 }
 public void Dispose(){pixels=null;depth=null;}
}

