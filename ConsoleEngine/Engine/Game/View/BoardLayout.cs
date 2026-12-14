using ConsoleEngine;

namespace PvZ;

/// <summary>마당이 화면 어디에 그려지는지(가운데 정렬 + 카메라 흔들림)와 좌표 변환을 담당.</summary>
internal sealed class BoardLayout
{
    public int Bx { get; private set; }   // 마당 왼쪽 열
    public int Ox { get; private set; }   // 흔들림 오프셋
    public int Oy { get; private set; }

    public void UpdateOrigin(int renderWidth) =>
        Bx = Math.Max(0, (renderWidth - GridMetrics.BoardW) / 2);

    public void ApplyShake(Camera camera)
    {
        Ox = (int)MathF.Round(camera.ShakeX);
        Oy = (int)MathF.Round(camera.ShakeY);
    }

    /// <summary>칸 좌표 → Juice(파티클/플로팅 텍스트)가 쓰는 월드 좌표.</summary>
    public (float wx, float wy) ToJuice(float cellX, float cellY)
    {
        int col = (int)MathF.Round(Bx + cellX * GridMetrics.CellW);
        int row = (int)MathF.Round(GridMetrics.HudRows + cellY * GridMetrics.CellH);
        return (col / 2f, row - GridMetrics.HudRows);
    }
}
