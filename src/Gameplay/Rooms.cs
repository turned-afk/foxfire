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
class Room
{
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
    public static Room[] all = {
        new Room("Тропа фонарей", "{0} {1}  ходьба   ·   {4}  удерживай для прыжка", 183, 104, 210, 56,
                 B(0, 183, 76), B(105, 157, 49), B(187, 130, 54), B(273, 142, 40), B(166, 72, 54, 9))
            .Flag(199, 130),
        new Room("Ветер", "{5}  рывок   +   {2} {0} {3} {1}  направление", 168, 126, 185, 69, B(0, 168, 67),
                 B(166, 145, 54), B(306, 173, 22))
            .Spike(196, 145, 16)
            .Flag(177, 145),
        new Room("Ступени храма", "{6}  у стены  +  {2}   ·   {4}  оттолкнуться", 196, 73, 125, 43,
                 B(0, 196, 63), B(111, 87, 38), B(213, 169, 45), B(301, 73, 43))
            .Spike(141, 87, 8)
            .Flag(234, 169),
        new Room("Бирюзовый свет", "Кристалл возвращает рывок", 177, 104, 192, 42, B(0, 177, 54),
                 B(222, 143, 41, 14), B(164, 57, 38, 10))
            .Gem(143, 135)
            .Gem(302, 106)
            .Flag(239, 143),
        new Room("Переправа", "", 183, 98, 220, 51, B(0, 183, 54), M(86, 150, 36, 68, 0), B(204, 119, 38),
                 M(281, 163, 32, 0, -94))
            .Spike(228, 119, 14)
            .Flag(214, 119),
        new Room("Хрупкий сланец", "Не задерживайся на трещинах", 185, 80, 252, 174, B(0, 185, 46),
                 F(87, 152, 34), F(160, 115, 31), F(237, 144, 31), F(291, 105, 24), B(207, 191, 57, 9))
            .Spike(207, 191, 18),
        new Room("Колодец", "", 189, 61, 83, 48, B(0, 189, 60), B(98, 54, 30), B(163, 0, 28, 119),
                 B(164, 183, 55), B(265, 91, 36), B(318, 0, 15, 37))
            .Gem(148, 151)
            .Spike(208, 183, 10)
            .Flag(183, 183),
        new Room("Маятники", "", 172, 119, 155, 53, B(0, 172, 54), M(108, 150, 33, 0, -63), B(206, 134, 43),
                 F(294, 101, 21))
            .Saw(78, 66, 0, 91)
            .Saw(259, 74, 0, 90)
            .Spike(230, 134, 18)
            .Flag(217, 134),
        new Room("За облаками", "", 184, 80, 198, 181, B(0, 184, 47), B(180, 197, 35, 10),
                 B(146, 103, 84, 12), B(275, 0, 21, 80))
            .Spike(146, 103, 84)
            .Gem(117, 144)
            .Gem(242, 146)
            .Gem(315, 112),
        new Room("Красная луна", "", 185, 68, 188, 47, B(0, 185, 50), F(91, 140, 24), B(164, 83, 40),
                 B(234, 0, 18, 98), M(253, 172, 34, 41, -37))
            .Spike(190, 83, 14)
            .Saw(133, 83, 0, 82)
            .Flag(174, 83)
            .Gem(311, 109),
        new Room("Последний порыв", "", 192, 112, 251, 44, B(0, 192, 44), B(168, 76, 26), F(242, 99, 23),
                 B(292, 0, 19, 78))
            .Gem(113, 131)
            .Saw(212, 64, 0, 93)
            .Spike(178, 76, 16)
            .Saw(316, 104, 0, 73),
        new Room("Корни неба", "", 184, 81, 154, 75, B(0, 184, 54), B(105, 0, 23, 130), F(136, 189, 33),
                 B(200, 62, 27), B(265, 0, 19, 107), B(286, 185, 33))
            .Spike(217, 62, 10)
            .Flag(300, 185)
            .Gem(255, 141),
        new Room("Гроза", "", 171, 142, 209, 59, B(0, 171, 45), B(73, 0, 63, 105), M(118, 179, 24, 49, -28),
                 B(190, 90, 35, 11), B(249, 0, 44, 103), F(275, 192, 28))
            .Spike(190, 90, 35)
            .Saw(178, 107, 0, 66)
            .Saw(306, 113, 0, 64)
            .Gem(224, 150),
        new Room("Нить света", "", 185, 76, 170, 59, B(0, 185, 45), B(94, 0, 24, 98), B(190, 175, 29),
                 B(255, 0, 19, 91))
            .Spike(190, 175, 29)
            .Gem(117, 149)
            .Gem(212, 124)
            .Gem(299, 110)
            .Saw(149, 99, 0, 56)
            .Saw(316, 56, 0, 54),
        new Room("Небесные врата", "Зажги последний фонарь", 192, 57, 196, 185, B(0, 192, 45), F(85, 150, 23),
                 B(160, 91, 35), B(222, 0, 21, 110), B(166, 201, 43, 9), M(247, 175, 25, 42, -42),
                 B(328, 57, 16))
            .Spike(184, 91, 11)
            .Flag(171, 91)
            .Saw(122, 98, 0, 76)
            .Gem(222, 161)
            .Gem(307, 104)
            .Saw(309, 49, 0, 39)
    };
}
