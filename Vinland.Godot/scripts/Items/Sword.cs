using Godot;
using Vinland.Godot.Items.ItemExtensions;

namespace Vinland.Godot.Items;

[GlobalClass]
public partial class Sword : GodotItem, IAttackable
{
    public string AttackName { get; } = "sword_swing";

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
    }
}