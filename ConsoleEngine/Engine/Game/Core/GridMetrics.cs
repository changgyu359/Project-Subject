namespace PvZ;

/// <summary>마당 격자와 화면 배치에 관한 고정 수치.</summary>
internal static class GridMetrics
{
    public const int Cols = 9;
    public const int Rows = 5;
    public const int CellW = 8;                 // 한 칸 = 가로 8열
    public const int CellH = 3;                 //        세로 3행
    public const int BoardW = Cols * CellW;
    public const int BoardH = Rows * CellH;
    public const int HudRows = 3;               // 상단 HUD 줄 수 (EngineHost.HudRows 와 동일해야 함)
}
