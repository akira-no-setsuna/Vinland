using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using Serilog;
using Vinland.Core.Infrastructure.Channels;
using Vinland.Core.Infrastructure.Services;

namespace Vinland.Core.ECS.Services;

public class InventoryService
{
    [DI] private GameAspect _aspect;
    [DI] private ChannelHub _hub;
    [DI] private EntityRegistry _registry;
    [DI] private ProtoWorld _world;

    public void Equip(EquipCommand cmd)
    {
        if (!_registry.TryGet(cmd.OwnerId, out var packed))
        {
            Log.Warning("Entity {Id} not found", cmd.OwnerId);
            return;
        }

        packed.TryUnpack(_world, out var entity);

        ref var identity = ref _aspect.IdentityPool.Get(entity);
        ref var inventory = ref _aspect.InventoryPool.Get(entity);

        inventory.MainSlot = cmd.Weapon;
        _hub.Main.Writer.TryWrite(cmd);

        Log.Debug("{Name} {Id} equipped {Weapon}",
            identity.Kind ,identity.Id, cmd.Weapon);
    }
}