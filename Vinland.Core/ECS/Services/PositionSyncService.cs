using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using Serilog;
using Vinland.Core.Infrastructure.Channels;
using Vinland.Core.Infrastructure.Services;

namespace Vinland.Core.ECS.Services;

public sealed class PositionSyncService
{
    [DI] private GameAspect _aspect;
    [DI] private EntityRegistry _registry;
    [DI] private ProtoWorld _world;
    
    public Dictionary<(int, int), List<long>> EntitiesMap { get; private set; } = new(4096);
    
    public void UpdatePositions(PositionSnapshot snap)
    {
        if (snap.Entities.Count != snap.Positions.Count)
        {
            Log.Error("Snapshot mismatch: {Ids} ids, {Pos} positions",
                snap.Entities.Count, snap.Positions.Count);
            return;
        }

        for (var i = 0; i < snap.Entities.Count; i++)
            UpdatePosition(snap.Entities[i], snap.Positions[i]);
    }
    
    private void UpdatePosition(long id, Vector2 position)
    {
        if (!_registry.TryGet(id, out var packed))
        {
            Log.Warning("Entity {ID} not found, cannot set position", id);
            return;
        }
        
        if (packed.TryUnpack(_world, out var entity))
        {
            ref var pos = ref _aspect.PositionPool.Get(entity);
            
            var oldCell = pos.Value.GetCell();
            var newCell = position.GetCell();

            if (oldCell != newCell)
            {
                RemoveFromCell(oldCell, id);
                AddToCell(newCell, id);
            }
            
            pos.Value = position;
        }
    }
    
    public void AddToCell((int, int) cell, long id)
    {
        if (!EntitiesMap.TryGetValue(cell, out var list))
        {
            list = new List<long>(4);
            EntitiesMap[cell] = list;
        }

        list.Add(id);
    }

    public void RemoveFromCell((int, int) cell, long id)
    {
        if (!EntitiesMap.TryGetValue(cell, out var list)) return;

        var idx = list.IndexOf(id);
        if (idx < 0) return;

        list[idx] = list[^1];
        list.RemoveAt(list.Count - 1);

        if (list.Count == 0) EntitiesMap.Remove(cell);
    }
    
    public void RemoveFromCell(long id)
    {
        if (!_registry.TryGet(id, out var packed) || !packed.TryUnpack(_world, out var entity))
        {
            Log.Warning("Entity {ID} not found, cannot remove from cell", id);
            return;
        }

        if (!_aspect.PositionPool.Has(entity)) return;

        var cell = _aspect.PositionPool.Get(entity).Value.GetCell();
        RemoveFromCell(cell, id);
    }
}