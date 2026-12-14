namespace PvZ;

/// <summary>하늘에서 떨어져 칸에 내려앉는 태양.</summary>
internal sealed class SkySun
{
    public SkySun(int row, int col)
    {
        Row = row;
        Col = col;
        Y = Balance.SkySunStartY;
        Life = Balance.SkySunLife;
    }

    public int Row { get; }
    public int Col { get; }
    public float Y { get; private set; }        // 칸 단위 세로 위치
    public float Life { get; private set; }     // 착지 후 남은 시간
    public bool Landed { get; private set; }

    /// <returns>아직 살아 있으면 true, 시간이 다 되어 사라져야 하면 false</returns>
    public bool Update(float dt)
    {
        if (!Landed)
        {
            Y += Balance.SkySunFallSpeed * dt;
            if (Y >= Row) { Y = Row; Landed = true; }
            return true;
        }

        Life -= dt;
        return Life > 0f;
    }
}
