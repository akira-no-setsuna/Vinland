using Godot;

namespace Vinland.Godot.Items;

public partial class GodotItem : Node2D
{
    [Export] private Node2D _visual;
    [Export] public AnimationPlayer _player;

    public override void _PhysicsProcess(double delta)
    {
        bool isLookingLeft = Mathf.Cos(GlobalRotation) < 0f;
        _visual.Scale = new Vector2(-1f, isLookingLeft ? -1f : 1f);
    }
}