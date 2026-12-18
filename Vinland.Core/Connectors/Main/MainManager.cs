using Serilog;
using Vinland.Core.Infrastructure.Channels;

namespace Vinland.Core.Connectors.Main;

public abstract class MainManager(ChannelHub hub)
{
    public void Init()
    {
        CommandRead();
    }
    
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
                case EquipCommand equip:
                    Equip(equip);
                    break;
                default:
                    Log.Warning("Unknown command: {Command}", cmd);
                    break;
            }
    }

    protected virtual void FixedUpdate(float deltaTime)
    {
    }

    protected abstract void Spawn(SpawnCommand spawn);
    protected abstract void Despawn(DespawnCommand despawn);
    protected abstract void PositionSnapshot(PositionSnapshot snapshot);
    protected abstract void Equip(EquipCommand equip);
}