using System;

partial class Art
{
    // Five-bit rows for the hand-lettered title.
    static readonly byte[][] title = {
        new byte[]{14,17,17,17,17,17,14}, new byte[]{31,16,16,16,16,16,16},
        new byte[]{14,17,17,17,17,17,14}, new byte[]{17,17,17,31,17,17,17},
        new byte[]{16,16,16,30,17,17,30}
    };

    public const int Subtle = 0xb9b7d9, Panel = 0x191934, Line = 0x393859;
    // Seven-pixel menu pictograms, one mask per row.
    static readonly byte[][] icons = {
        new byte[]{64,112,124,127,124,112,64}, new byte[]{8,8,8,127,8,8,8},
        new byte[]{8,93,62,107,62,93,8}, new byte[]{120,72,66,79,66,72,120},
        new byte[]{64,94,97,96,113,10,28}, new byte[]{8,28,62,127,54,54,54},
        new byte[]{12,10,42,73,93,62,28}, new byte[]{54,54,54,54,54,54,54},
        new byte[]{28,34,73,79,65,34,28}, new byte[]{62,127,73,73,127,62,42},
        new byte[]{8,28,42,85,42,28,8}, new byte[]{15,9,9,9,57,121,48},
        new byte[]{127,65,65,65,127,8,62}, new byte[]{0,127,85,127,65,127,0}
    };
    public enum Symbol { Play, Add, Gear, Exit, Restart, Home, Fire, Pause, Time, Skull, Spark, Music, Display, Keys }
    public void Icon(Symbol symbol, int x, int y, int color, int scale = 1)
    {
        byte[] rows = icons[(int)symbol];
        for (int j=0; j<7; j++)
            for (int i=0; i<7; i++)
                if ((rows[j] & (64>>i)) != 0) R(x+i*scale,y+j*scale,scale,scale,color);
    }

    public void Tile(int x,int y,int width,int height,int color)
    {
        R(x+2,y,width-4,height,color);
        R(x,y+2,width,height-4,color);
    }
    public int menuAge;
    public void Modal(int x,int y,int width,int height)
    {
        // Ease the panel into place without delaying input.
        int remaining = Math.Max(0,8-menuAge);
        Wash(0,0,400,224,Ink,148-remaining*9);
        g.TranslateTransform(0,(remaining*remaining+4)/9);
        Tile(x,y+3,width,height,Ink);
        Tile(x,y,width,height,Line);
        Tile(x+1,y+1,width-2,height-2,Panel);
    }
    public void Progress(int x,int y,int current,int cleared)
    {
        for(int i=0;i<Room.all.Length;i++)
            R(x+8*i,y,6,3,(cleared & (1<<i))!=0 ? Mint : i==current ? Gold : 0x464569);
    }
    public void ActionRow(int x,int y,int width,string label,Symbol icon,bool active,int tick)
    {
        if(active)
        {
            Tile(x,y+2,width,19,0x33797d);
            Tile(x,y,width,19,Mint);
            int right=x+width-11+(int)(1.6*Math.Sin(tick*.09));
            for(int j=-3;j<=3;j++) R(right-Math.Abs(j),y+9+j,2,1,Ink);
        }
        Icon(icon,x+9,y+6,active ? Ink : Gold);
        Text(label,x+25,y+3,active ? Ink : White,0,false);
    }
    public void Home(string[] lines, int selected, int tick, int level, bool completed, bool padUI, string trail, int cleared)
    {
        for(int x=0;x<248;x+=4)
        {
            double t = Math.Min(1, (248-x)/106.0);
            Wash(x,0,4,224,Ink,(int)(244*t*t*(3-2*t)));
        }
        Icon(Symbol.Fire,25,15,0xff7858,2);
        R(31,23,2,4,Gold);
        Text("Л И С И Й",49,13,Gold,2,false);
        R(111,21,32,1,0x915264);
        Star(149,21,Gold,3);
        for (int i=0;i<title.Length;i++)
            for (int row=0;row<7;row++)
                for (int col=0;col<5;col++)
                    if ((title[i][row] & (16>>col))!=0)
                    {
                        int x=25+i*26+col*4, y=35+row*4;
                        R(x,y+3,5,4,0xba414b);
                        R(x,y,5,4,row<4 ? White : row==4 ? 0xffe6b2 : row==5 ? Gold : 0xff945d);
                    }
        bool saved = lines.Length==4;
        if(saved)
        {
            Text(completed ? "Все врата открыты" : trail!="" ? trail : (level+1).ToString("00")+"  /  "+Room.all[level].title,
                 26,72,Subtle,0,false);
            Progress(26,87,completed ? Room.all.Length : level,cleared);
        }
        for(int i=0;i<lines.Length;i++)
        {
            int y=(saved ? 99 : 87)+23*i;
            ActionRow(20,y,145,lines[i],(Symbol)(i+(saved ? 0 : 1)),i==selected,tick);
        }
        Text(padUI ? "↑ ↓  Выбор    A  ОК" : "↑ ↓  Выбор    Enter  ОК",26,202,Subtle,0,false);
        if (!padUI) Text("F11  Экран",352,202,White);
    }
}
