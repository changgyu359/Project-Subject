namespace PvZ;

internal sealed record StageConfig(
    string Name, int Total, int FinalWave,
    float FirstDelay, float StartInterval, float EndInterval,
    float Speed, float ConeRatio, float BucketRatio, float SunInterval);

/// <summary>★ 스테이지 난이도 표</summary>
internal static class Stages
{
    public static readonly StageConfig[] All =
    {
        new("평화로운 앞마당", Total: 6,  FinalWave: 0, FirstDelay: 25f, StartInterval: 18f, EndInterval: 13f, Speed: 0.20f, ConeRatio: 0f,   BucketRatio: 0f,    SunInterval: 9f),
        new("어스름 저녁",     Total: 22, FinalWave: 5, FirstDelay: 20f, StartInterval: 11f, EndInterval: 6.5f,  Speed: 0.20f, ConeRatio: 0.30f, BucketRatio: 0f,    SunInterval: 11f),
        new("한밤의 습격",     Total: 40, FinalWave: 10, FirstDelay: 15f, StartInterval: 8f, EndInterval: 4.5f,  Speed: 0.20f, ConeRatio: 0.30f, BucketRatio: 0.15f, SunInterval: 13f),
    };

    public static int Count => All.Length;
}
