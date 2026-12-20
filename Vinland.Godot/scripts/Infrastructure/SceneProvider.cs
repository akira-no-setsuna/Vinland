using System;
using System.Collections.Generic;
using Godot;

namespace Vinland.Godot.Infrastructure;

public static class SceneProvider
{
    private static readonly Dictionary<string, PackedScene> _sceneCache = new(StringComparer.OrdinalIgnoreCase);

    public static bool TryGet<TId>(TId id, out PackedScene scene)
    {
        var key = id?.ToString()?.ToLowerInvariant();
        
        if (string.IsNullOrWhiteSpace(key))
        {
            scene = null;
            return false;
        }
        
        if (_sceneCache.TryGetValue(key, out scene))
            return true;

        var path = $"res://scenes/{key}.tscn";
        
        if (!ResourceLoader.Exists(path))
            return false;

        scene = GD.Load<PackedScene>(path);
        if (scene == null)
            return false;

        _sceneCache[key] = scene;
        return true;
    }

    public static void Clear() => _sceneCache.Clear();
}