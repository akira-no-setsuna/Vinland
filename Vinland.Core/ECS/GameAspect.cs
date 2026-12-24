using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace Vinland.Core.ECS;

public class GameAspect : ProtoAspectInject
{
    public ProtoIt BrainIt = new(It.Inc<VisionComponent, StateComponent>());
    public ProtoPool<IdentityComponent> IdentityPool;
    public ProtoPool<InventoryComponent> InventoryPool;

    public ProtoIt MovementIt = new(It.Inc<MovementComponent>());
    public ProtoPool<MovementComponent> MovementPool;
    public ProtoPool<PositionComponent> PositionPool;
    public ProtoPool<StateComponent> StatePool;
    public ProtoPool<VisionComponent> VisionPool;
    public ProtoPool<HealthComponent> HealthPool;
}