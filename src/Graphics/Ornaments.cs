using System;

partial class Art
{
    // World-space silhouettes are baked once, away from moving and fragile floors.
    void Stroke(int x,int y,int u,int v,int size,int color)
    {
        int n=Math.Max(1,Math.Max(Math.Abs(u-x),Math.Abs(v-y)));
        for(int i=0;i<=n;i++) R(x+(u-x)*i/n,y+(v-y)*i/n,size,size,color);
    }

    void Sakura(int x,int y,int size,int seed)
    {
        Random r=new Random(seed);
        int bark=0x291937;
        // A bent trunk, forks, and clumps of petals with a sunlit rim.
        for(int i=0;i<size;i++)
        {
            int u=x+(int)(Math.Sin(i*.098)*6)-i/6;
            int w=5+(size-i)/13+Math.Max(0,6-i);
            R(u-w/2,y-i,w,1,bark);
            R(u-w/2,y-i,2,1,0x603048);
            if(i%4==0) Dot(u,y-i,0x91435b);
        }
        for(int i=0;i<8;i++)
        {
            int u=x-size/7+(i-4)*size/7, v=y-size+Math.Abs(i-4)*7+r.Next(-6,6);
            Stroke(x-6,y-size/2,u,v+10,4,bark);
            Stroke(u,v+10,u+6,v-3,2,bark);
            Stroke(u,v+8,u-13,v+1,2,bark);
            for(int j=0;j<10;j++)
            {
                int a=u+r.Next(-11,12), b=v+r.Next(-9,8), rad=r.Next(5,12);
                Disc(a,b+2,rad,0x572044);
                Disc(a,b,rad,0x902955);
                Disc(a,b-2,rad-2,0xbc4263);
                for(int k=0;k<12;k++)
                {
                    int dx=r.Next(-rad,rad+1);
                    int dy=(int)Math.Sqrt(rad*rad-dx*dx);
                    R(a+dx,b-dy+r.Next(5),r.Next(1,4),2,r.Next(5)==0?0xffaf8d:0xf97076);
                    Dot(a+dx,b+dy+r.Next(4),0xff8084);
                }
            }
            if(i==2 || i==6) { R(u,v+9,1,21,bark); Lantern(u,v+28); }
        }
        for(int i=0;i<31;i++) R(x+r.Next(-26,23),y-r.Next(1,5),r.Next(1,4),1,0xff8584);
    }

    void Fence(int x,int y,int w)
    {
        for(int j=0;j<=w;j+=9)
        {
            R(x+j-1,y-14,4,14,0x31203d);
            R(x+j,y-13,1,12,0x9e4c4e);
            R(x+j-1,y-15,4,2,0xcb7852);
        }
        R(x-2,y-10,w+4,3,0x4a2844);
        R(x-2,y-10,w+4,1,0x9d494b);
        R(x-2,y-5,w+4,1,0x6a364b);
    }

    void PrayerLine(int x,int y,int u,int v,int sag,bool banners)
    {
        for(int i=0;i<=u-x;i++)
        {
            double t=i/(double)(u-x);
            int py=y+(int)((v-y)*t+4*sag*t*(1-t));
            Dot(x+i,py,0x311d3a);
            if(i%15!=7) continue;
            if(banners)
            {
                for(int j=0;j<10;j++) R(x+i+j/3,py+1+j,10-j,1,(i/15)%3==0?0xf9b36b:0xc54850);
            }
            else
            {
                R(x+i-1,py,4,5+i%4,0x98405c);
                R(x+i,py+1,2,3+i%4,0xffcb9a);
                if(i%60==22) {R(x+i,py+3,1,14,Ink); Lantern(x+i,py+15);}
            }
        }
    }

    void Cairn(int x,int y)
    {
        for(int j=0;j<5;j++)
        {
            int w=10-j*2;
            int u=x+j%2*3-w;
            R(u,y-5,2*w,5,Ink);
            R(u+1,y-5,2*w-2,3,0x52527d);
            R(u+2,y-6,2*w-2,2,0x94bbd2);
            y-=5;
        }
    }
    void Quartz(int x,int y,int scale)
    {
        for(int i=-2;i<=2;i++)
        {
            int h=(7-2*Math.Abs(i))*scale;
            for(int j=0;j<h;j++)
            {
                int w=Math.Min(scale,(h-j+1)/2);
                int u=x+i*(scale+j/6);
                R(u-w,y-j,w*2+1,1,0x253558);
                R(u-w+1,y-j,w,1,j>h/2?0xa9d0eb:0x6187ae);
                R(u+1,y-j,w,1,0x5469a2);
                if(w==scale) Dot(u,y-j,0xe3f7ff);
            }
        }
    }

