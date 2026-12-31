using System;

partial class World
{
    public Room room;
    public float x, y, vx, vy, energy;
    int pendingDash;
    int carry, springTime;
    float liftX, liftY;
    public int springPulse;
    public bool bounced, unlocked=false;
    public int lit=0;
    public bool Open { get { return room.Trail ? unlocked : room.exit>200 || (room.padX!=0 ? bounced : flag); } }
    public int t, face, air, buffer, dash, lockout, ground, wall, last, cd0, cd1, cd2;
    public int[] cracks;
    public bool ready, grab, flag, star, won, dead;
    public Action<int, float, float> effect = null;
    public World(Room r, bool checkpoint = false, bool collected = false, int anchor = -1)
    {
        room = r;
        cracks = new int[r.blocks.Count];
        flag = checkpoint;
        star = collected;
        x = (flag ? r.cx : 24) - 4;
        y = (flag ? r.cy : r.start) - 13;
        if (r.Trail) { Box p = r.Anchor(anchor); x=p.x-4; y=p.y-13; }
        face = 1;
        ready = true;
        energy = Tuning.Energy;
        ground = Floor();
        air = Tuning.Grace;
    }
    public World Copy()
    {
        World n = (World)MemberwiseClone();
        n.cracks = (int[])cracks.Clone();
        return n;
    }
    public void Emit(int i)
    {
        if (effect != null)
            effect(i, x + 4, y + 7);
    }
    public Box Block(int i)
    {
        return room.blocks[i].At(t);
    }
    public int Touch(float X, float Y)
    {
        for (int i = 0; i < room.blocks.Count; i++)
            if (cracks[i] <= 32 && (room.petals<0 || i<room.petals || flowers) &&
                Block(i).Hit(X, Y, 8, 13))
                return i;
        return -1;
    }
    int Floor()
    {
        return Touch(x, y + .06f);
    }
    static float Approach(float a, float b, float step)
    {
        return Math.Max(a - step, Math.Min(a + step, b));
    }
    void Move(float d, bool horizontal)
    {
        int steps = (int)Math.Ceiling(Math.Abs(d));
        for (int j = 0; j < steps; j++)
        {
            float X = x + (horizontal ? d / steps : 0), Y = y + (horizontal ? 0 : d / steps);
            int i = Touch(X, Y);
            if (i >= 0)
            {
                Box b = Block(i);
                if (horizontal && dash > 0 && vy == 0 && Y+13>b.y && Y+13-b.y<=Tuning.DashLip &&
                    Touch(x,b.y-13)<0 && Touch(X,b.y-13)<0)
                {
                    x = X;
                    y = b.y - 13;
                    continue;
                }
                // Clear a lip only if the displaced hitbox fits on both sides of this step.
                if (!horizontal && d < 0 && !grab)
                {
                    float offset = X + 4 < b.x + b.w * .5f ? b.x-8-X : b.x+b.w-X;
                    if (Math.Abs(offset)<=Tuning.Corner && X+offset>=0 && X+offset<=room.width-8 &&
                        Touch(X+offset,y)<0 && Touch(X+offset,Y)<0)
                    {
                        x=X+offset; y=Y;
                        continue;
                    }
                }
                if (horizontal)
                {
                    x = d > 0 ? b.x - 8 : b.x + b.w;
                    vx = 0;
                }
                else
                {
                    y = d > 0 ? b.y - 13 : b.y + b.h;
                    vy = 0;
                }
                break;
            }
            x = Math.Max(0, Math.Min(room.width-8, X));
            y = Math.Max(18, Y);
            if (y == 18 && vy < 0)
                vy = 0;
        }
    }
    bool Near(int X, int Y, int r)
    {
        return Math.Abs(x + 4 - X) <= r && Math.Abs(y + 6 - Y) <= r + 2;
    }
    public int Cool(int i)
    {
        return i == 0 ? cd0 : i == 1 ? cd1 : cd2;
    }
    // bits: left, right, up, down, jump, burst, grip
    public void Step(int keys)
    {
        int h = (keys & 2) / 2 - (keys & 1), v = (keys & 8) / 8 - (keys & 4) / 4;
        int pressed = keys & ~last;
        last = keys;
        if (cd0 > 0)
            cd0--;
        if (cd1 > 0)
            cd1--;
        if (cd2 > 0)
            cd2--;
        t++;
        if (springPulse>0) springPulse--;
        if (springTime>0) springTime--;
        if (carry>0) carry--;
        for (int i = 0; i < room.blocks.Count; i++)
        {
            Box b = Block(i);
            if (b.fragile)
            {
                if (cracks[i] == 0 && ground == i)
                {
                    cracks[i] = 1;
                    Emit(7);
                }
                else if (cracks[i] > 0 && ++cracks[i] > 144 && !b.Hit(x, y, 8, 13))
                    cracks[i] = 0;
            }
            if (b.dx != 0 || b.dy != 0)
            {
                Box old = room.blocks[i].At(t - 1);
                if (ground == i)
                {
                    x += b.x - old.x;
                    y += b.y - old.y;
                    // Use the path tangent instead of the integer pixel displacement.
                    float rate=(float)(Math.Sin(t*Math.PI/95)*Math.PI/190);
                    if (Math.Abs(rate)>.001f)
                    {
                        liftX=b.dx*rate*Tuning.LiftScale;
                        liftY=Math.Min(0,b.dy*rate*Tuning.LiftScale);
                        carry=Tuning.LiftMemory;
                    }
                }
                else if (b.Hit(x, y, 8, 13))
                {
                    if (b.dy != 0)
                        y = b.y < old.y ? b.y - 13 : b.y + b.h;
                    else
                        x = b.x < old.x ? b.x - 8 : b.x + b.w;
                }
            }
        }
        ground = Floor();
        wall = Touch(x - 1, y) >= 0 ? -1 : Touch(x + 1, y) >= 0 ? 1 : 0;
        if (ground >= 0)
        {
            if (room.blocks[ground].dx==0 && room.blocks[ground].dy==0) carry=0;
            air = Tuning.Grace;
            energy = Tuning.Energy;
            if (dash == 0)
                ready = true;
        }
        else if (air > 0)
            air--;
        if(room.Trail) UseSite(keys,pressed);
        if ((pressed & 16) != 0)
            buffer = Tuning.Buffer;
        else if (buffer > 0)
            buffer--;
        if (lockout > 0)
            lockout--;
        grab = false;
        if (h != 0 && lockout == 0 && dash == 0)
            face = h;
        if ((pressed & 32) != 0) pendingDash = Tuning.DashBuffer;
        else if (pendingDash > 0) pendingDash--;
        if (pendingDash > 0 && ready && dash == 0)
        {
            pendingDash = 0;
            if (h == 0 && v == 0)
                h = face;
            float speed = Tuning.Dash * (h * v == 0 ? 1 : .707107f);
            vx = h * speed;
            vy = v * speed;
            ready = false;
            dash = Tuning.Burst;
            springTime=carry=sail=0;
            air = 0;
            lockout = 0;
            Emit(1);
        }
        // A late jump can flow out of a grounded horizontal dash.
        bool launch=dash>0 && dash<=4 && vy==0 && ground>=0 && buffer>0;
        if (launch) { dash=0; vx*=.52f; }
        if (dash > 0)
        {
            Move(vx, true);
            Move(vy, false);
            if (--dash == 0)
            {
                vx *= .42f;
                vy *= .33f;
            }
        }
        else
        {
            int kick = wall;
            if (buffer>0 && air==0 && kick==0 && lockout==0)
                kick = Touch(x-Tuning.WallReach,y)>=0 ? -1 : Touch(x+Tuning.WallReach,y)>=0 ? 1 : 0;
            if(rope>=0)
            {
                grab=true;
                vx=0;
                vy=Math.Max(-3.15f,room.sites[rope].link-y-13);
                energy=Math.Max(0,energy-.32f);
                if(vy>=0) { rope=-1; air=Tuning.Grace; vy=-3.4f; }
            }
            else if (buffer > 0 && (air > 0 || (kick != 0 && lockout==0)))
            {
                vy = -Tuning.Jump;
                if (air == 0)
                {
                    vx = -kick * 3.35f;
                    face = -kick;
                    lockout = 8;
                }
                else if (carry>0)
                {
                    vx+=liftX;
                    vy+=liftY;
                }
                carry=springTime=0;
                buffer = air = 0;
                Emit(0);
            }
            else if (wall != 0 && (keys & 64) != 0 && energy > 0 && lockout == 0 && (ground < 0 || v < 0))
            {
                grab = true;
                face = wall;
                vx = 0;
                vy = v * Tuning.Climb;
                energy = Math.Max(0, energy - (v < 0 ? 1 : .32f));
            }
            if (!grab)
            {
                if (lockout == 0)
                {
                    bool turn = vx*h < 0;
                    float step = ground < 0 ? (turn ? Tuning.AirTurn : Tuning.Air)
                        : turn ? Tuning.Turn : h == 0 ? Tuning.Brake : Tuning.Accel;
                    if(vx*h>Tuning.Speed)step=.09f;
                    vx = Approach(vx, h * Tuning.Speed, step);
                }
                if ((keys & 16) == 0 && springTime==0 && vy < -Tuning.Cut)
                    vy = Approach(vy, -Tuning.Cut, 1.65f);
                bool apex = Math.Abs(vy) < 1.05f && (keys & 16) != 0 && ground < 0;
                vy = Math.Min(Tuning.Fall, vy + (apex ? Tuning.ApexGravity : Tuning.Gravity));
                if (wall != 0 && wall == h && vy > 2.1f)
                    vy = 2.1f;
            }
            if(sail>0 && !grab)
            {
                // The gust crosses hazards even if the player keeps holding forward.
                float remaining=room.sites[active].link-(x+4)+h*5;
                vx=Math.Max(-4.8f,Math.Min(4.8f,remaining));
                if(Math.Abs(remaining)>5) vy=Math.Min(vy,.72f);
            }
            float impact = vy;
            Move(vx, true);
            Move(vy, false);
            if (ground < 0 && Floor() >= 0 && impact > 1.8f)
                Emit(2);
        }
        ground = Floor();
        if(room.padX!=0 && ground>=0 && vy>=0 && Math.Abs(y+13-room.padY)<1 &&
           Math.Abs(x+4-room.padX)<=12)
        {
            vy=-Tuning.SpringSpeed;
            vx*=.55f;
            dash=air=buffer=carry=0;
            ready=true;
            energy=Tuning.Energy;
            springTime=20;
            springPulse=13;
            bounced=true;
            y-=1;
            ground=-1;
            Emit(3);
        }
        if (ground >= 0 && dash == 0)
        {
            ready = true;
            energy = Tuning.Energy;
        }
        if (y > room.height+1 || Touch(x, y) >= 0)
            dead = true;
        foreach (Box hazard in room.traps)
        {
            Box b = hazard.At(t);
            if (b.Hit(x + 1, y + 2, 6, 10))
                dead = true;
        }
        if (dead)
        {
            Emit(4);
            return;
        }
        for (int i = 0; i < room.gems.Count; i++)
        {
            Box g = room.gems[i];
            if (!ready && Cool(i) == 0 && Near(g.x, g.y, 11))
            {
                ready = true;
                if (i == 0)
                    cd0 = 130;
                else if (i == 1)
                    cd1 = 130;
                else
                    cd2 = 130;
                Emit(3);
            }
        }
        if (!star && Near(room.sx, room.sy, 10))
        {
            star = true;
            Emit(6);
        }
        if (!flag && room.cx > 0 && Near(room.cx, room.cy - 9, 11))
        {
            flag = true;
            Emit(8);
        }
        if (!room.Trail && Open && Near(room.exit, room.end - 13, 13))
        {
            won = true;
            Emit(9);
        }
    }
}
