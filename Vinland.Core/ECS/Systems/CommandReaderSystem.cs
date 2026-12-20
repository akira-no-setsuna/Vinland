using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using Serilog;
using Vinland.Core.ECS.Services;
using Vinland.Core.Infrastructure.Channels;
using Vinland.Core.Infrastructure.Services;

namespace Vinland.Core.ECS.Systems;

public class CommandReaderSystem : IProtoRunSystem
{
    [DI] private CommandBuffer _buffer;
    [DI] private ChannelHub _hub;

    [DI] private EntityLifecycleService _lifecycle;
    [DI] private PerceptionResponseService _perceptionResponse;
    [DI] private PositionSyncService _positionSync;
    [DI] private InventoryService _inventory;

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
                case RayCastResponse response:
                    _perceptionResponse.Handle(response);
                    break;
                default:
                    Log.Warning("Command {cmd} not complied", cmd);
                    break;
            }
    }
}