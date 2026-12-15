namespace PvZ;

/// <summary>식물 한 종류의 "카드" 정보와 심는 방법.</summary>
internal abstract class PlantDef
{
    protected PlantDef(PlantKind kind, string name, int cost, float hp)
    {
        Kind = kind;
        Name = name;
        Cost = cost;
        Hp = hp;
    }

    public PlantKind Kind { get; }
    public string Name { get; }
    public int Cost { get; }
    public float Hp { get; }

    /// <summary>심기 전 커서 위에 보여 줄 미리보기 그림.</summary>
    public abstract Seg[] Preview { get; }

    /// <summary>이 식물의 새 인스턴스(풀 체력). 일회성 식물(체리폭탄)은 null.</summary>
    public abstract Plant? Create();

    /// <summary>비용 지불이 끝난 뒤 실제로 (row, col) 에 식물을 적용한다.</summary>
    public abstract void PlaceAt(GameWorld world, int row, int col);
}

/// <summary>칸에 남아서 계속 동작하는 식물.</summary>
internal abstract class StandingPlantDef : PlantDef
{
    protected StandingPlantDef(PlantKind kind, string name, int cost, float hp) : base(kind, name, cost, hp) { }

    public override void PlaceAt(GameWorld world, int row, int col)
    {
        world.Lawn.Place(row, col, Create()!);
        world.Fx.PlantPlaced(row, col);
    }
}

internal sealed class PeashooterDef : StandingPlantDef
{
    public PeashooterDef() : base(PlantKind.Peashooter, "완두콩 슈터", 100, 300f) { }
    public override Seg[] Preview => PlantArt.Peashooter;
    public override Plant? Create() => new Peashooter(Hp);
}

internal sealed class SunflowerDef : StandingPlantDef
{
    public SunflowerDef() : base(PlantKind.Sunflower, "해바라기", 50, 300f) { }
    public override Seg[] Preview => PlantArt.Sunflower;
    public override Plant? Create() => new Sunflower(Hp);
}

internal sealed class WallnutDef : StandingPlantDef
{
    public WallnutDef() : base(PlantKind.Wallnut, "호두", 50, 4000f) { }
    public override Seg[] Preview => PlantArt.WalnutFull;
    public override Plant? Create() => new Wallnut(Hp);
}

/// <summary>심자마자 폭발하고 칸은 비어 있는 일회성 식물.</summary>
internal sealed class CherryBombDef : PlantDef
{
    public CherryBombDef() : base(PlantKind.CherryBomb, "체리폭탄", 300, 0f) { }
    public override Seg[] Preview => PlantArt.CherryBomb;
    public override Plant? Create() => null;
    public override void PlaceAt(GameWorld world, int row, int col) => world.Explode(row, col);
}

/// <summary>숫자키 슬롯 순서(1~4) 그대로의 식물 목록.</summary>
internal static class PlantCatalog
{
    public static readonly PlantDef[] All =
    {
        new PeashooterDef(),
        new SunflowerDef(),
        new WallnutDef(),
        new CherryBombDef(),
    };

    public static PlantDef Get(PlantKind kind) => All[(int)kind];
}
