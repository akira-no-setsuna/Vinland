using ConcurrentCollections;
using Vinland.Core.Entities;

namespace Vinland.Core.Infrastructure.Channels;

public interface IToLogic;

public sealed record SpawnCommand(
    long Id,
    EntityKind Kind,
    Vector2 Position
) : IToLogic, IToMain, IToPhysics;

public sealed record DespawnCommand(
    long Id
) : IToLogic, IToMain, IToPhysics;

public sealed record AddObserver
(
    long ObserverId,
    float Radius,
    ConcurrentHashSet<long> Targets
) : IToPhysics;

public sealed record EquipCommand(
    long OwnerId,
    Weapon Weapon
) : IToLogic, IToMain;

public sealed record SetVelocity(
    long Id,
    Vector2 Velocity
) : IToPhysics;

public sealed record Knockback(
    long TargetId,
    Vector2 Direction,
    float Force
) : IToPhysics;

public sealed record RayCast(
    long Origin,
    List<long> Targets
);

public sealed record RayCastRequest(
    List<RayCast> Requests
) : IToPhysics;

public sealed record SetTarget(
    long AgentID,
    long TargetID
) : IToPhysics;

public sealed record SetDestination(
    long AgentID,
    Vector2 TargetPosition
) : IToPhysics;