using ConcurrentCollections;
using Vinland.Core.Entities;

namespace Vinland.Core.ECS;

public struct IdentityComponent
{
    public long Id;
    public EntityKind Kind;
}

public struct PositionComponent
{
    public Vector2 Value;
}

public struct MovementComponent
{
    public Vector2 Direction;
    public float Speed;
}

public struct StateComponent
{
    public EntityState State;
}

public struct InventoryComponent
{
    public Weapon MainSlot;
}

public struct VisionComponent
{
    public long? BestTargetId;
    public ConcurrentHashSet<long> Targets;
}

public struct HealthComponent
{
    public float CurrentHealth;
    public float MaxHealth;
}