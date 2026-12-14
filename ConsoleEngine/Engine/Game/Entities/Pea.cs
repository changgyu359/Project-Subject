namespace PvZ;

internal sealed class Pea
{
    public Pea(int row, float x)
    {
        Row = row;
        X = x;
    }

    public int Row { get; }
    public float X { get; private set; }

    public bool IsOutOfBounds => X > GridMetrics.Cols + Balance.PeaDespawnOffset;

    public void Advance(float dt) => X += Balance.PeaSpeed * dt;

    public bool Hits(Zombie z) =>
        z.Row == Row &&
        X >= z.X + Balance.PeaHitMinOffset &&
        X <= z.X + Balance.PeaHitMaxOffset;
}
