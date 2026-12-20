using System.Collections.Generic;
using Godot;
using Serilog;
using Vinland.Core.Connectors.Main;
using Vinland.Core.Entities;
using Vinland.Core.Infrastructure.Channels;
using Vinland.Godot.Connector;
using Vinland.Godot.Entities;
using Vinland.Godot.Entities.EntityExtensions;
using Vinland.Godot.Infrastructure;
using Player = Vinland.Godot.Entities.Player;

namespace Vinland.Godot.Main;

public class GodotMainManager(ChannelHub hub, Node2D level)
    : MainManager(hub)
{

    protected override void Spawn(SpawnCommand spawn)
    {
        if (!SceneProvider.TryGet(spawn.Kind, out var scene))
        {
            Log.Warning("Scene not found for {Name}", spawn.Kind);
            return;
        }

        var instance = scene.Instantiate();

        if (instance is not Node2D node2D)
        {
            Log.Warning(
                "Scene '{Name}' root {Type} is not Node2D)", 
                spawn.Kind, instance.GetType().Name);
            instance.QueueFree();
            return;
        }

        node2D.Position = spawn.Position.ToGodot();


        if (instance is GodotEntity entity)
        {
            entity.Init(spawn.Id, hub);
            
            level.AddChild(node2D);
            GodotEntityRegistry.TryAdd(spawn.Id, entity);
            Log.Debug("{Name} {Id} added to scene", spawn.Kind, spawn.Id);
        }
        else
        {
            Log.Warning(
                "Scene {Name} root {Type} is not GodotEntity",
                spawn.Kind,instance.GetType().Name);
        }
    }

    protected override void Despawn(DespawnCommand despawn)
    {
        Log.Verbose("DespawnCommand is not implemented");
    }

    protected override void PositionSnapshot(PositionSnapshot snapshot)
    {
        Log.Verbose("PositionSnapshot is not implemented");
    }
    
    protected override void Equip(EquipCommand equip)
    {
        if (!GodotEntityRegistry.TryGet(equip.OwnerId, out var entity))
        {
            Log.Warning("Entity {OwnerId} not found", equip.OwnerId);
            return;
        }

        if (entity is not IItemHolder holder)
        {
            Log.Warning(
                "{Name} {OwnerId} ({Type}) is not IItemHolder",
                entity.Name, equip.OwnerId, entity.GetType().Name);
            return;
        }

        holder.Equip(equip.Weapon);
    }
    
}