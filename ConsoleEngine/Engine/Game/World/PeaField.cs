namespace PvZ;

/// <summary>날아가는 완두콩들.</summary>
internal sealed class PeaField
{
    private readonly List<Pea> _peas = new();

    public IReadOnlyList<Pea> Items => _peas;

    public void Clear() => _peas.Clear();

    /// <param name="shots">한 번에 발사하는 콩 수. 2발 이상이면 뒤로 간격을 두고 줄지어 날아간다.</param>
    public void Fire(int row, int col, int shots = 1)
    {
        for (int i = 0; i < shots; i++)
            _peas.Add(new Pea(row, col + Balance.PeaMuzzleOffset - i * Balance.RepeaterShotSpacing));
    }

    public void Update(GameWorld world, float dt)
    {
        for (int i = _peas.Count - 1; i >= 0; i--)
        {
            Pea p = _peas[i];
            p.Advance(dt);
            if (p.IsOutOfBounds) { _peas.RemoveAt(i); continue; }

            Zombie? hit = world.Horde.FirstHitBy(p);
            if (hit == null) continue;

            hit.TakeHit(Balance.PeaDamage);
            _peas.RemoveAt(i);
            world.Fx.PeaHit(p);
            if (hit.IsDead) world.Horde.Kill(hit);
        }
    }
}
