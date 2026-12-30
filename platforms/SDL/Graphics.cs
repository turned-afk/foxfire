using System;
using System.Drawing;
using SkiaSharp;

partial class Art
{
    public SKBitmap sky = new(400,224), far = new(432,224), near = new(432,224), land = new(400,224);
}

sealed class SolidBrush(Color color) : IDisposable
{
    public Color Color => color;
    public SKPaint Paint { get; } = new() { Color = new SKColor((uint)color.ToArgb()) };
    public void Dispose() => Paint.Dispose();
}

// The art code uses integer coordinates in one 400 × 224 framebuffer.
sealed class Graphics : IDisposable
{
    readonly SKCanvas canvas;
    static readonly SKTypeface face = SKTypeface.FromFamilyName("Arial", SKFontStyle.Bold);
    static readonly SKFont[] fonts = {
        new(face, 10) { Edging = SKFontEdging.Antialias },
        new(face, 11) { Edging = SKFontEdging.Antialias },
        new(face, 32) { Edging = SKFontEdging.Antialias }
    };
    Graphics(SKBitmap target) => canvas = new SKCanvas(target);
    public static Graphics FromImage(SKBitmap target) => new(target);
    public void Dispose() => canvas.Dispose();
    public void Clear(Color color) => canvas.Clear(new SKColor((uint)color.ToArgb()));
    public int Save() => canvas.Save();
    public void Restore(int index) => canvas.RestoreToCount(index);
    public void TranslateTransform(int dx, int dy) => canvas.Translate(dx, dy);
    public void FillRectangle(SolidBrush b, int x, int y, int w, int h) =>
        canvas.DrawRect(x, y, w, h, b.Paint);
    public void FillEllipse(SolidBrush b, int x, int y, int w, int h) =>
        canvas.DrawOval(SKRect.Create(x, y, w, h), b.Paint);
    public void DrawImageUnscaled(SKBitmap source, int x, int y) => canvas.DrawBitmap(source, x, y);
    public void Text(string s, int x, int y, int rgb, int size, bool center)
    {
        SKFont font = fonts[size];
        var align = center ? SKTextAlign.Center : SKTextAlign.Left;
        y += size == 2 ? 31 : size == 1 ? 11 : 10;
        using var paint = new SKPaint { Color = new SKColor(0xff000000u | Art.Ink) };
        canvas.DrawText(s, x+1, y+1, align, font, paint);
        paint.Color = new SKColor(0xff000000u | (uint)rgb);
        canvas.DrawText(s, x, y, align, font, paint);
    }
}
