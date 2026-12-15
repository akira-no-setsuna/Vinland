using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace Vinland.Core.ECS;

public class GameAspect : ProtoAspectInject
{
    public ProtoPool<IdentityComponent> IdentityPool;
    public ProtoPool<PositionComponent> PositionPool;
    public ProtoPool<MovementComponent> MovementPool;
    public ProtoPool<VisionComponent> VisionPool;
    public ProtoPool<StateComponent> StatePool;
    public ProtoPool<InventoryComponent> InventoryPool;
    
    public ProtoIt MovementIt = new(It.Inc<MovementComponent>());
    public ProtoIt BrainIt = new(It.Inc<VisionComponent, StateComponent>());
}