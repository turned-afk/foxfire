using System;
using System.Drawing;
#if SDL
using Bitmap = SkiaSharp.SKBitmap;
#endif

partial class Art
{
    // One cached backdrop per visit. Structural walls and walkable floors live in land.
    readonly Bitmap hall = new Bitmap(640,384);
    int interior, offset;
    void BuildInterior(Room room)
    {
        interior = room == Room.trails[1] || !room.Trail && location>=3 && location<=5 ? 1 :
                   room == Room.trails[2] || !room.Trail && location>=6 && location<=8 ? 2 : 0;
        if(interior==0) return;
        chapter=interior;
        hues=skies[chapter];
        offset=room.Trail ? 0 : (location*47)%120;
        Random r=new Random(77+location);
        using(g=Graphics.FromImage(hall))
        {
            g.Clear(Color.Black);
            if(interior==1) Cistern(r);
            else Temple(r);
            // Shade the edges of the shaft, keeping the light behind the path.
            for(int i=0;i<30;i++)
            {
                Wash(0,i*2,640,2,Ink,140-i*4);
                Wash(0,382-i*2,640,2,Ink,154-i*5);
            }
        }
    }

    // A counterweight hoist marks the long elevator shaft.
    void Hoist(Room r)
    {
        foreach(Box b in r.blocks)
        {
            if(b.dy>=-50) continue;
            int x=b.x+b.w/2,y=b.y+b.dy-49;
            for(int j=-1;j<=1;j+=2)
            {
                R(x+18*j-2,y,4,b.y-y,0x1a253e);
                for(int v=y+5;v<b.y;v+=11) R(x+18*j-2,v,4,3,0x486076);
            }
            Disc(x,y,24,0x13203a);
            Disc(x,y,21,0x486076);
            Disc(x,y,18,0x1a2841);
            Disc(x,y,4,0x6a908d);
        }
    }
    void TurnWheel(World w)
    {
        foreach(Box b in w.room.blocks)
        {
            if(b.dy>=-50) continue;
            int x=b.x+b.w/2,y=b.y+b.dy-49;
            double spin=(b.At(w.t).y-y)*.051;
            for(int j=0;j<8;j++)
            {
                double a=spin+j*Math.PI/4;
                for(int k=4;k<19;k++)
                    R(x+(int)(k*Math.Cos(a))-1,y+(int)(k*Math.Sin(a))-1,2,2,0x44637b);
            }
        }
    }
    void HangSilk(int x,int y,int length)
    {
        // Woven fox crest with a split tail.
        for(int i=-12;i<=12;i++)
        {
            int h=length+Math.Abs(i)/2;
            R(x+i,y,1,h,Math.Abs(i)==10 ? 0xb36548 : (i+12)%6<2 ? 0x6c223c:0x82273a);
            Dot(x+i,y+h-1,0xc97945);
        }
        R(x-15,y-2,31,3,0x2a182c);
        for(int j=0;j<7;j++)
        {
            int half=6-j;
            R(x-half,y+18+j,2*half+1,1,0xcf8058);
            if(j<5)
            {
                R(x-6,y+13+j,j+1,1,0xd78e58);
                R(x+6-j,y+13+j,j+1,1,0xd78e58);
            }
        }
        Dot(x-3,y+19,0x471933);
        Dot(x+3,y+19,0x471933);
        Star(x,y+33,0xeaab68,2);
    }
    void Cistern(Random r)
    {
        // Mortared vaults and shafts cut into a second gallery behind the water.
        for(int y=0;y<384;y+=12)
            for(int x=-(y%24);x<640;x+=26)
            {
                int stone=Mix(0x172239,0x2d4b68,r.NextDouble()*.57);
                R(x,y,25,11,stone);
                R(x+2,y,21,1,Mix(stone,0x578296,.13));
            if(r.Next(4)==0) R(x+4,y+2,r.Next(3,13),1,0x253751);
            }
        for(int row=0;row<2;row++)
        for(int x=73;x<710;x+=154)
        {
            int y=93+row*184;
            Disc(x,y,70,0x151a32);
            Disc(x,y,68,0x304966);
            Disc(x,y,61,0x17213b);
            for(int j=0;j<=16;j++)
            {
                double a=Math.PI*j/16;
                for(int k=58;k<=68;k++)
                    R(x+(int)(k*Math.Cos(a)),y-(int)(k*Math.Sin(a)),2,1,0x17213b);
            }
            R(x-61,y,123,89,0x17213b);
            Disc(x,y,55,0x254967);
            R(x-55,y,111,85,0x254967);
            for(int k=-54;k<=54;k++)
            {
                int h=(int)Math.Sqrt(55*55-k*k);
                int depth=Math.Abs(k);
                R(x+k,y-h,1,h+84,Mix(0x32788c,0x1d3456,depth/55.0));
                if(k%7==0) R(x+k,y-h,3,r.Next(6,23),0x1c3455);
                if(k%5==1) R(x+k,y-h+1,1,r.Next(12,35),0x254361);
            }
            // Distant arched drain, recessed steps and ripples.
            Disc(x,y+47,32,0x203357);
            Disc(x,y+47,27,0x14203e);
            R(x-27,y+47,55,34,0x14203e);
            for(int j=-22;j<=22;j+=8) R(x+j,y+24,3,56,0x213553);
            R(x-55,y+70,111,15,0x285374);
            for(int j=0;j<57;j++) R(x+r.Next(-53,42),y+r.Next(70,84),r.Next(3,13),1,0x408294);
            int u=x-31+row*56;
            for(int j=-8;j<9;j++)
            {
                int top=y-23+r.Next(5);
                R(u+j,top,1,y+76-top,Math.Abs(j)<7 ? (j%3==0?0x5da2ab:0x4689a4) : 0x376f89);
            }
            R(u-12,y-27,25,7,0x243b59);
            R(u-14,y-28,28,2,0x598093);
            for(int j=0;j<24;j++) Disc(u+r.Next(-14,15),y+74+r.Next(4),r.Next(1,5),0x60b1b9);
            Halo(u,y+65,65,0x49ffdd,10);
            for(int j=-1;j<=1;j+=2)
            {
                int c=x+j*66;
                R(c-8,y,17,90,0x192641);
                R(c-5,y,9,90,0x273b57);
                R(c-5,y,2,90,0x355574);
                for(int k=0;k<3;k++) R(c-12+k*2,y+4*k,24-4*k,3,0x3c6177);
                for(int k=0;k<4;k++)R(c-8,y+18+k*20,17,2,0x192641);
                R(c-11,y+77,22,10,0x304566);
            }
        }
        Wash(0,0,640,384,0x0f173a,60);
    }

