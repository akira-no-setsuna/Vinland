using Vinland.Core.Entities;

namespace Vinland.Core.Infrastructure.Channels;

public interface IToPhysics;

public sealed record PositionSnapshot(
    List<long> Entities,
    List<Vector2> Positions
) : IToLogic, IToMain;

public sealed record RayCastResponse(
    List<RayCastResult> Results
) : IToLogic;

public sealed record RayCastResult(
    long Origin,
    List<long> VisibleTargets
);

public sealed record Hit(
    long TargetId,
    long OwnerId,
    Weapon Weapon
) : IToLogic;