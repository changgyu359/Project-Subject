namespace PvZ;

/// <summary>플레이어가 가진 태양과 "부족!" 경고 표시 시간.</summary>
internal sealed class SunBank
{
    public int Amount { get; private set; }
    public float WarnTimer { get; private set; }
    public bool IsWarning => WarnTimer > 0f;

    public void Reset()
    {
        Amount = Balance.StartSun;
        WarnTimer = 0f;
    }

    public bool CanAfford(int cost) => Amount >= cost;
    public void Add(int amount) => Amount += amount;
    public void Spend(int cost) => Amount -= cost;
    public void Warn() => WarnTimer = Balance.SunWarnTime;

    public void Tick(float dt)
    {
        if (WarnTimer > 0f) WarnTimer = MathF.Max(0f, WarnTimer - dt);
    }
}
