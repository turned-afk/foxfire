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
            if (d.Length != 19)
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
    void Spawn()
    {
        transition = buffered = 0;
        art.sparks.Clear();
        art.shake = 0;
        w = new World(Room.all[level], checkpoint, (stars & (1 << level)) != 0);
        art.camera = w.x / 13f;
        w.effect = delegate(int i, float x, float y)
        {
            audio.Play(i);
            art.Burst(i, x, y);
        };
    }
    void EnterRoom()
    {
        art.Landscape(level);
        art.Cache(Room.all[level]);
        art.sparks.Clear();
        Spawn();
        transition = -ArrivalTicks;
        Go(Page.Play);
        Save();
    }
    void Go(Page p)
    {
        page = p;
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
        practice = checkpoint = completed = false;
        exists = true;
        EnterRoom();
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
        if (!practice)
            frames++;
        w.Step(bits);
        art.camera += (w.x / 13f - art.camera) * .19f;
        if (w.dead)
        {
            if (!practice)
                deaths++;
            transition = DeathTicks;
            Save();
        }
        else if (w.won)
            transition = ExitTicks;
        else if (w.flag != checkpoint || w.star != ((stars & (1 << level)) != 0))
        {
            checkpoint = w.flag;
            if (w.star)
                stars |= 1 << level;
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
            if (practice || level == Room.all.Length - 1)
            {
                completed = true;
                practice = false;
                level = Room.all.Length - 1;
                Go(Page.End);
                art.endFade = ArrivalTicks;
            }
            else
            {
                level++;
                EnterRoom();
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
            return new[] { "Продолжить", "К флажку", "С начала комнаты", "Настройки", "В главное меню" };
        case Page.Options:
            return new[] { "Музыка     " + audio.music,
                           "Эффекты    " + audio.sound,
                           "Полный экран   " + On(full),
                           "Частицы   " + On(detail),
                           "Тряска   " + On(shake),
                           "Управление",
                           "Назад" };
        case Page.Bindings:
            var list = new List<string>();
            for (int i = 0; i < 7; i++)
                list.Add(actions[i] + "    " + (waiting && i == choice ? "…" : binding(i)));
            list.Add("Назад");
            return list.ToArray();
        case Page.Confirm:
            return new[] { "Отмена", "Начать заново" };
        case Page.End:
            return new[] { "Выбор комнаты", "Главное меню" };
        case Page.Select:
            return new[] { (choice + 1).ToString("00") + "  " + Room.all[choice].title };
        default:
            return new string[0];
        }
    }
    string On(bool b)
    {
        return b ? "да" : "нет";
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
            if (choice == 0)
                Back();
            else if (choice == 1 || choice == 2)
            {
                if (choice == 2)
                    checkpoint = false;
                Spawn();
                Go(Page.Play);
                Save();
            }
            else if (choice == 3)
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
                audio.music = (audio.music + 11 + delta) % 11;
            if (choice == 1)
                audio.sound = (audio.sound + 11 + delta) % 11;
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
            Go(choice == 0 ? Page.Select : Page.Home);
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
            if (page == Page.Play || page == Page.Pause)
            {
                art.Scene(w, tick, detail, shake, transition);
                art.R(0, 0, 400, 17, Art.Ink);
                art.Text((level + 1).ToString("00") + " / " + w.room.title, 6, 2, Art.White, 0, false);
                art.Star(214, 8, Art.Gold);
                art.Text(Count() + "/" + Room.all.Length, 221, 2, Art.Gold, 0, false);
                art.Text("× " + deaths, 287, 2, 0xff9090);
                art.Text(practice ? "Повтор" : Clock(), 362, 2);
                art.R(0, 16, w.ready ? 400 : 0, 1, 0x328184);
                if (w.room.hint != "" && page == Page.Play)
                {
                    string hint = w.room.hint;
                    for (int i = 0; i < 7; i++)
                        hint = hint.Replace("{" + i + "}", binding(i));
                    using (var panel = new SolidBrush(Color.FromArgb(188, 16, 15, 39)))
                        g.FillRectangle(panel, 5, 206, 390, 17);
                    art.Text(hint, 200, 206, Art.White, 1);
                }
            }
            else
                art.Cover(tick);
            if (page == Page.Home)
                art.Home(MenuLines(), choice, tick, exists && !completed ? (level + 1).ToString("00") : "");
            else if (page != Page.Play)
            {
                bool home = page == Page.End;
                int x = home ? 108 : 200;
                if (!home)
                    using (var b = new SolidBrush(Color.FromArgb(110, Art.Ink >> 16, 15, 39)))
                        g.FillRectangle(b, 0, 0, 400, 224);
                int top = home ? 29 : 11;
                using (var b = new SolidBrush(Color.FromArgb(226, 17, 15, 41)))
                    g.FillRectangle(b, x - 97, top, 194, 224 - top - 22);
                art.R(x - 97, top, 194, 1, Art.Gold);
                art.R(x - 97, 201, 194, 1, 0xae625c);
                art.Star(x, top, Art.Gold);
                int first = home ? 103 : 48;
                if (page == Page.End)
                {
                    art.Text("Врата открыты", x, 47, Art.Gold, 1);
                    art.Text("Все огни зажжены", x, 69);
                    art.Text(Clock() + "   × " + deaths, x, 90);
                    art.Text("Искры   " + Count() + " / " + Room.all.Length, x, 106, Art.Mint);
                    first = 136;
                }
                else
                {
                    string name = page == Page.Options    ? "НАСТРОЙКИ"
                                  : page == Page.Bindings ? "УПРАВЛЕНИЕ"
                                  : page == Page.Pause    ? "ПАУЗА"
                                  : page == Page.Select   ? "ВЫБОР КОМНАТЫ"
                                                          : "ЗАМЕНИТЬ ПРОГРЕСС?";
                    art.Text(name, x, 22, Art.Gold, 1);
                    if (page == Page.Select || page == Page.Confirm)
                        first = 95;
                    if (page == Page.Select)
                        art.Text((stars & (1 << choice)) != 0 ? "Искра собрана" : "Найди искру", x, 124,
                                 Art.Mint);
                    if (page == Page.Pause)
                    {
                        first = 53;
                        art.Text(binding(4) + "  прыжок    " + binding(5) + "  рывок", x, 161, Art.Mint);
                        art.Text(binding(6) + "  захват    F11  экран", x, 176);
                    }
                }
                string[] lines = MenuLines();
                int step = page == Page.Bindings ? 18 : 20;
                for (int i = 0; i < lines.Length; i++)
                {
                    int y = first + i * step;
                    bool sel = i == choice || page == Page.Select;
                    if (sel)
                    {
                        art.R(x - 88, y - 1, 176, 17, 0x502744);
                        art.R(x - 88, y - 1, 2, 17, Art.Red);
                        art.Star(x - 80, y + 7, Art.Gold, 2);
                    }
                    art.Text(lines[i], x, y, sel ? Art.Gold : Art.White, 1);
                }
                art.Text(waiting               ? "Нажми клавишу   ·   Esc — отмена"
                         : page == Page.Select ? "← →   Комната    Enter   Играть"
                                               : "↑ ↓   Выбор    Enter   ОК    Esc   Назад",
                         200, 207);
            }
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