    void Books(int x,int y,int cols,int rows)
    {
        Random r=new Random(x+y);
        int[] spines={0x723545,0x93604a,0x3b4450,0x504552,0xa04d45};
        R(x-4,y-rows*21-5,cols*29+7,rows*21+5,0x27182b);
        for(int i=0;i<cols;i++) for(int j=0;j<rows;j++)
        {
            int u=x+i*29,v=y-j*21;
            R(u-2,v-20,2,20,0x794039);
            R(u-1,v-2,29,2,0x633435);
            if((i+j*2)%4==0)
            {
                for(int n=0;n<6;n++) {
                    int a=u+4+n%3*7, b=v-6-n/3*6;
                    Disc(a,b,3,0xb47250); Disc(a,b,1,0x50293b);
                }
            }
            else for(int n=0;n<6;n++)
            {
                int h=r.Next(9,17);
                R(u+1+n*4,v-h-2,3,h,spines[r.Next(5)]);
                R(u+1+n*4,v-h,3,1,0xc2835b);
            }
        }
        R(x-6,y-rows*21-6,cols*29+10,3,0x7d3636);
    }
    void Candles(int x,int y)
    {
        for(int j=0;j<3;j++)
        {
            int h=j==1?12:6+j;
            R(x+6*j,y-h,3,h,0xc56149);
            R(x+6*j,y-h,1,h,0xffac69);
            Glow(x+6*j,y-h-3,4,0xff7c38);
            R(x+6*j,y-h-4,2,4,Gold);
            Dot(x+6*j,y-h-3,White);
        }
    }
    void Pipe(int x,int y,int u,int v)
    {
        for(int j=0;j<8;j++)
        {
            int c=j==0||j==7?0x13182d:j==2?0x68768b:j<5?0x3c506e:0x283954;
            R(x,y+j,u-x+8,1,c);
            R(u+j,y+4,1,v-y,c);
        }
        for(int i=x+18;i<u;i+=42)
        {
            R(i,y-2,6,12,0x1c2034); R(i+1,y-1,3,10,0x875352); R(i+1,y+1,3,2,0xcb8759);
        }
        for(int i=y+12;i<v;i+=40) {R(u-2,i,12,5,0x222841); R(u-1,i,10,2,0x6c5459);}
        R(u-3,v,14,5,0x30374f);
        R(u-3,v,14,1,0xaa795e);
    }
    void Fungi(int x,int y)
    {
        Random r=new Random(x);
        for(int j=0;j<6;j++)
        {
            int h=r.Next(4,17), a=x+j*4;
            Stroke(a,y,a-3,y-h,1,0x5395ac);
            Glow(a-3,y-h,4,0x4dfbdc);
            R(a-7,y-h,8,2,0x2488af);
            R(a-6,y-h-2,6,2,0x42c8bb);
            R(a-5,y-h-3,3,2,0xb8ffe1);
        }
    }
    void Pillar(int x,int y,int h)
    {
        R(x-9,y-h,18,h,0x48365d);
        R(x-8,y-h,15,h,0x855570);
        for(int j=0;j<3;j++) R(x-7+j*5,y-h,2,h,0xb56d79);
        for(int j=0;j<2;j++)
        {
            int a=j==0?y-h:y-11;
            R(x-12,a,24,11,0x563554);
            R(x-11,a+2,22,6,0xb96760);
            R(x-12,a+2,24,1,0xffca79);
            R(x-12,a+7,24,1,0xee955d);
        }
        for(int j=0;j<h-17;j+=19) R(x-8,y-13-j,16,1,0x493153);
        Star(x,y-h+6,Gold,3);
    }
    void Ornaments(Room r)
    {
        if(!r.Trail)
        {
            // Different silhouettes also mark the entrances to the short trials.
            switch(location)
            {
            case 0: Fence(4,r.start,54); Sakura(17,r.start,64,10); Fence(109,83,36); break;
            case 1: Sakura(40,183,71,41); PrayerLine(46,125,294,39,49,false); break;
            case 2: Fence(4,196,45); Wayside(125,73); Sakura(299,184,47,82); break;
            case 3: Pipe(0,32,104,75); Fungi(18,r.start); Fungi(261,136); break;
            case 4: Pipe(209,99,287,125); Fungi(221,184); Pipe(12,101,95,131); break;
            case 5: Pipe(0,105,43,141); Pipe(190,84,252,131); Fungi(10,185); break;
            case 6: Books(102,167,1,2); Candles(268,186); HangSilk(191,115,53); break;
            case 7: Books(3,187,1,3); Candles(235,173); HangSilk(194,100,47); break;
            case 8: Candles(24,180); Books(346,192,1,3); HangSilk(98,73,43); break;
            case 9: Fence(7,r.start,36); Wayside(152,72); PrayerLine(43,128,141,56,28,true); break;
            case 10: Fence(349,98,36); Chain(29,80,54); Chain(125,83,27); break;
            case 11: Fence(6,184,27); Chain(104,116,34); Chain(263,117,43); break;
            case 12: Quartz(14,r.start,4); Cairn(34,r.start); Ropeway(190,93,401,4,36); break;
            case 13: Pillar(9,r.start,67); Chain(106,102,34); Chain(263,96,39); break;
            case 14: Pillar(9,r.start,76); Observatory(298,131,38); Chain(82,68,33); break;
            }
            return;
        }
        if(location==0)
        {
            Fence(9,360,90); Sakura(52,360,83,10);
            PrayerLine(74,299,141,321,7,false);
            Sakura(216,200,58,47); Fence(188,200,54);
            Wayside(54,128); Sakura(117,128,64,7);
            Fence(356,288,126); Sakura(459,288,67,13);
            PrayerLine(481,94,647,175,25,false);
            Fence(455,134,99); Wayside(534,134);
            Sakura(766,297,69,2); Fence(717,297,54);
            Fence(620,492,135); Sakura(649,492,67,32);
            PrayerLine(476,258,644,442,56,false);
            Wayside(426,483); Wayside(842,432);
            Fence(881,201,72);
        }
        else if(interior==1)
        {
            Pipe(0,45,129,111); Pipe(214,282,353,320);
            Pipe(19,361,144,481); Pipe(449,22,556,63);
            Pipe(433,340,533,375); Pipe(634,118,763,193);
            Pipe(752,270,874,317);
            Fungi(81,146); Fungi(248,344); Fungi(129,503); Fungi(474,512);
            Fungi(685,228); Fungi(868,346); Fungi(931,112);
        }
        else if(interior==2)
        {
            Books(53,454,1,3); Candles(106,454);
            Books(176,233,1,3); Candles(272,233);
            Books(440,124,1,2); Books(245,499,1,2);
            Books(605,488,2,3); Candles(715,488);
            Candles(107,152); Candles(663,198); Candles(553,264);
            Books(802,144,1,2); Candles(738,144); Candles(885,382);
            PrayerLine(224,195,377,102,31,false);
            PrayerLine(617,203,777,105,23,false);
        }
        else if(chapter==3)
        {
            Ropeway(-5,281,294,376,43);
            Ropeway(388,222,778,62,47);
            Ropeway(688,406,966,270,24);
            Quartz(13,504,6); Cairn(66,504); Quartz(70,352,3);
            PrayerLine(95,462,358,341,26,true);
            Quartz(397,382,5); Cairn(326,382);
            PrayerLine(112,82,397,145,34,true);
            Cairn(81,122); Quartz(530,319,3); Quartz(601,405,3);
            Cairn(766,315); Quartz(847,492,5); Quartz(944,88,5);
            PrayerLine(733,273,919,47,45,true);
        }
        else
        {
            Observatory(180,353,52);
            Observatory(675,361,65);
            Observatory(453,149,43);
            Chain(70,128,72); Chain(253,351,61);
            Chain(361,157,48); Chain(611,278,33); Chain(836,287,65);
            Pillar(68,289,58); Pillar(18,423,71); Pillar(145,513,90);
            Pillar(282,119,76); Pillar(361,119,51);
            Pillar(430,482,47); Pillar(495,482,67);
            Pillar(813,468,75); Pillar(613,96,52);
            Pillar(755,259,81);  Pillar(945,74,45);
            PrayerLine(282,49,359,73,17,false);
        }
    }
}
