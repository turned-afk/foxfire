using System;
using System.Collections.Generic;
struct Box
{
    public int x, y, w, h, dx, dy;
    public bool fragile;
    public Box(int X, int Y, int W, int H = 240, int Xtravel = 0, int Ytravel = 0, bool fragile = false)
    {
        x = X;
        y = Y;
        w = W;
        h = H;
        dx = Xtravel;
        dy = Ytravel;
        this.fragile = fragile;
    }
    public Box At(int tick)
    {
        Box b = this;
        if (dx != 0 || dy != 0)
        {
            double phase = (1 - Math.Cos(tick * Math.PI / 95)) / 2;
            b.x += (int)Math.Round(dx * phase);
            b.y += (int)Math.Round(dy * phase);
        }
        return b;
    }
    public bool Hit(float X, float Y, float W, float H)
    {
        return X < x + w && X + W > x && Y < y + h && Y + H > y;
    }
}
partial class Room
{
    public IEnumerable<Box> StaticBlocks()
    {
        for(int i=0;i<(petals<0 ? blocks.Count : petals);i++)
            if(!blocks[i].fragile && blocks[i].dx==0 && blocks[i].dy==0) yield return blocks[i];
    }
    public string title, hint;
    public List<Box> blocks = new List<Box>(), traps = new List<Box>(), gems = new List<Box>();
    public int start, end, sx, sy, cx, cy;
    Room(string name, string help, int y, int finish, int starX, int starY, params Box[] path)
    {
        title = name;
        hint = help;
        start = y;
        end = finish;
        sx = starX;
        sy = starY;
        blocks.AddRange(path);
        blocks.Add(new Box(344, end, 56));
    }
    Room Spike(int x, int y, int w)
    {
        traps.Add(new Box(x, y - 8, w, 8));
        return this;
    }
    Room Saw(int x, int y, int dx, int dy)
    {
        traps.Add(new Box(x, y, 12, 12, dx, dy));
        return this;
    }
    Room Gem(int x, int y)
    {
        gems.Add(new Box(x, y, 0, 0));
        return this;
    }
    Room Flag(int x, int y)
    {
        cx = x;
        cy = y;
        return this;
    }
    static Box B(int x, int y, int w, int h = 240)
    {
        return new Box(x, y, w, h);
    }
    static Box M(int x, int y, int w, int dx, int dy)
    {
        return new Box(x, y, w, 9, dx, dy);
    }
    static Box F(int x, int y, int w)
    {
        return new Box(x, y, w, 9, 0, 0, true);
    }

    public int exit=374, padX, padY;
    Room Balcony(int width)
    {
        exit=29;
        blocks[blocks.Count-1]=B(0,end,width,15);
        return this;
    }
    Room Drum(int x,int y)
    {
        padX=x; padY=y;
        return this;
    }

