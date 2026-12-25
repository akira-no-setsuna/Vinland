using Serilog;
using Vinland.Core.Infrastructure.Channels;

namespace Vinland.Core.Connectors.Physics;

public abstract class PhysicsManager(ChannelHub hub)
{
    public void Update(float deltaTime)
    {
        CommandRead();
        FixedUpdate(deltaTime);

        var snap = PositionSnapshot();
        hub.Logic.Writer.TryWrite(snap);
        hub.Main.Writer.TryWrite(snap);
    }


    private void CommandRead()
    {
        while (hub.Physics.Reader.TryRead(out var cmd))
            switch (cmd)
            {
                case SpawnCommand spawn:
                    Spawn(spawn);
                    break;
                case DespawnCommand despawn:
                    Despawn(despawn);
                    break;
                case AddObserver observer:
                    AddObserver(observer);
                    break;
                case SetVelocity setVelocity:
                    SetVelocity(setVelocity);
                    break;
                case RayCastRequest rayCast:
                    RayCast(rayCast);
                    break;
                case SetTarget setTarget:
                    SetTarget(setTarget);
                    break;
                case Knockback knockback:
                    ApplyKnockback(knockback);
                    break;
                default:
                    Log.Warning("Unknown physics command: {Command}", cmd);
                    break;
            }
    }

    public virtual void FixedUpdate(float deltaTime)
    {
    }

    protected abstract PositionSnapshot PositionSnapshot();
    protected abstract void Spawn(SpawnCommand spawn);
    protected abstract void Despawn(DespawnCommand despawn);
    protected abstract void AddObserver(AddObserver observer);
    protected abstract void SetVelocity(SetVelocity setVelocity);
    protected abstract void RayCast(RayCastRequest rayCast);
    protected abstract void SetTarget(SetTarget setTarget);
    protected abstract void ApplyKnockback(Knockback knockback);
}