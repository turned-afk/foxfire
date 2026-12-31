using System;

partial class Art
{
    float viewX,viewY;
    int lookTicks;
    public int OnScreenY(float y) { return (int)(y-viewY); }
    public void Follow(World w,bool snap)
    {
        if(w.pulse==44 && w.active>=0 && w.room.sites[w.active].kind==Feature.Mirror) snap=true;
        if(!w.room.Trail)
        {
            viewX=viewY=0;
            camera=snap ? w.x/13f : camera+(w.x/13f-camera)*.19f;
            return;
        }
        // Keep small jumps in a dead zone. Look farther down when descending.
        float x=w.x+4, y=w.y+7;
        float aimX=x-200+Math.Max(-53,Math.Min(53,w.vx*17));
        float aimY=y-115+Math.Max(-28,Math.Min(35,w.vy*7));
        int look=((w.last&8)!=0?1:0)-((w.last&4)!=0?1:0);
        if(snap || look==0 || w.ground<0 || Math.Abs(w.vx)>.12f) lookTicks=0;
        else lookTicks++;
        bool looking=lookTicks>9;
        if(looking) aimY+=look*102;
        if(snap) { viewX=x-200; viewY=y-115; }
        else
        {
            if(Math.Abs(aimX-viewX)>21) viewX+=(aimX-viewX-Math.Sign(aimX-viewX)*21)*.11f;
            if(Math.Abs(aimY-viewY)>32) viewY+=(aimY-viewY-Math.Sign(aimY-viewY)*32)*.12f;
            viewY=Math.Max(y-(looking?191:160),Math.Min(y-(looking?33:64),viewY));
        }
        viewX=Math.Max(0,Math.Min(w.room.width-400,viewX));
        viewY=Math.Max(0,Math.Min(w.room.height-224,viewY));
        camera=31*viewX/(w.room.width-400);
    }
    void Shrine(int x,int y,int index)
    {
        // Carved pillars, a rope of paper charms and a hanging bronze bell.
        R(x-17,y-34,35,34,0x211c39);
        R(x-11,y-31,23,31,Ink);
        for(int i=-1;i<=1;i+=2)
        {
            int u=x+16*i;
            R(u-3,y-38,7,38,Ink);
            R(u-2,y-36,5,32,0xad4443);
            R(u-2,y-36,1,32,0xff9661);
            R(u-4,y-6,9,6,Ink);
            R(u-3,y-5,7,2,0x6a5060);
            R(u-3,y-24,7,2,Gold);
            R(u+i*7,y-35,1,12,Ink);
            Lantern(u+i*7,y-22);
        }
        for(int j=-27;j<=27;j++)
        {
            int top=y-43+(Math.Abs(j)>19?-(Math.Abs(j)-19)/2:0);
            R(x+j,top,1,7,Ink);
            R(x+j,top+1,1,2,j%4==0?0x50345e:0x754764);
            Dot(x+j,top,Gold);
            R(x+j,top+6,1,2,0xd64448);
        }
        R(x-21,y-34,43,3,Ink);
        for(int j=-14;j<=14;j++)
        {
            int a=y-30+(196-j*j)/42;
            Dot(x+j,a,Gold);
            if(j%6==0) R(x+j,a+1,2,3,White);
        }
        for(int j=0;j<=index;j++) Star(x-index*5+j*10,y-40,Gold,2);
    }
    void Scenery(Room r)
    {
        Random random=new Random(774+location);
        // Long shadows and broken wooden supports lead down into the ravine.
        for(int j=0;j<20;j++) Wash(0,323+10*j,r.width,10,Ink,12+5*j);
        Wash(0,523,r.width,53,Ink,112);
        if(interior==0) for(int k=0;k<24;k++)
        {
            int u=random.Next(r.width);
            Pine(u,r.height,random.Next(58,192),Mix(Ink,hues[6],.56));
        }
        foreach(Box b in r.StaticBlocks())
        {
            if(b.w<65 || b.h<20 || b.y+b.h>r.height-10) continue;
            int y=b.y+b.h-3;
            int c=Mix(Ink,hues[6],.50);
            for(int j=0;j<2;j++)
            {
                int x=b.x+(j==0?13:b.w-18);
                R(x,y,5,47,c);
                R(x+1,y,1,37,hues[6]);
                for(int n=0;n<20;n++) R(x+(j==0?n:-n),y+19-n,4,3,c);
                R(x-1,y+34,7,3,c);
            }
            int u=b.x+b.w/2;
            R(u,y,1,14,Ink);
            if(interior==1) Star(u,y+15,Mint,3);
            else Lantern(u,y+15);
        }
        Ornaments(r);
        for(int j=0;j<3;j++) Sanctuary(r.shrines[j].x,r.shrines[j].y,j);
        if(location!=0) Gate(36,r.start);
    }
    void TrailLights(World w,int tick)
    {
        Room r=w.room;
        for(int i=0;i<3;i++)
        {
            Box p=r.shrines[i];
            int x=p.x,y=p.y-15;
            if(x<viewX-40 || x>viewX+440 || y<viewY-50 || y>viewY+274) continue;
            bool lit=(w.lit&(1<<i))!=0;
            int color=lit?Mint:Gold;
            int offset=(int)Math.Round(2*Math.Sin(tick*.08+i));
            Glow(x,y,lit?12:7,color);
            Star(x,y+offset,color,5);
            if(lit) {R(x-10,y+12,21,2,Mint); Star(x,y-38,Mint,3);}
            else
                for(int n=-3;n<=3;n++) R(x+n,y-39+offset+Math.Abs(n),1,2,White);
        }
        for(int i=0;i<3;i++)
            Star(r.exit-10+i*10,r.end-52,(w.lit&(1<<i))!=0 ? Mint:Ink,3);
    }
}
