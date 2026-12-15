using ConsoleEngine;

namespace PvZ;

/// <summary>
/// 엔진(IGameScene)과 게임을 이어 주는 얇은 어댑터.
/// 규칙은 GameWorld, 입력은 PlayerController, 그리기는 BoardView/HudView 가 맡는다.
/// </summary>
internal sealed class PvzScene : IGameScene
{
    private BoardLayout _layout = null!;
    private GameWorld _world = null!;
    private PlayerController _player = null!;
    private BoardView _board = null!;
    private HudView _hud = null!;
    private readonly DevTools _dev = new();
    private readonly TitleScreen _title;
    private bool _onTitle = true;

    public PvzScene() => _title = new TitleScreen(_dev);

    public void Initialize(EngineContext ctx)
    {
        _layout = new BoardLayout();
        _world = new GameWorld(ctx.Juice, _layout);
        _player = new PlayerController(_world, ReturnToTitle);
        _board = new BoardView(_layout, _world);
        _hud = new HudView(_layout, _world, _dev);
        // 게임은 타이틀에서 '게임 시작'을 고를 때 시작된다.
    }

    private void StartStage(EngineContext ctx, int index, bool newRun = false)
    {
        if (newRun) _world.StartRun(index);   // 새 판: 해금 초기화
        else _world.StartStage(index);
        _player.Reset();
        ctx.Paused = false;
    }

    public void UpdateUi(EngineContext ctx, float dt)
    {
        _layout.UpdateOrigin(ctx.Renderer.Width);

        if (_onTitle)
        {
            switch (_title.Update(ctx.Input))
            {
                case TitleChoice.Start:
                    _onTitle = false;
                    StartStage(ctx, _dev.ResolveStartStage(), newRun: true);
                    break;
                case TitleChoice.Quit:
                    ctx.QuitRequested = true;
                    break;
            }
            return;
        }

        _world.Sun.Tick(dt);

        if (_world.State == GameState.Playing)
            _player.Update(ctx);
        else
            UpdateEndScreen(ctx, dt);
    }

    public void UpdateWorld(EngineContext ctx, float dt)
    {
        if (_onTitle) return;
        _world.Update(dt);
    }

    public void Render(EngineContext ctx)
    {
        Renderer r = ctx.Renderer;
        _layout.UpdateOrigin(r.Width);

        if (_onTitle)
        {
            r.Clear(Rgb.Black);
            _title.Render(r, ctx.Juice.TotalTime);
            return;
        }

        _layout.ApplyShake(ctx.Camera);

        r.Clear(Rgb.Black);
        _board.Render(r, ctx.Juice.IsFlashing, _player.Selected);
        ctx.Juice.Render(r, ctx.Camera, Palette.LawnA);
        _hud.Render(r, ctx.Paused, _player.Selected);
    }

    /// <summary>스테이지 클리어 / 게임 오버 / 최종 승리 화면의 입력.</summary>
    private void UpdateEndScreen(EngineContext ctx, float dt)
    {
        _world.EndTimer += dt;
        if (_world.EndTimer < Balance.EndScreenInputDelay) return;   // 연타로 결과창이 바로 넘어가는 것 방지

        if (ctx.Input.WasPressed(GameAction.Confirm))
        {
            int next = _world.State switch
            {
                GameState.StageClear => _world.StageIndex + 1,   // 다음 스테이지
                GameState.GameOver => _world.StageIndex,         // 같은 스테이지 재도전
                _ => 0,                                          // 최종 승리 → 처음부터
            };
            StartStage(ctx, next, newRun: _world.State == GameState.Victory);
        }
        else if (ctx.Input.WasPressed(GameAction.Cancel))
        {
            ReturnToTitle(ctx);
        }
    }

    private void ReturnToTitle(EngineContext ctx)
    {
        _onTitle = true;
        ctx.Paused = false;
        _world.Juice.Reset();   // 남은 파티클/흔들림 정리
    }
}