    void Temple(Random r)
    {
        R(0,0,640,384,0x27172e);
        for(int tier=0;tier<2;tier++)
        for(int x=92;x<744;x+=176)
        {
            int y=103+tier*183;
            R(x-85,y-69,171,140,0x522536);
            for(int j=-80;j<=80;j+=10) R(x+j,y-68,2,136,0x391b32);
            // Circular paper windows with a bamboo silhouette behind the lattice.
            Disc(x,y,64,0x23162a);
            Disc(x,y,59,0x995043);
            Disc(x,y,57,0x311a2c);
            for(int j=-54;j<=54;j++)
            {
                int span=(int)Math.Sqrt(54*54-j*j);
                R(x-span,y+j,span*2+1,1,Mix(0xffbb75,0xb54948,(j+54)/108.0));
            }
            for(int j=0;j<53;j++)
            {
                int px=x-45+j, py=y+22-j/2-(j>27?j-27:0);
                R(px,py,2,3,0x87343d);
                if(j%8==6)
                {
                    for(int t=0;t<13;t++)
                    {
                        R(px+t,py-t*2,2,3,0x963c41);
                        if(t%3==0)
                        {
                            Disc(px+t-2,py-t*2,3,0xcc5b48);
                            Dot(px+t-1,py-t*2,0xffcf84);
                        }
                    }
                }
            }
            for(int j=-45;j<=45;j+=15)
            {
                int h=(int)Math.Sqrt(54*54-j*j);
                R(x+j-1,y-h,3,h*2+1,0x6a2a3a);
                R(x-h,y+j,h*2+1,2,0x6a2a3a);
            }
            Halo(x,y,105,0xff793e,12);
            for(int i=-1;i<=1;i+=2)
            {
                int u=x+80*i;
                R(u-9,y-94,19,188,0x221429);
                R(u-5,y-94,11,188,0x702d38);
                R(u-5,y-94,2,188,0xb44b3f);
                for(int j=-1;j<=1;j+=2)
                {
                    R(u-10,y+j*56,21,9,0x28172c);
                    R(u-9,y+j*56,19,2,0xc17b4b);
                }
            }
            R(x-88,y-90,176,22,0x27172b);
            R(x-88,y-80,176,5,0x79303a);
            R(x-88,y-72,176,1,0xcb794b);
            for(int i=0;i<32;i++)
            {
                R(x-68+i,y-67,4,34-i,0x371c31);
                R(x+64-i,y-67,4,34-i,0x371c31);
            }
            R(x-88,y+64,176,21,0x2b172d);
            for(int n=-81;n<83;n+=9) R(x+n,y+48,3,19,0x39192d);
            R(x-87,y+47,174,4,0x5e2634);
            R(x-87,y+47,174,1,0xbd5c42);
            if((x/176+tier)%2==0) HangSilk(x+78,y-67,r.Next(71,112));
            if((x/176+tier+location)%4==2)
            {
                for(int j=-52;j<=52;j+=5)
                {
                    int h=(int)Math.Sqrt(54*54-j*j);
                    R(x+j,y-h,4,h+24,0x6a2a3a);
                }
                HangSilk(x,y-64,82);
            }
            for(int j=0;j<10;j++)
                Dot(x+r.Next(-66,67),y+r.Next(-61,65),0xe57d56);
        }
        Wash(0,0,640,384,0x220f30,102);
    }
    void InteriorBack(int tick,bool detail)
    {
        int dx=offset+(int)(viewX*.415f), dy=(int)(viewY*.44f);
        g.DrawImageUnscaled(hall,-dx,-dy);
        if(!detail) return;
        if(interior==1)
        {
            for(int j=0;j<=1;j++)
                for(int x=42+j*56;x<640;x+=154)
                    for(int k=0;k<10;k++)
                    {
                        int u=x-dx+(k*7)%13-6;
                        int v=75+j*184+(tick*2+17*k)%85-dy;
                        R(u,v,1,2+k%6,0x70adb7);
                    }
        }
        for(int j=0;j<37;j++)
        {
            int x=(j*191+tick/5)%414-7;
            int y=(j*57+4600-(tick/7)%230)%230;
            if((tick/14+j)%5<3) Dot(x,y,interior==1 ? 0x74c9cf : 0xf3a764);
        }
    }

