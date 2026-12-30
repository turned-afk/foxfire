using System;
using System.IO;
using System.Threading;
using System.Runtime.InteropServices;
using System.Collections.Generic;
class Audio
{
    [StructLayout(LayoutKind.Sequential, Pack = 2)]
    struct Format
    {
        public ushort tag, channels;
        public int rate, bytes;
        public ushort align, bits, extra;
    }
    [StructLayout(LayoutKind.Sequential)]
    struct Header
    {
        public IntPtr data;
        public int length, recorded;
        public IntPtr user;
        public int flags, loops;
        public IntPtr next, reserved;
    }
    [DllImport("winmm.dll")]
    static extern int waveOutOpen(out IntPtr handle, int id, ref Format fmt, IntPtr callback, IntPtr instance,
                                  int flags);
    [DllImport("winmm.dll")]
    static extern int waveOutPrepareHeader(IntPtr handle, IntPtr h, int size);
    [DllImport("winmm.dll")]
    static extern int waveOutWrite(IntPtr handle, IntPtr h, int size);
    [DllImport("winmm.dll")]
    static extern int waveOutUnprepareHeader(IntPtr handle, IntPtr h, int size);
    [DllImport("winmm.dll")]
    static extern int waveOutReset(IntPtr handle);
    [DllImport("winmm.dll")]
    static extern int waveOutClose(IntPtr handle);
    public volatile int music = 5, sound = 8;
    public volatile bool stop, active;
    short[] track, fx, wind, foot, shard;
    class Voice
    {
        public int start, len, id;
        public float pos, pitch, volume;
    }
    List<Voice> voices = new List<Voice>();
    public void Play(int i)
    {
        int[] starts = { 1650, 143, 12, 8870, 16, 1650, 8870, 15, 3420, 8860 };
        float[] rates = { 1.65f, 1.18f, 1.2f, 1.45f, .96f, 2.1f, 1, .69f, 1.25f, .76f };
        int[] durations = { 230, 335, 230, 630, 675, 135, 800, 230, 490, 850 };
        lock (voices) if (voices.Count < 12)
            voices.Add(new Voice { id = i, start = starts[i] * 48, len = durations[i] * 48, pitch = rates[i],
                                   volume = i == 2             ? .54f
                                            : i == 0 || i == 5 ? .34f
                                                               : .68f });
    }
    static short[] Load(string name)
    {
        using (Stream s = typeof(Audio).Assembly.GetManifestResourceStream(name))
        {
            short[] a = new short[(s.Length - 44) / 2];
            s.Position = 44;
            using (BinaryReader b = new BinaryReader(s))
            {
                byte[] bytes = b.ReadBytes(a.Length * 2);
                Buffer.BlockCopy(bytes, 0, a, 0, bytes.Length);
            }
            return a;
        }
    }
    public void Begin()
    {
        var thread = new Thread(Run);
        thread.IsBackground = true;
        thread.Start();
    }
    void Run()
    {
        IntPtr device = IntPtr.Zero;
        int size = Marshal.SizeOf(typeof(Header));
        var headers = new List<IntPtr>();
        try
        {
            track = Load("Sky.wav");
            fx = Load("Fx.wav");
            wind = Load("Wind.wav");
            foot = Load("Foot.wav");
            shard = Load("Shard.wav");
            Format f =
                new Format { tag = 1, channels = 2, rate = 48000, bytes = 192000, align = 4, bits = 16 };
            if (waveOutOpen(out device, -1, ref f, IntPtr.Zero, IntPtr.Zero, 0) != 0)
                return;
            short[] mix = new short[1024];
            for (int i = 0; i < 4; i++)
            {
                IntPtr h = Marshal.AllocHGlobal(size);
                headers.Add(h);
                Marshal.StructureToPtr(new Header { data = Marshal.AllocHGlobal(2048), length = 2048 }, h,
                                       false);
                if (waveOutPrepareHeader(device, h, size) != 0)
                    return;
            }
            active = true;
            int p = 0, k = 0;
            while (!stop)
            {
                IntPtr h = headers[k % 4];
                if (k >= 4 && (Marshal.ReadInt32(h, IntPtr.Size * 2 + 8) & 1) == 0)
                {
                    Thread.Sleep(3);
                    continue;
                }
                lock (voices)
                {
                    for (int i = 0; i < mix.Length; i += 2)
                    {
                        float a = 0;
                        for (int j = voices.Count - 1; j >= 0; j--)
                        {
                            Voice v = voices[j];
                            int u = (int)v.pos;
                            if (u >= v.len)
                            {
                                voices.RemoveAt(j);
                                continue;
                            }
                            short[] sample = v.id == 1                ? wind
                                             : v.id == 2              ? foot
                                             : v.id == 4 || v.id == 7 ? shard
                                                                      : fx;
                            a += sample[(v.start + u) * 2] * v.volume *
                                 Math.Min(1, Math.Min(u / 100f, (v.len - u) / 1700f));
                            v.pos += v.pitch;
                        }
                        float gain =
                            music * .072f * Math.Min(1, Math.Min(p / 48000f, (track.Length - p) / 48000f));
                        for (int c = 0; c < 2; c++)
                            mix[i + c] =
                                (short)Math.Max(-32767, Math.Min(32767, track[p++] * gain + a * sound * .1f));
                        if (p == track.Length)
                            p = 0;
                    }
                }
                Marshal.Copy(mix, 0, Marshal.ReadIntPtr(h), mix.Length);
                if (waveOutWrite(device, h, size) != 0)
                    return;
                k++;
            }
        }
        catch (Exception)
        {
            active = false;
        }
        finally
        {
            if (device != IntPtr.Zero)
            {
                waveOutReset(device);
                foreach (IntPtr h in headers)
                {
                    waveOutUnprepareHeader(device, h, size);
                    Marshal.FreeHGlobal(Marshal.ReadIntPtr(h));
                    Marshal.FreeHGlobal(h);
                }
                waveOutClose(device);
            }
        }
    }
}
