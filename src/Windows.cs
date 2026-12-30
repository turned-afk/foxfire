#if !SDL
using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.IO;
partial class Game : Form
{
    void RestoreFullscreen() { Shown += delegate { Toggle(); }; }
    [DllImport("winmm.dll")]
    static extern int timeBeginPeriod(int ms);
    [DllImport("winmm.dll")]
    static extern int timeEndPeriod(int ms);
    [DllImport("XInput1_4.dll")]
    static extern int XInputGetState(int i, out Pad p);
    Rectangle window;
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
    protected override bool IsInputKey(Keys k)
    {
        return true;
    }
    protected override void OnKeyDown(KeyEventArgs e)
    {
        Keys k = e.KeyCode;
        if (!(e.Alt && k == Keys.F4)) Press(k);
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
#endif
