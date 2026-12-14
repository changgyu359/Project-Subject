namespace PvZ;

/// <summary>한 스테이지의 좀비 등장 일정표. 스테이지 번호로 시드를 고정해 항상 같은 일정을 만든다.</summary>
internal sealed class SpawnSchedule
{
    private readonly List<SpawnEntry> _entries = new();
    private readonly List<int> _bag = new();
    private Random _rng = new(0);
    private StageConfig _cfg = Stages.All[0];
    private int _next;

    public bool IsExhausted => _next >= _entries.Count;

    public void Build(StageConfig cfg, int stageIndex)
    {
        _cfg = cfg;
        _rng = new Random(1000 + stageIndex * 17);
        _bag.Clear();
        _entries.Clear();
        _next = 0;

        int normalCount = cfg.Total - cfg.FinalWave;
        float t = cfg.FirstDelay;
        for (int i = 0; i < normalCount; i++)
        {
            // 인자 평가 순서(종류 → 줄)가 난수 소비 순서를 결정하므로 바꾸지 말 것
            _entries.Add(new SpawnEntry(t, i == 0 ? ZombieKind.Normal : RollKind(), NextRow(), false));
            float k = normalCount > 1 ? i / (float)(normalCount - 1) : 1f;
            float interval = cfg.StartInterval + (cfg.EndInterval - cfg.StartInterval) * k;
            t += interval * (0.8f + 0.4f * (float)_rng.NextDouble());
        }

        if (cfg.FinalWave > 0)
        {
            t += 12f;
            for (int j = 0; j < cfg.FinalWave; j++)
                _entries.Add(new SpawnEntry(t + j * 0.5f, RollKind(), NextRow(), true));
        }
    }

    /// <summary>등장 시각이 된 다음 좀비가 있으면 꺼낸다.</summary>
    public bool TryTakeDue(float time, out SpawnEntry entry)
    {
        if (_next < _entries.Count && _entries[_next].Time <= time)
        {
            entry = _entries[_next++];
            return true;
        }
        entry = default;
        return false;
    }

    // 줄을 한 번씩 섞어서 돌려 쓰는 "가방" 방식으로, 같은 줄이 연달아 나오는 것을 줄인다.
    private int NextRow()
    {
        if (_bag.Count == 0)
        {
            for (int r = 0; r < GridMetrics.Rows; r++) _bag.Add(r);
            for (int i = _bag.Count - 1; i > 0; i--)
            {
                int j = _rng.Next(i + 1);
                (_bag[i], _bag[j]) = (_bag[j], _bag[i]);
            }
        }
        int row = _bag[^1];
        _bag.RemoveAt(_bag.Count - 1);
        return row;
    }

    private ZombieKind RollKind()
    {
        double v = _rng.NextDouble();
        if (v < _cfg.BucketRatio) return ZombieKind.Bucket;
        if (v < _cfg.BucketRatio + _cfg.ConeRatio) return ZombieKind.Cone;
        return ZombieKind.Normal;
    }
}
