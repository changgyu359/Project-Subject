namespace PvZ;

/// <summary>마당에 심어진 식물의 공통 기반. 각 식물은 Act 에서 자기 행동을 구현한다.</summary>
internal abstract class Plant
{
    protected float Timer;

    protected Plant(float hp, float initialTimer)
    {
        Hp = hp;
        MaxHp = hp;
        Timer = initialTimer;
    }

    public float Hp { get; private set; }
    public float MaxHp { get; }
    public float Hurt { get; private set; }     // 피격 깜빡임 남은 시간
    public float HpRatio => Hp / MaxHp;
    public bool IsDead => Hp <= 0f;

    public abstract Seg[] Sprite { get; }

    public void TakeBite(float damage)
    {
        Hp -= damage;
        Hurt = Balance.PlantHurtFlash;
    }

    public void Update(GameWorld world, int row, int col, float dt)
    {
        if (Hurt > 0f) Hurt -= dt;
        Act(world, row, col, dt);
    }

    protected abstract void Act(GameWorld world, int row, int col, float dt);
}

internal sealed class Peashooter : Plant
{
    public Peashooter(float hp) : base(hp, Balance.PeashooterInitialTimer) { }

    public override Seg[] Sprite => PlantArt.Peashooter;

    protected override void Act(GameWorld world, int row, int col, float dt)
    {
        Timer = MathF.Max(0f, Timer - dt);
        if (Timer > 0f) return;
        if (!world.Horde.HasTargetFor(row, col)) return;

        world.Peas.Fire(row, col);
        Timer = Balance.PeaInterval;
    }
}

internal sealed class Sunflower : Plant
{
    public Sunflower(float hp) : base(hp, Balance.SunflowerFirst) { }

    public override Seg[] Sprite => PlantArt.Sunflower;

    protected override void Act(GameWorld world, int row, int col, float dt)
    {
        Timer -= dt;
        if (Timer > 0f) return;

        Timer += Balance.SunflowerInterval;
        world.Sun.Add(Balance.SunflowerAmount);
        world.Fx.SunflowerSun(row, col, Balance.SunflowerAmount);
    }
}

internal sealed class Wallnut : Plant
{
    public Wallnut(float hp) : base(hp, 0f) { }

    // 체력 구간마다 모양이 바뀜: 66% 초과 / 33% 초과 / 그 이하
    public override Seg[] Sprite =>
        HpRatio > 0.66f ? PlantArt.WalnutFull :
        HpRatio > 0.33f ? PlantArt.WalnutCracked :
                          PlantArt.WalnutBroken;

    protected override void Act(GameWorld world, int row, int col, float dt) { }
}
