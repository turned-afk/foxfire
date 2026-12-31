using System;

partial class Art
{
    void TrailSign(int x,int y,Box destination,bool open)
    {
        int a=x,b=y-18;
        R(a-2,b,5,18,Ink);
        R(a-1,b,2,18,0xb66049);
        R(a-4,y-2,9,2,Ink);
        Disc(a,b,9,Ink);
        Disc(a,b,8,0x904047);
        Disc(a,b,7,0x351e37);
        double angle=Math.Atan2(destination.y-y,destination.x-x);
        double c=Math.Cos(angle),s=Math.Sin(angle);
        int color=open ? Mint : Gold;
        for(int i=-4;i<=4;i++)
        {
            int u=a+(int)Math.Round(c*i), v=b+(int)Math.Round(s*i);
            R(u,v,2,2,color);
            if(i<0) continue;
            for(int j=-1;j<=1;j+=2)
                R(u-(int)Math.Round(j*s*(4-i)),v+(int)Math.Round(j*c*(4-i)),2,2,color);
        }
    }
    void Windmill(int x,int y,int t,int side)
    {
        int cy=y-43;
        for(int j=0;j<39;j++)
        {
            int half=2+j/6;
            R(x-half,cy+j,2*half+1,1,0x252044);
            R(x-half,cy+j,2,1,0x7373a0);
            if(j%8==0)R(x-half,cy+j,2*half,2,0xa05b66);
        }
        R(x-9,y-5,19,5,Ink);
        for(int j=0;j<4;j++)
        {
            double a=side*t*.025+j*Math.PI/2;
            double u=Math.Cos(a),v=Math.Sin(a);
            for(int m=4;m<28;m++)
            {
                int px=x+(int)Math.Round(m*u),py=cy+(int)Math.Round(m*v);
                R(px,py,2,2,Ink);
                if(m<10) continue;
                for(int n=1;n<6;n++)
                    R(px-(int)(n*v),py+(int)(n*u),2,2,m==25?0xffd49d:m<25?0xb05569:0x814361);
            }
        }
        Disc(x,cy,6,Ink); Disc(x,cy,4,0xab5553); Star(x,cy,Gold,3);
        for(int i=0;i<5;i++)
        {
            int px=x+side*(12+(i*15+t*2)%73);
            R(px,cy+i*7-11,i*2+2,1,0xcac9f9);
        }
    }
    void Bell(int x,int y,int time)
    {
        R(x-17,y-38,35,4,Ink); R(x-18,y-39,37,2,0xb84841);
        for(int i=-1;i<=1;i+=2)
        {
            R(x+i*13-2,y-36,4,36,0x351930);
            R(x+i*13-2,y-32,2,30,0x9f4245);
            R(x+i*13-3,y-4,6,4,Ink);
        }
        int dx=(int)(Math.Sin(time*.4)*time/9);
        Stroke(x,y-35,x+dx,y-28,2,Gold);
        x+=dx;
        Disc(x,y-21,8,Ink); Disc(x,y-21,7,0x996149);
        R(x-7,y-21,15,7,0x8e5849); R(x-5,y-25,3,11,0xd78e55);
        R(x-10,y-15,21,4,Ink); R(x-9,y-14,19,2,Gold);
        Star(x+2,y-20,Gold,2); R(x-1,y-11,3,7,Red);
    }
    void Fountain(int x,int y,int t,int pulse)
    {
        R(x-13,y-6,27,6,Ink); R(x-12,y-5,25,2,0x7087aa);
        for(int j=-9;j<=9;j+=3) R(x+j,y-4,1,4,0x37bfc8);
        R(x+6,y-19,4,14,0x5f4853);
        Disc(x+8,y-17,7,Ink); Disc(x+8,y-17,6,0xe25b49); Disc(x+8,y-17,4,0x38223f);
        R(x+7,y-21,2,9,0xe25b49); R(x+4,y-18,9,2,0xe25b49);
        int h=pulse>0 ? Math.Min(190,Math.Min(45-pulse,pulse)*13) : 14;
        if(pulse>0)
        {
            R(x-9,y-h-5,10,h,0x358eb3);
            R(x-7,y-h-5,5,h,0x67d3d4);
            for(int j=0;j<8;j++) Disc(x-13+j*3,y-h+(t+j*5)%9-9,3,0xbaede2);
        }
        for(int j=0;j<14;j++)
        {
            int px=x-9+j%10;
            int k=(t*3+j*13)%h;
            R(px,y-7-k,1,2,Mint);
            if(pulse>0) R(px,y-7-k,1,Math.Min(k+1,17),0x579fbe);
        }
    }
    void Mirror(int x,int y,int t,int pair)
    {
        int col=pair==0?Mint:0xf9a8ff;
        Glow(x,y-24,12,col);
        for(int j=-19;j<=19;j++)
        {
            int half=(int)Math.Sqrt(361-j*j)*2/3;
            R(x-half-3,y+j-24,2*half+7,1,Ink);
            R(x-half-2,y+j-24,2*half+5,1,Gold);
            R(x-half-1,y+j-24,2*half+3,1,Mix(0x282056,col,.18+.12*Math.Cos(j*.32+t*.06)));
            if(half>1 && j%3==0) Dot(x+(int)(half*Math.Sin(t*.07+j)),y+j-24,col);
        }
        for(int j=-1;j<=1;j+=2)
        {
            R(x+j*16-1,y-31,3,30,Ink);
            Star(x+j*16,y-32,col,3);
        }
        R(x-19,y-5,39,5,0x663456);
        R(x-19,y-5,39,2,Gold);
        Star(x,y-24,col,4);
    }
    void Features(World w,int tick)
    {
        Room r=w.room;
        if(chapter==0)
        {
            Perch(w,97,360,tick); Perch(w,396,288,tick+2);
            Perch(w,510,134,tick+4); Perch(w,628,492,tick);
            Perch(w,730,297,tick+3);
        }
        if(w.sail>0)
            for(int j=0;j<7;j++)
            {
                int px=(int)w.x-7-(tick*3+j*17)%40;
                R(px,(int)w.y+3*j-4,5+j,1,j%3==0?White:0x9de7ef);
            }
        foreach(Box p in r.posts)
            if(p.x>viewX-15 && p.x<viewX+416 && p.y>viewY && p.y<viewY+256)
                TrailSign(p.x,p.y,r.Direction(p,w.lit),w.Open);
        for(int i=0;i<r.sites.Length;i++)
        {
            Site p=r.sites[i];
            if(p.x<viewX-40 || p.x>viewX+445) continue;
            int pulse=w.active==i?w.pulse:0;
            switch(p.kind)
            {
            case Feature.Bell: Bell(p.x,p.y,pulse); break;
            case Feature.Fountain: Fountain(p.x,p.y,tick,pulse); break;
            case Feature.Sail: Windmill(p.x,p.y,tick,Math.Sign(p.link-p.x)); break;
            case Feature.Mirror: Mirror(p.x,p.y,tick,i/2); break;
            case Feature.Silk:
                R(p.x-10,p.link-7,21,6,Ink);
                R(p.x-9,p.link-6,19,2,Gold);
                for(int y=p.link-2;y<p.y-7;y++)
                {
                    int u=p.x+(int)(Math.Sin(tick*.04+y*.04)*(w.rope==i ? 1:3));
                    R(u-3,y,7,1,0x722331);
                    R(u-2,y,4,1,y%20==1 ? Gold:0xf65348);
                    Dot(u-2,y,0xffac6c);
                }
                Star(p.x,p.link+3,Gold,4);
                break;
            }
        }
        if(w.flowers)
            for(int j=r.petals;j<r.blocks.Count;j++)
            {
                Box b=r.blocks[j];
                R(b.x,b.y,b.w,b.h,0x632347);
                R(b.x,b.y,b.w,2,0xffdfa1);
                for(int k=2;k<b.w-2;k+=5)
                {
                    Disc(b.x+k,b.y+5,3,0xe65579);
                    R(b.x+k-2,b.y+3,4,2,0xff9a9d);
                }
                Star(b.x+(tick/2+j*13)%b.w,b.y-3,Gold,1);
            }
    }
}
