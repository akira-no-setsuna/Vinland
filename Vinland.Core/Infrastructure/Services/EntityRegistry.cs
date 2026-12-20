using Leopotam.EcsProto.QoL;

namespace Vinland.Core.Infrastructure.Services;

public sealed class EntityRegistry
{
    private readonly BidirectionalDictionary<long, ProtoPackedEntity> _entities = new();
    private long _currentId = 1;

    public bool TryAdd(long? id, ProtoPackedEntity entity, out long assignedId)
    {
        if (id == null)
        {
            while (!_entities.TryAdd(_currentId, entity))
                _currentId++;
            assignedId = _currentId++;
            return true;
        }

        assignedId = (long)id;
        return _entities.TryAdd((long)id, entity);
    }

    public bool TryGet(long? id, out ProtoPackedEntity entity)
    {
        if (id == null)
        {
            entity = default;
            return false;
        }

        return _entities.TryGetValue(id.Value, out entity);
    }

    public bool TryGet(ProtoPackedEntity entity, out long id)
    {
        return _entities.Inverse.TryGetValue(entity, out id);
    }

    public bool Remove(long id)
    {
        return _entities.Remove(id);
    }
}