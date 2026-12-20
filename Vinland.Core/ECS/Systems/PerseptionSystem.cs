using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using Vinland.Core.ECS.Services;
using Vinland.Core.Entities;
using Vinland.Core.Infrastructure.Channels;
using Vinland.Core.Infrastructure.Services;

namespace Vinland.Core.ECS.Systems; 

public class PerceptionSystem : IProtoInitSystem, IProtoRunSystem
{
    [DI] private GameAspect _aspect;
    [DI] private ProtoWorld _world;
    [DI] private ChannelHub _hub;
    [DI] private EntityRegistry _registry;
    [DI] private PositionSyncService _positionSync;
    
    ProtoIt _sightedEntities;

    
    public void Init(IProtoSystems systems)
    {
        _sightedEntities = _aspect.BrainIt;
        _sightedEntities.Init(_world);
    }
    
    public void Run()
    {
        var requests = new List<RayCast>();
        
        foreach (ProtoEntity entity in _sightedEntities)
        {
            var id = _aspect.IdentityPool.Get(entity).Id;
            ref var pos = ref _aspect.PositionPool.Get(entity);
            ref var vision = ref _aspect.VisionPool.Get(entity);
            
            var candidates = CollectCandidates(id, vision.Range, pos.Value);
            if (candidates.Count == 0)
            {
                vision.VisibleEntities.Clear();
                continue;
            }
            requests.Add(new RayCast(id, candidates));
        }
        
        if (requests.Count > 0)
            _hub.Physics.Writer.TryWrite(new RayCastRequest(requests));
    }
    
    private List<long> CollectCandidates(
        long observerId,
        float radius,
        Vector2 position)
    {
        var r2 = radius * radius;
        var candidates = new List<long>();

        foreach (var cell in new CircleCells(position, radius))
        {
            if (!_positionSync.EntitiesMap.TryGetValue(cell, out var ids)) continue;

            foreach (var id in ids)
            {
                if (id == observerId) continue;
                
                if (!_registry.TryGet(id, out var packed)) continue;
                if (!packed.TryUnpack(_world, out var entity)) continue;
                
                ref var pos = ref _aspect.PositionPool.Get(entity);

                if ((pos.Value - position).LengthSquared() < r2)
                    candidates.Add(id);
            }
        }

        return candidates;
    }
}

