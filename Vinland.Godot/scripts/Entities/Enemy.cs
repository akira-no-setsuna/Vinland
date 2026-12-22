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
        Hub.ActionStates[Id] = new ActionState
        {
            MoveDirection = Vector2.Normalize((Agent.GetNextPathPosition() - GlobalPosition).ToNet())
        };
        base._PhysicsProcess(delta);
    }
}