using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using Vinland.Core.Infrastructure.Channels;

namespace Vinland.Core.ECS.Systems;

public class MovementSystem : IProtoInitSystem, IProtoRunSystem
{
    [DI] private GameAspect _aspect;
    [DI] private ChannelHub _hub;

    private ProtoIt _movableEntities;
    [DI] private ProtoWorld _world;

    public void Init(IProtoSystems systems)
    {
        _movableEntities = _aspect.MovementIt;
        _movableEntities.Init(_world);
    }

    public void Run()
    {
        foreach (var entity in _movableEntities)
        {
            var id = _aspect.IdentityPool.Get(entity).Id;
            ref var mov = ref _aspect.MovementPool.Get(entity);

            if (!_hub.ActionStates.TryGetValue(id, out var action))
                continue;

            mov.Direction = action.MoveDirection;

            _hub.Physics.Writer.TryWrite(new SetVelocity(id, mov.Direction * mov.Speed));
        }
    }
}