namespace ConsoleEngine;

public readonly record struct Aabb(float X, float Y, float W, float H)
{
    public float Left => X;
    public float Right => X + W;
    public float Top => Y;
    public float Bottom => Y + H;

    public bool Overlaps(Aabb other) =>
        Left < other.Right && Right > other.Left && Top < other.Bottom && Bottom > other.Top;
}

public readonly record struct HitResult(
    bool HitLeft,
    bool HitRight,
    bool HitTop,
    bool HitBottom,
    byte TriggerTile)
{
    public bool AnyWall => HitLeft || HitRight || HitTop || HitBottom;
}

public sealed class TileMap
{
    public const byte EmptyTile = 0;
    public const byte SolidTile = 1;

    public int Width { get; }
    public int Height { get; }
    private readonly byte[] _tiles;

    public TileMap(int width, int height)
    {
        Width = width;
        Height = height;
        _tiles = new byte[width * height];
    }

    public byte Get(int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
            return SolidTile; // COLLIDE-1: out-of-bounds is solid
        return _tiles[y * Width + x];
    }

    public void Set(int x, int y, byte tileId)
    {
        if (x >= 0 && x < Width && y >= 0 && y < Height)
            _tiles[y * Width + x] = tileId;
    }

    public bool IsSolid(int x, int y) => Get(x, y) == SolidTile;
    public bool IsEmpty(int x, int y) => Get(x, y) == EmptyTile;
}

public static class Physics
{
    private const float Skin = 0.001f;
    private const float MaxStep = 0.45f;

    public static HitResult MoveAndCollide(
        TileMap map,
        ref float x,
        ref float y,
        float w,
        float h,
        float dx,
        float dy,
        Func<byte, bool>? isSolidPredicate = null)
    {
        isSolidPredicate ??= static id => id == TileMap.SolidTile;

        bool hitLeft = false, hitRight = false, hitTop = false, hitBottom = false;
        byte triggerTile = TileMap.EmptyTile;

        int stepsX = Math.Max(1, (int)MathF.Ceiling(MathF.Abs(dx) / MaxStep));
        float stepX = dx / stepsX;
        for (int s = 0; s < stepsX; s++)
        {
            x += stepX;
            CheckTiles(map, ref x, ref y, w, h, stepX, 0f, isSolidPredicate,
                ref hitLeft, ref hitRight, ref hitTop, ref hitBottom, ref triggerTile);
        }

        int stepsY = Math.Max(1, (int)MathF.Ceiling(MathF.Abs(dy) / MaxStep));
        float stepY = dy / stepsY;
        for (int s = 0; s < stepsY; s++)
        {
            y += stepY;
            CheckTiles(map, ref x, ref y, w, h, 0f, stepY, isSolidPredicate,
                ref hitLeft, ref hitRight, ref hitTop, ref hitBottom, ref triggerTile);
        }

        return new HitResult(hitLeft, hitRight, hitTop, hitBottom, triggerTile);
    }

    private static void CheckTiles(
        TileMap map,
        ref float x,
        ref float y,
        float w,
        float h,
        float moveX,
        float moveY,
        Func<byte, bool> isSolid,
        ref bool hitLeft,
        ref bool hitRight,
        ref bool hitTop,
        ref bool hitBottom,
        ref byte triggerTile)
    {
        int minTx = (int)MathF.Floor(x);
        int maxTx = (int)MathF.Floor(x + w - 0.0001f);
        int minTy = (int)MathF.Floor(y);
        int maxTy = (int)MathF.Floor(y + h - 0.0001f);

        for (int ty = minTy; ty <= maxTy; ty++)
        {
            for (int tx = minTx; tx <= maxTx; tx++)
            {
                byte t = map.Get(tx, ty);
                if (t == TileMap.EmptyTile) continue;

                Aabb tileBox = new(tx, ty, 1f, 1f);
                Aabb entityBox = new(x, y, w, h);
                if (!entityBox.Overlaps(tileBox)) continue;

                if (!isSolid(t))
                {
                    triggerTile = t;
                    continue;
                }

                if (moveX > 0f) { x = tx - w - Skin; hitRight = true; }
                else if (moveX < 0f) { x = tx + 1f + Skin; hitLeft = true; }

                if (moveY > 0f) { y = ty - h - Skin; hitBottom = true; }
                else if (moveY < 0f) { y = ty + 1f + Skin; hitTop = true; }
            }
        }
    }
}
