namespace PvZ;

internal readonly record struct SpawnEntry(float Time, ZombieKind Kind, int Row, bool Final);
