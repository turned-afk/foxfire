using System;
using System.Collections.Generic;
using System.Drawing;
partial class Art
{
    public class Spark
    {
        public float x, y, u, v;
        public int life, c;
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
        if (id == 4 || id == 1)
            shake = id == 4 ? 7 : 4;
        for (int i = 0; i < (id == 4 ? 33 : id == 2 ? 5 : 13); i++)
        {
            double a = rng.NextDouble() * 6.28;
            float s = (float)rng.NextDouble() * 2.6f;
            sparks.Add(new Spark { x = x, y = y + (id == 0 || id == 2 ? 6 : 0), u = s * (float)Math.Cos(a),
                                   v = s * (float)Math.Sin(a) - .75f, life = rng.Next(9, 24),
                                   c = id == 4              ? Red
                                       : id == 1 || id == 3 ? Mint
                                       : id >= 6            ? Gold
                                                            : White });
        }
    }
    public void Update()
    {
        if (endFade > 0) endFade--;
        if (shake > 0)
            shake--;
        for (int i = sparks.Count - 1; i >= 0; i--)
        {
            Spark p = sparks[i];
            p.x += p.u;
            p.y += p.v;
            p.v += .09f;
            if (--p.life <= 0)
                sparks.RemoveAt(i);
        }
    }
    static string[] fox = { "..W......W..", "..WW....WW..", "..WPWWWWPW..", ".WWWWWWWWWW.", ".WWWWWWWWWW.",
                            ".WWWRWWWWRW.", ".SWWIKWWIKW.", "..SWWWWWWW..", "...SSWWSS...", "...RRRRRR...",
                            "...BTTTTB...", "..WBTYYTBW..", "...BBBBBB..." };
    public void Fox(int x, int y, int face, int t, bool ready, bool running, bool jump, bool cling)
    {
        int bob = jump ? 0 : running ? (t / 5) % 2 : (t / 39) % 2;
        int coat = ready ? 0x268ca0 : 0x735284;
        for (int i = 0; i < 11; i++)
        {
            int a = x - face * (i + 3), b = y - 5 + (int)(Math.Sin(t * .19 - i * .42) * 1.6) + bob;
            R(a, b, 1, 3, i == 10 ? Gold : 0xc52c52);
            Dot(a, b, 0xff6952);
        }
        for (int j = 0; j < fox.Length; j++)
            for (int i = 0; i < 12; i++)
            {
                char k = fox[j][i];
                if (k == '.')
                    continue;
                int c = k == 'W'               ? White
                        : k == 'P'             ? 0xff8873
                        : k == 'S'             ? 0xedb79a
                        : k == 'R'             ? Red
                        : k == 'I' || k == 'K' ? Ink
                        : k == 'T'             ? coat
                        : k == 'Y'             ? Gold
                                               : 0x282044;
                if (k == 'K' && j == 6)
                    c = 0x9b3440;
                if (k == 'I' && t % 211 < 6)
                    c = White;
                Dot(x + (i - 5) * face, y - 15 + j + bob, c);
            }
        if (face > 0)
        {
            Dot(x - 2, y - 9 + bob, White);
            Dot(x - 1, y - 9 + bob, Ink);
        }
        else
        {
            Dot(x + 2, y - 9 + bob, White);
            Dot(x + 1, y - 9 + bob, Ink);
        }
        int leg = jump ? 2 : running ? (int)(Math.Sin(t * .61) * 3) : 0;
        R(x - 3 - leg, y - 3, 3, 3, Ink);
        R(x + 1 + leg, y - 3, 3, jump ? 2 : 3, Ink);
        if (cling)
            R(x + face * 4 - 1, y - 8, 3, 3, White);
        if (ready)
            R(x - 2, y - 5 + bob, 4, 1, Mint);
    }
    public void Petals(int t)
    {
        for (int i = 0; i < 29; i++)
        {
            int x = (i * 173 + t / (i % 3 + 1)) % 403,
                y = (int)(i * 83 + t * .3 + Math.Sin(i + t * .03) * 7) % 225;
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
        Back((int)Math.Round(camera));
        if (detail)
            Petals(tick);
        g.DrawImageUnscaled(land, 0, 0);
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
                    R(a.x + b.w / 2 + b.dx * j / 16, a.y + 5 + b.dy * j / 16, 2, 2, White);
                R(b.x, b.y, b.w, 9, Ink);
                R(b.x, b.y, b.w, 2, Mint);
                R(b.x + 2, b.y + 3, b.w - 4, 4, 0x366280);
                for (int j = 4; j < b.w; j += 7)
                    Dot(b.x + j, b.y + 5, Mint);
                Star(b.x + b.w / 2, b.y + 5, White, 2);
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
            Glow(b.x, y, 5, Mint);
            for (int j = -8; j <= 8; j++)
            {
                int z = (8 - Math.Abs(j)) * 3 / 4;
                R(b.x - z, y + j, z * 2 + 1, 1, Ink);
                R(b.x - z + 1, y + j, z * 2 - 1, 1, Mint);
                R(b.x, y + j, z, 1, 0x168c9c);
            }
            Star(b.x - 2, y - 2, White, 2);
        }
        if (!w.star)
        {
            int y = r.sy + (int)(Math.Sin(tick * .08) * 2);
            Glow(r.sx, y, 5, Gold);
            Disc(r.sx, y, 6, 0x972d44);
            Star(r.sx, y, Gold, 5);
            Star(r.sx, y, White, 2);
        }
        // A flowering screen parts when the fox approaches a hidden platform.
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
        if (r.cx > 0)
        {
            R(r.cx, r.cy - 23, 2, 23, Ink);
            R(r.cx - 1, r.cy - 24, 4, 3, Gold);
            for (int j = 0; j < 12; j++)
                R(r.cx + 2 + j, r.cy - 21 + (int)Math.Sin(tick * .12 + j * .4), 1, 8 - j / 2,
                  w.flag ? Mint : Red);
        }
        int X = (int)w.x + 4, Y = (int)w.y + 13;
        if (w.dash > 0 && detail && !w.dead)
            for (int j = 1; j < 6; j++)
                Disc(X - (int)(w.vx * j), Y - (int)(w.vy * j) - 7, 4 - j / 2,
                     j < 3 ? Mint : 0x43cec4);
        if (!w.dead)
            Fox(X, Y, w.face, tick, w.ready, Math.Abs(w.vx) > .4, w.ground < 0, w.grab);
        if (transition != 0)
        {
            double phase = Math.Abs(transition) / (w.won ? 19.0 : 14.0);
            int cx = X, cy = Math.Min(210, Y - 7);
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
        if (!w.dead && w.energy < Tuning.Energy)
        {
            R(X - 9, Y - 22, 18, 4, Ink);
            R(X - 8, Y - 21, (int)(16 * w.energy / Tuning.Energy), 2, w.energy < 20 ? Red : Mint);
        }
        if (detail)
            foreach (var p in sparks)
                R((int)p.x, (int)p.y, p.life / 12 + 1, 2, p.c);
        g.Restore(state);
    }
    public void Cover(int tick)
    {
        Back(14);
        Terrain(new Box(232, 190, 168), 7);
        Gate(330, 190);
        Fox(283, 190, 1, tick, true, false, false, false);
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
