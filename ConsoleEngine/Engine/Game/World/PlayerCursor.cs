namespace PvZ;

internal sealed class PlayerCursor
{
    public int Row { get; private set; } = 2;
    public int Col { get; private set; } = 1;

    public void Reset()
    {
        Row = 2;
        Col = 1;
    }

    public void MoveLeft() => Col = Math.Max(0, Col - 1);
    public void MoveRight() => Col = Math.Min(GridMetrics.Cols - 1, Col + 1);
    public void MoveUp() => Row = Math.Max(0, Row - 1);
    public void MoveDown() => Row = Math.Min(GridMetrics.Rows - 1, Row + 1);
}
