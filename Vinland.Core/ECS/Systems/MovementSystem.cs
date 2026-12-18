using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using Serilog;
using Vinland.Core.Connectors.Input;
using Vinland.Core.Infrastructure.Channels;
using Vinland.Core.Infrastructure.Services;

namespace Vinland.Core.ECS.Systems;


public class MovementSystem : IProtoInitSystem,IProtoRunSystem
{
    [DI] private GameAspect _aspect;
    [DI] private ChannelHub _hub;
    [DI]ProtoWorld _world;
    
    ProtoIt _movableEntities;
    
    public void Init(IProtoSystems systems)
    {
        _movableEntities = _aspect.MovementIt;
        _movableEntities.Init(_world);
    }
    
    public void Run()
    {
        foreach (ProtoEntity entity in _movableEntities)
        {
            var id  = _aspect.IdentityPool.Get(entity).Id;
            ref var mov = ref _aspect.MovementPool.Get(entity);

            if (!_hub.ActionStates.TryGetValue(id, out var action))
                continue;
            
            mov.Direction = action.MoveDirection;
            
            _hub.Physics.Writer.TryWrite(new SetVelocity(id, mov.Direction * mov.Speed));
        }
    }
}