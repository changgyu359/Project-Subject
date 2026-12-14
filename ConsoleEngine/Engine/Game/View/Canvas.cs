using ConsoleEngine;

namespace PvZ;

/// <summary>Renderer 위에서 쓰는 작은 그리기 도구들.</summary>
internal static class Canvas
{
    public static void Fill(Renderer r, int x, int y, int w, int h, Rgb bg)
    {
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
                r.SetCell(x + i, y + j, ' ', Rgb.White, bg);
    }

    public static Rgb Mix(Rgb a, Rgb b, float t) => new(
        (byte)(a.R + (b.R - a.R) * t),
        (byte)(a.G + (b.G - a.G) * t),
        (byte)(a.B + (b.B - a.B) * t));
}
