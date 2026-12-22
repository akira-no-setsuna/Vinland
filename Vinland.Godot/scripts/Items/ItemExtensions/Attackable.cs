using Godot;
using Serilog;
using Vinland.Core.Entities;
using Vinland.Godot.Entities;
using Vinland.Godot.Entities.EntityExtensions;
using Vinland.Godot.Infrastructure;

namespace Vinland.Godot.Items.ItemExtensions;

public interface IAttackable
{
    string AttackName { get; }
}

public static class AttackableExtensions
{
    public static void Attack(this GodotItem item)
    {
        if (item is not IAttackable attackable)
        {
            Log.Warning(
                "{Name} attack failed: {EntityType} is not IAttackable",
                item.Name, item.GetType().Name);
            return;
        }

        if (item._player == null)
        {
            Log.Warning(
                "Animation failed: Player is null for {EntityType} (item {Item})",
                item.GetType().Name, item.Name);
            return;
        }

        item._player.Play(attackable.AttackName);
    }
}