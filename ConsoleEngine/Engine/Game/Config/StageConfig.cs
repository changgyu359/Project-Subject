namespace PvZ;

internal sealed record StageConfig(
    string Name, int Total, int FinalWave,
    float FirstDelay, float StartInterval, float EndInterval,
    float Speed, float ConeRatio, float BucketRatio, float SunInterval,
    PlantKind? Reward = null);   // 이 스테이지를 클리어했을 때 얻는 식물

/// <summary>★ 스테이지 난이도 표</summary>
internal static class Stages
{
    public static readonly StageConfig[] All =
    {
        new("평화로운 앞마당", Total: 6,  FinalWave: 0, FirstDelay: 25f, StartInterval: 18f, EndInterval: 13f, Speed: 0.20f, ConeRatio: 0f,   BucketRatio: 0f,    SunInterval: 9f,  Reward: PlantKind.Wallnut),
        new("어스름 저녁",     Total: 14, FinalWave: 3, FirstDelay: 20f, StartInterval: 14f, EndInterval: 9f,  Speed: 0.20f, ConeRatio: 0.30f, BucketRatio: 0f,    SunInterval: 11f, Reward: PlantKind.CherryBomb),
        new("한밤의 습격",     Total: 26, FinalWave: 6, FirstDelay: 15f, StartInterval: 10f, EndInterval: 6f,  Speed: 0.20f, ConeRatio: 0.30f, BucketRatio: 0.15f, SunInterval: 13f),
    };

    public static int Count => All.Length;
}
