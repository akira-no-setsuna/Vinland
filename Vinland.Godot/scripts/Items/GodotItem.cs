using Godot;
using Vinland.Core.Entities;
using Vinland.Godot.Entities;

namespace Vinland.Godot.Items;

[GlobalClass]
public partial class GodotItem : Node2D
{
    public new GodotEntity Owner { get; set; }
    public Weapon Kind { get; set; }
    public bool IsBusy { get; set; }
    
    [Export] public Node2D Visual;
    [Export] public AnimationPlayer _animationPlayer;
    
    public override void _PhysicsProcess(double delta)
    {
        bool isLookingLeft = Mathf.Cos(GlobalRotation) < 0f;
        Scale = new Vector2(1f, isLookingLeft ? -1f : 1f);
    }
}