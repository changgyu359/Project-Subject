using ConsoleEngine;

namespace PvZ;

internal enum TitleChoice { None, Start, Quit }

/// <summary>타이틀 화면: 로고, 메뉴(게임 시작/종료), 아래쪽 장식 애니메이션.</summary>
internal sealed class TitleScreen
{
    private static readonly string[] PlantsLogo =
    {
        @" ____  _        _    _   _ _____ ____  ",
        @"|  _ \| |      / \  | \ | |_   _/ ___| ",
        @"| |_) | |     / _ \ |  \| | | | \___ \ ",
        @"|  __/| |___ / ___ \| |\  | | |  ___) |",
        @"|_|   |_____/_/   \_\_| \_| |_| |____/ ",
    };

    private static readonly string[] ZombiesLogo =
    {
        @" _____ ___  __  __ ____ ___ _____ ____  ",
        @"|__  // _ \|  \/  | __ )_ _| ____/ ___| ",
        @"  / /| | | | |\/| |  _ \| ||  _| \___ \ ",
        @" / /_| |_| | |  | | |_) | || |___ ___) |",
        @"/____|\___/|_|  |_|____/___|_____|____/ ",
    };

    private static readonly string[] MenuItems = { "게임 시작", "종료" };

    private const int LayoutRows = 19;
    private static readonly Rgb Skin = new(150, 195, 140);

    private readonly DevTools _dev;
    private int _index;

    public TitleScreen(DevTools dev) => _dev = dev;

    /// <summary>메뉴 입력을 처리하고, 선택이 확정되면 그 결과를 돌려준다.</summary>
    public TitleChoice Update(InputState input)
    {
        if (input.WasPressed(GameAction.DevToggle)) _dev.Toggle();
        if (_dev.Enabled)
        {
            if (input.WasPressed(GameAction.Left)) _dev.ChangeStartStage(-1);
            if (input.WasPressed(GameAction.Right)) _dev.ChangeStartStage(+1);
        }

        if (input.WasPressed(GameAction.Up) || input.WasPressed(GameAction.Down))
            _index = (_index + 1) % MenuItems.Length;

        if (input.WasPressed(GameAction.Confirm) || input.WasPressed(GameAction.Action))
            return _index == 0 ? TitleChoice.Start : TitleChoice.Quit;

        if (input.WasPressed(GameAction.Cancel))
            return TitleChoice.Quit;

        return TitleChoice.None;
    }

    public void Render(Renderer r, float time)
    {
        int top = Math.Max(0, (r.Height - LayoutRows) / 2);

        DrawLogo(r, PlantsLogo, top, Rgb.Green);

        float pulse = 0.5f + 0.5f * MathF.Sin(time * 3f);
        r.DrawCenteredText(top + 5, "~ vs ~", Canvas.Mix(Rgb.Yellow, Rgb.White, pulse), Rgb.Black);

        DrawLogo(r, ZombiesLogo, top + 6, Skin);

        r.DrawCenteredText(top + 12, "- 콘솔 정원 방어전 -", Rgb.Gray, Rgb.Black);

        for (int i = 0; i < MenuItems.Length; i++)
        {
            bool selected = i == _index;
            string text = selected ? $"> {MenuItems[i]} <" : $"  {MenuItems[i]}  ";
            r.DrawCenteredText(top + 14 + i, text, selected ? Rgb.Yellow : Rgb.Gray, Rgb.Black);
        }

        if (_dev.Enabled)
            r.DrawCenteredText(top + 16,
                $"[개발자 도구] 시작 스테이지 < {_dev.StartStageIndex + 1}/{Stages.Count} >  (A/D, 방향키)",
                Rgb.Cyan, Rgb.Black);

        r.DrawCenteredText(top + 17, "W/S, 방향키 선택     Enter / Space 확인     Esc 종료", new Rgb(90, 98, 115), Rgb.Black);
        r.DrawCenteredText(top + 18, "태양을 모아 식물을 심고, 좀비로부터 마당을 지켜내세요!", new Rgb(90, 98, 115), Rgb.Black);

        DrawGroundStrip(r, top + LayoutRows, time);
    }

    private static void DrawLogo(Renderer r, string[] lines, int y, Rgb color)
    {
        int w = 0;
        foreach (string l in lines) w = Math.Max(w, l.Length);
        int x = Math.Max(0, (r.Width - w) / 2);
        for (int i = 0; i < lines.Length; i++)
            r.DrawText(x, y + i, lines[i], color, Rgb.Black);
    }

    /// <summary>화면이 충분히 높을 때만 아래에 잔디와 걸어가는 좀비를 그린다.</summary>
    private static void DrawGroundStrip(Renderer r, int minY, float time)
    {
        const int stripH = 3;
        int y = r.Height - stripH;
        if (y < minY) return;

        for (int j = 0; j < stripH; j++)
            for (int x = 0; x < r.Width; x++)
                r.SetCell(x, y + j, ' ', Rgb.White, ((x / 8 + j) & 1) == 0 ? Palette.LawnA : Palette.LawnB);

        DrawSprite(r, PlantArt.Peashooter, 6, y);
        DrawSprite(r, PlantArt.Sunflower, 16, y);
        DrawSprite(r, PlantArt.WalnutFull, 26, y);

        int span = r.Width + 8;
        int zx = r.Width - (int)(time * 5f) % span;
        int frame = (int)(time * 2f) & 1;
        DrawSprite(r, new[]
        {
            new Seg(" (oo) ", Skin),
            new Seg("/|##|\\", new Rgb(120, 150, 170)),
            new Seg(frame == 0 ? " /  \\ " : " |  | ", new Rgb(110, 120, 100)),
        }, zx, y);
    }

    private static void DrawSprite(Renderer r, Seg[] lines, int x, int y)
    {
        for (int i = 0; i < lines.Length; i++)
        {
            string t = lines[i].T;
            for (int j = 0; j < t.Length; j++)
            {
                if (t[j] == ' ') continue;
                int px = x + j, py = y + i;
                Rgb bg = (((px / 8) + i) & 1) == 0 ? Palette.LawnA : Palette.LawnB;
                r.SetCell(px, py, t[j], lines[i].C, bg);
            }
        }
    }
}
