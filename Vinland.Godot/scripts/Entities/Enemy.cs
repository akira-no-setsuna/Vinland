using Godot;
using Vinland.Core.Entities.Controller;
using Vinland.Godot.Connector;
using Vinland.Godot.Entities.EntityExtensions;
using Vector2 = System.Numerics.Vector2;

namespace Vinland.Godot.Entities;

public partial class Enemy : GodotEntity, IAgent
{
    [Export] public NavigationAgent2D Agent { get; set; }

    public override void _PhysicsProcess(double delta)
    {
        if (Agent == null) return;

        var direction = (Agent.GetNextPathPosition() - GlobalPosition).Normalized();

        Hub.ActionStates[Id] = new ActionState
        {
            MoveDirection = direction.ToNetDir()
        };

        base._PhysicsProcess(delta);
    }
}