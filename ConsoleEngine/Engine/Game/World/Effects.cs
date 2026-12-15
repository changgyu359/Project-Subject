using ConsoleEngine;

namespace PvZ;

/// <summary>게임 이벤트 → Juice(흔들림/파티클/텍스트) 연출을 한 곳에 모은 클래스.</summary>
internal sealed class Effects
{
    private readonly Juice _juice;
    private readonly BoardLayout _layout;

    public Effects(Juice juice, BoardLayout layout)
    {
        _juice = juice;
        _layout = layout;
    }

    public void Warn(int col, int row, string message)
    {
        var (wx, wy) = _layout.ToJuice(col, row);
        _juice.SpawnText(wx, wy, message, Rgb.Red, -1.5f, 0.8f);
        _juice.AddTrauma(0.12f);
    }

    public void PlantPlaced(int row, int col)
    {
        var (wx, wy) = _layout.ToJuice(col + 0.5f, row + 0.5f);
        _juice.SpawnBurst(wx, wy, 8, 5f, Palette.PlantPuff, '.', 4f);
        _juice.AddTrauma(0.06f);
    }

    public void Explosion(int row, int col)
    {
        var (wx, wy) = _layout.ToJuice(col + 0.5f, row + 0.5f);
        _juice.SpawnBurst(wx, wy, 36, 16f, Palette.Fire, '*', 6f);
        _juice.SpawnBurst(wx, wy, 24, 10f, Rgb.Yellow, '+', 4f);
        _juice.AddTrauma(0.9f);
        _juice.TriggerHitstop(0.09f);
        _juice.TriggerFlash(0.12f);
    }

    public void ZombieKilled(Zombie z)
    {
        var (wx, wy) = _layout.ToJuice(z.X + 0.5f, z.Row + 0.5f);
        _juice.SpawnBurst(wx, wy, 8, 7f, Palette.ZombieGore, '%', 10f);
        _juice.AddTrauma(0.08f);
    }

    public void PlantEaten(int row, int col)
    {
        var (wx, wy) = _layout.ToJuice(col + 0.5f, row + 0.5f);
        _juice.SpawnBurst(wx, wy, 10, 6f, Palette.PlantGore, '.', 8f);
        _juice.AddTrauma(0.2f);
    }

    public void PlantUpgraded(int row, int col)
    {
        var (wx, wy) = _layout.ToJuice(col + 0.5f, row + 0.5f);
        _juice.SpawnText(wx, wy, "강화!", Rgb.Yellow);
        _juice.SpawnBurst(wx, wy, 16, 8f, Rgb.Yellow, '+', 4f);
        _juice.AddTrauma(0.1f);
    }

    public void PlantRemoved(int row, int col)
    {
        var (wx, wy) = _layout.ToJuice(col + 0.5f, row + 0.5f);
        _juice.SpawnBurst(wx, wy, 8, 5f, Palette.Dirt, '.', 8f);
        _juice.AddTrauma(0.06f);
    }

    public void PeaHit(Pea p)
    {
        var (wx, wy) = _layout.ToJuice(p.X, p.Row + 0.5f);
        _juice.SpawnBurst(wx, wy, 3, 4f, Palette.Pea, '.', 6f);
    }

    public void SunflowerSun(int row, int col, int amount)
    {
        var (wx, wy) = _layout.ToJuice(col + 0.3f, row);
        _juice.SpawnText(wx, wy, $"+{amount}", Rgb.Yellow);
        _juice.SpawnBurst(wx + 1f, wy + 1f, 6, 4f, Rgb.Yellow, '.', 0f);
    }

    public void SkySunCollected(SkySun s)
    {
        var (wx, wy) = _layout.ToJuice(s.Col + 0.3f, s.Row);
        _juice.SpawnText(wx, wy, $"+{Balance.SkySunAmount}", Rgb.Yellow);
        _juice.SpawnBurst(wx + 2f, wy + 1f, 8, 6f, Rgb.Yellow, '.', 0f);
    }

    public void FinalWaveWarning() => _juice.AddTrauma(0.5f);

    public void GameOver()
    {
        _juice.AddTrauma(1f);
        _juice.TriggerFlash(0.2f);
    }

    public void StageCleared()
    {
        for (int i = 0; i < 4; i++)
        {
            var (wx, wy) = _layout.ToJuice(1f + i * 2.3f, 1f + (i % 2) * 2f);
            _juice.SpawnBurst(wx, wy, 20, 10f, i % 2 == 0 ? Rgb.Yellow : Rgb.Cyan, '*', 5f);
        }
    }
}
