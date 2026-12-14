using ConsoleEngine;

namespace PvZ;

/// <summary>상단 HUD(스테이지/태양/식물 카드), 하단 안내문, 중앙 배너와 결과 창.</summary>
internal sealed class HudView
{
    private readonly BoardLayout _layout;
    private readonly GameWorld _world;

    public HudView(BoardLayout layout, GameWorld world)
    {
        _layout = layout;
        _world = world;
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

        r.DrawText(_layout.Bx, y, "1~4 식물 선택   WASD/방향키 이동   Space/Enter 심기   P 일시정지", Rgb.Gray, Rgb.Black);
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
            DrawBox(r, midY, 7, new[] { "일시정지", "P / Esc : 계속하기", "X : 종료" },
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
                DrawBox(r, midY, 9, new[] { "게임 오버", "좀비가 집까지 도달했습니다!", "Enter : 재도전   X : 종료" },
                    new[] { Rgb.Red, Rgb.White, Rgb.Gray });
                break;
            case GameState.StageClear:
                DrawBox(r, midY, 9, new[] { $"스테이지 {_world.StageIndex + 1} 클리어!", "마당을 지켜냈습니다", "Enter : 다음 스테이지   X : 종료" },
                    new[] { Rgb.Green, Rgb.White, Rgb.Gray });
                break;
            case GameState.Victory:
                DrawBox(r, midY, 9, new[] { "모든 스테이지 클리어!", "당신이 진정한 정원사입니다", "Enter : 처음부터   X : 종료" },
                    new[] { Rgb.Yellow, Rgb.White, Rgb.Gray });
                break;
        }
    }
}
