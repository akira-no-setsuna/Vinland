using Godot;
using Vinland.Core.Infrastructure.Channels;
using Vinland.Godot.Connector;
using Vinland.Godot.Entities.EntityExtensions;

namespace Vinland.Godot.Entities;

public partial class Player : GodotEntity, IItemHolder
{
    [Export] public Node2D FirstSlot { get; set; }
    
    private GodotInput _input;

    public override void _Ready()
    {
        base._Ready();
        _input = new GodotInput(Hub, this, Id);
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        _input.Update();
    }
}