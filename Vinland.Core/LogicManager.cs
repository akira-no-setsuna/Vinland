using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using Serilog;
using Vinland.Core.ECS;
using Vinland.Core.ECS.Services;
using Vinland.Core.ECS.Systems;
using Vinland.Core.Entities;
using Vinland.Core.Infrastructure.Channels;
using Vinland.Core.Infrastructure.Services;
using Vinland.Core.Infrastructure.Services.Threads;
using EntityKind = Vinland.Core.Entities.EntityKind;

namespace Vinland.Core;

public class LogicManager(
    ChannelHub hub,
    CommandBuffer buffer,
    EntityRegistry registry,
    
    CommandReaderSystem commandReader,
    BrainSystem brain,
    MovementSystem movement,
    PerceptionSystem perception,
    
    EntityLifecycleService  entityLifecycle,
    PositionSyncService positionSync,
    PerceptionResponseService perceptionResponse
    ) : BaseThread
{
    public override string ThreadName { get; } = "Simulation";
    
    private ProtoWorld _world;
    private IProtoSystems _systems;
    
    protected override void Init()
    {
        var aspect = new GameAspect();
        _world = new ProtoWorld(aspect);
        _systems = new ProtoSystems(_world);

        _systems
            .AddModule(new AutoInjectModule(true)) 
            .AddService(hub)
            .AddService(aspect)
            .AddService(_world)
            .AddService(registry)
            .AddService(buffer)
            
            .AddService(entityLifecycle)
            .AddService(positionSync)
            .AddService(perceptionResponse)


            .AddSystem(commandReader, 1)
            .AddSystem(movement, 2)
            .AddSystem(perception, 3)
            .AddSystem(brain, 4)

            .Init();

        hub.Logic.Writer.TryWrite(new SpawnCommand(1, EntityKind.Player, Vector2.Zero));
        hub.Logic.Writer.TryWrite(new SpawnCommand(2, EntityKind.Enemy, Vector2.Zero));
    }

    protected override void Update(float deltaTime)
    {
        _systems.Run();
    }
}