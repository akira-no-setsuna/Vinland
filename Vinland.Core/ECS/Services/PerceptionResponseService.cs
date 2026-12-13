using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using Vinland.Core.Infrastructure.Channels;
using Vinland.Core.Infrastructure.Services;

namespace Vinland.Core.ECS.Services;

public class PerceptionResponseService
{
    [DI] private GameAspect _aspect;
    [DI] private ProtoWorld _world;
    [DI] private EntityRegistry _registry;
    
    public void Handle(RayCastResponse response)
    {
        foreach (var result in response.Results)
        {
            if (!_registry.TryGet(result.Origin, out var packed)) continue;
            if (!packed.TryUnpack(_world, out var entity)) continue;
            
            ref var vision = ref _aspect.VisionPool.Get(entity);

            vision.VisibleEntities.Clear();
            vision.VisibleEntities.AddRange(result.VisibleTargets);
        }
    }
}