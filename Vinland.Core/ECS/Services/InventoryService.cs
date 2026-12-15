using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using Serilog;
using Vinland.Core.Entities;
using Vinland.Core.Entities.Controller;
using Vinland.Core.Infrastructure.Channels;
using Vinland.Core.Infrastructure.Services;

namespace Vinland.Core.ECS.Services;

public class InventoryService
{
    [DI] private GameAspect _aspect;
    [DI] private ProtoWorld _world;
    [DI] private ChannelHub _hub;
    [DI] private EntityRegistry _registry;
    
    public void Equip(EquipCommand cmd)
    {
        if (!_registry.TryGet(cmd.OwnerId, out var packed))
        {
            Log.Warning("Entity {Id} not found", cmd.OwnerId);
            return;
        }
        packed.TryUnpack(_world, out var entity);
        
        ref var inventory = ref _aspect.InventoryPool.Get(entity);

        inventory.MainSlot = cmd.Weapon;
        _hub.Core.Writer.TryWrite(cmd);
        
        Log.Debug("Entity {Id} equipped {Weapon}", 
            cmd.OwnerId, cmd.Weapon);
    }
}