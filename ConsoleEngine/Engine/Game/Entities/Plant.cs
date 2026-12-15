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

    /// <summary>식물의 "계열". 강화형(리피터 등)도 원래 식물과 같은 값을 갖는다.</summary>
    public abstract PlantKind Kind { get; }

    public float Hp { get; private set; }
    public float MaxHp { get; }
    public float Hurt { get; private set; }     // 피격 깜빡임 남은 시간
    public float HpRatio => Hp / MaxHp;
    public bool IsDead => Hp <= 0f;

    public abstract Seg[] Sprite { get; }

    /// <summary>같은 식물을 한 번 더 심어 강화할 수 있는가? (이미 강화된 식물은 false)</summary>
    public virtual bool CanUpgrade => false;

    /// <summary>강화형 식물을 새로 만든다. 이전 체력과 무관하게 풀 체력으로 만들어진다.</summary>
    public virtual Plant CreateUpgrade() =>
        throw new InvalidOperationException($"{GetType().Name} 은(는) 강화할 수 없습니다.");

    /// <summary>강화 시 발사/생산 주기가 끊기지 않도록 이전 식물의 타이머를 이어받는다.</summary>
    public void InheritTimer(Plant other) => Timer = other.Timer;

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

internal class Peashooter : Plant
{
    public Peashooter(float hp) : base(hp, Balance.PeashooterInitialTimer) { }

    public override PlantKind Kind => PlantKind.Peashooter;
    public override Seg[] Sprite => PlantArt.Peashooter;
    public override bool CanUpgrade => true;
    public override Plant CreateUpgrade() => new Repeater(MaxHp);

    protected virtual int ShotCount => 1;

    protected override void Act(GameWorld world, int row, int col, float dt)
    {
        Timer = MathF.Max(0f, Timer - dt);
        if (Timer > 0f) return;
        if (!world.Horde.HasTargetFor(row, col)) return;

        world.Peas.Fire(row, col, ShotCount);
        Timer = Balance.PeaInterval;
    }
}

/// <summary>완두콩 슈터 강화형: 완두콩을 2개 발사한다.</summary>
internal sealed class Repeater : Peashooter
{
    public Repeater(float hp) : base(hp) { }

    public override Seg[] Sprite => PlantArt.Repeater;
    public override bool CanUpgrade => false;
    protected override int ShotCount => Balance.RepeaterShots;
}

internal class Sunflower : Plant
{
    public Sunflower(float hp) : base(hp, Balance.SunflowerFirst) { }

    public override PlantKind Kind => PlantKind.Sunflower;
    public override Seg[] Sprite => PlantArt.Sunflower;
    public override bool CanUpgrade => true;
    public override Plant CreateUpgrade() => new TwinSunflower(MaxHp);

    protected virtual int Amount => Balance.SunflowerAmount;

    protected override void Act(GameWorld world, int row, int col, float dt)
    {
        Timer -= dt;
        if (Timer > 0f) return;

        Timer += Balance.SunflowerInterval;
        world.Sun.Add(Amount);
        world.Fx.SunflowerSun(row, col, Amount);
    }
}

/// <summary>해바라기 강화형: 한 번에 태양 50을 만든다.</summary>
internal sealed class TwinSunflower : Sunflower
{
    public TwinSunflower(float hp) : base(hp) { }

    public override Seg[] Sprite => PlantArt.TwinSunflower;
    public override bool CanUpgrade => false;
    protected override int Amount => Balance.TwinSunflowerAmount;
}

internal class Wallnut : Plant
{
    public Wallnut(float hp) : base(hp, 0f) { }

    public override PlantKind Kind => PlantKind.Wallnut;
    public override bool CanUpgrade => true;
    public override Plant CreateUpgrade() => new Tallnut(MaxHp * Balance.TallnutHpMultiplier);

    protected virtual Seg[] FullArt => PlantArt.WalnutFull;
    protected virtual Seg[] CrackedArt => PlantArt.WalnutCracked;
    protected virtual Seg[] BrokenArt => PlantArt.WalnutBroken;

    // 체력 구간마다 모양이 바뀜: 66% 초과 / 33% 초과 / 그 이하
    public override Seg[] Sprite =>
        HpRatio > 0.66f ? FullArt :
        HpRatio > 0.33f ? CrackedArt :
                          BrokenArt;

    protected override void Act(GameWorld world, int row, int col, float dt) { }
}

/// <summary>호두 강화형: 체력이 2배.</summary>
internal sealed class Tallnut : Wallnut
{
    public Tallnut(float hp) : base(hp) { }

    public override bool CanUpgrade => false;
    protected override Seg[] FullArt => PlantArt.TallnutFull;
    protected override Seg[] CrackedArt => PlantArt.TallnutCracked;
    protected override Seg[] BrokenArt => PlantArt.TallnutBroken;
}
