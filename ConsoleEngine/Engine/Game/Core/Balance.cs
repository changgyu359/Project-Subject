namespace PvZ;

/// <summary>게임 규칙/밸런스 수치 모음. (리팩토링 전 PvzScene 의 상수와 값이 동일)</summary>
internal static class Balance
{
    // 태양
    public const int StartSun = 50;
    public const int SunflowerAmount = 25;
    public const float SunflowerFirst = 5f;
    public const float SunflowerInterval = 15f;
    public const int SkySunAmount = 25;
    public const float SkySunFirst = 5f;          // 첫 하늘 태양이 떨어지기까지
    public const float SkySunFallSpeed = 2.2f;    // 칸/초
    public const float SkySunLife = 8f;           // 착지 후 사라지기까지
    public const float SkySunStartY = -1.5f;

    // 강화 식물 (같은 식물을 한 번 더 심으면 강화)
    public const int RepeaterShots = 2;               // 리피터: 한 번에 발사하는 완두콩 수
    public const float RepeaterShotSpacing = 0.3f;    // 두 번째 콩이 첫 콩 뒤로 떨어진 거리(칸)
    public const int TwinSunflowerAmount = 50;        // 트윈해바라기가 한 번에 만드는 태양
    public const float TallnutHpMultiplier = 2f;      // 키다리 호두 체력 배수

    // 완두콩
    public const float PeaInterval = 1.5f;
    public const float PeaDamage = 20f;
    public const float PeaSpeed = 5f;             // 칸/초
    public const float PeashooterInitialTimer = 0.8f;
    public const float PeaMuzzleOffset = 0.75f;
    public const float PeaHitMinOffset = 0.3f;
    public const float PeaHitMaxOffset = 1.1f;
    public const float PeaDespawnOffset = 0.6f;

    // 좀비
    public const float ZombieDps = 100f;
    public const float ArmorBreakHp = 270f;       // 이 체력 이하가 되면 콘/양동이가 벗겨짐
    public const float ZombieSpawnOffset = 0.4f;
    public const float ZombieBiteOffset = 0.35f;
    public const float ZombieHomeX = -0.35f;      // 이 위치 이하로 오면 게임 오버
    public const float ZombieHitFlash = 0.08f;
    public const float PlantHurtFlash = 0.1f;

    // 연출/흐름
    public const float BlastDuration = 0.45f;
    public const float StageBannerTime = 2.5f;
    public const float FinalWaveBannerTime = 3f;
    public const float EndScreenInputDelay = 0.8f;
    public const float SunWarnTime = 0.4f;
}
