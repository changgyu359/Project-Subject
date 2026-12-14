using System.Diagnostics;

namespace ConsoleEngine;

public interface IGameScene
{
    void Initialize(EngineContext ctx);
    void UpdateWorld(EngineContext ctx, float dt);
    void UpdateUi(EngineContext ctx, float dt);
    void Render(EngineContext ctx);
}

public sealed class EngineContext
{
    public Renderer Renderer { get; } = new();
    public InputState Input { get; } = new();
    public Camera Camera { get; } = new();
    public Juice Juice { get; } = new();
    public bool Paused { get; set; }
    public bool QuitRequested { get; set; }
}

public sealed class EngineHost
{
    private const double TargetHz = 60.0;
    private const float FixedDt = 1.0f / 60.0f;

    public int MinRenderWidth { get; init; } = 60;
    public int MinRenderHeight { get; init; } = 20;
    public int HudRows { get; init; } = 0;

    public void Run(IGameScene scene)
    {
        using var terminal = new Terminal();
        var ctx = new EngineContext();
        ctx.Input.BindDefaults();

        ctx.Renderer.ResizeIfNeeded(Console.WindowWidth, Console.WindowHeight);
        ctx.Camera.SetViewport(ctx.Renderer.Width, ctx.Renderer.Height, HudRows);
        scene.Initialize(ctx);

        long freq = Stopwatch.Frequency;
        long tickInterval = (long)(freq / TargetHz);
        long maxLag = tickInterval * 5;
        long twoMsTicks = (long)(freq * 0.002);
        long nextTick = Stopwatch.GetTimestamp();

        while (!ctx.QuitRequested)
        {
            long now = Stopwatch.GetTimestamp();

            if (now - nextTick >= maxLag)
                nextTick = now;

            if (now >= nextTick)
            {
                ctx.Input.Update(FixedDt);

                if (ctx.Renderer.ResizeIfNeeded(Console.WindowWidth, Console.WindowHeight))
                    ctx.Camera.SetViewport(ctx.Renderer.Width, ctx.Renderer.Height, HudRows);

                if (ctx.Renderer.Width < MinRenderWidth || ctx.Renderer.Height < MinRenderHeight)
                {
                    ctx.Renderer.Clear(Rgb.Black);
                    ctx.Renderer.DrawCenteredText(
                        ctx.Renderer.Height / 2,
                        $"창을 키워 주세요 (최소 {MinRenderWidth}x{MinRenderHeight})",
                        Rgb.White,
                        Rgb.Black);
                    ctx.Renderer.Present(terminal);
                }
                else
                {
                    ctx.Juice.Update(FixedDt, ctx.Camera);
                    scene.UpdateUi(ctx, FixedDt);

                    if (!ctx.Paused && !ctx.Juice.IsHitstop)
                        scene.UpdateWorld(ctx, FixedDt);

                    scene.Render(ctx);
                    ctx.Renderer.Present(terminal);
                }

                nextTick += tickInterval;
                continue;
            }

            long remaining = nextTick - now;
            if (remaining > twoMsTicks)
                Thread.Sleep(1);
            else
                Thread.SpinWait(16);
        }
    }
}
