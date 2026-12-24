using ConcurrentCollections;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using Serilog;
using Vinland.Core.Entities;
using Vinland.Core.Entities.Controller;
using Vinland.Core.Infrastructure.Channels;
using Vinland.Core.Infrastructure.Services;

namespace Vinland.Core.ECS.Services;

public sealed class EntityLifecycleService
{
    [DI] private GameAspect _aspect;
    [DI] private ChannelHub _hub;
    [DI] private PositionSyncService _positionSync;
    [DI] private EntityRegistry _registry;
    [DI] private ProtoWorld _world;

    public void Spawn(SpawnCommand cmd)
    {
        if (_registry.TryGet(cmd.Id, out _))
        {
            Log.Warning("Duplicate entity {Id}, skipped", cmd.Id);
            return;
        }

        ref var identity = ref _aspect.IdentityPool.NewEntity(out var entity);
        identity.Id = cmd.Id;
        identity.Kind = cmd.Kind;

        // TODO: Hardcore
        if (cmd.Kind == EntityKind.Player)
        {
            _aspect.MovementPool.Add(entity).Speed = 5f;
        }
        else
        {
            var targets = new ConcurrentHashSet<long>();
            
            _aspect.MovementPool.Add(entity).Speed = 1.5f;
            _aspect.StatePool.Add(entity).State = EntityState.Idle;
            _aspect.VisionPool.Add(entity).Targets = targets;
            
            _hub.Physics.Writer.TryWrite(new AddObserver(identity.Id, 10f, targets));
        }
        _aspect.PositionPool.Add(entity).Value = cmd.Position;
        _aspect.InventoryPool.Add(entity);
        
        ref var health = ref _aspect.HealthPool.Add(entity);
        health.MaxHealth = 100f;
        health.CurrentHealth = health.MaxHealth;
        
        var packed = _world.PackEntity(entity);

        _registry.TryAdd(cmd.Id, packed, out _);
        _positionSync.AddToCell(cmd.Position.GetCell(), cmd.Id);

        _hub.ActionStates.TryAdd(cmd.Id, new ActionState());
        _hub.Main.Writer.TryWrite(cmd);
        _hub.Physics.Writer.TryWrite(cmd);

        Log.Information("{Name} {Id} added", identity.Kind, identity.Id);
    }

    public void Despawn(DespawnCommand cmd)
    {
        if (!_registry.TryGet(cmd.Id, out var packed))
        {
            Log.Warning("Entity {Id} not found, skipped", cmd.Id);
            return;
        }

        if (!packed.TryUnpack(_world, out var entity))
        {
            _registry.Remove(cmd.Id);
            return;
        }
        
        _positionSync.RemoveFromCell(cmd.Id);
        _registry.Remove(cmd.Id);
        _world.DelEntity(entity);


        _hub.ActionStates.TryRemove(cmd.Id, out _);
        _hub.Main.Writer.TryWrite(cmd);
        _hub.Physics.Writer.TryWrite(cmd);

        Log.Information("Entity {Id} despawned", cmd.Id);
    }
}