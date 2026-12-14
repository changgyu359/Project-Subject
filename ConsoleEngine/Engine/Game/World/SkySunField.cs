namespace PvZ;

/// <summary>하늘에서 떨어지는 태양의 생성·낙하·수집(커서를 올리면 수집).</summary>
internal sealed class SkySunField
{
    private readonly List<SkySun> _suns = new();
    private readonly Random _rng;
    private readonly SunBank _bank;
    private readonly PlayerCursor _cursor;
    private readonly Effects _fx;
    private float _timer;

    public SkySunField(Random rng, SunBank bank, PlayerCursor cursor, Effects fx)
    {
        _rng = rng;
        _bank = bank;
        _cursor = cursor;
        _fx = fx;
    }

    public IReadOnlyList<SkySun> Items => _suns;

    public void Reset()
    {
        _suns.Clear();
        _timer = Balance.SkySunFirst;
    }

    public void Update(float dt, float spawnInterval)
    {
        _timer -= dt;
        if (_timer <= 0f)
        {
            _timer += spawnInterval * (0.8f + 0.4f * (float)_rng.NextDouble());
            TrySpawn();
        }

        for (int i = _suns.Count - 1; i >= 0; i--)
        {
            SkySun s = _suns[i];
            if (!s.Update(dt)) { _suns.RemoveAt(i); continue; }

            if (s.Landed && s.Row == _cursor.Row && s.Col == _cursor.Col)
            {
                _bank.Add(Balance.SkySunAmount);
                _fx.SkySunCollected(s);
                _suns.RemoveAt(i);
            }
        }
    }

    private void TrySpawn()
    {
        for (int tries = 0; tries < 10; tries++)
        {
            int row = _rng.Next(GridMetrics.Rows);
            int col = _rng.Next(GridMetrics.Cols);
            if (_suns.Exists(s => s.Row == row && s.Col == col)) continue;
            _suns.Add(new SkySun(row, col));
            break;
        }
    }
}
