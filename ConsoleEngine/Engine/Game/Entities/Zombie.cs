using ConsoleEngine;

namespace PvZ;

/// <summary>콘/양동이처럼 벗겨지는 방어구의 겉모습.</summary>
internal readonly record struct ZombieArmor(string Head, Rgb Color);

internal abstract class Zombie
{
    protected Zombie(int row, float maxHp, float speed, float phase)
    {
        Row = row;
        X = GridMetrics.Cols + Balance.ZombieSpawnOffset;
        Hp = maxHp;
        MaxHp = maxHp;
        Speed = speed;
        Phase = phase;
    }

    public int Row { get; }
    public float X { get; private set; }        // 칸 단위, 왼쪽 끝. 0 = 마당 왼쪽 끝
    public float Hp { get; private set; }
    public float MaxHp { get; }
    public float Speed { get; }
    public float Hurt { get; private set; }
    public float Phase { get; private set; }    // 걷기 애니메이션용
    public bool Eating { get; private set; }

    public virtual ZombieArmor? Armor => null;
    public bool HasArmor => Armor is not null && Hp > Balance.ArmorBreakHp;
    public bool IsDead => Hp <= 0f;

    public void TakeHit(float damage)
    {
        Hp -= damage;
        Hurt = Balance.ZombieHitFlash;
    }

    /// <returns>집(왼쪽 끝)에 도달했으면 true</returns>
    public bool Update(GameWorld world, float dt)
    {
        if (Hurt > 0f) Hurt -= dt;
        Phase += dt;

        int col = (int)MathF.Floor(X + Balance.ZombieBiteOffset);
        Plant? target = (col >= 0 && col < GridMetrics.Cols) ? world.Lawn[Row, col] : null;

        if (target != null)
        {
            Eating = true;
            target.TakeBite(Balance.ZombieDps * dt);
            if (target.IsDead)
            {
                world.Lawn.Remove(Row, col);
                world.Fx.PlantEaten(Row, col);
            }
        }
        else
        {
            Eating = false;
            X -= Speed * dt;
        }

        return X <= Balance.ZombieHomeX;
    }
}

internal sealed class NormalZombie : Zombie
{
    public NormalZombie(int row, float speed, float phase) : base(row, 270f, speed, phase) { }
}

internal sealed class ConeZombie : Zombie
{
    private static readonly ZombieArmor Cone = new(" /oo\\ ", new Rgb(245, 150, 60));
    public ConeZombie(int row, float speed, float phase) : base(row, 640f, speed, phase) { }
    public override ZombieArmor? Armor => Cone;
}

internal sealed class BucketZombie : Zombie
{
    private static readonly ZombieArmor Bucket = new(" [oo] ", new Rgb(170, 185, 205));
    public BucketZombie(int row, float speed, float phase) : base(row, 1370f, speed, phase) { }
    public override ZombieArmor? Armor => Bucket;
}

internal static class ZombieFactory
{
    /// <remarks>난수 호출 순서(속도 → 위상)는 리팩토링 이전과 같아야 한다.</remarks>
    public static Zombie Create(ZombieKind kind, int row, float baseSpeed, Random rng)
    {
        float speed = baseSpeed * (0.9f + 0.2f * (float)rng.NextDouble());
        float phase = (float)rng.NextDouble();
        return kind switch
        {
            ZombieKind.Cone => new ConeZombie(row, speed, phase),
            ZombieKind.Bucket => new BucketZombie(row, speed, phase),
            _ => new NormalZombie(row, speed, phase),
        };
    }
}
