namespace PvZ;

/// <summary>마당의 한 칸에 있던 식물 기록 (스테이지 사이에 배치를 넘길 때 사용).</summary>
internal readonly record struct PlantSlot(int Row, int Col, PlantKind Kind);

/// <summary>9x5 마당. 어느 칸에 어떤 식물이 있는지만 책임진다.</summary>
internal sealed class Lawn
{
    private readonly Plant?[,] _grid = new Plant?[GridMetrics.Rows, GridMetrics.Cols];

    public Plant? this[int row, int col] => _grid[row, col];

    public bool IsEmpty(int row, int col) => _grid[row, col] == null;
    public void Place(int row, int col, Plant plant) => _grid[row, col] = plant;
    public void Remove(int row, int col) => _grid[row, col] = null;
    public void Clear() => Array.Clear(_grid);

    /// <summary>현재 배치를 종류/위치만 기록한다. (체력·타이머는 이어지지 않음)</summary>
    public List<PlantSlot> Capture()
    {
        var slots = new List<PlantSlot>();
        foreach (var (row, col, plant) in Plants())
            slots.Add(new PlantSlot(row, col, plant.Kind));
        return slots;
    }

    /// <summary>기록된 배치를 풀 체력의 새 식물로 다시 심는다.</summary>
    public void Restore(IEnumerable<PlantSlot> slots)
    {
        foreach (PlantSlot slot in slots)
        {
            Plant? plant = PlantCatalog.Get(slot.Kind).Create();
            if (plant == null) continue;
            plant.OnCarriedOver();
            _grid[slot.Row, slot.Col] = plant;
        }
    }

    /// <summary>행 우선(위→아래, 왼→오른쪽) 순서로 식물을 순회한다.</summary>
    public IEnumerable<(int Row, int Col, Plant Plant)> Plants()
    {
        for (int r = 0; r < GridMetrics.Rows; r++)
            for (int c = 0; c < GridMetrics.Cols; c++)
                if (_grid[r, c] is { } p)
                    yield return (r, c, p);
    }
}
