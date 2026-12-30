using System;
using System.IO;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Collections.Generic;
partial class Game : Form
{
    [DllImport("winmm.dll")]
    static extern int timeBeginPeriod(int ms);
    [DllImport("winmm.dll")]
    static extern int timeEndPeriod(int ms);
    [StructLayout(LayoutKind.Sequential)]
    struct Pad
    {
        public uint packet;
        public ushort buttons;
        public byte l, r;
        public short x, y, x2, y2;
    }
    [DllImport("XInput1_4.dll")]
    static extern int XInputGetState(int i, out Pad p);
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
    string file = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                               "KitsuneDusk", "progress.txt");
    Keys[] keys = { Keys.A, Keys.D, Keys.W, Keys.S, Keys.Space, Keys.X, Keys.C };
    string[] actions = { "Влево", "Вправо", "Вверх", "Вниз", "Прыжок", "Рывок", "Захват" };
    HashSet<Keys> held = new HashSet<Keys>();
    int taps;
    Rectangle window;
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
                Shown += delegate
                {
                    Toggle();
                };
        }
        catch
        {
            exists = false;
            level = 0;
            checkpoint = false;
        }
    }
    void Toggle()
    {
        if (!full)
        {
            WindowState = FormWindowState.Normal;
            window = Bounds;
            FormBorderStyle = FormBorderStyle.None;
            Bounds = Screen.FromControl(this).Bounds;
        }
        else
        {
            FormBorderStyle = FormBorderStyle.Sizable;
            Bounds = window;
        }
        full = !full;
    }
    void Spawn()
    {
        w = new World(Room.all[level], checkpoint, (stars & (1 << level)) != 0);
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
        if (!practice)
            frames++;
        w.Step(bits);
        if (w.dead)
        {
            if (!practice)
                deaths++;
            Spawn();
            Save();
        }
        else if (w.won)
        {
            checkpoint = false;
            if (practice || level == Room.all.Length - 1)
            {
                completed = true;
                practice = false;
                level = Room.all.Length - 1;
                Go(Page.End);
            }
            else
            {
                level++;
                EnterRoom();
            }
        }
        else if (w.flag != checkpoint || w.star != ((stars & (1 << level)) != 0))
        {
            checkpoint = w.flag;
            if (w.star)
                stars |= 1 << level;
            Save();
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
    protected override bool IsInputKey(Keys k)
    {
        return true;
    }
    protected override void OnKeyDown(KeyEventArgs e)
    {
        Keys k = e.KeyCode;
        if (!held.Add(k))
            return;
        if (e.Alt && k == Keys.F4)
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
    protected override void OnKeyUp(KeyEventArgs e)
    {
        held.Remove(e.KeyCode);
    }
    protected override void OnDeactivate(EventArgs e)
    {
        held.Clear();
        if (page == Page.Play && !test)
            Go(Page.Pause);
        base.OnDeactivate(e);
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
                art.Scene(w, tick, detail, shake);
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
                        g.FillRectangle(panel, 35, 206, 330, 17);
                    art.Text(hint, 200, 206, Art.White, 1);
                }
            }
            else
                art.Cover(tick);
            if (page != Page.Play)
            {
                bool home = page == Page.Home || page == Page.End;
                int x = home ? 108 : 200;
                if (!home)
                    using (var b = new SolidBrush(Color.FromArgb(110, Art.Ink >> 16, 15, 39)))
                        g.FillRectangle(b, 0, 0, 400, 224);
                int top = home ? 29 : 11;
                using (var b = new SolidBrush(Color.FromArgb(226, 17, 15, 41)))
                    g.FillRectangle(b, x - 88, top, 176, 224 - top - 22);
                art.R(x - 88, top, 176, 1, Art.Gold);
                art.R(x - 88, 201, 176, 1, 0xae625c);
                art.Star(x, top, Art.Gold);
                int first = home ? 103 : 48;
                if (page == Page.Home)
                {
                    art.Text("Л И С И Й", x, 40, Art.Gold, 1);
                    art.Text("ОГОНЬ", x, 49, Art.White, 2);
                    art.Text("◆   ПУТЬ К НЕБУ   ◆", x, 87, Art.Gold);
                }
                else if (page == Page.End)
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
                        art.R(x - 78, y - 1, 156, 17, 0x502744);
                        art.R(x - 78, y - 1, 2, 17, Art.Red);
                        art.Star(x - 68, y + 7, Art.Gold, 2);
                    }
                    art.Text(lines[i], x, y, sel ? Art.Gold : Art.White, 1);
                }
                art.Text(waiting               ? "Нажми клавишу   ·   Esc — отмена"
                         : page == Page.Select ? "← →   Комната    Enter   Играть"
                                               : "↑ ↓   Выбор    Enter   ОК    Esc   Назад",
                         200, 207);
            }
            if (saveFailed)
                art.Text("Ошибка записи сохранения", 200, 19, Art.Red);
        }
    }
    [DllImport("gdi32.dll")]
    static extern int StretchDIBits(IntPtr dc, int x, int y, int width, int height, int sx, int sy, int sw,
                                    int sh, IntPtr pixels, int[] header, int usage, int operation);
    readonly int[] bitmapInfo = { 40, 400, -224, 0x200001, 0, 0, 0, 0, 0, 0 };
    protected override void OnPaintBackground(PaintEventArgs e)
    {
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        double s = Math.Min(ClientSize.Width / 400.0, ClientSize.Height / 224.0);
        int a = (int)(400 * s), b = (int)(224 * s);
        if (a <= 0 || b <= 0)
            return;
        int x = (ClientSize.Width - a) / 2, y = (ClientSize.Height - b) / 2;
        if (a != ClientSize.Width || b != ClientSize.Height)
        {
            g.FillRectangle(Brushes.Black, 0, 0, ClientSize.Width, y);
            g.FillRectangle(Brushes.Black, 0, y + b, ClientSize.Width, y + 1);
            g.FillRectangle(Brushes.Black, 0, y, x, b);
            g.FillRectangle(Brushes.Black, x + a, y, x + 1, b);
        }
        var pixels = frame.LockBits(new Rectangle(0, 0, 400, 224),
                                    System.Drawing.Imaging.ImageLockMode.ReadOnly, frame.PixelFormat);
        IntPtr dc = g.GetHdc();
        try
        {
            StretchDIBits(dc, x, y, a, b, 0, 0, 400, 224, pixels.Scan0, bitmapInfo, 0, 0xcc0020);
        }
        finally
        {
            g.ReleaseHdc(dc);
            frame.UnlockBits(pixels);
        }
    }
    public Game(bool testing)
    {
        test = testing;
        Text = "Лисий огонь";
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.Opaque, true);
        ResizeRedraw = true;
        StartPosition = FormStartPosition.CenterScreen;
        int zoom =
            Screen.PrimaryScreen.WorkingArea.Width >= 1200 && Screen.PrimaryScreen.WorkingArea.Height >= 715
                ? 3
                : 2;
        ClientSize = new Size(400 * zoom, 224 * zoom);
        MinimumSize = new Size(416, 263);
        Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        if (test)
            file = Path.GetFullPath("test-progress.txt");
        else
            LoadGame();
        art.Landscape(-1);
    }
    [STAThread]
    static void Main(string[] args)
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        bool test = args.Length > 0 && args[0] == "--test";
        using (var game = new Game(test))
        {
            timeBeginPeriod(1);
            try
            {
                game.Show();
                game.audio.Begin();
                if (test)
                {
                    game.Tests();
                    return;
                }
                var sw = Stopwatch.StartNew();
                double next = 0;
                while (!game.IsDisposed)
                {
                    Application.DoEvents();
                    if (game.IsDisposed)
                        break;
                    double now = sw.Elapsed.TotalMilliseconds;
                    if (now < next)
                    {
                        System.Threading.Thread.Sleep(1);
                        continue;
                    }
                    if (now - next > 100)
                        next = now;
                    do
                    {
                        game.tick++;
                        game.art.Update();
                        int input = game.Input();
                        if (game.page == Page.Play)
                            game.Advance(input);
                        next += 1000.0 / 60;
                    } while (next <= now);
                    if (!game.IsDisposed && game.WindowState != FormWindowState.Minimized)
                    {
                        game.Render();
                        game.Refresh();
                    }
                }
                game.Save();
            }
            finally
            {
                game.audio.stop = true;
                timeEndPeriod(1);
            }
        }
    }
}
