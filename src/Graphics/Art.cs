using System;
using System.Drawing;
#if !SDL
using System.Drawing.Drawing2D;
using System.Drawing.Text;
#else
using Bitmap = SkiaSharp.SKBitmap;
#endif
using System.Collections.Generic;
partial class Art
{
    public Graphics g;
    Dictionary<int, SolidBrush> brushes = new Dictionary<int, SolidBrush>();
#if !SDL
    public Bitmap sky = new Bitmap(400, 224, System.Drawing.Imaging.PixelFormat.Format32bppPArgb),
                  far = new Bitmap(432, 224, System.Drawing.Imaging.PixelFormat.Format32bppPArgb),
                  near = new Bitmap(432, 224, System.Drawing.Imaging.PixelFormat.Format32bppPArgb),
                  land = new Bitmap(400, 224, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
#endif
    public const int Ink = 0x100f27, White = 0xfff5dc, Gold = 0xffce73, Mint = 0x71ffdf, Red = 0xff515b;
    public SolidBrush C(int c)
    {
        SolidBrush b;
        if (!brushes.TryGetValue(c, out b))
        {
            b = new SolidBrush(Color.FromArgb(c | unchecked((int)0xff000000)));
            brushes.Add(c, b);
        }
        return b;
    }
    public void R(int x, int y, int w, int h, int c)
    {
        if (w > 0 && h > 0)
            g.FillRectangle(C(c), x, y, w, h);
    }
    public void Dot(int x, int y, int c)
    {
        R(x, y, 1, 1, c);
    }
    public void Disc(int x, int y, int r, int c)
    {
        for (int i = -r; i <= r; i++)
        {
            int w = (int)Math.Sqrt(r * r - i * i);
            R(x - w, y + i, 2 * w + 1, 1, c);
        }
    }
    readonly Dictionary<long,Bitmap> lights = new Dictionary<long,Bitmap>();
    public void Glow(int x, int y, int r, int c)
    {
        long key = ((long)r<<24) | (uint)c;
        Bitmap light;
        if(!lights.TryGetValue(key,out light))
        {
            light=new Bitmap(6*r+2,6*r+2);
            Graphics target=g;
            using (g=Graphics.FromImage(light))
            {
                g.Clear(Color.Transparent);
                Halo(3*r+1,3*r+1,3*r,c,10);
            }
            g=target;
            lights.Add(key,light);
        }
        g.DrawImageUnscaled(light,x-3*r-1,y-3*r-1);
    }
    public void Star(int x, int y, int c, int s = 3)
    {
        R(x - s, y, s * 2 + 1, 1, c);
        R(x, y - s, 1, s * 2 + 1, c);
        R(x - 1, y - 1, 3, 3, c);
        Dot(x, y, White);
    }
    int Mix(int a, int b, double t)
    {
        int c = 0;
        for (int i = 0; i < 24; i += 8)
            c |= (int)(((a >> i) & 255) * (1 - t) + ((b >> i) & 255) * t) << i;
        return c;
    }
    void Pine(int x, int y, int h, int c)
    {
        R(x, y - h, 2, h, c);
        for (int i = 3; i < h - 2; i++)
        {
            int w = (int)(i * .24 * (1 - .45 * ((h - i) % 7) / 7.0));
            R(x - w, y - h + i, w * 2 + 1, 1, c);
            if (i % 3 == 0)
                R(x - w - 2, y - h + i + 1, w * 2 + 5, 1, c);
        }
    }
    void Tower(int x, int y, int n, int c, int roof)
    {
        R(x, y - 24, 1, 28, roof);
        Disc(x, y - 14, 2, roof);
        for (int j = 0; j < n; j++, y += 17)
        {
            int w = 12 + j * 3;
            R(x - w + 5, y, w * 2 - 9, 19, c);
            R(x - w + 7, y + 3, w * 2 - 13, 8, roof);
            for (int k = -w + 9; k < w - 7; k += 5)
                R(x + k, y + 5, 2, 4, (k + j) % 3 == 0 ? Gold : Mix(c,Gold,.23));
            for (int i = -w - 3; i <= w + 3; i++)
            {
                int z = (int)(Math.Sqrt(Math.Abs(i) / (double)w) * 9);
                if (Math.Abs(i) > w - 2)
                    z -= Math.Abs(i) - w + 2;
                R(x + i, y - 10 + z, 1, 5, roof);
                Dot(x + i, y - 11 + z, Mix(c,Gold,.33));
            }
            R(x - w, y + 3, 2, 4, c);
            R(x + w, y + 3, 2, 4, c);
        }
        R(x - 14, y, 29, 100, c);
    }
    public void Lantern(int x, int y)
    {
        Glow(x, y, 6, 0xff9644);
        R(x - 2, y - 5, 5, 12, Ink);
        R(x - 3, y - 3, 7, 7, Red);
        R(x - 2, y - 3, 5, 6, Gold);
        R(x - 1, y - 2, 2, 4, White);
        R(x, y + 5, 1, 4, Red);
    }
    public void Gate(int x, int y)
    {
        for (int i = -1; i <= 1; i += 2)
        {
            int a = x + 14 * i;
            R(a - 3, y - 38, 6, 38, Ink);
            R(a - 2, y - 36, 4, 32, 0xb43749);
            R(a - 2, y - 36, 1, 29, 0xff7654);
            R(a - 4, y - 6, 8, 6, Ink);
        }
        R(x - 21, y - 30, 43, 3, 0x882943);
        R(x - 22, y - 31, 45, 1, Red);
        for (int i = -25; i <= 25; i++)
        {
            int z = Math.Max(0, Math.Abs(i) - 17);
            int h = y - 41 - z * z / 14;
            R(x + i, h, 1, 5, Ink);
            R(x + i, h + 5, 1, 2, Red);
            Dot(x + i, h, Gold);
        }
        for(int i=-13;i<=13;i++)
        {
            int a=y-29+(169-i*i)/34;
            Dot(x+i,a,Gold);
            if(i%6==0) R(x+i,a+1,2,3,White);
        }
        R(x - 4, y - 37, 9, 10, Ink);
        Star(x, y - 33, Gold, 2);
        Lantern(x, y - 17);
    }
    public void Cache(Room room)
    {
        BuildInterior(room);
        if(land.Width!=room.width || land.Height!=room.height)
        {
            land.Dispose();
#if SDL
            land=new Bitmap(room.width,room.height);
#else
            land=new Bitmap(room.width,room.height,System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
#endif
        }
        g = Graphics.FromImage(land);
        g.Clear(Color.Transparent);
        if(interior!=0) Rafters(room);
        if(room.Trail) Scenery(room);
        else Ornaments(room);
        if(interior==1) Hoist(room);
        // A soft edge behind each cliff separates the playable silhouette from the hills.
        foreach (Box b in room.StaticBlocks())
        {
            for(int i=1;i<=7;i++)
                Wash(b.x-i,b.y-i/2+2,b.w+2*i,b.h+i+2,Ink,10);
        }
        foreach (Box b in room.StaticBlocks())
        {
            if(interior==0) Terrain(b,b.x+b.y);
            else InteriorFloor(b);
        }
        if(!room.Trail || location==0) Wayside(7,room.start);
        Gate(room.exit, room.end);

        foreach (Box b in room.traps)
            if (b.h == 8)
            {
                int count=Math.Max(1,(b.w+3)/7);
                R(b.x,b.y+6,b.w,2,Ink);
                for (int j = 0; j < count; j++)
                    for (int i = 0; i < 8; i++)
                    {
                        int x=b.x+(2*j+1)*b.w/(2*count);
                        int spread=i*3/7;
                        R(x-spread-1,b.y+i-1,spread*2+3,2,Ink);
                    }
                for(int j=0;j<count;j++)
                    for(int i=0;i<7;i++)
                    {
                        int x=b.x+(2*j+1)*b.w/(2*count);
                        int spread=i*3/7;
                        R(x-spread,b.y+i,spread*2+1,1,0xa31c46);
                        R(x-spread,b.y+i,spread+1,1,i<3?White:Red);
                        Dot(x-spread,b.y+i,i<5?White:0xff9082);
                    }
            }
        g.Dispose();
    }
    public void Back(int shift,int tick=0,bool detailed=false)
    {
        g.DrawImageUnscaled(sky, 0, 0);
        g.DrawImageUnscaled(far, -shift / 2, detailed ? (int)(-viewY*.05f) : 0);
        if(detailed) Air(tick,shift);
        int rise=detailed ? (int)(viewY*.09f) : 0;
        g.DrawImageUnscaled(near,-shift,-rise);
        if(rise>0) R(0,224-rise,400,rise,Mix(hues[6],hues[4],.30));
    }
}
