using System.Globalization;

namespace PvZ;

/// <summary>타이틀 화면에서 J 로 켜는 개발자 도구: 시작 스테이지 선택, 스테이지 소요 시간 표시.</summary>
internal sealed class DevTools
{
    public bool Enabled { get; private set; }
    public int StartStageIndex { get; private set; }

    /// <summary>실제로 게임을 시작할 스테이지. 도구가 꺼져 있으면 항상 1스테이지(0).</summary>
    public int ResolveStartStage() => Enabled ? StartStageIndex : 0;

    public void Toggle() => Enabled = !Enabled;

    public void ChangeStartStage(int delta) =>
        StartStageIndex = Math.Clamp(StartStageIndex + delta, 0, Stages.Count - 1);

    /// <summary>초 → "mm:ss.t"</summary>
    public static string FormatTime(float seconds)
    {
        int minutes = (int)(seconds / 60f);
        float rest = seconds - minutes * 60f;
        return $"{minutes:00}:{rest.ToString("00.0", CultureInfo.InvariantCulture)}";
    }
}
