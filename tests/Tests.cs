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
        Render();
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
    void Tests()
    {
        File.WriteAllText("results.txt", "");
        try
        {
            Shot("menu");
            exists = true;
            Shot("continue");
            exists = false;
            MenuKey(Keys.Enter);
            Check(page == Page.Play, "new game");
            Settle();
            Shot("scene");
            MenuKey(Keys.Escape);
            Check(page == Page.Pause, "pause");
            Shot("pause");
            choice = 3;
            MenuKey(Keys.Enter);
            choice = 5;
            MenuKey(Keys.Enter);
            choice = 4;
            MenuKey(Keys.Enter);
            Press(Keys.Z);
            held.Remove(Keys.Z);
            Check(keys[4] == Keys.Z, "remap");
            keys[4] = Keys.Space;
            Back();
            Back();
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
            foreach (int k in new[] { 1, 2, 4, 8, 5, 6, 9, 10 })
            {
                a = new World(Room.all[0]);
                a.x = 90;
                a.y = 80;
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
                if (i == 3 || i == 6 || i == 14)
                    Shot("level" + i);
                foreach (byte k in File.ReadAllBytes("route" + i + ".bin"))
                {
                    Advance(k);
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
                Check(deaths == 0 && (i == 14 ? completed : level == i + 1), "room " + (i + 1));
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
            level = 7;
            practice = true;
            EnterRoom();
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
