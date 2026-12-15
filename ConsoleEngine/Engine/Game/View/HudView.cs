using ConsoleEngine;

namespace PvZ;

/// <summary>상단 HUD(스테이지/태양/식물 카드), 하단 안내문, 중앙 배너와 결과 창.</summary>
internal sealed class HudView
{
    private readonly BoardLayout _layout;
    private readonly GameWorld _world;
    private readonly DevTools _dev;

    public HudView(BoardLayout layout, GameWorld world, DevTools dev)
    {
        _layout = layout;
        _world = world;
        _dev = dev;
    }

    public void Render(Renderer r, bool paused, PlantKind selected)
    {
        DrawHud(r, selected);
        DrawFooter(r);
        DrawBannerAndOverlays(r, paused);
    }

    private void DrawHud(Renderer r, PlantKind selected)
    {
        int bx = _layout.Bx;
        Canvas.Fill(r, 0, 0, r.Width, GridMetrics.HudRows, Palette.HudBg);

        r.DrawText(bx, 0, $"스테이지 {_world.StageIndex + 1}/{Stages.Count}", Rgb.White, Palette.HudBg);

        r.DrawText(bx + 26, 0, $"태양 {_world.Sun.Amount}",
            _world.Sun.IsWarning ? Rgb.Red : Rgb.Yellow, Palette.HudBg);

        string progress = $"처치 {_world.Horde.Killed}/{_world.Stage.Total}";
        r.DrawText(bx + GridMetrics.BoardW - TextWidth.Of(progress), 0, progress, Rgb.Cyan, Palette.HudBg);

        for (int i = 0; i < PlantCatalog.All.Length; i++)
            DrawCard(r, i, PlantCatalog.All[i], selected);
    }

    private void DrawCard(Renderer r, int slot, PlantDef def, PlantKind selected)
    {
        int x = _layout.Bx + slot * 18;

        if (!_world.Unlocks.IsUnlocked(def.Kind))
        {
            Canvas.Fill(r, x, 1, 16, 2, Palette.LockedCard);
            r.DrawText(x + 1, 1, $"{slot + 1} ???", Rgb.Gray, Palette.LockedCard);
            r.DrawText(x + 1, 2, "  잠김", Rgb.Gray, Palette.LockedCard);
            return;
        }

        bool isSelected = def.Kind == selected;
        bool affordable = _world.Sun.CanAfford(def.Cost);

        Rgb bg = isSelected ? Rgb.Yellow : Rgb.DarkGray;
        Rgb nameColor = isSelected ? Rgb.Black : affordable ? Rgb.White : Rgb.Gray;
        Rgb costColor = isSelected ? Rgb.Black : affordable ? Rgb.Yellow : Rgb.Gray;

        Canvas.Fill(r, x, 1, 16, 2, bg);
        r.DrawText(x + 1, 1, $"{slot + 1} {def.Name}", nameColor, bg);
        r.DrawText(x + 1, 2, $"  태양 {def.Cost}", costColor, bg);
    }

    private void DrawFooter(Renderer r)
    {
        int y = GridMetrics.HudRows + GridMetrics.BoardH;
        for (int row = y; row < r.Height; row++) Canvas.Fill(r, 0, row, r.Width, 1, Rgb.Black);

        r.DrawText(_layout.Bx, y, "1~4 식물 선택   WASD/방향키 이동   Space/Enter 심기   C 삽   P 일시정지", Rgb.Gray, Rgb.Black);
        if (y + 1 < r.Height)
            r.DrawText(_layout.Bx, y + 1, "하늘에서 떨어진 태양 위로 커서를 옮기면 수집됩니다", Rgb.Yellow, Rgb.Black);
    }

    private void DrawBox(Renderer r, int y, int h, string[] lines, Rgb[] colors)
    {
        const int w = 46;
        int x = Math.Max(0, (r.Width - w) / 2);
        Canvas.Fill(r, x, y, w, h, Palette.OverlayBg);
        for (int i = 0; i < lines.Length; i++)
            r.DrawCenteredText(y + 1 + i * 2, lines[i], colors[i], Palette.OverlayBg);
    }

    private void DrawBannerAndOverlays(Renderer r, bool paused)
    {
        int midY = GridMetrics.HudRows + GridMetrics.BoardH / 2 - 2;
        GameState state = _world.State;

        if (state == GameState.Playing && paused)
        {
            DrawBox(r, midY, 7, new[] { "일시정지", "P / Esc : 계속하기", "X : 타이틀" },
                new[] { Rgb.White, Rgb.Gray, Rgb.Gray });
            return;
        }

        if (state == GameState.Playing && _world.Banner.IsVisible)
        {
            DrawBox(r, midY + 1, 3, new[] { _world.Banner.Text }, new[] { _world.Banner.Color });
            return;
        }

        switch (state)
        {
            case GameState.GameOver:
                DrawEndBox(r, midY, "게임 오버", Rgb.Red, "좀비가 집까지 도달했습니다!",
                    "생존 시간", "Enter : 재도전   X : 타이틀");
                break;
            case GameState.StageClear:
                DrawEndBox(r, midY, $"스테이지 {_world.StageIndex + 1} 클리어!", Rgb.Green, "마당을 지켜냈습니다",
                    "클리어 시간", "Enter : 다음 스테이지   X : 타이틀", UnlockLine());
                break;
            case GameState.Victory:
                DrawEndBox(r, midY, "모든 스테이지 클리어!", Rgb.Yellow, "당신이 진정한 정원사입니다",
                    "클리어 시간", "Enter : 처음부터   X : 타이틀");
                break;
        }
    }

    private string? UnlockLine() =>
        _world.NewlyUnlocked is { } kind ? $"** 새 식물 획득: {PlantCatalog.Get(kind).Name}! **" : null;

    /// <summary>결과 창. 보상 줄(있을 때)과 개발자 도구 시간 줄(켜져 있을 때)이 추가된다.</summary>
    private void DrawEndBox(Renderer r, int y, string title, Rgb titleColor, string subtitle,
        string timeLabel, string prompt, string? extraLine = null)
    {
        var lines = new List<string> { title, subtitle };
        var colors = new List<Rgb> { titleColor, Rgb.White };
        if (extraLine != null)
        {
            lines.Add(extraLine);
            colors.Add(Rgb.Yellow);
        }
        if (_dev.Enabled)
        {
            lines.Add($"[DEV] {timeLabel}  {DevTools.FormatTime(_world.Time)}");
            colors.Add(Rgb.Cyan);
        }
        lines.Add(prompt);
        colors.Add(Rgb.Gray);

        int h = Math.Max(9, lines.Count * 2 + 1);
        DrawBox(r, y - (h - 9) / 2, h, lines.ToArray(), colors.ToArray());
    }
}
