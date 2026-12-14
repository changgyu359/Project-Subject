using ConsoleEngine;

namespace PvZ;

/// <summary>9x5 마당과 그 위의 모든 것(식물/좀비/완두콩/폭발/태양/커서)을 그린다.</summary>
internal sealed class BoardView
{
    private const int ZombieSpriteWidth = 6;

    private readonly BoardLayout _layout;
    private readonly GameWorld _world;
    private bool _flash;

    public BoardView(BoardLayout layout, GameWorld world)
    {
        _layout = layout;
        _world = world;
    }

    public void Render(Renderer r, bool flash, PlantKind selected)
    {
        _flash = flash;
        DrawLawn(r);
        DrawPlants(r);
        DrawZombies(r);
        DrawPeas(r);
        DrawBlasts(r);
        DrawSkySuns(r);
        DrawCursor(r, selected);
    }

    // ── 배경색 ──
    private Rgb BgAt(int x, int y)
    {
        int lx = x - _layout.Bx - _layout.Ox, ly = y - GridMetrics.HudRows - _layout.Oy;
        if (lx < 0 || lx >= GridMetrics.BoardW || ly < 0 || ly >= GridMetrics.BoardH) return Rgb.Black;
        return CellBg(ly / GridMetrics.CellH, lx / GridMetrics.CellW);
    }

    private Rgb CellBg(int row, int col)
    {
        Rgb b = ((row + col) & 1) == 0 ? Palette.LawnA : Palette.LawnB;
        if (_world.State == GameState.Playing && row == _world.Cursor.Row && col == _world.Cursor.Col)
            b = Canvas.Mix(b, Rgb.White, 0.18f);
        if (_flash) b = Canvas.Mix(b, Rgb.White, 0.55f);
        return b;
    }

    // ── 화면 좌표 ──
    private int CellX(int col) => _layout.Bx + _layout.Ox + col * GridMetrics.CellW;
    private int CellY(int row) => GridMetrics.HudRows + _layout.Oy + row * GridMetrics.CellH;

    // ── 스프라이트 (공백은 투명) ──
    private void DrawSprite(Renderer r, Seg[] lines, int x, int y, int cellW, Rgb? tint = null)
    {
        int w = 0;
        foreach (var s in lines) w = Math.Max(w, s.T.Length);
        int sx = x + (cellW - w) / 2;
        for (int i = 0; i < lines.Length; i++)
        {
            string t = lines[i].T;
            for (int j = 0; j < t.Length; j++)
            {
                if (t[j] == ' ') continue;
                int px = sx + j, py = y + i;
                r.SetCell(px, py, t[j], tint ?? lines[i].C, BgAt(px, py));
            }
        }
    }

    private void DrawLawn(Renderer r)
    {
        for (int row = 0; row < GridMetrics.Rows; row++)
            for (int col = 0; col < GridMetrics.Cols; col++)
                Canvas.Fill(r, CellX(col), CellY(row), GridMetrics.CellW, GridMetrics.CellH, CellBg(row, col));
    }

    private void DrawPlants(Renderer r)
    {
        foreach (var (row, col, plant) in _world.Lawn.Plants())
        {
            Rgb? tint = plant.Hurt > 0f ? Palette.PlantHurt : null;
            DrawSprite(r, plant.Sprite, CellX(col), CellY(row), GridMetrics.CellW, tint);
        }
    }

    private void DrawZombies(Renderer r)
    {
        foreach (Zombie z in _world.Horde.Items)
        {
            Rgb? tint = z.Hurt > 0f ? Rgb.White : null;
            int x = _layout.Bx + _layout.Ox + (int)MathF.Round(z.X * GridMetrics.CellW) + 1;
            DrawSprite(r, ZombieArt.Compose(z), x, CellY(z.Row), ZombieSpriteWidth, tint);
        }
    }

    private void DrawPeas(Renderer r)
    {
        foreach (Pea p in _world.Peas.Items)
        {
            int x = _layout.Bx + _layout.Ox + (int)(p.X * GridMetrics.CellW);
            int y = CellY(p.Row) + 1;
            r.SetCell(x, y, 'o', Palette.Pea, BgAt(x, y));
        }
    }

    private void DrawBlasts(Renderer r)
    {
        foreach (Blast b in _world.Blasts)
        {
            Rgb bg = Canvas.Mix(new Rgb(255, 230, 90), new Rgb(200, 50, 30), 1f - b.Remaining);
            int phase = (int)(b.Life * 30f);
            int r0 = Math.Max(0, b.Row - 1), r1 = Math.Min(GridMetrics.Rows - 1, b.Row + 1);
            int c0 = Math.Max(0, b.Col - 1), c1 = Math.Min(GridMetrics.Cols - 1, b.Col + 1);
            for (int row = r0; row <= r1; row++)
            {
                for (int col = c0; col <= c1; col++)
                {
                    int x0 = CellX(col), y0 = CellY(row);
                    for (int j = 0; j < GridMetrics.CellH; j++)
                        for (int i = 0; i < GridMetrics.CellW; i++)
                        {
                            bool spark = ((i + j + phase) % 3) == 0;
                            r.SetCell(x0 + i, y0 + j, spark ? '*' : ' ',
                                spark ? Rgb.White : Rgb.Yellow, bg);
                        }
                }
            }
        }
    }

    private void DrawSkySuns(Renderer r)
    {
        foreach (SkySun s in _world.SkySuns.Items)
        {
            if (s.Landed && s.Life < 2f && ((int)(s.Life * 8f) & 1) == 0) continue; // 사라지기 직전 깜빡임
            int y = GridMetrics.HudRows + _layout.Oy + (int)MathF.Round(s.Y * GridMetrics.CellH);
            DrawSprite(r, SunArt.SkySun, CellX(s.Col), y, GridMetrics.CellW);
        }
    }

    private void DrawCursor(Renderer r, PlantKind selected)
    {
        if (_world.State != GameState.Playing) return;

        int row = _world.Cursor.Row, col = _world.Cursor.Col;
        int x = CellX(col), y = CellY(row);

        // 빈 칸이면 심었을 때의 모습을 미리 보여 줌 (태양이 모자라면 붉게)
        if (_world.Lawn.IsEmpty(row, col))
        {
            PlantDef def = PlantCatalog.Get(selected);
            Rgb ghost = _world.Sun.CanAfford(def.Cost) ? new Rgb(190, 235, 190) : new Rgb(200, 90, 90);
            DrawSprite(r, def.Preview, x, y, GridMetrics.CellW, ghost);
        }

        int right = x + GridMetrics.CellW - 1, bottom = y + GridMetrics.CellH - 1;
        r.SetCell(x, y, '┌', Rgb.Yellow, BgAt(x, y));
        r.SetCell(right, y, '┐', Rgb.Yellow, BgAt(right, y));
        r.SetCell(x, bottom, '└', Rgb.Yellow, BgAt(x, bottom));
        r.SetCell(right, bottom, '┘', Rgb.Yellow, BgAt(right, bottom));
    }
}
