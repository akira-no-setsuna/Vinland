namespace Vinland.Core.Entities;

public enum EntityKind
{
    Player = 1,
    Enemy = 2
}

public enum EntityState
{
    Idle = 1,
    Roaming = 2,
    Follow = 3
}

public enum Weapon
{
    Sword,
    Bow,
}


public abstract record EntityDefinition(
    string Species,
    string Role,
    string Faction
);

public sealed record Player() : EntityDefinition(
    "human",
    "knight",
    "player"
);

public sealed record Enemy() : EntityDefinition(
    "skeleton",
    "meat",
    "undead"
);