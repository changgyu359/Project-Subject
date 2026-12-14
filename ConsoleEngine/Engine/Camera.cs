namespace ConsoleEngine;

public sealed class Camera
{
    public float X { get; private set; }
    public float Y { get; private set; }
    public float ShakeX { get; set; }
    public float ShakeY { get; set; }

    private int _viewTilesW;
    private int _viewTilesH;
    private int _hudRows;
    private int _camTileX;
    private int _camTileY;

    public int ViewTilesW => _viewTilesW;
    public int ViewTilesH => _viewTilesH;
    public int HudRows => _hudRows;

    public void SetViewport(int screenWidth, int screenHeight, int hudRows = 0)
    {
        _hudRows = hudRows;
        _viewTilesW = Math.Max(1, screenWidth / 2);
        _viewTilesH = Math.Max(1, screenHeight - hudRows);
    }

    public void SnapTo(float targetX, float targetY, int mapWidth, int mapHeight)
    {
        float desiredX = targetX - _viewTilesW * 0.5f;
        float desiredY = targetY - _viewTilesH * 0.5f;
        ApplyClamp(desiredX, desiredY, mapWidth, mapHeight);
        UpdateIntOrigin();
    }

    public void Follow(float targetX, float targetY, int mapWidth, int mapHeight, float sharpness, float dt)
    {
        float desiredX = targetX - _viewTilesW * 0.5f;
        float desiredY = targetY - _viewTilesH * 0.5f;
        float alpha = 1f - MathF.Exp(-sharpness * dt);
        float nextX = X + (desiredX - X) * alpha;
        float nextY = Y + (desiredY - Y) * alpha;
        ApplyClamp(nextX, nextY, mapWidth, mapHeight);
        UpdateIntOrigin();
    }

    private void ApplyClamp(float nextX, float nextY, int mapWidth, int mapHeight)
    {
        X = mapWidth <= _viewTilesW
            ? (mapWidth - _viewTilesW) * 0.5f
            : Math.Clamp(nextX, 0f, mapWidth - _viewTilesW);

        Y = mapHeight <= _viewTilesH
            ? (mapHeight - _viewTilesH) * 0.5f
            : Math.Clamp(nextY, 0f, mapHeight - _viewTilesH);
    }

    private void UpdateIntOrigin()
    {
        _camTileX = (int)MathF.Floor(X);
        _camTileY = (int)MathF.Floor(Y);
    }

    public (int MinX, int MaxX, int MinY, int MaxY) VisibleTiles(int mapWidth, int mapHeight) =>
        (Math.Max(0, _camTileX - 1),
         Math.Min(mapWidth - 1, _camTileX + _viewTilesW + 1),
         Math.Max(0, _camTileY - 1),
         Math.Min(mapHeight - 1, _camTileY + _viewTilesH + 1));

    public (int ScreenX, int ScreenY) WorldToScreen(float worldX, float worldY)
    {
        int sx = ((int)MathF.Round(worldX) - _camTileX) * 2 + (int)MathF.Round(ShakeX);
        int sy = ((int)MathF.Round(worldY) - _camTileY) + _hudRows + (int)MathF.Round(ShakeY);
        return (sx, sy);
    }

    public (int ScreenX, int ScreenY) WorldToScreenFine(float worldX, float worldY)
    {
        int sx = (int)MathF.Round((worldX - _camTileX) * 2f) + (int)MathF.Round(ShakeX);
        int sy = (int)MathF.Round(worldY - _camTileY) + _hudRows + (int)MathF.Round(ShakeY);
        return (sx, sy);
    }

    public void DrawTile(Renderer renderer, float worldX, float worldY, string glyph2, Rgb fg, Rgb bg)
    {
        var (sx, sy) = WorldToScreen(worldX, worldY);
        if (sy < _hudRows) return;
        renderer.DrawText(sx, sy, glyph2, fg, bg);
    }
}
