using System;

partial class Game
{
    bool outside, upHeld;
    int area, rest, cleared, destination;
    Room Current { get { return outside ? Room.trails[area] : Room.all[level]; } }
    int SparkBit { get { return 1 << (outside ? Room.all.Length+area : level); } }
    int TotalSparks { get { return Room.all.Length+Room.trails.Length; } }
    int Nearby()
    {
        return w.ground<0 || w.dash>0 ? -2 : w.room.Nearby(w.x+4,w.y+13);
    }
    void Travel(int valley,int anchor)
    {
        area=valley;
        rest=anchor;
        level=area*3;
        checkpoint=false;
        outside=true;
        EnterRoom();
    }
    void Explore(int bits)
    {
        int near=Nearby();
        // Passing a shrine remembers a safe floor. Entering it needs a separate tap.
        if(near>=-1 && near!=rest)
        {
            rest=near;
            Save();
        }
        bool up=(bits&4)!=0;
        bool enter=up && !upHeld && (bits&123)==0;
        upHeld=up;
        if(!enter || near==-2 || (near==-1 && area==0) || (near==3 && !w.Open)) return;
        destination=near;
        w.won=true;
        w.Emit(9);
    }
    void CrossPass()
    {
        if(destination<0) Travel(area-1,3);
        else if(destination<3)
        {
            outside=false;
            level=area*3+destination;
            EnterRoom();
        }
        else if(area+1<Room.trails.Length) Travel(area+1,-1);
        else
        {
            completed=true;
            outside=false;
            level=Room.all.Length-1;
            Go(Page.End);
            art.endFade=ArrivalTicks;
        }
    }
    void TrailHint()
    {
        int near=Nearby();
        string key=padUI ? "↑" : binding(2);
        string label="";
        int site=w.AtSite();
        if(site>=0) label=(padUI?"LB":binding(6))+"   "+w.room.sites[site].Verb;
        else if(near>=0 && near<3)
            label=key+(((w.lit>>near)&1)!=0 ? "  Повтор" : "  Войти")+"  ·  "+Room.all[area*3+near].title;
        else if(near==-1 && area>0 && w.t<95) label=w.room.title;
        else if(near==-1 && area>0) label=key+"   Назад   ·   "+Room.trails[area-1].title;
        else if(near==3) label=!w.Open ? "Зажги три святилища" :
            key+"   "+(area==4?"К вершине":Room.trails[area+1].title);
        else if(w.t<255 && area==0 && cleared==0)
            label=padUI ? "← →  Идти   A  Прыжок   X  Рывок   Start  Пауза" :
                binding(0)+" "+binding(1)+"  Идти    "+binding(4)+"  Прыжок    "+binding(5)+"  Рывок    Esc  Пауза";
        else if(w.t<140 || w.t<285 && w.lit==7)
            label=w.lit==7 ? "Перевал открыт" :
                  w.room.title;
        if(label=="") return;
        int y=art.OnScreenY(w.y)>160 ? 8 : 196;
        int width=label.Length*6+14;
        art.Tile(200-width/2,y,width,17,Art.Ink);
        art.Text(label,200,y+2,near>=0?Art.Gold:Art.White);
    }
}
