namespace BelowZeroCreatures.CreatureEggs;

public record BzCreatureEggData(string HatchedCreature, Vector2int Size, float InitialSize, float MaxSize, float OutsideSize)
{
    internal string AdultCreatureClassId { get; init; }
    internal (float initial, float max, float outside) AdultWaterParkParameters { get; init; } = (1, 1, 1);
    internal string AssetPathOverride { get; init; }
    internal LargeWorldEntity.CellLevel CellLevel { get; init; } = LargeWorldEntity.CellLevel.Medium;
    internal float MaxHealth { get; init; } = 200;
    internal float Mass { get; init; } = 30;
    internal float HatchingTime { get; init; } = 1.5f;
    internal float DaysToGrow { get; init; } = 1.5f;
    internal bool IsNeutrallyBuoyant { get; init; } = false;
    internal bool UseCreatureSpawnSlots { get; init; } = false;
}