using Vinland.Core.Entities;

namespace Vinland.Core.Infrastructure.Channels;

public abstract record CoreCommand;

public sealed record SpawnCommand(
    long Id,
    EntityKind Kind,
    Vector2 Position
) : CoreCommand;

public sealed record DespawnCommand(
    long Id
) : CoreCommand;

public sealed record EquipCommand(
    long OwnerId,
    Weapon Weapon
) : CoreCommand;

public sealed record SetVelocity(
    long Id,
    Vector2 Velocity
) : CoreCommand;

public sealed record RayCast(
    long Origin,
    List<long> Targets
);

public sealed record RayCastRequest(
    List<RayCast> Requests
) : CoreCommand;

public sealed record SetTarget(
    long AgentID,
    long TargetID
) : CoreCommand;

public sealed record SetDestination(
    long AgentID,
    Vector2 TargetPosition
) : CoreCommand;