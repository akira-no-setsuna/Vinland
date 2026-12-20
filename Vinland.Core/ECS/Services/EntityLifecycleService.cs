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
    [DI] private ProtoWorld _world;
    [DI] private ChannelHub _hub;
    [DI] private EntityRegistry _registry;
    [DI] private PositionSyncService _positionSync;
    
    public void Spawn(SpawnCommand cmd)
    {
        if (_registry.TryGet(cmd.Id, out _))
        {
            Log.Warning("Spawn: duplicate entity {Id}, skipped", cmd.Id);
            return;
        }
        
        ref var identity = ref _aspect.IdentityPool.NewEntity(out var entity);
        identity.Id = cmd.Id;
        identity.Kind = cmd.Kind;
        
        // TODO: Hardcore
        _aspect.PositionPool.Add(entity).Value = cmd.Position;
        _aspect.MovementPool.Add(entity).Speed = 2f;
        _aspect.StatePool.Add(entity).State = EntityState.Idle;
        
        ref var vision = ref _aspect.VisionPool.Add(entity);
        vision.Range = 10f;
        vision.VisibleEntities = new();
        
        ProtoPackedEntity packed = _world.PackEntity(entity);
        
        _registry.TryAdd(cmd.Id, packed, out _);
        _positionSync.AddToCell(cmd.Position.GetCell(), cmd.Id);
        
        _hub.ActionStates.TryAdd(cmd.Id, new ActionState()); 
        _hub.Main.Writer.TryWrite(cmd);
        _hub.Physics.Writer.TryWrite(cmd);
        
        Log.Information("Spawn: entity {Id} added", cmd.Id);
    }

    public void Despawn(DespawnCommand cmd)
    {
        if (!_registry.TryGet(cmd.Id, out  var packed))
        {
            Log.Warning("Despawn: entity {Id} not found, skipped", cmd.Id);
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
        
        Log.Information("Despawn: entity {Id} removed", cmd.Id);
    }
}