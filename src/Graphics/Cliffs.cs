using System;
using System.Drawing;

partial class Art
{
    static readonly int[] lip = {0xffe6a1,0xc0fff5,0xffdb94,0xacebff,0xfff6d1};
    static readonly int[] mat = {0x56bda3,0x4ab6c1,0xec9460,0x7d9de1,0xffba70};
    static readonly int[] moss = {0x236673,0x236280,0x953c58,0x394680,0xb85b72};
    static readonly int[] rock = {0x41315a,0x273c67,0x492749,0x342e5a,0x633e5c};

    void Stone(Random r,int x,int y,int width,int h,int color)
    {
        int notch=r.Next(1,4),cut=r.Next(1,5);
        int bevel=Mix(color,mat[chapter],.14);
        int shadow=Mix(color,Ink,.56);
        for(int j=0;j<h;j++)
        {
            int l=Math.Max(0,notch-j)+Math.Max(0,j-h+3);
            int right=Math.Max(0,cut-h+j)+Math.Max(0,2-j);
            int span=width-l-right;
            if(span<=0)continue;
            R(x+l,y+j,span,1,j==0?bevel:j>=h-2?shadow:color);
            if(j>0 && j<notch+3)R(x+l,y+j,Math.Min(2,span),1,bevel);
            if(j>h/2)Dot(x+l+span-1,y+j,shadow);
        }
        if(width>10 && h>6)
        {
            R(x+3,y+2,r.Next(1,width/2),1,bevel);
            R(x+width/2,y+4,2,1,shadow);
        }
    }

    public void Terrain(Box b,int seed)
    {
        Random r=new Random(seed+153);
        int x=b.x,y=b.y,w=b.w,h=Math.Min(land.Height-y,b.h);
        if(h<=0)return;
        int dark=rock[chapter],rim=lip[chapter],leaf=mat[chapter],green=moss[chapter];
        R(x,y,w,h,Ink);
        // Keep the middle of large masses dark and concentrate texture near exposed edges.
        for(int j=2;j<h;)
        {
            int band=Math.Min(h-j,r.Next(8,19));
            for(int i=1;i<w-1;)
            {
                int n=Math.Min(w-i-1,r.Next(9,24));
                int depth=Math.Min(j,Math.Min(i,w-i-n)*2+10);
                int color=Mix(dark,Ink,Math.Min(.94,depth*.022+r.Next(4)*.1));
                if(n>3) Stone(r,x+i,y+j,n,band,color);
                i+=n;
            }
            j+=band;
        }
        for(int j=2;j<h;j++)
        {
            int color=Mix(green,dark,.72);
            if(r.Next(6)>0)Dot(x,y+j,color);
            if(r.Next(5)>0)Dot(x+w-1,y+j,color);
            if(j%9==0)
            {
                R(x+1,y+j,2,2,dark);
                R(x+w-3,y+j,2,2,dark);
            }
        }
        if(y==0)
        {
            R(x,y+h-2,w,2,dark);
            for(int i=2;i<w-1;i+=5)
            {
                int len=r.Next(3,14);
                R(x+i,y+h,1,len,green);
                R(x+i-1,y+h+len-3,2,3,leaf);
            }
            return;
        }
        int fringe=3;
        for(int i=0;i<w;i++)
        {
            int u=x+i;
            if(r.Next(4)==0)fringe=r.Next(3,Math.Min(10,h));
            R(u,y,1,fringe,green);
            R(u,y,1,fringe/2+1,leaf);
            R(u,y,1,r.Next(1,3),rim);
            if(i%3==0 && r.Next(3)!=0)
            {
                int blade=r.Next(2,5);
                R(u,y-blade,1,blade,leaf);
                Dot(u+1,y-blade,rim);
            }
            if(i%12==5 && h>15 && r.Next(3)!=0)
            {
                int len=r.Next(9,Math.Min(h,35));
                for(int k=3;k<len;k++)
                {
                    int dx=(int)Math.Round(Math.Sin(k*.34));
                    Dot(u+dx,y+k,green);
                    if(k%3==0)R(u+dx+(k%2==0?1:-2),y+k,2,2,k<11?leaf:green);
                }
            }
        }
        if(w>=29 && h>=16)
        {
            int patch=x+r.Next(5,w-6);
            for(int i=-4;i<=4;i+=2)
            {
                int top=y-r.Next(3,8);
                R(patch+i,top,1,y-top,green);
                R(patch+i-1,top,3,2,chapter==1?0x9eeaff:0xff7b83);
                Dot(patch+i,top-1,White);
            }
        }
    }

    void Air(int tick,int shift)
    {
        if(chapter==1)
        {
            for(int i=0;i<17;i++)
            {
                int x=fallsX-shift/2+(i%3==0?7+i%7:-12+i%15);
                int y=88-(int)(viewY*.05f)+(tick*(2+i%2)+i*31)%89;
                R(x,y,1,2+i%8,0x77bcd1);
            }
        }
        if(chapter==3)
        {
            for(int i=0;i<95;i++)
            {
                int y=(i*47+tick*(4+i%3))%233;
                int x=(i*131+i*i*31+460-y/2)%423;
                for(int k=0;k<4;k++)R(x-k,y+2*k,1,2,0x8383b8);
            }
        }
        else
        {
            for(int i=0;i<6;i++)
            {
                int x=(i*11+tick/3+95)%508-58;
                int y=61+(int)(Math.Sin(tick*.025+i)*4)+Math.Abs(i-3)*4;
                int wing=(int)Math.Round(Math.Sin(tick*.15+i));
                R(x-2,y-wing,2,1,hues[5]);
                R(x+1,y-wing,2,1,hues[5]);
                Dot(x,y,hues[5]);
            }
        }
    }

    void Wayside(int x,int y)
    {
        int stone=Mix(rock[chapter],0x9892ab,.39);
        R(x-5,y-3,11,3,Ink);
        R(x-4,y-4,9,2,stone);
        R(x-2,y-14,5,11,Ink);
        R(x-1,y-14,2,10,stone);
        R(x-5,y-19,11,9,Ink);
        R(x-3,y-17,7,5,0xd94e47);
        R(x-2,y-17,5,5,Gold);
        R(x-1,y-17,2,4,White);
        for(int i=0;i<5;i++)
        {
            R(x-7+i,y-18-i,15-2*i,1,Ink);
            Dot(x-7+i,y-18-i,stone);
        }
        R(x-1,y-25,3,3,stone);
        R(x-3,y-22,7,1,stone);
        Halo(x,y-14,24,0xff882f,8);
    }

    void Banner(int x,int y,bool lit,int t)
    {
        R(x-2,y-3,5,3,Ink);
        R(x,y-25,2,25,Ink);
        R(x,y-24,1,20,0xaa654e);
        int c=lit?Mint:Red;
        if(lit) Glow(x,y-24,5,Mint);
        Star(x,y-25,Gold,2);
        for(int j=0;j<16;j++)
        {
            double wave=Math.Sin(j*.4-t*.12);
            int py=y-22+(int)Math.Round(wave*j/8.0);
            int notch=Math.Max(0,j-11);
            R(x+2+j,py-1,1,11,Ink);
            R(x+2+j,py,1,9,lit?0x218879:0xa1264e);
            R(x+2+j,py,1,7-notch,wave<-.2?(lit?0x47d5ac:0xe24357):c);
            if(j<10) Dot(x+2+j,py,lit?White:Gold);
        }
        Star(x+8,y-18,White,2);
    }
}
