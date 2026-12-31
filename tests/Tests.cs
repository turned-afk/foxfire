using System;
using System.IO;
#if !SDL
using System.Windows.Forms;
#endif
using System.Diagnostics;
partial class Game
{
    void Check(bool ok, string s)
    {
        File.AppendAllText("results.txt", (ok ? "OK " : "FAIL ") + s + "\r\n");
        if (!ok)
            throw new Exception(s);
    }
#if !SDL
    void Pump() { Application.DoEvents(); }
#endif
    void Shot(string name)
    {
        int opened = openedAt;
        openedAt = tick - 8;
        Render();
        openedAt = opened;
        Refresh();
        Pump();
#if SDL
        using (var data = frame.Encode(SkiaSharp.SKEncodedImageFormat.Png, 100))
            File.WriteAllBytes(name + ".png", data.ToArray());
#else
        frame.Save(name + ".png", System.Drawing.Imaging.ImageFormat.Png);
#endif
    }
    void Settle()
    {
        int elapsed = frames;
        for (int i = 0; i < 45 && (transition != 0 || art.endFade > 0); i++)
        {
            tick++;
            art.Update();
            if (page == Page.Play) Advance(0);
            Render();
        }
        if (transition != 0 || frames != elapsed) throw new Exception("transition timing");
    }
    byte[] TrailRoute(int valley,int leg)
    {
        return File.ReadAllBytes("routeT"+valley+"-"+leg+".bin");
    }
    void WalkTo(int leg)
    {
        foreach(byte k in TrailRoute(area,leg))
        {
            Advance(k);
            tick++;
            art.Update();
            if(tick%8==0) Render();
            if(tick%32==0) { Pump(); Refresh(); }
        }
        Check(!w.dead && outside && Nearby()==leg,"arrive "+area+" / "+leg);
        Advance(0);
        Advance(4);
        Check(transition==ExitTicks,"enter "+area+" / "+leg);
        Settle();
    }
    void CheckSites()
    {
        for(int i=0;i<5;i++)
        {
            Travel(i,-1);
            Settle();
            Room r=w.room;
            for(int j=0;j<r.sites.Length;j++)
            {
                Site p=r.sites[j];
                w=new World(r);
                w.x=p.x-4; w.y=p.y-13;
                w.Step(0);
                art.Follow(w,true);
                Check(w.AtSite()==j,"reach feature "+i+"-"+j);
                Shot("site"+i+"-"+j);
                int y=p.y;
                w.Step(p.kind==Feature.Silk ? 68 : 64);
                for(int k=0;k<15;k++) { w.Step(64); art.Follow(w,false); }
                Shot("use"+i+"-"+j);
                Check(!w.dead && w.active==j,"activate feature "+i+"-"+j);
                if(p.kind==Feature.Silk)
                {
                    Check(w.grab && w.y+13<y-25,"silk ascent");
                    w.Step(16);
                    Check(w.rope<0 && w.vy<0,"silk release");
                }
                if(p.kind==Feature.Bell)
                    Check(w.flowers && w.Touch(110,303)>=r.petals,"bloom path");
                if(p.kind==Feature.Fountain)
                    Check(w.y+13<y-90 && w.ready,"water jet");
                if(p.kind==Feature.Sail)
                {
                    Check(w.sail>0 && w.x>p.x+40,"wind launch");
                    for(int dir=0;dir<=2;dir++)
                    {
                        World testFlight=w.Copy();
                        for(int k=0;k<110 && !testFlight.dead && testFlight.ground<0;k++) testFlight.Step(dir);
                        Check(!testFlight.dead && testFlight.ground>=0 && Math.Abs(testFlight.x+4-p.link)<9,"gust landing "+j+"/"+dir);
                    }
                    w.Step(34);
                    Check(w.sail==0 && w.dash>0,"exit gust");
                }
                if(p.kind==Feature.Mirror)
                    Check(w.AtSite()==p.link && w.ground>=0,"mirror exit");
            }
        }
    }
    void CheckTrails()
    {
        for(int i=0;i<5;i++)
        {
            World back=new World(Room.trails[i],false,false,3);
            foreach(byte k in TrailRoute(i,5)) back.Step(k);
            Check(!back.dead && back.room.Nearby(back.x+4,back.y+13)==-1,"return "+i);
            World spark=new World(Room.trails[i],false,false,new[]{0,1,0,2,0}[i]);
            foreach(byte k in TrailRoute(i,4)) spark.Step(k);
            Check(!spark.dead && spark.star,"hidden spark "+i);
        }
        Travel(1,3);
        Settle();
        Advance(0);
        Advance(4);
        Check(!w.won && !w.Open,"locked pass");
        Travel(1,-1);
        Settle();
        Advance(0);
        Advance(4);
        Settle();
        Check(outside && area==0 && rest==3,"back through pass");
        Travel(0,1);
        Settle();
        Save();
        rest=-1; outside=false; area=3;
        LoadGame();
        Check(outside && area==0 && rest==1,"trail reload");
        Spawn();
        w.y=600;
        Advance(0);
        Settle();
        Check(Nearby()==1,"shrine respawn");
        Advance(0);
        Advance(4);
        Settle();
        Check(!outside && level==1,"enter out of order");
        MenuKey(Keys.Escape);
        choice=2;
        MenuKey(Keys.Enter);
        Settle();
        Check(outside && Nearby()==1 && cleared==0,"leave trial");
    }
    void Tests()
    {
        File.WriteAllText("results.txt", "");
        try
        {
            Shot("menu");
            MenuKey(Keys.Down);
            MenuKey(Keys.Enter);
            Check(page == Page.Options, "settings from home");
            MenuKey(Keys.Escape);
            Check(page == Page.Home && choice == 1, "return to home settings");
            choice = 0;
            exists = true;
            Shot("continue");
            exists = false;
            MenuKey(Keys.Enter);
            Check(page == Page.Play, "new game");
            Settle();
            Shot("scene");
            CheckTrails();
            CheckSites();
            NewRun();
            Settle();
            MenuKey(Keys.Escape);
            Check(page == Page.Pause, "pause");
            Shot("pause");
            padUI = true;
            Shot("pad");
            padUI = false;
            Check(MenuLines().Length == 4, "pause before flag");
            choice = 2;
            MenuKey(Keys.Enter);
            Check(page == Page.Options, "pause settings");
            Shot("options");
            int volume = audio.music;
            MenuKey(Keys.Left);
            Check(audio.music == Math.Max(0,volume-1), "adjust volume");
            audio.music = volume;
            choice = 3;
            bool particles = detail;
            MenuKey(Keys.Enter);
            Check(detail != particles, "toggle particles");
            MenuKey(Keys.Enter);
            choice = 5;
            MenuKey(Keys.Enter);
            Shot("bindings");
            choice = 4;
            MenuKey(Keys.Enter);
            Shot("rebind");
            Press(Keys.Z);
            held.Remove(Keys.Z);
            Check(keys[4] == Keys.Z, "remap");
            keys[4] = Keys.Space;
            Back();
            Check(page == Page.Options && choice == 5, "return to controls");
            Back();
            Check(page == Page.Pause && choice == 2, "return to pause settings");
            Back();
#if SDL
            TestPlatform();
#else
            Toggle();
            Check(full && FormBorderStyle == FormBorderStyle.None, "fullscreen");
            Toggle();
            Check(!full && FormBorderStyle == FormBorderStyle.Sizable, "windowed");
#endif
            var a = new World(Room.all[0]);
            var b = a.Copy();
            for (int i = 0; i < 15; i++)
            {
                a.Step(16);
                b.Step(i == 0 ? 16 : 0);
            }
            Check(a.y + 20 < b.y, "variable height");
            a = new World(Room.all[0]);
            while (a.ground >= 0)
                a.Step(2);
            a.Step(2);
            a.Step(18);
            Check(a.vy < 0, "coyote");
            a = new World(Room.all[0]);
            a.y -= 9;
            a.air = 0;
            a.vy = 2;
            for (int i = 0; i < 6; i++)
                a.Step(16);
            Check(a.vy < 0, "buffer");
            a = new World(Room.all[0]);
            a.y -= 2;
            a.vy = 3;
            a.ready = false;
            a.Step(34);
            a.Step(2);
            Check(a.dash > 0 && a.vx > 0, "dash before landing");
            a = new World(Room.all[0]);
            for(int j=0;j<7;j++) a.Step(2);
            for(int j=0;j<4;j++) a.Step(1);
            Check(a.vx < 0, "ground reversal");
            foreach (int k in new[] { 1, 2, 4, 8, 5, 6, 9, 10 })
            {
                a = new World(Room.all[0]);
                a.x = 90;
                a.y = 50;
                a.Step(k | 32);
                Check(a.dash > 0 && !a.ready &&
                          Math.Abs(Math.Sqrt(a.vx * a.vx + a.vy * a.vy) - Tuning.Dash) < .01,
                      "dash " + k);
            }
            a = new World(Room.all[2]);
            a.x = 103;
            a.y = 152;
            a.Step(70);
            Check(a.grab && a.energy < Tuning.Energy, "climb");
            a.air = 0;
            a.Step(18);
            Check(a.vx < 0 && a.vy < 0, "wall jump");
            a = new World(Room.all[2]);
            a.x = 103;
            a.y = 152;
            a.energy = .5f;
            a.Step(70);
            a.Step(70);
            Check(!a.grab && a.energy == 0, "exhaustion");
            a = new World(Room.all[1]);
            a.x = 199;
            a.y = 132;
            a.Step(0);
            Check(a.dead, "spikes");
            a = new World(Room.all[7]);
            a.x = 79;
            a.y = 66;
            a.Step(0);
            Check(a.dead, "saw");
            a = new World(Room.all[5]);
            a.x = 89;
            a.y = 139;
            a.ground = 1;
            for (int j = 0; j < 35; j++)
                a.Step(0);
            Check(a.ground < 0 && a.y > 139, "fragile");
            a = new World(Room.all[4]);
            a.x = 90;
            a.y = 137;
            a.ground = 1;
            for (int j = 0; j < 55; j++)
                a.Step(0);
            Check(a.ground == 1 && a.x > 120, "moving");
            a.vx = Tuning.Speed;
            a.Step(18);
            Check(a.vx > Tuning.Speed && a.vy < 0, "jump inherits platform speed");
            a = new World(Room.all[0]);
            for(int j=0;j<Tuning.Burst-4;j++) a.Step(34);
            a.Step(18);
            Check(a.vx>Tuning.Speed && a.vy<0 && a.dash==0, "jump out of dash");
            a = new World(Room.all[3]);
            a.x = 134;
            a.y = 128;
            a.Step(34);
            Check(a.ready && a.cd0 > 0, "refill");
            a = new World(Room.all[0]);
            a.Step(18);
            a.Step(36);
            for (int j = 0; j < 90; j++)
                a.Step(0);
            Check(a.ready && a.ground >= 0, "landing refill");
            a = new World(Room.all[5]);
            a.x=a.room.padX-4;
            a.y=a.room.padY-13;
            Check(!a.Open,"locked gate");
            a.Step(0);
            Check(a.Open && a.vy< -8 && a.ready,"drum and unlock");
            a=new World(Room.all[0]); a.x=80; a.y=143; a.Step(34);
            Check(a.y==141 && a.x>85,"dash ledge correction");
            a=new World(Room.all[2]); a.x=101; a.y=128; a.air=0; a.Step(16);
            Check(a.vx<0 && a.vy<0,"wall reach");
            WalkTo(0);
            w.x = 85;
            w.y = 226;
            Advance(0);
            Check(transition == DeathTicks && w.dead, "death animation");
            Settle();
            Check(deaths == 1 && w.y == 170, "respawn");
            w.x = 195;
            w.y = 117;
            Advance(0);
            Check(checkpoint, "checkpoint");
            checkpoint = false;
            deaths = 0;
            LoadGame();
            Check(checkpoint && deaths == 1, "save/load");
            Spawn();
            Check(w.x == 195 && w.y == 117, "checkpoint spawn");
            MenuKey(Keys.Escape);
            Check(MenuLines().Length == 6, "pause after flag");
            MenuKey(Keys.Down);
            Shot("flag");
            MenuKey(Keys.Enter);
            Settle();
            Check(checkpoint && w.x==195 && page==Page.Play, "restart at flag");
            MenuKey(Keys.Escape);
            choice = 2;
            MenuKey(Keys.Enter);
            Settle();
            Check(!checkpoint && w.x==20, "restart at entrance");
            foreach (int action in new[] {16, 32})
            {
                NewRun();
                while (transition < -4) Advance(0);
                Advance(action);
                Settle();
                Advance(0);
                Check(action == 16 ? w.vy < 0 : w.dash > 0, "arrival input " + action);
            }
            NewRun();
            Settle();
            var sw = Stopwatch.StartNew();
            int draws = 0;
            for (int i = 0; i < Room.all.Length; i++)
            {
                if(i%3==0)
                {
                    Shot("valley"+area);
                    MenuKey(Keys.Escape);
                    Shot("pause"+area);
                    MenuKey(Keys.Escape);
                }
                WalkTo(i%3);
                Check(!outside && level==i,"trial "+i);
                Shot("level" + i);
                foreach (byte k in File.ReadAllBytes("route" + i + ".bin"))
                {
                    Advance(k);
                    if (i == 0 && w.dash == 3) Shot("dash");
                    tick++;
                    art.Update();
                    if (tick % 4 == 0)
                    {
                        Render();
                        draws++;
                    }
                    if (tick % 30 == 0)
                    {
                        Pump();
                        Refresh();
                    }
                }
                Check(transition == ExitTicks, "exit animation");
                Settle();
                Check(deaths==0 && outside && Nearby()==i%3 && (cleared&(1<<i))!=0,"room "+(i+1));
                Shot("shrine"+i);
                if(i%3==2)
                {
                    Check(w.Open,"pass "+area);
                    WalkTo(3);
                }
            }
            Shot("finish");
            Check(page == Page.End, "end");
            sw.Stop();
            MenuKey(Keys.Enter);
            choice = 0;
            MenuKey(Keys.Enter);
            Check(practice && level == 0, "room select");
            Settle();
            foreach (byte k in File.ReadAllBytes("route0.bin"))
                Advance(k);
            Settle();
            Check(page == Page.End && completed, "replay");
            File.AppendAllText("results.txt", draws + " frames + simulation " + sw.ElapsedMilliseconds +
                                                  "ms audio=" + audio.active + "\r\n");
            int best=frames;
            choice=1;
            MenuKey(Keys.Enter);
            Settle();
            Advance(0);
            Check(outside && area==4 && frames==best && completed,"free exploration after ending");
            Travel(1,0);
            Settle();
            int previousY=art.OnScreenY(w.y);
            for(int j=0;j<36;j++) Advance(8);
            Check(art.OnScreenY(w.y)<previousY-35,"look down");
            Shot("look");
            Travel(2,0);
            Settle();
            Shot("temple");
            MenuKey(Keys.Escape);
            Shot("summit");
            MenuKey(Keys.Escape);
            Travel(1,2);
            Settle();
            Shot("water");
            int rendered = 0;
            var bench = Stopwatch.StartNew();
            double next = 0;
            while (bench.ElapsedMilliseconds < 4000)
            {
                Pump();
                if (bench.Elapsed.TotalMilliseconds < next)
                {
                    System.Threading.Thread.Sleep(1);
                    continue;
                }
                tick++;
                art.Update();
                w.Step(0);
                Render();
                Refresh();
                rendered++;
                next += 1000.0 / 60;
            }
            File.AppendAllText("results.txt",
                               "Window " + ClientSize + " mean FPS " +
                                   (rendered * 1000.0 / bench.ElapsedMilliseconds).ToString("F1") + "\r\n");
            File.AppendAllText("results.txt", "PASS\r\n");
        }
        catch (Exception e)
        {
            File.AppendAllText("results.txt", e.ToString());
        }
    }
}
