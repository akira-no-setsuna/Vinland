using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using Serilog;
using Vinland.Core.Infrastructure.Channels;
using Vinland.Core.Infrastructure.Services;

namespace Vinland.Core.ECS.Services;

public class CombatService
{
    [DI] GameAspect _aspect;
    [DI] ChannelHub _hub;
    [DI] EntityRegistry _registry;
    [DI] ProtoWorld _world;
    [DI] EntityLifecycleService _entityLifecycle;

    public void Hit(Hit hit)
    {
        _registry.TryGet(hit.TargetId, out var packed);
        packed.TryUnpack(_world, out var target);
        
        ref var health = ref _aspect.HealthPool.Get(target);
        health.CurrentHealth -= 10f;
        
        _registry.TryGet(hit.OwnerId, out var packed2);
        packed2.TryUnpack(_world, out var owner);
        
        ref var targetIdentity = ref _aspect.IdentityPool.Get(target);
        ref var ownerIdentity = ref _aspect.IdentityPool.Get(owner);
        
        ref var targetPosition = ref _aspect.PositionPool.Get(target);
        ref var ownerPosition = ref _aspect.PositionPool.Get(owner);
        
        _hub.Physics.Writer.TryWrite(new Knockback(targetIdentity.Id, targetPosition.Value - ownerPosition.Value, 0.5f));
        
        
        Log.Debug("{Owner} {OwnerId} take {Damage} to {Target} {TargetId} with {Weapon}",
            ownerIdentity.Kind, ownerIdentity.Id, 25, targetIdentity.Kind, targetIdentity.Id, hit.Weapon);

        if (health.CurrentHealth <= 0)
        {
            Log.Information("{Target} {TargetId} dead", targetIdentity.Kind, targetIdentity.Id);
            _entityLifecycle.Despawn(new DespawnCommand(hit.TargetId));
        }
    }
}