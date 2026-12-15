namespace PvZ;

/// <summary>이번 판(run)에서 해금된 식물. 스테이지를 클리어하면 그 스테이지의 보상 식물이 해금된다.</summary>
internal sealed class UnlockProgress
{
    /// <summary>처음부터 쓸 수 있는 식물.</summary>
    public static readonly PlantKind[] StartingPlants = { PlantKind.Peashooter, PlantKind.Sunflower };

    private readonly HashSet<PlantKind> _unlocked = new();

    public UnlockProgress() => ResetForStage(0);

    public bool IsUnlocked(PlantKind kind) => _unlocked.Contains(kind);

    /// <summary>새 판을 stageIndex 에서 시작할 때: 기본 식물 + 그 이전 스테이지들의 보상을 모두 받은 상태로 만든다.</summary>
    public void ResetForStage(int stageIndex)
    {
        _unlocked.Clear();
        foreach (PlantKind kind in StartingPlants) _unlocked.Add(kind);
        for (int i = 0; i < stageIndex; i++)
            if (Stages.All[i].Reward is { } reward) _unlocked.Add(reward);
    }

    /// <summary>스테이지 보상을 해금한다.</summary>
    /// <returns>이번에 새로 얻은 식물 (보상이 없거나 이미 가지고 있으면 null)</returns>
    public PlantKind? Unlock(StageConfig stage)
    {
        if (stage.Reward is { } reward && _unlocked.Add(reward)) return reward;
        return null;
    }
}
