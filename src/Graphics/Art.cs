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
    Font small = new Font("Consolas", 10, FontStyle.Bold, GraphicsUnit.Pixel),
         body = new Font("Segoe UI", 11, FontStyle.Bold, GraphicsUnit.Pixel),
         big = new Font("Segoe UI", 32, FontStyle.Bold, GraphicsUnit.Pixel);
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
    public void Glow(int x, int y, int r, int c)
    {
        for (int i = 3; i > 0; i--)
            using (var b = new SolidBrush(Color.FromArgb(16, C(c).Color)))
                g.FillEllipse(b, x - i * r, y - i * r, i * r * 2, i * r * 2);
    }
    public void Text(string s, int x, int y, int c = White, int size = 0, bool center = true)
    {
#if SDL
        g.Text(s,x,y,c,size,center);
#else
        Font f = size == 0 ? small : size == 1 ? body : big;
        g.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;
        if (center)
            x -= (int)g.MeasureString(s, f).Width / 2;
        g.DrawString(s, f, C(Ink), x + 1, y + 1);
        g.DrawString(s, f, C(c), x, y);
#endif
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
                R(x + k, y + 5, 2, 4, (k + j) % 3 == 0 ? Gold : 0xc57991);
            for (int i = -w - 3; i <= w + 3; i++)
            {
                int z = (int)(Math.Sqrt(Math.Abs(i) / (double)w) * 9);
                if (Math.Abs(i) > w - 2)
                    z -= Math.Abs(i) - w + 2;
                R(x + i, y - 10 + z, 1, 5, roof);
                Dot(x + i, y - 11 + z, 0xd78ba2);
            }
            R(x - w, y + 3, 2, 4, c);
            R(x + w, y + 3, 2, 4, c);
        }
        R(x - 14, y, 29, 100, c);
    }
    public void Landscape(int index)
    {
        Random rand = new Random(627 + index);
        g = Graphics.FromImage(sky);
        int[] colors = index < 4   ? new[] { 0x282757, 0x96579a, 0xff977f, 0xffdb9c }
                       : index < 8 ? new[] { 0x101835, 0x305081, 0x5ea6bc, 0xffc698 }
                                   : new[] { 0x211638, 0x743663, 0xf26470, 0xffbc74 };
        for (int y = 0; y < 224; y++)
        {
            double f = Math.Min(2.999, (y / 2 * 2) / 51.0);
            R(0, y, 400, 1, Mix(colors[(int)f], colors[(int)f + 1], f % 1));
        }
        for (int i = 0; i < 126; i++)
        {
            int x = rand.Next(400), y = rand.Next(91);
            if (i % 21 == 0)
                Star(x, y, 0xffddbe, 2);
            else
                Dot(x, y, 0xffcacc);
        }
        int sun = index < 0 ? 289 : 80 + (index * 77 + 190) % 240;
        Glow(sun, 79, 22, Gold);
        Disc(sun, 79, 33, 0xffc895);
        Disc(sun, 78, 32, 0xffedb5);
        for (int i = 0; i < 35; i++)
        {
            int x = rand.Next(-30, 394), y = rand.Next(58, 149), w = rand.Next(14, 86);
            int c = Mix(colors[2], colors[3], rand.NextDouble() * .65);
            R(x, y, w, 2, c);
            R(x + 9, y - 3, w / 2, 4, c);
            R(x + 15, y - 5, w / 5, 3, c);
            R(x - 16, y + 4, w / 2, 1, c);
        }
        g.Dispose();
        g = Graphics.FromImage(far);
        g.Clear(Color.Transparent);
        for (int j = 0; j < 2; j++)
        {
            int c = j == 0 ? Mix(colors[1], colors[2], .4) : Mix(colors[1], 0x453566, .55);
            for (int x = 0; x < 432; x++)
            {
                int y = (int)(129 + j * 29 + 18 * Math.Sin(x * .034 + index + j * 2) +
                              11 * Math.Sin(x * .084) + 5 * Math.Sin(x * .16) + rand.Next(4));
                R(x, y, 1, 224 - y, c);
                if (x % 6 == 0)
                    Pine(x, y + 5, rand.Next(6, 23), c);
            }
            for (int i = 0; i < 36; i++)
                R(rand.Next(402), rand.Next(133 + j * 23, 161 + j * 23), rand.Next(8, 77), rand.Next(1, 4),
                  Mix(c, colors[2], .33));
        }
        Tower(index < 0 ? 358 : 66 + (index * 97) % 302, 96, 4, 0x593965, 0x412f5c);
        Tower(index < 0 ? 218 : 34 + (index * 43) % 338, 131, 3, 0x593965, 0x412f5c);
        g.Dispose();
        g = Graphics.FromImage(near);
        g.Clear(Color.Transparent);
        for (int x = 0; x < 432; x++)
        {
            int y = 184 + (int)(15 * Math.Sin(x * .048) + 13 * Math.Cos(x * .021 + index));
            R(x, y, 1, 90, 0x30264b);
            if (x % 6 == 0)
                Pine(x, y + 9, rand.Next(12, 48), 0x30264b);
            if (x % 11 == 0)
                Pine(x, 231, rand.Next(12, 50), 0x201c3b);
        }
        for (int i = 0; i < 40; i++)
            R(rand.Next(432), rand.Next(190, 223), rand.Next(2, 5), 1, 0xe68c77);
        g.Dispose();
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
        R(x - 4, y - 37, 9, 10, Ink);
        Star(x, y - 33, Gold, 2);
        Lantern(x, y - 17);
    }
    public void Terrain(Box b, int seed)
    {
        Random r = new Random(seed + 153);
        int x = b.x, y = b.y, w = b.w, h = Math.Min(225 - y, b.h);
        R(x, y, w, h, Ink);
        for (int j = 3; j < h; j += 8)
        {
            for (int i = 1; i < w - 1;)
            {
                int n = Math.Min(w - i - 1, r.Next(7, 22));
                int c = new[] { 0x24203d, 0x1a1933, 0x302442, 0x211c37 }[r.Next(4)];
                R(x + i, y + j, n - 1, Math.Min(7, h - j), c);
                if (j + 6 < h)
                {
                    R(x + i, y + j, n / 2, 1, 0x443253);
                    R(x + i, y + j, 1, 4, 0x393052);
                }
                i += n;
            }
        }
        for (int i = 0; i < w; i++)
        {
            int a = x + i, k = r.Next(2, 7);
            R(a, y, 1, k + 1, 0x164254);
            R(a, y, 1, k - 1, 0x26857e);
            R(a, y, 1, r.Next(1, 3), 0x55c893);
            Dot(a, y, r.Next(3) == 0 ? 0x80e8af : 0xffe6a3);
            if (i % 3 == 0)
                R(a, y - r.Next(1, 4), 1, 2, 0x64d29a);
            if (r.Next(13) == 0)
            {
                R(a, y - 5, 1, 5, 0x30866f);
                R(a - 1, y - 6, 3, 2, Red);
                Dot(a, y - 6, Gold);
            }
            if (i % 11 == 1 && h > 23)
            {
                int l = r.Next(7, 27);
                R(a, y + 4, 1, l, 0x236263);
                for (int m = 5; m < l; m += 4)
                    R(a + (m % 8 == 1 ? -2 : 1), y + m, 2, 3, 0x318476);
            }
        }
    }
    public void Cache(Room room)
    {
        g = Graphics.FromImage(land);
        g.Clear(Color.Transparent);
        foreach (Box b in room.blocks)
            if (!b.fragile && b.dx == 0 && b.dy == 0)
                Terrain(b, b.x + b.y);
        Gate(374, room.end);
        foreach (Box b in room.traps)
            if (b.h == 8)
                for (int j = 0; j < b.w; j += 7)
                    for (int i = 0; i < 8; i++)
                    {
                        int x = b.x + j + 3 - i / 2;
                        R(x, b.y + i, 1 + i, 1, 0x961f49);
                        R(x, b.y + i, i / 2 + 1, 1, i < 3 ? White : Red);
                    }
        g.Dispose();
    }
    public void Back(int shift)
    {
        g.DrawImageUnscaled(sky, 0, 0);
        g.DrawImageUnscaled(far, -shift / 2, 0);
        g.DrawImageUnscaled(near, -shift, 0);
    }
}
