partial class Game
{
    static readonly string[] PadLabel = { "←", "→", "↑", "↓", "A", "X", "LB" };
    string AcceptKey { get { return padUI ? "A" : "Enter"; } }
    string BackKey { get { return padUI ? "B" : "Esc"; } }
    static readonly Art.Symbol[] pauseIcons = {
        Art.Symbol.Play, Art.Symbol.Fire, Art.Symbol.Restart, Art.Symbol.Gear, Art.Symbol.Home, Art.Symbol.Exit
    };
    // The checkpoint action only exists once a flag is lit.
    int PauseAction(int index)
    {
        int id=!checkpoint && index>0 ? index+1 : index;
        if(!outside && !practice && id>=3) return id==3?5:id-1;
        return id;
    }
    void DrawPause()
    {
        art.Modal(34,39,332,146);
        art.Tile(39,44,148,136,0x242141);
        art.Icon(Art.Symbol.Pause,54,55,Art.Gold);
        art.Text(practice ? "Повтор" : "Пауза",70,52,Art.Gold,0,false);
        art.Text(outside ? (area+1).ToString("00")+" / "+Room.trails.Length : (level+1).ToString("00")+" / "+Room.all.Length,130,52,Art.Subtle,0,false);
        art.Text(w.room.title,54,72,Art.White,2,false);
        if(outside)
        {
            for(int i=0;i<3;i++)
            {
                bool on=(w.lit&(1<<i))!=0;
                art.Icon(Art.Symbol.Fire,56+15*i,89,on ? Art.Mint : 0x777399);
            }
            art.Text(w.Open ? "Открыто" : "Святилища",142,86,w.Open ? Art.Mint : Art.Subtle);
        }
        else art.Progress(54,91,level,cleared);
        Stat(105,Art.Symbol.Time,"Время",Clock());
        Stat(126,Art.Symbol.Skull,"Смерти",deaths.ToString());
        Stat(147,Art.Symbol.Spark,"Искры",Count()+" / "+TotalSparks);
        string[] lines=MenuLines();
        for(int i=0;i<lines.Length;i++)
            art.ActionRow(200,lines.Length==6 ? 46+22*i : lines.Length==5 ? 53+24*i : 60+27*i,152,lines[i],pauseIcons[PauseAction(i)],choice==i,tick);
        art.Text(AcceptKey+"  Выбрать     "+BackKey+"  Продолжить",200,192);
    }
    void Stat(int y,Art.Symbol icon,string label,string value)
    {
        art.Icon(icon,54,y+3,icon==Art.Symbol.Spark ? Art.Gold : Art.Subtle);
        art.Text(label,69,y,Art.Subtle,0,false);
        art.Text(value,173-value.Length*6,y,Art.White,0,false);
    }

    void DrawOptions()
    {
        bool controls=page==Page.Bindings;
        art.Modal(56,10,288,204);
        art.Icon(controls ? Art.Symbol.Keys : Art.Symbol.Gear,72,23,Art.Gold);
        art.Text(controls ? "Управление" : "Настройки",88,18,Art.Gold,2,false);
        art.Text(BackKey+"  Назад",296,20,Art.Subtle);
        art.R(70,40,260,1,Art.Line);
        string[] lines=MenuLines();
        for(int i=0;i<lines.Length;i++)
        {
            int y=controls ? 45+18*i : 45+19*i+(i>=2 ? 5 : 0)+(i>=5 ? 5 : 0);
            bool active=i==choice;
            int ink=active ? Art.Ink : Art.White;
            int accent=active ? Art.Ink : Art.Mint;
            if(!controls && (i==2 || i==5)) art.R(74,y-4,252,1,Art.Line);
            if(active) art.Tile(68,y,264,17,Art.Mint);
            if(!controls && (i==0 || i==2 || i==5))
                art.Icon(i==0 ? Art.Symbol.Music : i==2 ? Art.Symbol.Display : Art.Symbol.Keys,76,y+5,active ? ink : Art.Subtle);
            art.Text(lines[i],controls ? 82 : 94,y+2,ink,0,false);
            if(i==lines.Length-1 || (!controls && i==5))
                art.Text(i==5 ? "→" : "←",314,y+2,accent);
            else if(controls)
            {
                string key=active && waiting ? "Нажми клавишу" : binding(i);
                int width=System.Math.Max(36,key.Length*6+14);
                art.Tile(322-width,y+2,width,13,active ? Art.Ink : Art.Line);
                art.Text(key,322-width/2,y+2,active ? Art.Mint : Art.White);
            }
            else if(i<2)
            {
                int amount=i==0 ? audio.music : audio.sound;
                for(int j=0;j<10;j++)
                    art.R(210+j*9,y+6,7,5,j<amount ? accent : active ? 0x52c5b7 : Art.Line);
                art.Text(amount.ToString(),314,y+2,ink);
            }
            else
            {
                bool on=i==2 ? full : i==3 ? detail : shake;
                art.Text(on ? "Вкл" : "Выкл",275,y+2,active ? ink : Art.Subtle);
                art.Tile(299,y+3,23,11,on ? accent : active ? 0x469c96 : Art.Line);
                art.Tile(on ? 313 : 301,y+5,7,7,on ? (active ? Art.Mint : Art.Ink) : Art.White);
            }
        }
        art.R(70,191,260,1,Art.Line);
        art.Text(waiting ? "Нажми клавишу   ·   "+BackKey+"  Отмена" :
                 controls ? "Клавиатура   ·   "+AcceptKey+"  Назначить" :
                 choice<5 ? "↑ ↓  Выбор    ← →  Изменить" : "↑ ↓  Выбор    "+AcceptKey+"  Открыть",200,195,Art.Subtle);
    }

    void DrawDialog()
    {
        bool end=page==Page.End, select=page==Page.Select;
        art.Modal(91,44,218,end?156:136);
        art.Star(200,44,Art.Gold,4);
        art.Text(end ? "Врата открыты" : select ? "Выбор комнаты" : "Начать заново?",200,57,Art.Gold,2);
        if(end)
        {
            art.Text(Clock()+"     Смерти "+deaths,200,76);
            art.Text("Искры   "+Count()+" / "+TotalSparks,200,92,Art.Mint);
        }
        else if(select)
        {
            art.Text("←   "+MenuLines()[0]+"   →",200,90);
            art.Text((stars & (1 << choice))!=0 ? "Искра собрана" : "Найди искру",200,112,Art.Mint);
            art.Text(AcceptKey+"  Играть   "+BackKey+"  Назад",200,149,Art.Subtle);
            return;
        }
        else art.Text("Прогресс будет сброшен",200,85,Art.Subtle);
        string[] lines=MenuLines();
        for(int i=0;i<lines.Length;i++)
            art.ActionRow(126,(end?111:116)+i*24,148,lines[i],end ? (i==0 ? Art.Symbol.Play : Art.Symbol.Home)
                          : (i==0 ? Art.Symbol.Exit : Art.Symbol.Restart),choice==i,tick);
    }
}
