namespace PvZ;

/// <summary>마당 위의 살아 있는 좀비들과 처치 수.</summary>
internal sealed class ZombieHorde
{
    private readonly List<Zombie> _zombies = new();
    private readonly Effects _fx;

    public ZombieHorde(Effects fx) => _fx = fx;

    public IReadOnlyList<Zombie> Items => _zombies;
    public int Count => _zombies.Count;
    public int Killed { get; private set; }

    public void Clear()
    {
        _zombies.Clear();
        Killed = 0;
    }

    public void Add(Zombie z) => _zombies.Add(z);

    public void Kill(Zombie z)
    {
        _zombies.Remove(z);
        Killed++;
        _fx.ZombieKilled(z);
    }

    /// <summary>(row, col) 식물 앞쪽, 화면 안에 같은 줄 좀비가 있는가?</summary>
    public bool HasTargetFor(int row, int col)
    {
        foreach (Zombie z in _zombies)
            if (z.Row == row && z.X >= col && z.X < GridMetrics.Cols) return true;
        return false;
    }

    /// <summary>완두콩에 맞는 좀비 중 가장 앞(왼쪽)에 있는 좀비.</summary>
    public Zombie? FirstHitBy(Pea pea)
    {
        Zombie? hit = null;
        foreach (Zombie z in _zombies)
            if (pea.Hits(z) && (hit == null || z.X < hit.X))
                hit = z;
        return hit;
    }

    /// <summary>중심 칸 기준 3x3 범위의 좀비를 모두 처치.</summary>
    public void KillInArea(int row, int col)
    {
        for (int i = _zombies.Count - 1; i >= 0; i--)
        {
            Zombie z = _zombies[i];
            int zc = (int)MathF.Floor(z.X + 0.5f);
            if (Math.Abs(z.Row - row) <= 1 && Math.Abs(zc - col) <= 1)
                Kill(z);
        }
    }

    /// <returns>어느 좀비든 집에 도달하면 즉시 true (남은 좀비 갱신은 중단)</returns>
    public bool UpdateAll(GameWorld world, float dt)
    {
        foreach (Zombie z in _zombies)
            if (z.Update(world, dt)) return true;
        return false;
    }
}
