using System.Collections.Generic;

namespace Vinland.Godot.Entities;

public static class GodotEntityRegistry
{
    private static Dictionary<long, GodotEntity> _entities = new();

    public static bool TryAdd(long id, GodotEntity entity)
    {
        return _entities.TryAdd((long)id, entity);
    }

    public static bool TryGet(long id, out GodotEntity entity)
    {
        return _entities.TryGetValue(id, out entity);
    }

    public static bool Remove(long id)
    {
        return _entities.Remove(id);
    }
    
    public static Dictionary<long, GodotEntity> Current() => _entities;
    public static void Clear() => _entities.Clear();
}