    // The top eighteen pixels are the solid ceiling in the movement model.
    void Rafters(Room room)
    {
        int light=interior==1 ? 0x416986:0x9b443c;
        int trim=interior==1 ? 0x25365a:0x56263a;
        int width=room.width;
        R(0,0,width,18,Ink);
        R(0,7,width,6,trim);
        R(0,12,width,1,light);
        for(int x=6;x<width;x+=26)
        {
            R(x,5,12,11,Ink);
            R(x+2,6,7,7,trim);
            R(x+3,7,4,1,light);
        }
        for(int i=0;i<2;i++)
        {
            int x=i*(width-5);
            R(x,0,5,room.height,Ink);
            R(x+2,10,1,room.height,trim);
            for(int j=0;j<48;j++)
                R(i==0?j:width-1-j,14,1,(48-j)*(48-j)/66,Ink);
        }
        Random rng=new Random(481+location);
        for(int x=51;x<width-25;x+=rng.Next(85,150))
        {
            int len=rng.Next(12,43);
            R(x,16,1,len,Ink);
            if(interior==1)
            {
                for(int i=0;i<len;i+=5) R(x-1,17+i,3,3,trim);
                R(x-4,16+len,9,4,Ink);
                Glow(x,24+len,6,Mint);
                R(x-2,20+len,5,6,0x40b9c9);
                R(x-1,20+len,2,6,0xb8ffe1);
                R(x-4,26+len,9,2,Ink);
            }
            else Lantern(x,16+len);
        }
    }
    void InteriorFloor(Box b)
    {
        int x=b.x,y=b.y,w=b.w,h=b.h;
        if(interior==1)
        {
            Terrain(b,x+y);
            if(y>0)
            {
                R(x,y,w,2,0xb6fcf1);
                R(x,y+3,w,2,0x228b9f);
                for(int i=3;i<w-3;i+=14) R(x+i,y+2,2,4,0x225076);
            }
            return;
        }
        h=Math.Min(h,land.Height-y);
        R(x,y,w,h,Ink);
        for(int j=2;j<h-1;j+=13)
        {
            int height=Math.Min(11,h-j-1);
            R(x+2,y+j,w-4,height,j<26 ? 0x522538:0x301b32);
            R(x+2,y+j,w-4,1,j<26 ? 0x8c3d3b:0x422337);
            for(int i=12+(j%3)*9;i<w-2;i+=39)
                R(x+i,y+j,1,height,0x231427);
        }
        for(int i=3;i<w-7;i+=35)
        {
            R(x+i,y+3,5,h-3,0x361a2b);
            R(x+i,y+3,1,h-3,0x712637);
            R(x+i,y+5,4,2,0xc27746);
            Dot(x+i+1,y+5,Gold);
        }
        if(y==0) { R(x,h-3,w,2,0x9e4340); return; }
        R(x,y,w,2,0xffdc91);
        R(x,y+2,w,2,0xc55942);
        for(int i=12;i<w-1;i+=17) R(x+i,y,1,3,0xaf5251);
    }
}
