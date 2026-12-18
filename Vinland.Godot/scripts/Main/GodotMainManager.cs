using System.Collections.Generic;
using Godot;
using Serilog;
using Vinland.Core.Connectors.Main;
using Vinland.Core.Infrastructure.Channels;
using Vinland.Godot.Connector;

namespace Vinland.Godot.Main;

public class GodotMainManager(ChannelHub hub, Node2D level, Dictionary<long, CharacterBody2D> entitiesBody)
    : MainManager(hub)
{
    private readonly Dictionary<string, PackedScene> _sceneCache = new();

    protected override void FixedUpdate(float deltaTime)
    {
    }

    protected override void Spawn(SpawnCommand spawn)
    {
        var kind = spawn.Kind.ToString().ToLowerInvariant();

        if (!_sceneCache.TryGetValue(kind, out var scene))
        {
            var path = $"res://scenes/{kind}.tscn";
            scene = GD.Load<PackedScene>(path);
            _sceneCache[kind] = scene;
        }

        var instance = scene.Instantiate<CharacterBody2D>();
        instance.Position = spawn.Position.ToGodot();

        level.AddChild(instance);
        entitiesBody.Add(spawn.Id, instance);

        Log.Debug($"Entity {spawn.Id} added to scene");
    }

    protected override void Despawn(DespawnCommand despawn)
    {
        Log.Verbose("DespawnCommand is not implemented");
    }

    protected override void PositionSnapshot(PositionSnapshot snapshot)
    {
        Log.Verbose("PositionSnapshot is not implemented");
    }
}