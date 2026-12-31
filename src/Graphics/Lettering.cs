using System;
using System.Collections.Generic;

partial class Art
{
    // One base-32 digit per five-pixel row. All strokes land on the game grid.
    static readonly Dictionary<char,string> glyphs = new Dictionary<char,string>();
    static void Alphabet(string chars, string data)
    {
        string[] rows = data.Split(' ');
        for (int i=0; i<chars.Length; i++) glyphs[chars[i]]=rows[i];
    }
    static Art()
    {
        Alphabet("+", "004V400");
        Alphabet("АБВГДЕЁЖЗИ", "EHHVHHH VGGUHHU UHHUHHU VGGGGGG 79999VH VGGUGGV A0VGUGV LLLELLL U11E11U HJLLPHH");
        Alphabet("ЙКЛМНОПРСТ", "A4HJLPH HIKOKIH 799999H HRLLHHH HHHVHHH EHHHHHE VHHHHHH UHHUGGG EHGGGHE V444444");
        Alphabet("УФХЦЧШЩЪЫЬ", "HHHA44O 4ELLLE4 HHA4AHH IIIIIV1 HHHF111 LLLLLLV LLLLLV1 O88E99E HHHPLLP GGGUHHU");
        Alphabet("ЭЮЯ", "EH171HE ILLTLLI FHHF591");
        Alphabet("ABCDEFGHIJKLMNOPQRSTUVWXYZ", "EHHVHHH UHHUHHU EHGGGHE UHHHHHU VGGUGGV VGGUGGG EHGNHHE HHHVHHH E44444E 71111HE HIKOKIH GGGGGGV HRLLHHH HPLJHHH EHHHHHE UHHUGGG EHHHLID UHHUKIH FGGE11U V444444 HHHHHHE HHHHHA4 HHHLLLA HHA4AHH HHA4444 V1248GV");
        Alphabet("0123456789", "EHHHHHE 4C4444E EH1248V U11E11U 26AIV22 VGGU11U EGGUHHE V124888 EHHEHHE EHHF11E");
        Alphabet("↑↓←→×/:.·—-?!…", "4EL4444 4444LE4 048V840 021V120 0HA4AH0 112448G 0040040 0000004 0004000 000V000 000E000 EH12404 4444404 000000L");
    }
    public void Text(string s, int x, int y, int c = White, int size = 0, bool center = true)
    {
        int step = size == 2 ? 7 : 6;
        if (center)
        {
            int width = 0;
            foreach (char ch in s) width += ch == ' ' ? 4 : step;
            x -= width / 2;
        }
        y += 3 + size;
        foreach (char ch in s)
        {
            if (ch == ' ') { x += 4; continue; }
            string rows;
            if (!glyphs.TryGetValue(char.ToUpperInvariant(ch), out rows)) rows = glyphs['?'];
            for (int j = 0; j < 7; j++)
            {
                int bits = rows[j] <= '9' ? rows[j]-'0' : rows[j]-'A'+10;
                for (int i = 0; i < 5; i++)
                {
                    if ((bits & (16 >> i)) == 0) continue;
                    int start = i;
                    while (i < 4 && (bits & (8 >> i)) != 0) i++;
                    R(x + start, y + j, i - start + 1, 1, c);
                }
            }
            x += step;
        }
    }
}
