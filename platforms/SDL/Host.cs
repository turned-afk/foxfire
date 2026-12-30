using System;
using System.IO;
using System.Diagnostics;
using System.Threading;
using SkiaSharp;
using static Native;

// Physical SDL scancodes keep WASD in place with a Cyrillic keyboard layout.
enum Keys
{
    A=4,B,C,D,E,F,G,H,I,J,K,L,M,N,O,P,Q,R,S,T,U,V,W,X,Y,Z,
    D1,D2,D3,D4,D5,D6,D7,D8,D9,D0,Enter,Escape,Backspace,Tab,Space,
    F1=58,F2,F3,F4,F5,F6,F7,F8,F9,F10,F11,F12,
    Right=79,Left,Down,Up,Ctrl=224,Shift,Alt,Cmd,RightCtrl,RightShift,RightAlt,RightCmd
}

partial class Game
{
    string file = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                               "Library", "Application Support", "KitsuneDusk", "progress.txt");
    IntPtr window, renderer, texture, controller;
    bool closing;
    string ClientSize {
        get { SDL_GetWindowSize(window,out int width,out int height); return $"{width}x{height}"; }
    }
    void Close() => closing = true;
    void RestoreFullscreen() => Toggle();
    void Toggle()
    {
        if (SDL_SetWindowFullscreen(window, full ? 0u : 0x1001u) == 0)
            full = !full;
    }
    int XInputGetState(int index, out Pad state)
    {
        state = default;
        if (controller != IntPtr.Zero && SDL_GameControllerGetAttached(controller) == 0)
        {
            SDL_GameControllerClose(controller);
            controller = IntPtr.Zero;
        }
        for (int i=0; controller==IntPtr.Zero && i<SDL_NumJoysticks(); ++i)
            controller = SDL_GameControllerOpen(i);
        if (controller == IntPtr.Zero) return -1;

        int Button(int id, int flag) => SDL_GameControllerGetButton(controller,id) != 0 ? flag : 0;
        state.buttons = (ushort)(Button(11,1)|Button(12,2)|Button(13,4)|Button(14,8)|Button(6,16)|
                                 Button(9,256)|Button(10,512)|Button(0,4096)|Button(1,8192)|Button(2,16384));
        state.x = SDL_GameControllerGetAxis(controller,0);
        state.y = (short)Math.Min(32767,-SDL_GameControllerGetAxis(controller,1));
        state.l = (byte)(SDL_GameControllerGetAxis(controller,4) >> 7);
        state.r = (byte)(SDL_GameControllerGetAxis(controller,5) >> 7);
        return 0;
    }
    void Pump()
    {
        while (SDL_PollEvent(out Event ev) != 0)
        {
            switch (ev.type)
            {
                case 0x100: Close(); break;
                case 0x200:
                    if (ev.windowEvent == 14) Close();
                    if (ev.windowEvent == 13)
                    {
                        held.Clear();
                        taps = 0;
                        if (!test && page == Page.Play) Go(Page.Pause);
                    }
                    break;
                case 0x300 when ev.repeat == 0:
                    if ((ev.mod & 0xC00) != 0 && ev.scan == Keys.Q) Close();
                    else Press(ev.scan);
                    break;
                case 0x301: held.Remove(ev.scan); break;
            }
        }
    }
    void Refresh()
    {
        if (SDL_UpdateTexture(texture,IntPtr.Zero,frame.GetPixels(),frame.RowBytes) != 0 ||
            SDL_RenderClear(renderer) != 0 ||
            SDL_RenderCopy(renderer,texture,IntPtr.Zero,IntPtr.Zero) != 0)
            throw Error();
        SDL_RenderPresent(renderer);
    }
    void TestPlatform()
    {
        var down = new Event { type=0x300, scan=Keys.D };
        SDL_PushEvent(ref down);
        Pump();
        Check((Input() & 2)!=0, "SDL key down");
        down.type = 0x301;
        SDL_PushEvent(ref down);
        Pump();
        Check((Input() & 2)==0, "SDL key up");
        Toggle();
        Pump();
        Check(full && (SDL_GetWindowFlags(window)&1)!=0,"fullscreen");
        Toggle();
        Pump();
        Check(!full && (SDL_GetWindowFlags(window)&1)==0,"windowed");
        Check(SpinWait.SpinUntil(()=>audio.active, 3000), "SDL audio queue");
    }
    void Run(bool testing)
    {
        test = testing;
        SDL_SetMainReady();
        SDL_SetHint("SDL_VIDEO_MAC_FULLSCREEN_SPACES","0");
        SDL_SetHint("SDL_RENDER_SCALE_QUALITY","0");
        if (SDL_Init(0x20)!=0) throw Error();
        try
        {
            SDL_InitSubSystem(0x2000);
            const int centered = 0x2FFF0000;
            window = SDL_CreateWindow("Лисий огонь",centered,centered,1200,672,0x2024);
            if (window == IntPtr.Zero) throw Error();
            renderer = SDL_CreateRenderer(window,-1,0);
            if (renderer == IntPtr.Zero || SDL_RenderSetLogicalSize(renderer,400,224)!=0) throw Error();
            uint format = frame.ColorType == SKColorType.Bgra8888 ? 0x16362004u : 0x16762004u;
            texture = SDL_CreateTexture(renderer,format,1,400,224);
            if (texture == IntPtr.Zero) throw Error();
            if (test) file = Path.GetFullPath("test-progress.txt");
            else LoadGame();
            art.Landscape(-1);
            if (SDL_InitSubSystem(0x10)==0) audio.Begin();
            if (test)
            {
                Tests();
                var result = File.ReadAllText("results.txt");
                Console.WriteLine(result);
                if (!result.TrimEnd().EndsWith("PASS")) Environment.ExitCode = 1;
                return;
            }
            var clock = Stopwatch.StartNew();
            double next = 0;
            while (!closing)
            {
                Pump();
                if (closing) break;
                double now = clock.Elapsed.TotalMilliseconds;
                if (now < next) { Thread.Sleep(1); continue; }
                if (now-next > 100) next = now;
                do
                {
                    tick++;
                    art.Update();
                    int bits = Input();
                    if (page == Page.Play) Advance(bits);
                    next += 1000.0/60;
                } while (next <= now);
                Render();
                Refresh();
            }
            Save();
        }
        finally
        {
            audio.Shutdown();
            if (controller != IntPtr.Zero) SDL_GameControllerClose(controller);
            if (texture != IntPtr.Zero) SDL_DestroyTexture(texture);
            if (renderer != IntPtr.Zero) SDL_DestroyRenderer(renderer);
            if (window != IntPtr.Zero) SDL_DestroyWindow(window);
            SDL_Quit();
        }
    }
    static void Main(string[] args) => new Game().Run(Array.IndexOf(args,"--test")>=0);
}

partial class Audio
{
    void Run()
    {
        uint device = 0;
        try
        {
            track = Load("Sky.wav");
            fx = Load("Fx.wav");
            wind = Load("Wind.wav");
            foot = Load("Foot.wav");
            shard = Load("Shard.wav");
            var spec = new Spec { frequency=48000, format=0x8010, channels=2, samples=512 };
            device = SDL_OpenAudioDevice(IntPtr.Zero,0,ref spec,IntPtr.Zero,0);
            if (device == 0) throw Error();
            var buffer = new short[1024];
            SDL_PauseAudioDevice(device,0);
            while (!stop)
            {
                if (SDL_GetQueuedAudioSize(device) >= 6144) { Thread.Sleep(3); continue; }
                Mix(buffer);
                if (SDL_QueueAudio(device,buffer,2048)!=0) throw Error();
                active = true;
            }
        }
        catch (Exception ex) { Console.Error.WriteLine(ex); }
        finally
        {
            active = false;
            if (device != 0) SDL_CloseAudioDevice(device);
        }
    }
    public void Shutdown()
    {
        stop = true;
        thread?.Join();
    }
}
