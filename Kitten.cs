using System;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Diagnostics;

class Kitten : Form {
 const string U="user32.dll", G="gdi32.dll";
 [DllImport(U)] static extern bool SetProcessDPIAware();
 [DllImport(U)] static extern bool GetCursorPos(out Point p);
 [DllImport(U)] static extern bool SetCursorPos(int x,int y);
 [DllImport(U)] static extern short GetAsyncKeyState(int key);
 [DllImport(U)] static extern IntPtr GetForegroundWindow();
 [DllImport(U)] static extern bool GetWindowRect(IntPtr h,out Rect r);
 [DllImport(U,CharSet=CharSet.Unicode)] static extern int GetClassName(IntPtr h,System.Text.StringBuilder s,int n);
 [DllImport(U)] static extern bool RegisterRawInputDevices(Device[] d,uint count,uint size);
 [DllImport(U)] static extern bool UpdateLayeredWindow(IntPtr h,IntPtr dc,ref Point pos,ref Size size,IntPtr src,ref Point origin,int key,ref int blend,int flags);
 [DllImport(G)] static extern IntPtr CreateCompatibleDC(IntPtr dc);
 [DllImport(G)] static extern IntPtr SelectObject(IntPtr dc,IntPtr obj);
 [DllImport(G)] static extern bool DeleteObject(IntPtr obj);
 [DllImport(G)] static extern bool DeleteDC(IntPtr dc);
 [DllImport(U)] static extern bool DestroyIcon(IntPtr h);
 struct Rect {public int l,t,r,b;}
 struct Device { public ushort page,usage; public uint flags; public IntPtr hwnd;
 public Device(ushort u,IntPtr h){page=1;usage=u;flags=256;hwnd=h;} }
 protected override CreateParams CreateParams {get {var p=base.CreateParams;p.ExStyle|=0x80800A0;return p;}}
 protected override bool ShowWithoutActivation {get{return true;}}
 static bool Full(){
 #if TEST
 if(simFull)return true;
 #endif
 var h=GetForegroundWindow();Rect r;
 if(h==IntPtr.Zero || !GetWindowRect(h,out r))return true;
 var b=Screen.FromHandle(h).Bounds;
 if(r.l>b.Left||r.t>b.Top||r.r<b.Right||r.b<b.Bottom)return false;
 var s=new System.Text.StringBuilder(128);GetClassName(h,s,128);
 return s.ToString()!="Progman"&&s.ToString()!="WorkerW"&&s.ToString()!="Shell_TrayWnd";
 }
 #if TEST
 static bool simFull=false;
 #endif
 static Color ink=Color.FromArgb(55,39,49), milk=Color.FromArgb(255,249,230),gold=Color.FromArgb(250,155,54),coal=Color.FromArgb(78,73,88),pink=Color.FromArgb(255,146,139);
 static void Oval(Graphics g,Color c,float x,float y,float w,float h,bool outline=false){
 using(var brush=new SolidBrush(c))g.FillEllipse(brush,x,y,w,h);
 if(outline)using(var pen=new Pen(ink,2.3f))g.DrawEllipse(pen,x,y,w,h);
 }
 static void Curve(Graphics g,Color c,float width,params float[] a){
 using(var p=new Pen(c,width)){p.StartCap=p.EndCap=LineCap.Round;g.DrawBezier(p,a[0],a[1],a[2],a[3],a[4],a[5],a[6],a[7]);}}
 static void Draw(Graphics g,double t,float stride,int face,bool run,bool push,float look){
 g.SmoothingMode=SmoothingMode.AntiAlias;
 if(face<0){g.TranslateTransform(128,0);g.ScaleTransform(-1,1);}
 Oval(g,Color.FromArgb(55,38,24,36),25,85,81,9);
 float swing=run?(float)Math.Sin(stride):0;
 float bob=run?-5*Math.Abs(swing):(float)Math.Sin(t*3)*1.3f;
 float tail=10*(float)Math.Sin(t*4);
 g.TranslateTransform(0,bob);
 foreach(var c in new[]{ink,gold})Curve(g,c,c==ink?16:11,42,71,12,74,11,28+tail,26,37+tail);
 Curve(g,coal,11,19,39+tail,20,36+tail,23,35+tail,26,37+tail);
 Oval(g,coal,42-10*swing,72,17,15,true);Oval(g,coal,69+10*swing,72,16,15,true);
 Oval(g,milk,29,47,60,36,true);
 Oval(g,gold,31,51,24,23);Oval(g,coal,48,49,16,13);
 Oval(g,milk,31+14*swing,71+Math.Min(0,swing*6),19,17,true);
 bool paw=push||(!run&&t%4<.58);
 Oval(g,milk,paw?87:71-13*swing,paw?61:73-Math.Max(0,swing*6),paw?24:18,15,true);
 if(paw){Oval(g,pink,101,66,6,6);Oval(g,pink,98,64,3,3);}
 g.TranslateTransform(0,look+(paw?2:0));
 using(var path=new GraphicsPath()){
 float ear=(t%3.7<.18)?5:0;
 path.AddBezier(52,40,50,9+ear,53,8+ear,72,24);
 path.AddBezier(72,24,78,23,84,23,88,25);
 path.AddBezier(88,25,105,10,108,11,106,41);
 path.AddBezier(106,41,121,79,37,79,52,40);
 path.CloseFigure();
 g.FillPath(Brushes.FloralWhite,path);
 var state=g.Save();g.SetClip(path);
 Oval(g,coal,36,5,41,46);Oval(g,gold,85,4,37,45);
 Curve(g,pink,4,57,32,56,21+ear,57,21+ear,64,28);
 Curve(g,pink,4,96,29,102,21,102,21,101,33);
 g.Restore(state);
 using(var p=new Pen(ink,2.6f))g.DrawPath(p,path);
 }
 foreach(int x in new[]{71,95}){
 if(t%4.3<.14)Curve(g,ink,2.6f,x-4,49,x-1,46,x+2,46,x+4,49);
 else {Oval(g,ink,x-5,41+look*.5f,10,13);Oval(g,Color.White,x-3,43+look*.5f,4,4);}
 }
 Oval(g,pink,58,53,9,4);Oval(g,pink,99,53,8,4);
 Oval(g,ink,80,51,6,4);
 Curve(g,ink,1.7f,77,56,78,59,82,58,83,54);
 Curve(g,ink,1.7f,83,54,84,58,87,59,89,56);
 foreach(int i in new[]{0,6}){
 Curve(g,ink,1.5f,56,53+i,52,52+i,48,52+i,44,51+i*1.5f);
 Curve(g,ink,1.5f,108,52+i,111,51+i,114,51+i,117,50+i*1.5f);}
 }
 readonly Stopwatch clock=Stopwatch.StartNew();
 Timer timer=new Timer();NotifyIcon tray=new NotifyIcon();
 ToolStripMenuItem pause=new ToolStripMenuItem("暂停并隐藏"),pushOption=new ToolStripMenuItem("闲置时推鼠标");
 Random random=new Random();
 double last,prev,x,y,phase,end,dx,dy,px,py;
 int face=1,idle=60;
 Point expected;
 bool ready,active,raw;
 [DllImport("winmm.dll")] static extern uint timeBeginPeriod(uint ms);
 [DllImport("winmm.dll")] static extern uint timeEndPeriod(uint ms);
 [DllImport(G)] static extern IntPtr CreateDIBSection(IntPtr dc,ref Header info,uint usage,out IntPtr bits,IntPtr file,uint offset);
 [DllImport(G)] static extern bool GdiFlush();
 [StructLayout(LayoutKind.Sequential,Size=40)]
 struct Header {public int size,width,height;public short planes,bpp;}
 IntPtr dc,hb,old;
 Bitmap frame;
 Graphics canvas;
 bool precise;
 double fastUntil;
 void Pace(int ms){
 if(ms==10&&!precise)precise=timeBeginPeriod(1)==0;
 if(ms!=10&&precise){timeEndPeriod(1);precise=false;}
 
 if(timer.Interval!=ms)timer.Interval=ms;
 }
 void SetupFrame(){
 dc=CreateCompatibleDC(IntPtr.Zero);
 var info=new Header{size=40,width=128,height=-104,planes=1,bpp=32};
 IntPtr bits;
 hb=CreateDIBSection(dc,ref info,0,out bits,IntPtr.Zero,0);
 if(hb==IntPtr.Zero)throw new System.ComponentModel.Win32Exception();
 old=SelectObject(dc,hb);
 frame=new Bitmap(128,104,512,System.Drawing.Imaging.PixelFormat.Format32bppPArgb,bits);
 canvas=Graphics.FromImage(frame);
 }
 void FreeFrame(){
 canvas.Dispose();frame.Dispose();SelectObject(dc,old);DeleteObject(hb);DeleteDC(dc);
 }
 #if TEST
 int frames,failed;
 #endif
 void Cancel(){active=false;last=clock.Elapsed.TotalSeconds;}
 protected override void WndProc(ref Message m){
 if(m.Msg==255){
 Cancel();
 if(ready&&timer.Interval>10&&!pause.Checked)Pace(10);
 }
 base.WndProc(ref m);
 }
 Kitten(){
 FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;TopMost=true;Size=new Size(128,104);
 raw=RegisterRawInputDevices(new[]{new Device(2,Handle),new Device(6,Handle)},2,(uint)Marshal.SizeOf(typeof(Device)));
 var menu=new ContextMenuStrip();
 pause.CheckOnClick=pushOption.CheckOnClick=true;pushOption.Checked=pushOption.Enabled=raw;
 menu.Items.Add(pause);menu.Items.Add(pushOption);
 var times=new ToolStripMenuItem("闲置多久开始推");menu.Items.Add(times);
 foreach(int seconds in new[]{15,60,180,300}){
 int delay=seconds;
 var item=new ToolStripMenuItem(delay+" 秒");item.Checked=delay==idle;
 item.Click+=delegate{foreach(ToolStripMenuItem other in times.DropDownItems)other.Checked=false;item.Checked=true;idle=delay;Cancel();};
 times.DropDownItems.Add(item);}
 menu.Items.Add("退出小猫",null,delegate{Application.Exit();});
 menu.Opening+=delegate{Cancel();};
 tray.ContextMenuStrip=menu;tray.Text="米粒 · 右键设置或退出";
 using(var bmp=new Bitmap(128,104)){
 using(var g=Graphics.FromImage(bmp))Draw(g,1,0,1,false,false,0);
 using(var crop=bmp.Clone(new Rectangle(46,9,64,64),bmp.PixelFormat)){
 var h=crop.GetHicon();tray.Icon=(Icon)Icon.FromHandle(h).Clone();DestroyIcon(h);}}
 tray.Visible=true;tray.DoubleClick+=delegate{pause.Checked=!pause.Checked;Cancel();};
 SetupFrame();timer.Tick+=Tick;Pace(10);timer.Start();
 Application.ApplicationExit+=delegate{timer.Stop();Pace(350);FreeFrame();tray.Visible=false;tray.Icon.Dispose();tray.Dispose();menu.Dispose();Dispose();};
 }
 static double Clamp(double a,double lo,double hi){return Math.Max(lo,Math.Min(hi,a));}
 void Tick(object sender,EventArgs args){
 double t=clock.Elapsed.TotalSeconds,dt=Clamp(t-prev,0,.065);prev=t;
 Point p;
 if(pause.Checked||Full()||!GetCursorPos(out p)){
 if(Visible)Hide();Cancel();Pace(350);ready=false;return;}
 var b=Screen.FromPoint(p).WorkingArea;
 #if TEST
 p=new Point(b.Left+b.Width/2+(int)(300*Math.Sin(t*5)),b.Top+b.Height/2+(int)(200*Math.Cos(t*5)));
 #endif
 if(p!=expected)fastUntil=t+.22;
 if(!ready){x=p.X-140;y=p.Y+50;ready=true;expected=p;}
 if(p!=expected||GetAsyncKeyState(1)<0||GetAsyncKeyState(2)<0||GetAsyncKeyState(4)<0||!pushOption.Checked)Cancel();
 if(active&&t>=end)Cancel();
 if(!active&&t-last>=idle&&b.Contains(p)){
 active=true;end=t+5;px=p.X;py=p.Y;
 dx=(p.X<b.Left+b.Width/2?1:-1)*90;dy=(random.NextDouble()-.5)*120;
 }
 if(active)face=dx>0?1:-1;
 else if(p.X<b.Left+120)face=-1;
 else if(p.X>b.Right-120)face=1;
 else if(Math.Abs(p.X-x)>10)face=p.X>x?1:-1;
 double tx=p.X-face*(active?44:66),ty=p.Y-(active?16:0);
 tx=Clamp(tx,b.Left+53,b.Right-54);ty=Clamp(ty,b.Top+40,b.Bottom-40);
 double ax=tx-x,ay=ty-y,d=Math.Sqrt(ax*ax+ay*ay);
 bool pushing=active&&d<4;
 if(pushing){
 if(px<=b.Left+105)dx=Math.Abs(dx);
 if(px>=b.Right-106)dx=-Math.Abs(dx);
 if(py<=b.Top+65)dy=Math.Abs(dy);
 if(py>=b.Bottom-66)dy=-Math.Abs(dy);
 double mx=dx*dt,my=(dy+24*Math.Sin(t*4))*dt;
 px=Clamp(px+mx,b.Left,b.Right-1);py=Clamp(py+my,b.Top,b.Bottom-1);
 Point check;
 if(GetCursorPos(out check)&&check==p&&SetCursorPos((int)px,(int)py)){
 p=new Point((int)px,(int)py);x=p.X-face*44;y=p.Y-16;phase+=dt*13;
 }else Cancel();
 }else{
 double step=Math.Min(d,dt*Math.Min(640,60+d*5));
 if(d>.1){x+=ax*step/d;y+=ay*step/d;phase+=step*.062;}
 }
 expected=p;
 x=Clamp(x,b.Left+53,b.Right-54);y=Clamp(y,b.Top+40,b.Bottom-40);
 bool run=pushing||d>5;
 Pace(run||t<fastUntil?10:50);
 GdiFlush();
 canvas.ResetTransform();
 canvas.Clear(Color.Transparent);
 Draw(canvas,t,(float)phase,face,run,pushing,(float)Clamp((p.Y-y)/25,-4,4));
 canvas.Flush(FlushIntention.Sync);
 Point pos=new Point((int)Math.Round(x)-64,(int)Math.Round(y)-52),zero=Point.Empty;
 Size sz=frame.Size;int blend=0x01ff0000;
 if(!UpdateLayeredWindow(Handle,IntPtr.Zero,ref pos,ref sz,dc,ref zero,0,ref blend,2)){
 #if TEST
 failed++;
 #endif
 return;
 }
 #if TEST
 frames++;
 #endif
 if(!Visible)Show();
 }
 [STAThread]static void Main(string[] args){
 if(args.Length>0&&args[0]=="preview"){
 using(var bmp=new Bitmap(512,104)){
 for(int i=0;i<4;i++)using(var g=Graphics.FromImage(bmp)){g.TranslateTransform(i*128,0);Draw(g,1+i,i*1.5f,i==2?-1:1,i!=0,i==3,0);}
 bmp.Save("preview.png");}return;}
 bool first;
 using(var mutex=new System.Threading.Mutex(true,"MiliCat_57D9",out first)){
 if(!first)return;SetProcessDPIAware();Application.EnableVisualStyles();
 var cat=new Kitten();
 #if TEST
 cat.pushOption.Checked=false;
 var test=new Timer();test.Interval=5000;int n=0;
 test.Tick+=delegate{
 Console.WriteLine("raw="+cat.raw+" visible="+cat.Visible+" full="+Full());
 Console.WriteLine("frames="+cat.frames+" seconds="+cat.clock.Elapsed.TotalSeconds+" failed="+cat.failed);
 if(n==0){test.Interval=500;simFull=true;}
 if(n==1)simFull=false;
 if(n==2)cat.pause.Checked=true;
 if(++n==4)Application.Exit();};
 test.Start();
 #endif
 Application.Run();GC.KeepAlive(cat);}
 }
}





