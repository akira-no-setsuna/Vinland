using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using Serilog;
using Vinland.Core.ECS.Services;
using Vinland.Core.Infrastructure.Channels;
using Vinland.Core.Infrastructure.Services;

namespace Vinland.Core.ECS.Systems;

public class CommandReaderSystem : IProtoRunSystem
{
    [DI] CommandBuffer _buffer;
    [DI] ChannelHub _hub;

    [DI] EntityLifecycleService _lifecycle;
    [DI] PositionSyncService _positionSync;
    [DI] InventoryService _inventory;
    [DI] CombatService _combat;

    public void Run()
    {
        _buffer.Swap();

        while (_buffer.TryDequeue(out var cmd))
            switch (cmd)
            {
                case SpawnCommand spawn:
                    _lifecycle.Spawn(spawn);
                    break;
                case DespawnCommand despawn:
                    _lifecycle.Despawn(despawn);
                    break;
                case EquipCommand equip:
                    _inventory.Equip(equip);
                    break;
                default:
                    Log.Warning("Command {cmd} not complied", cmd);
                    break;
            }

        while (_hub.Logic.Reader.TryRead(out var cmd))
            switch (cmd)
            {
                case SpawnCommand spawn:
                    _lifecycle.Spawn(spawn);
                    break;
                case DespawnCommand despawn:
                    _lifecycle.Despawn(despawn);
                    break;
                case PositionSnapshot snap:
                    _positionSync.UpdatePositions(snap);
                    break;
                case Hit hit:
                    _combat.Hit(hit);
                    break;
                default:
                    Log.Warning("Command {cmd} not complied", cmd);
                    break;
            }
    }
}