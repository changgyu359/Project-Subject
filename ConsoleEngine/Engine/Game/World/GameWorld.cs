using ConsoleEngine;

namespace PvZ;

/// <summary>
/// 한 판의 게임 상태를 모두 소유하고, 프레임마다 각 구성요소를 정해진 순서로 갱신한다.
/// (입력/렌더링은 모른다 → PlayerController / View 가 담당)
/// </summary>
internal sealed class GameWorld
{
    private readonly SpawnSchedule _schedule = new();
    private bool _finalAnnounced;

    // 식물 이어받기: 스테이지를 시작할 때의 배치 / 마지막으로 클리어했을 때의 배치
    private List<PlantSlot> _startLayout = new();
    private List<PlantSlot> _clearedLayout = new();

    public GameWorld(Juice juice, BoardLayout layout)
    {
        Juice = juice;
        Rng = new Random(1234);   // 스테이지가 바뀌어도 이어서 쓰는 하나의 난수원 (리팩토링 전과 동일)

        Fx = new Effects(juice, layout);
        Lawn = new Lawn();
        Cursor = new PlayerCursor();
        Sun = new SunBank();
        Horde = new ZombieHorde(Fx);
        Peas = new PeaField();
        SkySuns = new SkySunField(Rng, Sun, Cursor, Fx);
    }

    // 구성요소
    public Juice Juice { get; }
    public Random Rng { get; }
    public Effects Fx { get; }
    public Lawn Lawn { get; }
    public PlayerCursor Cursor { get; }
    public SunBank Sun { get; }
    public ZombieHorde Horde { get; }
    public PeaField Peas { get; }
    public SkySunField SkySuns { get; }
    public List<Blast> Blasts { get; } = new();
    public Banner Banner { get; } = new();

    // 진행 상태
    public GameState State { get; private set; }
    public int StageIndex { get; private set; }
    public StageConfig Stage { get; private set; } = Stages.All[0];
    public float Time { get; private set; }
    public float EndTimer { get; set; }

    public bool IsLastStage => StageIndex == Stages.Count - 1;

    /// <summary>새 판(타이틀/최종 승리 후): 빈 마당에서 시작.</summary>
    public void StartRun(int index)
    {
        _startLayout = new List<PlantSlot>();
        _clearedLayout = new List<PlantSlot>();
        StartStage(index);
    }

    /// <summary>다음 스테이지: 방금 클리어한 마당의 식물을 풀 체력으로 이어받는다.</summary>
    public void StartNextStage()
    {
        _startLayout = _clearedLayout;
        StartStage(StageIndex + 1);
    }

    /// <summary>재도전: 이 스테이지를 시작했을 때의 배치로 되돌아간다.</summary>
    public void RetryStage() => StartStage(StageIndex);

    private void StartStage(int index)
    {
        StageIndex = index;
        Stage = Stages.All[index];
        Sun.Reset();
        Lawn.Clear();
        Lawn.Restore(_startLayout);
        Horde.Clear();
        Peas.Clear();
        Blasts.Clear();
        SkySuns.Reset();
        Cursor.Reset();
        Time = 0f;
        EndTimer = 0f;
        _finalAnnounced = false;
        Banner.Show($"스테이지 {index + 1}  -  {Stage.Name}", Rgb.Yellow, Balance.StageBannerTime);
        State = GameState.Playing;
        Juice.Reset();
        _schedule.Build(Stage, index);
    }

    /// <summary>EngineHost 의 UpdateWorld 단계에서 호출. (일시정지/히트스톱 중에는 호출되지 않음)</summary>
    public void Update(float dt)
    {
        if (State != GameState.Playing) return;

        Time += dt;
        Banner.Tick(dt);

        SkySuns.Update(dt, Stage.SunInterval);
        SpawnDueZombies();
        UpdatePlants(dt);
        Peas.Update(this, dt);
        UpdateZombies(dt);
        UpdateBlasts(dt);
        CheckStageComplete();
    }

    /// <summary>(row, col) 중심 3x3 폭발.</summary>
    public void Explode(int row, int col)
    {
        Horde.KillInArea(row, col);
        Blasts.Add(new Blast(row, col));
        Fx.Explosion(row, col);
    }

    private void SpawnDueZombies()
    {
        while (_schedule.TryTakeDue(Time, out SpawnEntry entry))
        {
            Horde.Add(ZombieFactory.Create(entry.Kind, entry.Row, Stage.Speed, Rng));

            if (entry.Final && !_finalAnnounced)
            {
                _finalAnnounced = true;
                Banner.Show("마지막 습격이 몰려옵니다!", Rgb.Red, Balance.FinalWaveBannerTime);
                Fx.FinalWaveWarning();
            }
        }
    }

    private void UpdatePlants(float dt)
    {
        foreach (var (row, col, plant) in Lawn.Plants())
            plant.Update(this, row, col, dt);
    }

    private void UpdateZombies(float dt)
    {
        // 규칙: 좀비가 한 마리라도 마당을 가로지르면 게임 오버
        if (!Horde.UpdateAll(this, dt)) return;

        State = GameState.GameOver;
        EndTimer = 0f;
        Fx.GameOver();
    }

    private void UpdateBlasts(float dt)
    {
        for (int i = Blasts.Count - 1; i >= 0; i--)
        {
            Blasts[i].Update(dt);
            if (Blasts[i].IsExpired) Blasts.RemoveAt(i);
        }
    }

    private void CheckStageComplete()
    {
        if (State != GameState.Playing) return;
        if (!_schedule.IsExhausted || Horde.Count != 0) return;

        State = IsLastStage ? GameState.Victory : GameState.StageClear;
        EndTimer = 0f;
        _clearedLayout = Lawn.Capture();
        Fx.StageCleared();
    }
}
