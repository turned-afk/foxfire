using System;

partial class Art
{
    void Ring(int x,int y,int rx,int ry,int color)
    {
        for(int i=0;i<rx*7;i++)
        {
            double a=2*Math.PI*i/(rx*7);
            Dot(x+(int)Math.Round(rx*Math.Cos(a)),y+(int)Math.Round(ry*Math.Sin(a)),color);
        }
    }

    // The tiny star and the threshold remain consistent from valley to valley.
    void Sanctuary(int x,int y,int index)
    {
        if(chapter==0) { Shrine(x,y,index); return; }
        if(chapter==1)
        {
            for(int j=0;j<3;j++)
            {
                int radius=26-j*6;
                int color=j==0?0x14223c:j==1?0x467292:Ink;
                Disc(x,y-20,radius,color);
                R(x-radius,y-20,2*radius+1,20,color);
            }
            for(int k=0;k<=10;k++)
            {
                double a=k*Math.PI/10;
                int u=x+(int)(23*Math.Cos(a)), v=y-20-(int)(23*Math.Sin(a));
                Disc(u,v,3,0x354c6d);
                Dot(u-1,v-1,0x80b6c0);
            }
            for(int side=-1;side<=1;side+=2)
            {
                int u=x+side*21;
                R(u-5,y-23,11,23,0x213452); R(u-3,y-20,6,16,0x537395);
                R(u-6,y-23,13,3,0x8e6959); R(u-5,y-23,11,1,Gold);
                Glow(u,y-13,6,Mint);
                R(u-1,y-17,3,9,Mint);
            }
            for(int j=-10;j<=10;j+=5) R(x+j,y-28,2,6,0x536283);
            R(x-15,y-28,31,2,0xa36954);
            R(x-11,y-2,23,2,0x599aab);
        }
        else if(chapter==2)
        {
            R(x-19,y-38,39,38,Ink);
            for(int i=-1;i<=1;i+=2)
            {
                R(x+i*15-5,y-37,11,37,0xaa3e3a);
                for(int n=0;n<4;n++)R(x+i*15-4+2*n,y-36,1,36,0x6a2330);
                R(x+i*21,y-38,1,30,Gold);
                Lantern(x+i*23,y-20);
            }
            for(int n=0;n<2;n++)
            {
                int width=30-9*n;
                for(int j=-width;j<=width;j++)
                {
                    int h=y-36-n*13-(width-Math.Abs(j))/3-Math.Max(0,Math.Abs(j)-width+5);
                    R(x+j,h,1,7,0x28172e);
                    R(x+j,h,1,2,j%4==0?0xe17948:0x9d4246);
                    Dot(x+j,h+6,Gold);
                }
            }
            R(x-1,y-62,3,10,Gold);
            Star(x,y-62,Gold,3);
        }
        else if(chapter==3)
        {
            // Canvas wind shelter with a ridge pole, guy ropes and snow.
            Stroke(x-34,y-2,x,y-46,1,Ink); Stroke(x+34,y-2,x,y-46,1,Ink);
            R(x,y-61,2,44,Ink);
            for(int j=0;j<16;j++) R(x+j,y-60+j/7,1,8-j/3,0xd94757);
            for(int j=-29;j<=29;j++)
            {
                int top=y-47+Math.Abs(j)*5/4;
                int edge=Math.Abs(j);
                R(x+j,top,1,y-top,edge>22?0x623451:edge>15?0x974257:0xb54a4f);
                R(x+j,top,1,3,0xc0e0ec);
                if(edge<14) R(x+j,y-34+edge,1,34-edge,Ink);
            }
            for(int i=-1;i<=1;i+=2)
            {
                Stroke(x,y-36,x+i*20,y-3,2,0xffac69);
                R(x+i*25-1,y-19,3,19,Ink);
                Lantern(x+i*25,y-15);
            }
        }
        else
        {
            Glow(x,y-26,15,0xffb565);
            Disc(x,y-23,25,0x593755); Disc(x,y-23,21,0x27203e);
            R(x-16,y-20,33,20,0x27203e);
            for(int i=-1;i<=1;i+=2)
            {
                R(x+i*19-3,y-25,7,25,0x86445b);
                R(x+i*19-1,y-24,2,22,Gold);
            }
            Ring(x,y-23,23,23,Gold); Ring(x,y-23,29,29,0x763551);
            Ring(x,y-23,13,30,0xffaa62);
            for(int j=0;j<10;j++)
            {
                double a=Math.PI*j/5;
                Star(x+(int)(29*Math.Cos(a)),y-23+(int)(29*Math.Sin(a)),Gold,2);
            }
            for(int j=0;j<13;j++) Dot(x+j*19%25-12,y-11-j*7%25,0xc298c3);
            R(x-19,y-5,39,5,0x342140);
            R(x-19,y-5,39,1,Gold);
        }
        R(x-5*index-5,y-42,11+index*10,8,Ink);
        for(int j=0;j<=index;j++) Star(x-5*index+j*10,y-38,Gold,2);
    }

