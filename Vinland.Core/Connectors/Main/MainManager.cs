using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Vinland.Core.Connectors.Input;
using Vinland.Core.Infrastructure.Bootstrap;
using Vinland.Core.Infrastructure.Channels;
using Vinland.Core.Infrastructure.Services;

namespace Vinland.Core.Connectors.Main;

public abstract class MainManager(ChannelHub hub)
{
    public void Update(float deltaTime)
    {
        CommandRead();
        FixedUpdate(deltaTime);
    }
    
    private void CommandRead()
    {
        while (hub.Main.Reader.TryRead(out var cmd))
            switch (cmd)
            {
                case SpawnCommand spawn:
                    Spawn(spawn);
                    break;
                case DespawnCommand despawn:
                    Despawn(despawn);
                    break;
                case PositionSnapshot positionSnapshot:
                    PositionSnapshot(positionSnapshot);
                    break;
                default:
                    Log.Warning("Unknown main command: {Command}", cmd);
                    break;
            }
    }
    protected virtual void FixedUpdate(float deltaTime) { }
    protected abstract void Spawn(SpawnCommand spawn);
    protected abstract void Despawn(DespawnCommand despawn);
    protected abstract void PositionSnapshot(PositionSnapshot snapshot);
}   