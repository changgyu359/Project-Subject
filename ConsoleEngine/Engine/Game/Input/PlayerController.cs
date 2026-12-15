using ConsoleEngine;

namespace PvZ;

/// <summary>플레이 중의 키 입력(식물 선택, 커서 이동, 심기, 일시정지)을 게임 동작으로 바꾼다.</summary>
internal sealed class PlayerController
{
    private static readonly (GameAction Action, PlantKind Kind)[] SlotKeys =
    {
        (GameAction.Slot1, PlantKind.Peashooter),
        (GameAction.Slot2, PlantKind.Sunflower),
        (GameAction.Slot3, PlantKind.Wallnut),
        (GameAction.Slot4, PlantKind.CherryBomb),
    };

    private const float RepeatDelay = 0.22f;
    private const float RepeatInterval = 0.07f;

    private readonly GameWorld _world;
    private readonly Action<EngineContext> _returnToTitle;

    public PlayerController(GameWorld world, Action<EngineContext> returnToTitle)
    {
        _world = world;
        _returnToTitle = returnToTitle;
    }

    public PlantKind Selected { get; private set; } = PlantKind.Peashooter;

    public void Reset() => Selected = PlantKind.Peashooter;

    public void Update(EngineContext ctx)
    {
        InputState input = ctx.Input;

        if (input.WasPressed(GameAction.Pause)) { ctx.Paused = !ctx.Paused; return; }
        if (ctx.Paused)
        {
            if (input.WasPressed(GameAction.Cancel)) _returnToTitle(ctx);
            return;
        }

        foreach (var (action, kind) in SlotKeys)
            if (input.WasPressed(action)) Selected = kind;

        PlayerCursor cursor = _world.Cursor;
        if (input.Repeat(GameAction.Left, RepeatDelay, RepeatInterval)) cursor.MoveLeft();
        if (input.Repeat(GameAction.Right, RepeatDelay, RepeatInterval)) cursor.MoveRight();
        if (input.Repeat(GameAction.Up, RepeatDelay, RepeatInterval)) cursor.MoveUp();
        if (input.Repeat(GameAction.Down, RepeatDelay, RepeatInterval)) cursor.MoveDown();

        if (input.WasPressed(GameAction.Confirm) || input.WasPressed(GameAction.Action))
            TryPlant();

        if (input.WasPressed(GameAction.Shovel))
            TryDig();
    }

    private void TryPlant()
    {
        PlantDef def = PlantCatalog.Get(Selected);
        int row = _world.Cursor.Row, col = _world.Cursor.Col;

        Plant? existing = _world.Lawn[row, col];

        if (existing == null)
        {
            if (!_world.Sun.CanAfford(def.Cost)) { Reject("태양이 부족해요"); return; }

            _world.Sun.Spend(def.Cost);
            def.PlaceAt(_world, row, col);
            return;
        }

        // 이미 식물이 있는 칸: 같은 식물을 한 번 더 심으면 강화 (체리폭탄은 칸에 남지 않으므로 해당 없음)
        if (existing.Kind != def.Kind) { Reject("이미 식물이 있어요"); return; }
        if (!existing.CanUpgrade) { Reject("이미 최대로 강화됐어요"); return; }
        if (!_world.Sun.CanAfford(def.Cost)) { Reject("태양이 부족해요"); return; }

        _world.Sun.Spend(def.Cost);
        Plant upgraded = existing.CreateUpgrade();   // 이전 체력과 무관하게 풀 체력
        upgraded.InheritTimer(existing);
        _world.Lawn.Place(row, col, upgraded);
        _world.Fx.PlantUpgraded(row, col);
    }

    /// <summary>삽: 커서 칸의 식물을 치운다. (환불 없음)</summary>
    private void TryDig()
    {
        int row = _world.Cursor.Row, col = _world.Cursor.Col;
        if (_world.Lawn.IsEmpty(row, col))
        {
            _world.Fx.Warn(col, row, "치울 식물이 없어요");
            return;
        }

        _world.Lawn.Remove(row, col);
        _world.Fx.PlantRemoved(row, col);
    }

    private void Reject(string message)
    {
        _world.Fx.Warn(_world.Cursor.Col, _world.Cursor.Row, message);
        _world.Sun.Warn();
    }
}
