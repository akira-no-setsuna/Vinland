using Godot;
using Serilog;
using Vinland.Core.Entities;
using Vinland.Godot.Infrastructure;

namespace Vinland.Godot.Entities.EntityExtensions;

public interface IItemHolder
{
    Node2D FirstSlot { get; set; }
}

public static class ItemHolderExtensions
{
    public static void Equip(this IItemHolder holder, Weapon item)
    {
        if (holder is not GodotEntity entity)
        {
            Log.Warning(
                "Equip failed: holder {HolderType} is not a GodotEntity (item {Item})",
                holder?.GetType().Name ?? "null",
                item);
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
        
        if (scene.Instantiate() is not Node2D equipment)
        {
            Log.Warning(
                "Equip failed: scene root is not Node2D for item {Item} on {EntityType} (Id={Id})",
                item, entity.GetType().Name, entity.Id);
            return;
        }
        
        holder.FirstSlot.ClearChildren();
        holder.FirstSlot.AddChild(equipment);

        Log.Debug("{Name} {Id} equipped {Weapon}",
            entity.GetType().Name, entity.Id, item);
    }
}