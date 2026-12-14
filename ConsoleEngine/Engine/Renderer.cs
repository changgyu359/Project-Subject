using System.Text;

namespace ConsoleEngine;

public readonly record struct Rgb(byte R, byte G, byte B)
{
    public static readonly Rgb Black = new(12, 14, 20);
    public static readonly Rgb White = new(245, 247, 250);
    public static readonly Rgb Gray = new(110, 118, 135);
    public static readonly Rgb DarkGray = new(35, 40, 52);
    public static readonly Rgb Red = new(235, 75, 85);
    public static readonly Rgb Green = new(85, 235, 130);
    public static readonly Rgb Blue = new(80, 175, 255);
    public static readonly Rgb Cyan = new(80, 225, 245);
    public static readonly Rgb Yellow = new(255, 215, 65);
}

public struct Cell : IEquatable<Cell>
{
    public char Ch;
    public Rgb Fg;
    public Rgb Bg;
    public bool IsWideTrail;

    public bool Equals(Cell other) =>
        Ch == other.Ch && Fg.Equals(other.Fg) && Bg.Equals(other.Bg) && IsWideTrail == other.IsWideTrail;

    public override bool Equals(object? obj) => obj is Cell other && Equals(other);
    public override int GetHashCode() => HashCode.Combine(Ch, Fg, Bg, IsWideTrail);
}

public sealed class Renderer
{
    private int _width;
    private int _height;
    private Cell[] _backBuffer = Array.Empty<Cell>();
    private Cell[] _frontBuffer = Array.Empty<Cell>();
    private readonly StringBuilder _sb = new(32768);
    private byte[] _utf8Buffer = new byte[65536];
    private bool _forceFullRedraw = true;

    public int Width => _width;
    public int Height => _height;

    public bool ResizeIfNeeded(int winWidth, int winHeight)
    {
        int renderW = Math.Max(0, winWidth - 1); // RENDER-6
        int renderH = Math.Max(0, winHeight);

        if (renderW == _width && renderH == _height)
            return false;

        _width = renderW;
        _height = renderH;
        int len = _width * _height;
        _backBuffer = new Cell[len];
        _frontBuffer = new Cell[len];
        _forceFullRedraw = true;
        return true;
    }

    public void Clear(Rgb bg)
    {
        Cell blank = new() { Ch = ' ', Fg = Rgb.White, Bg = bg, IsWideTrail = false };
        Array.Fill(_backBuffer, blank);
    }

    public void SetCell(int x, int y, char ch, Rgb fg, Rgb bg)
    {
        if ((uint)x >= (uint)_width || (uint)y >= (uint)_height) return;
        _backBuffer[y * _width + x] = new Cell { Ch = ch, Fg = fg, Bg = bg, IsWideTrail = false };
    }

    public void DrawText(int x, int y, string text, Rgb fg, Rgb bg)
    {
        if ((uint)y >= (uint)_height || string.IsNullOrEmpty(text)) return;
        int cx = x;
        foreach (Rune rune in text.EnumerateRunes())
        {
            int w = TextWidth.IsWide(rune.Value) ? 2 : 1;
            if (cx >= _width || cx + w > _width) break;

            if (cx >= 0)
            {
                char ch = rune.Value <= 0xFFFF ? (char)rune.Value : '?';
                _backBuffer[y * _width + cx] = new Cell { Ch = ch, Fg = fg, Bg = bg, IsWideTrail = false };
                if (w == 2 && cx + 1 < _width)
                    _backBuffer[y * _width + cx + 1] = new Cell { Ch = '\0', Fg = fg, Bg = bg, IsWideTrail = true };
            }
            cx += w;
        }
    }

    public void DrawCenteredText(int y, string text, Rgb fg, Rgb bg)
    {
        int w = TextWidth.Of(text);
        int x = Math.Max(0, (_width - w) / 2);
        DrawText(x, y, text, fg, bg);
    }

    public void DrawRightText(int rightMargin, int y, string text, Rgb fg, Rgb bg)
    {
        int w = TextWidth.Of(text);
        int x = Math.Max(0, _width - w - rightMargin);
        DrawText(x, y, text, fg, bg);
    }

    public void Present(Terminal terminal)
    {
        if (_width <= 0 || _height <= 0) return;

        _sb.Clear();
        _sb.Append("\e[?2026h"); // RENDER-8

        Rgb lastFg = default;
        Rgb lastBg = default;
        bool hasColor = false;
        bool anyWritten = false;

        for (int y = 0; y < _height; y++)
        {
            int rowOffset = y * _width;
            bool rowDirty = _forceFullRedraw;
            if (!rowDirty)
            {
                for (int x = 0; x < _width; x++)
                {
                    if (!_backBuffer[rowOffset + x].Equals(_frontBuffer[rowOffset + x]))
                    {
                        rowDirty = true;
                        break;
                    }
                }
            }

            if (!rowDirty) continue;

            anyWritten = true;
            _sb.Append($"\e[{y + 1};1H");

            for (int x = 0; x < _width; x++)
            {
                Cell c = _backBuffer[rowOffset + x];
                _frontBuffer[rowOffset + x] = c;

                if (c.IsWideTrail) continue;

                if (!hasColor || !c.Fg.Equals(lastFg))
                {
                    _sb.Append($"\e[38;2;{c.Fg.R};{c.Fg.G};{c.Fg.B}m");
                    lastFg = c.Fg;
                }
                if (!hasColor || !c.Bg.Equals(lastBg))
                {
                    _sb.Append($"\e[48;2;{c.Bg.R};{c.Bg.G};{c.Bg.B}m");
                    lastBg = c.Bg;
                }
                hasColor = true;
                _sb.Append(c.Ch);
            }
        }

        _sb.Append("\e[?2026l"); // RENDER-8

        if (anyWritten || _forceFullRedraw)
        {
            int maxBytes = Encoding.UTF8.GetMaxByteCount(_sb.Length);
            if (_utf8Buffer.Length < maxBytes)
                _utf8Buffer = new byte[maxBytes * 2];

            int byteCount = Encoding.UTF8.GetBytes(_sb.ToString(), _utf8Buffer);
            terminal.WriteBytes(_utf8Buffer, byteCount);
        }

        _forceFullRedraw = false;
    }
}
