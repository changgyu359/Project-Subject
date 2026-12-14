namespace PvZ;

/// <summary>9x5 마당. 어느 칸에 어떤 식물이 있는지만 책임진다.</summary>
internal sealed class Lawn
{
    private readonly Plant?[,] _grid = new Plant?[GridMetrics.Rows, GridMetrics.Cols];

    public Plant? this[int row, int col] => _grid[row, col];

    public bool IsEmpty(int row, int col) => _grid[row, col] == null;
    public void Place(int row, int col, Plant plant) => _grid[row, col] = plant;
    public void Remove(int row, int col) => _grid[row, col] = null;
    public void Clear() => Array.Clear(_grid);

    /// <summary>행 우선(위→아래, 왼→오른쪽) 순서로 식물을 순회한다.</summary>
    public IEnumerable<(int Row, int Col, Plant Plant)> Plants()
    {
        for (int r = 0; r < GridMetrics.Rows; r++)
            for (int c = 0; c < GridMetrics.Cols; c++)
                if (_grid[r, c] is { } p)
                    yield return (r, c, p);
    }
}