    void Observatory(int x,int y,int rad)
    {
        // A faded astronomical instrument beyond the playable layer.
        int dark=0x774362,light=0xbd6b65;
        for(int j=0;j<3;j++) Ring(x,y,rad-j,rad-j,j==1?light:dark);
        Ring(x,y,rad-8,rad-8,dark);
        Ring(x,y,rad/2,rad-8,light);
        Ring(x,y,rad-8,rad/3,light);
        for(int j=0;j<32;j++)
        {
            double a=Math.PI*j/16;
            int u=x+(int)((rad-5)*Math.Cos(a)),v=y+(int)((rad-5)*Math.Sin(a));
            if(j%4==0) { Disc(u,v,3,dark); Star(u,v,Gold,1); }
            else R(u,v,2,2,dark);
        }
        Disc(x,y,10,dark); Disc(x,y,8,light);
        Disc(x,y,6,0xffbf78); Disc(x+2,y-2,5,light);
        for(int j=12;j<rad-10;j+=6)
        {
            Dot(x+j,y,dark); Dot(x-j,y,dark);
            Dot(x,y+j,dark); Dot(x,y-j,dark);
        }
    }
    void Chain(int x,int y,int length)
    {
        for(int j=0;j<length;j+=5)
        {
            R(x-1,y+j,3,5,0x321f40);
            R(x,y+j+1,1,3,0xbb7479);
            R(x,y+j+4,1,3,Ink);
        }
        Star(x,y+length,Gold,2);
    }
    void Ropeway(int x,int y,int u,int v,int along)
    {
        Stroke(x,y,u,v,1,0x332448);
        Stroke(x,y+4,u,v+4,1,0x332448);
        int a=x+(u-x)*along/100,b=y+(v-y)*along/100;
        R(a-5,b-2,10,7,0x201e3c);R(a-1,b,3,19,0x302142);
        R(a-14,b+14,29,26,0x221b36);
        R(a-12,b+16,25,22,0x873a4e);
        R(a-14,b+12,29,3,0x929fbe);
        for(int j=-10;j<=8;j+=8)
        {
            R(a+j-1,b+17,8,12,0x372345);
            R(a+j,b+18,6,9,0xc47a59);
            R(a+j,b+22,6,5,0xf4b261);
        }
        R(a-10,b+34,22,1,0xd37662);
        Glow(a,b+22,9,Gold);
    }

    void Perch(World w,int x,int y,int t)
    {
        if(x<viewX-50 || x>viewX+450 || y<viewY || y>viewY+300) return;
        int distance=Math.Abs((int)w.x+4-x)+Math.Abs((int)w.y+13-y);
        int lift=Math.Max(0,55-distance);
        int dir=x<w.x?-1:1;
        int a=x+dir*lift/2,b=y-4-lift;
        R(a-2,b,5,3,0x222141);
        R(a+dir-1,b-2,3,3,0x282041);
        R(a-2,b,4,2,0x889cc0);
        Dot(a+dir,b-2,White);
        Dot(a+dir*3,b-1,Gold);
        int wing=lift>0 ? (int)Math.Round(Math.Sin(t*.57)*3) : 1;
        Stroke(a,b,a-dir*4,b-wing,1,0x292041);
        if(lift==0) Dot(a,b+3,Ink);
    }
}
