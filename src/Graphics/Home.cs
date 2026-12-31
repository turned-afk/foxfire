using System;
using System.Drawing;

partial class Art
{
    // Five-bit rows for the hand-lettered title.
    static readonly byte[][] title = {
        new byte[]{14,17,17,17,17,17,14}, new byte[]{31,16,16,16,16,16,16},
        new byte[]{14,17,17,17,17,17,14}, new byte[]{17,17,17,31,17,17,17},
        new byte[]{16,16,16,30,17,17,30}
    };

    public void Home(string[] lines, int selected, int tick, string room)
    {
        for (int x = 0; x < 264; x += 4)
        {
            double t = Math.Min(1, (264 - x) / 118.0);
            using (var shade = new SolidBrush(Color.FromArgb((int)(243*t*t*(3-2*t)), 19, 16, 43)))
                g.FillRectangle(shade, x, 0, 4, 224);
        }
        Star(31, 29, Gold, 4);
        Text("Л И С И Й", 41, 20, Gold, 2, false);
        R(119, 29, 29, 1, 0xb36a66);
        for (int i = 0; i < title.Length; i++)
            for (int row = 0; row < 7; row++)
                for (int col = 0; col < 5; col++)
                    if ((title[i][row] & (16 >> col)) != 0)
                    {
                        int x = 26 + i*25 + col*4, y = 47 + row*4;
                        if (row == 6) R(x, y+4, 5, 2, 0xd95151);
                        R(x, y, 5, 4, row < 5 ? White : row == 5 ? 0xffe6b2 : 0xffcb82);
                    }

        for (int i = 0; i < lines.Length; i++)
        {
            int y = (lines.Length == 4 ? 96 : 105) + 25*i;
            bool focus = i == selected;
            if (focus)
            {
                R(27, y+2, 125, 22, 0xbb4450);
                R(24, y+3, 131, 16, Gold);
                R(27, y, 125, 22, Gold);
                int arrow = 142 + (int)(2*Math.Sin(tick*.09));
                for (int j = -4; j <= 4; j++)
                    R(arrow-Math.Abs(j), y+11+j, 3, 1, Ink);
            }
            Text(lines[i], 34, y+2, focus ? Ink : White, 2, false);
            if (i == 0 && room != "")
                Text(room, 125, y+4, focus ? Ink : Gold);
        }
        R(0, 201, 400, 23, Ink);
        Text("↑ ↓   Выбор", 23, 205, White, 0, false);
        Text("Enter   Открыть", 109, 205, White, 0, false);
        Text("F11   Экран", 309, 205, Gold, 0, false);
    }
}
