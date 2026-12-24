using Godot;
using Serilog;
using Vinland.Core.Entities;
using Vinland.Godot.Infrastructure;
using Vinland.Godot.Items;

namespace Vinland.Godot.Entities.EntityExtensions;

public interface IItemHolder
{
    public ItemSlot FirstSlot { get; protected set; }
}

public static class ItemHolderExtensions
{
    public static void Equip(this GodotEntity entity, Weapon item)
    {
        if (entity is not IItemHolder holder)
        {
            Log.Warning(
                "Equip failed: {EntityType} (Id={Id}) is not IItemHolder (item {Item})",
                entity.GetType().Name, entity.Id, item);
            return;
        }

        if (holder.FirstSlot == null)
        {
            Log.Warning(
                "Equip failed: FirstSlot is null for {EntityType} (Id={Id}, item {Item})",
                entity.GetType().Name, entity.Id, item);
            return;
        }

        if (!SceneProvider.TryGet(item, out var scene))
        {
            Log.Warning(
                "Equip failed: scene not found for item {Item} on {EntityType} (Id={Id})",
                item, entity.GetType().Name, entity.Id);
            return;
        }

        if (scene.Instantiate() is not GodotItem equipment)
        {
            Log.Warning(
                "Equip failed: scene root is not GodotItem for item {Item} on {EntityType} (Id={Id})",
                item, entity.GetType().Name, entity.Id);
            return;
        }
        
        equipment.Init(entity, item);
        equipment.Owner = entity;
        equipment.Kind = item;
        holder.FirstSlot.Item = equipment;
        
        Log.Debug("{Name} {Id} equipped {Weapon}",
            entity.GetType().Name, entity.Id, item);
    }
}