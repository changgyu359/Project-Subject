namespace PvZ;

/// <summary>체리폭탄 폭발의 시각 효과(3x3).</summary>
internal sealed class Blast
{
    public Blast(int row, int col)
    {
        Row = row;
        Col = col;
        Life = Balance.BlastDuration;
    }

    public int Row { get; }
    public int Col { get; }
    public float Life { get; private set; }

    public bool IsExpired => Life <= 0f;
    public float Remaining => Math.Clamp(Life / Balance.BlastDuration, 0f, 1f);

    public void Update(float dt) => Life -= dt;
}
