using Leopotam.EcsProto.QoL;

namespace Vinland.Core.Infrastructure.Services;

public sealed class EntityRegistry
{
    readonly Dictionary<long, ProtoPackedEntity> _entities = new();
    public bool TryAdd(long id, ProtoPackedEntity entity) => _entities.TryAdd(id, entity);
    public bool Remove(long id) => _entities.Remove(id);
    public bool TryGet(long id, out ProtoPackedEntity entity) => _entities.TryGetValue(id, out entity);
}