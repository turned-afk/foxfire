using System;
using System.IO;
using System.Diagnostics;
#if !SDL
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
#else
using System.Drawing;
using Bitmap = SkiaSharp.SKBitmap;
#endif
using System.Runtime.InteropServices;
using System.Collections.Generic;
partial class Game
{
    [StructLayout(LayoutKind.Sequential)]
    struct Pad
    {
        public uint packet;
        public ushort buttons;
        public byte l, r;
        public short x, y, x2, y2;
    }
    Art art = new Art();
    Audio audio = new Audio();
    Bitmap frame = new Bitmap(400, 224);
    World w;
    int level, deaths, frames, stars, tick, choice, oldPad;
    int openedAt;
    bool padUI;
    bool practice, checkpoint, exists, completed, full, detail = true, shake = true, waiting, fromPause, test,
                                                        saveFailed;
    enum Page
    {
        Home,
        Play,
        Pause,
        Options,
        Bindings,
        End,
        Confirm,
        Select
    }
    Page page;
#if !SDL
    string file = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                               "KitsuneDusk", "progress.txt");
#endif
    Keys[] keys = { Keys.A, Keys.D, Keys.W, Keys.S, Keys.Space, Keys.X, Keys.C };
    string[] actions = { "Влево", "Вправо", "Вверх", "Вниз", "Прыжок", "Рывок", "Захват" };
    HashSet<Keys> held = new HashSet<Keys>();
    int taps;
    string binding(int i)
    {
        return keys[i]
            .ToString()
            .Replace("LShiftKey", "Shift")
            .Replace("ShiftKey", "Shift")
            .Replace("ControlKey", "Ctrl");
    }
    void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            var data = new List<string>();
            foreach (object item in new object[] { practice ? Room.all.Length - 1 : level, deaths, frames,
                                                   stars, !practice && checkpoint, exists, completed, full,
                                                   detail, shake, audio.music, audio.sound })
                data.Add(item.ToString());
            foreach (Keys k in keys)
                data.Add(((int)k).ToString());
            data.Add(outside.ToString());
            data.Add(area.ToString());
            data.Add(rest.ToString());
            data.Add(cleared.ToString());
            File.WriteAllLines(file + ".tmp", data);
            if (File.Exists(file))
                File.Replace(file + ".tmp", file, null);
            else
                File.Move(file + ".tmp", file);
            saveFailed = false;
        }
        catch
        {
            saveFailed = true;
        }
    }
    void LoadGame()
    {
        if (!File.Exists(file))
            return;
        try
        {
            var d = File.ReadAllLines(file);
            if (d.Length != 19 && d.Length != 23)
                return;
            int i = 0;
            level = int.Parse(d[i++]);
            deaths = int.Parse(d[i++]);
            frames = int.Parse(d[i++]);
            stars = int.Parse(d[i++]);
            checkpoint = bool.Parse(d[i++]);
            exists = bool.Parse(d[i++]);
            completed = bool.Parse(d[i++]);
            bool wide = bool.Parse(d[i++]);
            detail = bool.Parse(d[i++]);
            shake = bool.Parse(d[i++]);
            audio.music = int.Parse(d[i++]);
            audio.sound = int.Parse(d[i++]);
            for (int j = 0; j < 7; j++)
                keys[j] = (Keys) int.Parse(d[i++]);
            if (level < 0 || level >= Room.all.Length)
                level = 0;
            // Legacy saves resume their current trial and credit the preceding ones.
            outside=false;
            area=level/3;
            rest=level%3;
            cleared=completed ? 32767 : (1<<level)-1;
            if(d.Length==23)
            {
                outside=bool.Parse(d[i++]) && !completed;
                area=Math.Max(0,Math.Min(4,int.Parse(d[i++])));
                rest=Math.Max(-1,Math.Min(3,int.Parse(d[i++])));
                cleared=int.Parse(d[i++])&32767;
            }
            if (wide && !full)
                RestoreFullscreen();
        }
        catch
        {
            exists = false;
            level = 0;
            checkpoint = false;
        }
    }
    // Positive ticks close the scene, negative ticks reveal the new spawn.
    int transition, buffered;
    const int DeathTicks = 14, ExitTicks = 19, ArrivalTicks = 14;
    bool[] learned = new bool[Room.all.Length];
    void Spawn()
    {
        transition = buffered = 0;
        art.sparks.Clear();
        art.shake = 0;
        art.ResetMotion();
        checkpoint = !outside && checkpoint && Current.cx>0;
        w = new World(Current,checkpoint,(stars & SparkBit)!=0,rest);
        upHeld=true;
        w.lit=(cleared>>(area*3))&7;
        w.unlocked=w.lit==7;
        art.Follow(w,true);
        w.effect = delegate(int i, float x, float y)
        {
            audio.Play(i);
            art.Burst(i, x, y);
        };
    }
    void EnterRoom()
    {
        art.Landscape(outside ? Room.vistas[area] : level);
        art.Cache(Current);
        art.sparks.Clear();
        Spawn();
        transition = -ArrivalTicks;
        Go(Page.Play);
        Save();
    }
    void Go(Page p)
    {
        page = p;
        openedAt = tick;
        choice = 0;
        taps = 0;
        waiting = false;
        if (p == Page.Home || p == Page.End)
            art.Landscape(-1);
        if (p != Page.Play)
            Save();
    }
    void NewRun()
    {
        level = frames = stars = deaths = 0;
        Array.Clear(learned,0,learned.Length);
        practice = checkpoint = completed = false;
        exists = true;
        cleared = 0;
        Travel(0,-1);
    }
    void Advance(int bits)
    {
        if (transition > 0)
        {
            if (--transition == 0)
                FinishTransition();
            return;
        }
        if (transition < 0)
        {
            if (transition >= -5)
                buffered |= bits & 48;
            transition++;
            return;
        }
        bits |= buffered;
        buffered = 0;
        if (!practice && !completed)
            frames++;
        bool closed = !w.Open;
        w.Step(bits);
        if (closed && w.Open) art.Burst(8,w.room.exit,w.room.end-17);
        art.Motion(w);
        if (!outside && (level==0 && w.x>100 || level==1 && w.dash>0 || level==2 && w.grab || level==3 && w.cd0>0 || w.x>155)) learned[level]=true;
        art.Follow(w,false);
        if(outside && !w.dead) Explore(bits);
        if (w.dead)
        {
            if (!practice && !completed)
                deaths++;
            transition = DeathTicks;
            Save();
        }
        else if (w.won)
            transition = ExitTicks;
        else if (w.flag != checkpoint || w.star != ((stars & SparkBit) != 0))
        {
            checkpoint = w.flag;
            if (w.star)
                stars |= SparkBit;
            Save();
        }
    }
    void FinishTransition()
    {
        if (w.dead)
        {
            Spawn();
            transition = -ArrivalTicks;
        }
        else
        {
            checkpoint = false;
            if (outside) CrossPass();
            else if (practice)
            {
                completed = true;
                practice = false;
                level = Room.all.Length - 1;
                Go(Page.End);
                art.endFade = ArrivalTicks;
            }
            else
            {
                cleared |= 1 << level;
                Travel(level/3,level%3);
            }
        }
    }
    string[] MenuLines()
    {
        switch (page)
        {
        case Page.Home:
            return exists ? new[] { completed ? "Итоги" : "Продолжить", "Новая игра", "Настройки", "Выход" }
                          : new[] { "Новая игра", "Настройки", "Выход" };
        case Page.Pause:
            if(outside) return new[] { "Продолжить", "К началу тропы", "Настройки", "В главное меню" };
            if(!practice) return checkpoint
                ? new[] { "Продолжить", "К флажку", "С начала комнаты", "На тропу", "Настройки", "В главное меню" }
                : new[] { "Продолжить", "С начала комнаты", "На тропу", "Настройки", "В главное меню" };
            return checkpoint
                ? new[] { "Продолжить", "К флажку", "С начала комнаты", "Настройки", "В главное меню" }
                : new[] { "Продолжить", "С начала комнаты", "Настройки", "В главное меню" };
        case Page.Options:
            return new[] { "Музыка", "Звуки", "Полный экран", "Частицы", "Тряска камеры", "Управление", "Назад" };
        case Page.Bindings:
            var list = new List<string>(actions);
            list.Add("Назад");
            return list.ToArray();
        case Page.Confirm:
            return new[] { "Отмена", "Начать заново" };
        case Page.End:
            return new[] { "Выбор комнаты", "К перевалу", "Главное меню" };
        case Page.Select:
            return new[] { (choice + 1).ToString("00") + "  " + Room.all[choice].title };
        default:
            return new string[0];
        }
    }
    void Back()
    {
        switch (page)
        {
        case Page.Play:
            Go(Page.Pause);
            break;
        case Page.Pause:
            Go(Page.Play);
            break;
        case Page.Options:
            Go(fromPause ? Page.Pause : Page.Home);
            choice = MenuLines().Length - 2;
            break;
        case Page.Bindings:
            Go(Page.Options);
            choice = 5;
            break;
        case Page.Select:
            Go(Page.End);
            break;
        case Page.End:
        case Page.Confirm:
            Go(Page.Home);
            break;
        }
    }
    void MenuKey(Keys k)
    {
        if (k == Keys.Escape)
        {
            Back();
            audio.Play(5);
            return;
        }
        if (page == Page.Play)
            return;
        int count = page == Page.Select ? Room.all.Length : MenuLines().Length;
        if (k == Keys.Up || k == Keys.Down)
        {
            choice = (choice + count + (k == Keys.Up ? -1 : 1)) % count;
            audio.Play(5);
            return;
        }
        bool ok = k == Keys.Enter || k == Keys.Space;
        if (!ok && k != Keys.Left && k != Keys.Right)
            return;
        int delta = k == Keys.Left ? -1 : 1;
        if (!ok && page != Page.Options && page != Page.Select)
            return;
        audio.Play(5);
        switch (page)
        {
        case Page.Home:
            switch (choice + (exists ? 0 : 1))
            {
            case 0:
                if (completed)
                    Go(Page.End);
                else
                    EnterRoom();
                break;
            case 1:
                if (exists)
                    Go(Page.Confirm);
                else
                    NewRun();
                break;
            case 2:
                fromPause = false;
                Go(Page.Options);
                break;
            case 3:
                Close();
                break;
            }
            break;
        case Page.Confirm:
            if (choice == 1)
                NewRun();
            else
                Go(Page.Home);
            break;
        case Page.Pause:
            int action = PauseAction(choice);
            if (action == 5) Travel(level/3,level%3);
            else if (action == 0)
                Back();
            else if (action == 1 || action == 2)
            {
                if(outside) rest=-1;
                if (action == 2)
                    checkpoint = false;
                Spawn();
                transition = -ArrivalTicks;
                Go(Page.Play);
                Save();
            }
            else if (action == 3)
            {
                fromPause = true;
                Go(Page.Options);
            }
            else
            {
                if (practice)
                {
                    practice = checkpoint = false;
                    level = Room.all.Length - 1;
                }
                Go(Page.Home);
            }
            break;
        case Page.Options:
            if (choice == 0)
                audio.music = ok ? (audio.music + 1) % 11 : Math.Max(0, Math.Min(10, audio.music + delta));
            if (choice == 1)
                audio.sound = ok ? (audio.sound + 1) % 11 : Math.Max(0, Math.Min(10, audio.sound + delta));
            if (choice == 2)
                Toggle();
            if (choice == 3)
                detail = !detail;
            if (choice == 4)
                shake = !shake;
            if (choice == 5 && ok)
                Go(Page.Bindings);
            else if (choice == 6 && ok)
                Back();
            Save();
            break;
        case Page.Bindings:
            if (choice == 7)
                Back();
            else
                waiting = true;
            break;
        case Page.End:
            if(choice==1)
            {
                Travel(Room.trails.Length-1,3);
            }
            else Go(choice == 0 ? Page.Select : Page.Home);
            break;
        case Page.Select:
            if (ok)
            {
                level = choice;
                practice = true;
                checkpoint = false;
                EnterRoom();
            }
            else
                choice = (choice + count + delta) % count;
            break;
        }
    }
    int padWait;
    int Input()
    {
        int bits = taps;
        taps = 0;
        for (int i = 0; i < 7; i++)
            if (held.Contains(keys[i]))
                bits |= 1 << i;
        Pad p;
        if (padWait-- > 0)
            return bits;
        if (XInputGetState(0, out p) != 0)
        {
            padWait = 60;
            oldPad = 0;
            return bits;
        }
        int b = p.buttons;
        if (p.x < -13000)
            b |= 4;
        if (p.x > 13000)
            b |= 8;
        if (p.y > 13000)
            b |= 1;
        if (p.y < -13000)
            b |= 2;
        int hit = b & ~oldPad;
        oldPad = b;
        if (hit != 0) padUI = true;
        if ((hit & 16) != 0)
            MenuKey(Keys.Escape);
        else if (page != Page.Play)
        {
            if (waiting)
            {
                if ((hit & 8192) != 0)
                    waiting = false;
                return 0;
            }
            if ((hit & 1) != 0)
                MenuKey(Keys.Up);
            if ((hit & 2) != 0)
                MenuKey(Keys.Down);
            if ((hit & 4) != 0)
                MenuKey(Keys.Left);
            if ((hit & 8) != 0)
                MenuKey(Keys.Right);
            if ((hit & 4096) != 0)
                MenuKey(Keys.Enter);
            if ((hit & 8192) != 0)
                MenuKey(Keys.Escape);
        }
        else
        {
            bits |= (b & 3) << 2 | (b & 12) >> 2;
            if ((b & 4096) != 0)
                bits |= 16;
            if ((b & 16384) != 0)
                bits |= 32;
            if ((b & 768) != 0 || p.l > 80 || p.r > 80)
                bits |= 64;
        }
        return bits;
    }
    string Clock()
    {
        return string.Format("{0:00}:{1:00}.{2:00}", frames / 3600, frames / 60 % 60, frames % 60 * 100 / 60);
    }
    int Count()
    {
        int n = 0;
        for (int i = stars; i != 0; i = (int)((uint)i >> 1))
            n += i & 1;
        return n;
    }
    void Render()
    {
        using (Graphics g = Graphics.FromImage(frame))
        {
            art.g = g;
            g.Clear(Color.Black);
            if (page == Page.Play || page == Page.Pause || (fromPause && (page == Page.Options || page == Page.Bindings)))
            {
                art.Scene(w, tick, detail, shake, transition);
                bool locked = !w.Open && (w.t<250 || (Math.Abs(w.x+4-w.room.exit)<32 && w.y<w.room.end+8));
                if (page==Page.Play && outside) TrailHint();
                else if (page == Page.Play && (locked || (!learned[level] && w.room.hint != "" && w.t<400)))
                {
                    string hint = locked && (w.t>125 || w.room.hint=="") ?
                        (w.room.padX!=0 ? "Прыгни на барабан  ·  открой врата" : "Зажги флажок  ·  открой врата") : w.room.hint;
                    for (int i = 0; i < 7; i++)
                        hint = hint.Replace("{" + i + "}", padUI ? PadLabel[i] : binding(i));
                    using (var panel = new SolidBrush(Color.FromArgb(188, 16, 15, 39)))
                        g.FillRectangle(panel, 190-hint.Length*3, 206, 20+hint.Length*6, 16);
                    art.Text(hint, 200, 206, Art.White, 1);
                }
            }
            else
                art.Cover(tick);
            art.menuAge = tick - openedAt;
            if (page == Page.Home)
                art.Home(MenuLines(), choice, tick, level, completed, padUI, outside ? Current.title : "", cleared);
            else if (page == Page.Pause)
                DrawPause();
            else if (page == Page.Options || page == Page.Bindings)
                DrawOptions();
            else if (page != Page.Play)
                DrawDialog();
            if(page==Page.Play && outside && w.pulse>35 && w.active>=0 && w.room.sites[w.active].kind==Feature.Mirror)
                art.Fade((w.pulse-35)/10.0);
            if (page == Page.Play && transition != 0)
                art.Fade(transition < 0 ? -transition / (double)ArrivalTicks :
                         w.dead ? 1 - transition / (double)DeathTicks : 1 - transition / (double)ExitTicks);
            if (page == Page.End && art.endFade > 0)
                art.Fade(art.endFade / (double)ArrivalTicks);
            if (saveFailed)
                art.Text("Ошибка записи сохранения", 200, 19, Art.Red);
        }
    }
    void Press(Keys k)
    {
        padUI = false;
        if (!held.Add(k))
            return;
        if (waiting)
        {
            waiting = false;
            if (k == Keys.Escape || k == Keys.F11)
                return;
            int n = Array.IndexOf(keys, k);
            if (n >= 0)
                keys[n] = keys[choice];
            keys[choice] = k;
            Save();
            return;
        }
        if (k == Keys.F11)
        {
            Toggle();
            Save();
            return;
        }
        if (page == Page.Play)
        {
            int n = Array.IndexOf(keys, k);
            if (n >= 0)
                taps |= 1 << n;
        }
        MenuKey(k);
    }
}
