using System;

enum Feature { Bell, Fountain, Silk, Sail, Mirror }

struct Site
{
    public readonly Feature kind;
    public readonly int x,y,link;
    public readonly float lift;
    public Site(Feature type, int x, int y, int link=0, float lift=0)
    {
        kind=type;
        this.x=x;
        this.y=y;
        this.link=link;
        this.lift=lift;
    }
    public string Verb
    {
        get
        {
            switch(kind)
            {
            case Feature.Bell: return "Позвонить";
            case Feature.Fountain: return "Открыть шлюз";
            case Feature.Silk: return "Держи для подъёма";
            case Feature.Sail: return "Поймать ветер";
            default: return "Шаг в зеркало";
            }
        }
    }
}

partial class Room
{
    public Site[] sites=new Site[0];
    public Box[] posts=new Box[0];
    public int petals=-1;

    Room Stops(params Site[] points) { sites=points; return this; }
    Room Signs(params Box[] forks) { posts=forks; return this; }
    Room Bloom(params Box[] steps)
    {
        petals=blocks.Count;
        blocks.AddRange(steps);
        return this;
    }
    public Box Direction(Box from,int mask)
    {
        int best=int.MaxValue;
        Box target=Anchor(3);
        for(int i=0;i<3;i++)
        {
            if((mask&(1<<i))!=0) continue;
            Box p=shrines[i];
            int x=p.x-from.x, y=p.y-from.y;
            int d=x*x+y*y;
            if(d<best) { target=p; best=d; }
        }
        return target;
    }
}

partial class World
{
    public int active=-1, pulse, rope=-1, sail;
    public bool flowers;
    public int AtSite()
    {
        if(dash>0 || rope>=0) return -1;
        for(int i=0;i<room.sites.Length;i++)
        {
            Site p=room.sites[i];
            if(p.kind==Feature.Bell && flowers) continue;
            if(Math.Abs(x+4-p.x)>13) continue;
            if(p.kind==Feature.Silk)
            {
                if(y+13<=p.y+9 && y+13>p.link+4) return i;
            }
            else if(ground>=0 && Math.Abs(y+13-p.y)<2) return i;
        }
        return -1;
    }

    // Only a deliberate grip starts a device. Wall climbing remains available beside it.
    void UseSite(int keys, int pressed)
    {
        if(pulse>0) pulse--;
        if(sail>0 && (--sail==0 || ground>=0 || dash>0 || wall!=0)) sail=0;
        if(rope>=0 && ((keys&64)==0 || (pressed&48)!=0 || energy<=0))
        {
            rope=-1;
            air=Tuning.Grace;
            vy=-1;
        }
        if((pressed&64)==0 || (keys&59)!=0 || rope>=0) return;
        int n=AtSite();
        if(n<0) return;
        Site p=room.sites[n];
        if(Touch(p.x-4,y)>=0) return;
        active=n;
        pulse=44;
        carry=pendingDash=buffer=sail=lockout=0;
        vx=vy=0;
        x=p.x-4;
        Emit(p.kind==Feature.Bell ? 6 : p.kind==Feature.Sail ? 1 : 3);
        switch(p.kind)
        {
        case Feature.Bell:
            flowers=true;
            break;
        case Feature.Silk:
            rope=n;
            break;
        case Feature.Fountain:
        case Feature.Sail:
            vy=-p.lift;
            springTime=34;
            if(p.kind==Feature.Sail) { face=Math.Sign(p.link-p.x); sail=112; }
            air=0;
            ground=-1;
            ready=true;
            break;
        case Feature.Mirror:
            Site target=room.sites[p.link];
            x=target.x-4;
            y=target.y-13;
            ground=Floor();
            ready=true;
            Emit(8);
            break;
        }
    }
}