    public static Room[] all = {
        // The first climb can be cleared with jumps alone.
        new Room("Тропа фонарей","{0} {1}  ходьба   ·   {4}  держи для высоты",183,89,133,66,
            B(0,183,66), B(93,154,54), B(183,130,54), B(267,113,36), B(105,83,49,10))
            .Flag(199,130),
        new Room("Ущелье","{5}  рывок   +   {2} {0} {3} {1}  направление",183,96,274,173,
            B(0,183,60), B(160,145,67), B(263,191,35,12), B(293,0,15,51))
            .Spike(193,145,31).Flag(176,145),
        new Room("Отвес","{6} + {2}  вверх по стене   ·   {4}  оттолкнуться",196,64,201,125,
            B(0,196,61), B(111,73,45), B(185,146,38), B(235,0,26,103), B(273,184,37))
            .Spike(145,73,11).Flag(200,146),
        new Room("Искры ветра","Кристалл даёт второй рывок",177,94,260,45,
            B(0,177,49), B(93,198,100), B(234,136,50), B(245,63,38,10))
            .Spike(93,198,100).Gem(143,135).Flag(247,136),
        // Climb up on the right, return across the upper span.
        new Room("Два берега","Прыгни с платформы по ходу движения",191,76,367,62,
            B(0,191,56), M(86,150,36,68,0), B(205,184,50), M(294,180,38,0,-103), B(348,84,52))
            .Balcony(199).Spike(71,76,51).Flag(226,184).Gem(251,77),
        new Room("Барабан","Золотой барабан подбрасывает вверх",185,65,344,169,
            B(0,185,54), F(87,152,34), F(161,134,30), B(170,65,59,46),
            B(242,195,55), B(328,186,72))
            .Balcony(170).Drum(273,195).Spike(79,65,53).Gem(207,45),
        new Room("Обратный поток","Оттолкнись от стены в обратную сторону",195,56,365,61,
            B(0,195,48), B(96,167,42), B(164,56,62,70), B(241,186,51), B(320,76,22),
            B(352,188,48), B(384,0,16,106))
            .Balcony(164).Flag(257,186).Spike(320,76,22).Spike(79,56,48).Gem(247,62),
        new Room("Маятники","",187,94,119,42,
            B(0,187,49), M(104,156,32,0,-88), B(183,0,23,105), B(213,173,39),
            F(285,128,26), B(300,192,33))
            .Saw(78,66,0,91).Saw(258,85,0,80).Flag(226,173).Spike(300,192,33),
        new Room("Под сводами","",180,58,150,187,
            B(0,180,46), B(123,204,53,11), B(232,181,38), B(343,192,57),
            B(309,0,20,58), F(211,82,27))
            .Balcony(151).Gem(89,143).Gem(295,146).Gem(274,71).Drum(370,192)
            .Flag(244,181).Spike(68,58,59),
        new Room("Красная луна","",181,66,151,44,
            B(0,181,55), F(98,145,28), B(140,72,37), B(207,0,23,121), B(218,190,49),
            M(276,170,28,30,-53))
            .Spike(160,72,17).Saw(109,79,0,43).Flag(244,190).Gem(323,104),
        new Room("Ломаный мост","",184,70,354,44,
            B(0,184,46), F(91,153,22), F(164,178,23), B(235,191,39),
            B(339,98,61), B(295,0,17,48), F(212,91,23))
            .Balcony(165).Flag(250,191).Spike(75,70,74).Saw(201,105,0,68)
            .Gem(301,120).Gem(143,43),
        new Room("Корни неба","",184,66,207,37,
            B(0,184,44), B(95,0,27,118), F(137,181,25), B(192,61,33), B(258,0,20,119),
            B(279,196,44))
            .Spike(215,61,10).Flag(291,196).Gem(241,148).Saw(140,75,0,68).Gem(337,124),
        new Room("Гроза","",190,60,364,151,
            B(0,190,47), M(77,169,28,71,0), B(151,60,46,52), B(208,181,40),
            F(287,148,21), B(332,190,68), B(270,69,41,12))
            .Balcony(151).Flag(222,181).Drum(364,190).Saw(256,122,0,57)
            .Spike(74,60,62).Gem(231,71),
        new Room("Нить света","",185,75,212,190,
            B(0,185,45), B(94,0,24,108), B(172,158,30), B(255,0,20,98),
            B(276,187,44), F(211,205,20))
            .Spike(172,158,30).Spike(276,187,44).Gem(113,148).Gem(215,112)
            .Gem(303,136).Saw(148,78,0,53).Saw(318,66,0,58),
        new Room("Небесные врата","Барабан справа  ·  врата слева",195,59,367,42,
            B(0,195,45), F(84,158,23), B(131,91,75,14), B(215,191,46),
            M(279,161,23,28,-27), B(348,186,52), F(243,79,22))
            .Balcony(131).Flag(231,191).Spike(131,91,75).Spike(63,59,55)
            .Saw(166,127,0,49).Saw(304,67,0,66).Drum(372,186)
            .Gem(122,145).Gem(285,63).Gem(178,53)
    };
}
