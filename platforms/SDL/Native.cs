using System;
using System.Runtime.InteropServices;

static class Native
{
    const string Lib = "SDL2";
    // SDL_Event is a 56-byte union. Only window and keyboard fields are used.
    [StructLayout(LayoutKind.Explicit, Size=56)]
    internal struct Event
    {
        [FieldOffset(0)] public uint type;
        [FieldOffset(12)] public byte windowEvent;
        [FieldOffset(13)] public byte repeat;
        [FieldOffset(16)] public Keys scan;
        [FieldOffset(24)] public ushort mod;
    }
    [StructLayout(LayoutKind.Sequential)]
    internal struct Spec
    {
        public int frequency;
        public ushort format;
        public byte channels, silence;
        public ushort samples, padding;
        public uint size;
        public IntPtr callback, userdata;
    }
    [DllImport(Lib)] internal static extern void SDL_SetMainReady();
    [DllImport(Lib)] internal static extern int SDL_Init(uint flags);
    [DllImport(Lib)] internal static extern int SDL_InitSubSystem(uint flags);
    [DllImport(Lib)] internal static extern void SDL_Quit();
    [DllImport(Lib)] internal static extern IntPtr SDL_GetError();
    [DllImport(Lib)] internal static extern int SDL_SetHint(string key, string value);
    [DllImport(Lib)] internal static extern IntPtr SDL_CreateWindow([MarshalAs(UnmanagedType.LPUTF8Str)] string name, int x, int y, int w, int h, uint flags);
    [DllImport(Lib)] internal static extern void SDL_DestroyWindow(IntPtr window);
    [DllImport(Lib)] internal static extern int SDL_SetWindowFullscreen(IntPtr window, uint flags);
    [DllImport(Lib)] internal static extern uint SDL_GetWindowFlags(IntPtr window);
    [DllImport(Lib)] internal static extern void SDL_GetWindowSize(IntPtr window, out int w, out int h);
    [DllImport(Lib)] internal static extern IntPtr SDL_CreateRenderer(IntPtr window,int index,uint flags);
    [DllImport(Lib)] internal static extern void SDL_DestroyRenderer(IntPtr renderer);
    [DllImport(Lib)] internal static extern int SDL_RenderSetLogicalSize(IntPtr renderer,int w,int h);
    [DllImport(Lib)] internal static extern IntPtr SDL_CreateTexture(IntPtr renderer,uint format,int access,int w,int h);
    [DllImport(Lib)] internal static extern void SDL_DestroyTexture(IntPtr texture);
    [DllImport(Lib)] internal static extern int SDL_UpdateTexture(IntPtr texture,IntPtr rect,IntPtr pixels,int pitch);
    [DllImport(Lib)] internal static extern int SDL_RenderClear(IntPtr renderer);
    [DllImport(Lib)] internal static extern int SDL_RenderCopy(IntPtr renderer,IntPtr texture,IntPtr src,IntPtr dst);
    [DllImport(Lib)] internal static extern void SDL_RenderPresent(IntPtr renderer);
    [DllImport(Lib)] internal static extern int SDL_PollEvent(out Event ev);
    [DllImport(Lib)] internal static extern int SDL_PushEvent(ref Event ev);
    [DllImport(Lib)] internal static extern int SDL_NumJoysticks();
    [DllImport(Lib)] internal static extern IntPtr SDL_GameControllerOpen(int index);
    [DllImport(Lib)] internal static extern void SDL_GameControllerClose(IntPtr controller);
    [DllImport(Lib)] internal static extern int SDL_GameControllerGetAttached(IntPtr controller);
    [DllImport(Lib)] internal static extern byte SDL_GameControllerGetButton(IntPtr controller,int button);
    [DllImport(Lib)] internal static extern short SDL_GameControllerGetAxis(IntPtr controller,int axis);
    [DllImport(Lib)] internal static extern uint SDL_OpenAudioDevice(IntPtr device,int recording,ref Spec desired,IntPtr obtained,int allowed);
    [DllImport(Lib)] internal static extern void SDL_PauseAudioDevice(uint device,int pause);
    [DllImport(Lib)] internal static extern int SDL_QueueAudio(uint device,short[] data,uint bytes);
    [DllImport(Lib)] internal static extern uint SDL_GetQueuedAudioSize(uint device);
    [DllImport(Lib)] internal static extern void SDL_CloseAudioDevice(uint device);
    internal static Exception Error() => new InvalidOperationException(Marshal.PtrToStringUTF8(SDL_GetError()));
}
