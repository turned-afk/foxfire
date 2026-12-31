using System;

partial class Art
{
    int landing;
    float stride;
    float scarfX,scarfY;
    struct Echo { public int x,y,face,life; }
    Echo[] trail = new Echo[8];
    public void ResetMotion()
    {
        Array.Clear(trail,0,trail.Length);
        landing = 0;
        stride = 0;
        scarfX = -1;
        scarfY = 0;
    }
    public void Motion(World w)
    {
        if (w.ground >= 0) stride += Math.Abs(w.vx)*.21f;
        scarfX += ((w.grab ? -w.face : -Math.Sign(w.vx==0?w.face:w.vx)) - scarfX)*.27f;
        scarfY += (Math.Max(-7,Math.Min(6,-1.45f*w.vy))-scarfY)*.31f;
        for (int i=0;i<trail.Length;i++) if (trail[i].life>0) trail[i].life--;
        if (w.dash>0)
            trail[w.t%8] = new Echo { x=(int)w.x+4,y=(int)w.y+13,face=w.face,life=8 };
    }
    void Actor(World w,int x,int y,bool detail)
    {
        if (detail)
            for (int i=1;i<8;i+=2)
            {
                Echo e=trail[(w.t+i)%8];
                if (e.life==0) continue;
                int shade=Mix(0x51447b,Mint,e.life/9.0);
                R(e.x-4,e.y-11,9,7,shade);
                R(e.x-3,e.y-13,2,3,shade);
                R(e.x+2,e.y-13,2,3,shade);
                R(e.x-3,e.y-4,6,3,shade);
                R(e.x-(e.face>0?12:0),e.y-7,12,1,Mint);
            }
        bool slide=w.wall!=0 && w.ground<0 && w.vy>0 && w.vy<=2.1f && w.face==w.wall;
        Fox(x,y,w.face,w.t,w.ready,w.vx,w.vy,w.ground<0,w.grab||slide,w.dash>0,landing);
    }
    static readonly string[] mask = {
        ".k.......k...",".kwk....kwk..",".kpwkkkkwpk..",".kpwwwwwwpk..",
        ".kwwwwwwwwwk.","kswwrwwwwrwk.","kswwkwwwwkwk.","kswwkwwwwkwk.",
        ".ksswwwkwsk..","..kksswssk...","....kkkkk...."
    };
    void Fox(int x,int y,int f,int t,bool charged,float vx,float vy,bool air,bool grip,bool dash,int land)
    {
        bool run=!air && Math.Abs(vx)>.25f;
        double wave=Math.Sin(run?stride:t*.085);
        int squash=air?0:land>4?2:land>2?1:0;
        int lift=grip?0:dash?2:air?(vy< -2?-1:0):squash+(run?Math.Abs(wave)>.65?0:1:wave>.5?1:0);
        int lean=grip?-2:dash?3:run?1:0;
        int coat=charged?0x268e98:0x735284;
        if (!air) R(x-5,y-1,10,1,Ink);
        // A tapered tail and a separate silk ribbon lag behind the torso.
        for (int i=0;i<10;i++)
        {
            double u=i/9.0;
            int a=x-f*(2+i), b=y-4+(int)Math.Round(u*(Math.Sin(t*.12-i*.2)*1.8-2-vy*.42));
            int h=i<2?1:i<7?2:1;
            R(a,b-h-1,1,2*h+3,Ink);
            R(a,b-h,1,2*h+1,i<6?0xe19376:White);
            R(a,b-h,1,h,i<6?0xffca8f:White);
        }
        for (int side=-1;side<=1;side+=2)
        {
            int step=run?(int)Math.Round(wave*3):air?1:0;
            int foot=x+f*side*(2+step);
            int rise=run?(int)Math.Max(0,side*Math.Cos(stride)*3):air?(side>0?2:1):0;
            if (grip) {foot=x+f*2;rise=2+side*(int)(2*Math.Sin(t*.36));}
            R(foot-1,y-rise-4,3,4,Ink);
            R(foot-1,y-rise-3,2,2,0x714467);
        }
        R(x-4,y-8+lift,9,6,Ink);
        R(x-3,y-7+lift,7,4,coat);
        R(x-2,y-6+lift,4,2,charged?Mint:0xb491ce);
        float stretch=t==0 || location<0 ? -f : scarfX;
        float sway=location<0 ? 0 : scarfY;
        for (int i=13;i>=0;i--)
        {
            double u=i/13.0;
            int b=y-8+lift+(int)Math.Round((Math.Sin(t*.18-i*.42)*1.6+sway+(run?-1:1))*u);
            int a=x-f*3+(int)Math.Round(stretch*i);
            R(a,b,1,3,0xa3274a);
            R(a,b,1,i<12?2:1,i==12?Gold:Red);
        }
        for(int j=0;j<mask.Length;j++)
        for(int i=0;i<mask[j].Length;i++)
        {
            char cell=mask[j][i];
            if(cell=='.')continue;
            if(j==6 && t%187>181 && (i==4||i==9))cell='w';
            int color=cell=='k'?Ink:cell=='p'?0xf2968b:cell=='r'?Red:cell=='s'?0xeac0ac:White;
            Dot(x+f*(i-6+lean),y-17+lift+j,color);
        }
        R(x-4,y-8+lift,9,2,Red);
        R(x-3,y-7+lift,6,1,0xc4324e);
        R(x+f*3,y-8+lift,2,2,charged?Mint:Gold);
        if(grip)R(x+f*4-1,y-9+(int)(2*Math.Sin(t*.36)),2,3,White);
    }
}
