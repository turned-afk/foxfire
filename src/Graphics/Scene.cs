using System;
using System.Collections.Generic;
using System.Drawing;
partial class Art
{
    public class Spark
    {
        public float x, y, u, v;
        public int life, c, kind;
    }
    public List<Spark> sparks = new List<Spark>();
    public int shake;
    public float camera;
    public int endFade;
    public void Fade(double fraction)
    {
        double eased = fraction * fraction * (3 - 2 * fraction);
        using (var veil = new SolidBrush(Color.FromArgb((int)(255 * eased), 16, 15, 39)))
            g.FillRectangle(veil, 0, 0, 400, 224);
    }
    Random rng = new Random();
    public void Burst(int id, float x, float y)
    {
        if (id == 2) landing = 7;
        if (id == 4 || id == 1)
            shake = id == 4 ? 7 : 4;
        for (int i = 0; i < (id == 4 ? 33 : id == 2 ? 5 : 13); i++)
        {
            double a = rng.NextDouble() * 6.28;
            float s = (float)rng.NextDouble() * 2.6f;
            bool dust = id==0 || id==2;
            sparks.Add(new Spark { x = x, y = y + (dust ? 6 : 0), u = s * (float)Math.Cos(a),
                                   v = dust ? -.25f-s*.32f : s * (float)Math.Sin(a) - .75f,
                                   kind=id, life = dust ? rng.Next(5,13) : rng.Next(9,24),
                                   c = id == 4              ? Red
                                       : id == 1 || id == 3 ? Mint
                                       : id >= 6            ? Gold
                                                            : lip[chapter] });
        }
    }
    public void Update()
    {
        if (landing > 0) landing--;
        if (endFade > 0) endFade--;
        if (shake > 0)
            shake--;
        for (int i = sparks.Count - 1; i >= 0; i--)
        {
            Spark p = sparks[i];
            p.x += p.u;
            p.y += p.v;
            p.v += p.kind>=6 ? -.024f : .07f;
            p.u *= .94f;
            if (--p.life <= 0)
                sparks.RemoveAt(i);
        }
    }
    public void Petals(int t)
    {
        for (int i = 0; i < 29; i++)
        {
            int x = (int)(i * 173 + t * (.37+.11*(i%4)) + Math.Sin(i+t*.023)*6) % 403,
                y = (int)(i * 83 + t * .27 + Math.Sin(i + t * .03) * 7) % 225;
            R(x, y, 2, 1, i % 3 == 0 ? Gold : 0xff9b98);
            if ((t / 8 + i) % 3 == 0)
                Dot(x + 2, y - 1, Red);
        }
    }
    public void Scene(World w, int tick, bool detail, bool tremor, int transition)
    {
        Room r = w.room;
        var state = g.Save();
        if (tremor && shake > 2)
            g.TranslateTransform(shake > 5 ? -1 : 0, shake > 4 ? -1 : 1);
        if(interior!=0) InteriorBack(tick,detail);
        else Back((int)Math.Round(camera),tick,detail);
        if (detail)
        {
            if (interior==0 && chapter!=3 && chapter!=1) Petals(tick);
            // Soft drifting lights behind solid terrain.
            for (int j=0;j<13;j++)
            {
                double phase = tick*.025+j*2.7;
                int px=(int)(j*33+Math.Cos(phase*.47)*11-camera*.65);
                int py=(int)(166+Math.Sin(phase*.35)*18+Math.Cos(j*67)*31);
                if(Math.Sin(phase)>.25) Glow(px,py,2,Gold);
                Dot(px,py,Math.Sin(phase)>.25?White:Gold);
            }
        }
        if(r.Trail) g.TranslateTransform(-(int)Math.Round(viewX),-(int)Math.Round(viewY));
        g.DrawImageUnscaled(land, 0, 0);
        if(r.Trail) { TrailLights(w,tick); Features(w,tick); }
        if(interior==1) TurnWheel(w);
        for (int i = 0; i < r.blocks.Count; i++)
        {
            Box b = w.Block(i);
            if (b.fragile)
            {
                if (w.cracks[i] > 32)
                {
                    for (int j = 0; j < b.w; j += 4)
                        Dot(b.x + j, b.y, 0xaa7a98);
                    continue;
                }
                int x = b.x + (w.cracks[i] > 16 ? tick % 3 - 1 : 0);
                R(x, b.y, b.w, 9, Ink);
                R(x + 1, b.y + 1, b.w - 2, 6, 0xa54e59);
                R(x, b.y, b.w, 2, w.cracks[i] > 0 ? Red : Gold);
                for (int j = 4; j < b.w - 1; j += 8)
                    for (int z = 0; z < 8; z++)
                        Dot(x + j + (z < 4 ? z / 2 : 4 - z / 2), b.y + z, Ink);
            }
            if (b.dx != 0 || b.dy != 0)
            {
                Box a = r.blocks[i];
                for (int j = 0; j <= 16; j++)
                    Dot(a.x + b.w / 2 + b.dx * j / 16, a.y + 5 + b.dy * j / 16, White);
                Glow(b.x+b.w/2,b.y+6,5,Mint);
                R(b.x, b.y, b.w, 9, Ink);
                R(b.x, b.y, b.w, 2, Mint);
                R(b.x + 2, b.y + 3, b.w - 4, 4, 0x366280);
                R(b.x+3,b.y,b.w-6,1,White);
                for(int side=0;side<2;side++)
                {
                    int u=b.x+side*(b.w-4);
                    R(u,b.y+2,4,5,0xa05d4b);
                    R(u+1,b.y+2,2,4,Gold);
                    R(u+1,b.y+7,2,3,Ink);
                }
                for (int j = 4; j < b.w; j += 7)
                    Dot(b.x + j, b.y + 5, Mint);
                Disc(b.x+b.w/2,b.y+5,5,Ink);
                Disc(b.x+b.w/2,b.y+5,4,0x23627c);
                Star(b.x + b.w / 2, b.y + 5, Mint, 3);
            }
        }
        foreach (Box a in r.traps)
            if (a.h == 12)
            {
                Box b = a.At(w.t);
                int x = b.x + 6, y = b.y + 6;
                for (int i = 0; i < 8; i++)
                {
                    double f = i * .7854 + w.t * .1;
                    R(x + (int)(7 * Math.Cos(f)) - 2, y + (int)(7 * Math.Sin(f)) - 2, 4, 4, Red);
                }
                Disc(x, y, 7, Ink);
                Disc(x, y, 5, 0xa32246);
                Star(x, y, Red);
            }
        for (int i = 0; i < r.gems.Count; i++)
        {
            Box b = r.gems[i];
            int y = b.y + (int)(Math.Sin(tick * .09) * 2);
            if (w.Cool(i) > 0)
            {
                Dot(b.x, y, White);
                continue;
            }
            Glow(b.x, y, 8, Mint);
            for (int j = -8; j <= 8; j++)
            {
                int z = (8 - Math.Abs(j)) * 3 / 4;
                R(b.x - z, y + j, z * 2 + 1, 1, Ink);
                R(b.x - z + 1, y + j, z * 2 - 1, 1, Mint);
                R(b.x, y + j, z, 1, 0x168c9c);
            }
            Star(b.x - 2, y - 2, White, 2);
            int orbit=(int)(9*Math.Sin(tick*.06));
            Dot(b.x+orbit,y-6,Mint);
            Dot(b.x-orbit,y+6,White);
        }
        if (!w.star)
        {
            int y = r.sy + (int)(Math.Sin(tick * .08) * 2);
            Glow(r.sx, y, 9, Gold);
            // A little fox fire. Its pointed crown moves independently of the core.
            int sway=(int)Math.Round(1.6*Math.Sin(tick*.17));
            Disc(r.sx,y+1,6,0x752445);
            Disc(r.sx,y+1,5,0xf14a38);
            for(int j=0;j<10;j++)
            {
                int span=(10-j)/3;
                int mid=r.sx+sway*j/6;
                R(mid-span,y-j,span*2+1,1,0xd53547);
                R(mid-span+1,y-j,span*2-1,1,Gold);
            }
            Disc(r.sx,y+1,4,Gold);
            Star(r.sx,y+1,White,3);
            Dot(r.sx-sway*2,y-11,Gold);
        }
        // A flowering screen parts when the fox approaches a hidden platform.
        if(r.Trail && interior!=0 && !w.star)
        {
            // A glint behind the screen gives away the hidden alcove.
            int distance=Math.Max(Math.Abs((int)w.x+4-r.sx),Math.Abs((int)w.y+6-r.sy));
            int closed=Math.Max(0,Math.Min(40,distance-24));
            int wood=interior==1 ? 0x25445c:0x632638;
            for(int j=-23;j<=23;j++)
            {
                int y=r.sy-19;
                R(r.sx+j,y,1,closed,wood);
                if(j%5==0) R(r.sx+j,y,1,closed,Art.Ink);
                if(closed>1) Dot(r.sx+j,y+closed-1,Art.Gold);
            }
            R(r.sx-26,r.sy-22,53,4,Art.Ink);
            R(r.sx-25,r.sy-21,51,1,wood);
            if(closed>24) Star(r.sx,r.sy,Gold,2+(tick/30)%2);
        }
        if ((r == Room.all[3] || r == Room.all[5] || r == Room.all[8]) && !w.star)
        {
            int gap = Math.Max(Math.Abs((int)w.x + 4 - r.sx), Math.Abs((int)w.y + 6 - r.sy));
            int radius = Math.Min(22, Math.Max(0, gap - 24));
            for (int i = -22; i < 22; i++)
            {
                if (Math.Abs(i) < 22 - radius)
                    continue;
                int x = r.sx + i, y = r.sy - 16 + Math.Abs(i) / 3;
                int d = (i * i * 31 + 173) % 7;
                if(interior==2)
                {
                    R(x,y,1,27+d,i%6==0 ? 0xb06a4e : 0x79243c);
                    Dot(x,y+26+d,Gold);
                    continue;
                }
                R(x, y, 1, 25 + d, 0x16394a);
                R(x, y, 1, 7 + d, 0x218274);
                R(x, y, 1, 2 + d / 2, 0x55c893);
                R(x, y + 21 + d, 1, d + 2, 0x246155);
                if (i % 4 == 0)
                    R(x, y + 5 + d, 2, 2, 0xff8167);
            }
            if (radius > 17)
                Star(r.sx, r.sy, Gold, 2);
        }
        if (w.Open)
            Glow(r.exit,r.end-17,11,0xff8526);
        else
        {
            R(r.exit-11,r.end-28,23,28,Ink);
            for(int j=-9;j<=9;j+=3) R(r.exit+j,r.end-28,1,28,0x563554);
            R(r.exit-11,r.end-17,23,3,0xba4050);
            Disc(r.exit,r.end-16,6,Ink);
            R(r.exit-3,r.end-17,7,5,Gold);
            R(r.exit-2,r.end-21,5,4,Gold);
            R(r.exit-1,r.end-20,3,3,Ink);
            Dot(r.exit,r.end-15,Ink);
        }
        if (r.padX!=0)
        {
            int u=r.padX,v=r.padY-4+(w.springPulse>8?3:0);
            Glow(u,v,7,Gold);
            R(u-12,v-2,25,8,Ink);
            R(u-10,v,21,5,0xb63b46);
            R(u-11,v-1,23,2,Gold);
            for(int j=-8;j<=8;j+=4) Dot(u+j,v+2,Gold);
            for(int i=-4;i<=4;i++)
                R(u+i,v-11+Math.Abs(i)+(int)Math.Round(Math.Sin(tick*.14)*2),1,2,Gold);
        }
        if (r.cx > 0) Banner(r.cx,r.cy,w.flag,tick);
        int X = (int)w.x + 4, Y = (int)w.y + 13;
        if (!w.dead)
        {
            if(detail) Glow(X,Y-9,w.dash>0?10:6,w.dash>0?Mint:0xff9f54);
            Actor(w, X, Y, detail);
        }
        if (transition != 0)
        {
            double phase = Math.Abs(transition) / (w.won ? 19.0 : 14.0);
            int cx = X, cy = Math.Min(r.height-14, Y - 7);
            int color = w.dead ? Red : w.won ? Gold : Mint;
            int radius = (int)(24 * (1 - phase * phase));
            Glow(cx, cy, 5, color);
            if (detail)
                for (int i = 0; i < 10; i++)
                {
                    double angle = i * Math.PI / 5 + phase * .9;
                    Disc(cx + (int)(radius * Math.Cos(angle)), cy + (int)(radius * Math.Sin(angle)),
                         i % 2 + 1, i % 3 == 0 ? White : color);
                }
            if (transition > 0) Star(cx, cy, White, 2 + (int)(phase * 5));
        }
        if (!w.dead && w.energy < Tuning.Energy && (w.grab || w.wall!=0))
        {
            R(X - 9, Y - 22, 18, 4, Ink);
            R(X - 8, Y - 21, (int)(16 * w.energy / Tuning.Energy), 2, w.energy < 20 ? Red : Mint);
        }
        if (detail)
            foreach (var p in sparks)
            {
                int px=(int)p.x,py=(int)p.y;
                if(p.kind>=6 && p.life%12==0) Star(px,py,p.c,2);
                else if(p.kind==0 || p.kind==2) R(px,py,1+p.life/4,1,p.c);
                else R(px,py,p.life/12+1,p.life/10+1,p.c);
            }
        g.Restore(state);
    }
    public void Cover(int tick)
    {
        Back(14);
        Terrain(new Box(232, 190, 168), 7);
        Gate(330, 190);
        Fox(283, 190, 1, tick, true, 0, 0, false, false, false, 0);
        for (int i = 0; i < 13; i++)
            Pine(215 + i * 17, 233, 27 + i % 4 * 6, Ink);
        for (int i = 0; i < 200; i++)
        {
            int y = 18 + (int)(18 * Math.Sin(i * .014));
            R(200 + i, y, 1, 1, Ink);
            if (i % 46 == 17)
            {
                R(200 + i, y, 1, 10, Ink);
                Lantern(200 + i, y + 12);
            }
        }
        Petals(tick);
    }
}
