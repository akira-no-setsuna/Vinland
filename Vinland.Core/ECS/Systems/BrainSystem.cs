using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using Vinland.Core.Entities;
using Vinland.Core.Infrastructure.Channels;
using Vinland.Core.Infrastructure.Services;

namespace Vinland.Core.ECS.Systems;

public class BrainSystem : IProtoInitSystem, IProtoRunSystem
{
    [DI] private GameAspect _aspect;
    [DI] private ProtoWorld _world;
    [DI] private EntityRegistry _registry;
    [DI] private ChannelHub _hub;

    private ProtoIt _brains;

    public void Init(IProtoSystems systems)
    {
        _brains = _aspect.BrainIt;
        _brains.Init(_world);
    }

    public void Run()
    {
        foreach (ProtoEntity entity in _brains)
        {
            ref var identity = ref _aspect.IdentityPool.Get(entity);
            if (identity.Kind == EntityKind.Player) continue;

            SightProcess(entity);
        }
    }

    private void SightProcess(ProtoEntity origin)
    {
        ref var vision = ref _aspect.VisionPool.Get(origin);
        
        if (vision.VisibleEntities == null) return;

        ref var pos    = ref _aspect.PositionPool.Get(origin);
        ref var state  = ref _aspect.StatePool.Get(origin);

        long? bestTargetId = null;
        var bestDistance = float.MaxValue;

        foreach (var targetId in vision.VisibleEntities)
        {
            if (!_registry.TryGet(targetId, out var packed)) continue;
            if (!packed.TryUnpack(_world, out var candidate)) continue;
            
            ref var candidateIdentity = ref _aspect.IdentityPool.Get(candidate);
            if (candidateIdentity.Kind != EntityKind.Player) continue;

            ref var candidatePos = ref _aspect.PositionPool.Get(candidate);
            var distance = (pos.Value - candidatePos.Value).LengthSquared();

            if (distance < bestDistance)
            {
                bestDistance = distance;
                bestTargetId = targetId;
            }
        }

        vision.TargetId = bestTargetId;

        if (bestTargetId != null && state.State != EntityState.Follow)
            ChangeState(origin, EntityState.Follow);
        else if (bestTargetId != null && vision.TargetId != bestTargetId)
            ChangeState(origin, EntityState.Idle);
    }

    private void ChangeState(ProtoEntity entity, EntityState newState)
    {
        ref var state = ref _aspect.StatePool.Get(entity);
        state.State = newState;
        StateProcess(entity);
    }

    private void StateProcess(ProtoEntity entity)
    {
        ref var state = ref _aspect.StatePool.Get(entity);

        switch (state.State)
        {
            case EntityState.Idle:
                return;

            case EntityState.Follow:
            {
                ref var vision = ref _aspect.VisionPool.Get(entity);
                if (vision.TargetId != null)
                {
                    ref var identity = ref _aspect.IdentityPool.Get(entity);
                    _hub.Core.Writer.TryWrite(
                        new SetTarget(identity.Id, vision.TargetId.Value));
                }
                break;
            }
        }
    }
}