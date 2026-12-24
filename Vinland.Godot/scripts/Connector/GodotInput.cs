using System.Collections.Generic;
using Godot;
using Vinland.Core.Connectors.Main.Input;
using Vinland.Core.Entities.Controller;
using Vinland.Core.Infrastructure.Channels;
using Vector2 = System.Numerics.Vector2;

namespace Vinland.Godot.Connector;

public class GodotInput(ChannelHub channelHub, Node2D owner, long id) : IInputSource
{
    public long Id { get; set; } = id;
    public ChannelHub Hub { get; set; } = channelHub;
    public Queue<ActionIntent> InputEvents { get; init; } = new();

    public ActionState InputSnapshot()
    {
        var viewport = owner.GetViewport();
        var playerScreenPos = owner.GetGlobalTransformWithCanvas().Origin;
        var mousePos = viewport.GetMousePosition();

        Vector2 dir = new(
            (global::Godot.Input.IsActionPressed("move_right") ? 1f : 0f) - (global::Godot.Input.IsActionPressed("move_left") ? 1f : 0f),
            (global::Godot.Input.IsActionPressed("move_down") ? 1f : 0f) - (global::Godot.Input.IsActionPressed("move_up") ? 1f : 0f)
        );
        
        var lookDir = (mousePos - playerScreenPos).Normalized();
        
        return new ActionState
        {
           MoveDirection = dir.LengthSquared() > 0.01f
               ? Vector2.Normalize(dir)
               : Vector2.Zero,
            LookDirection = lookDir.ToNet()
        };
    }

    public void ReadEvents()
    {
        CheckAction(GameAction.FirstAttack, "attack");
    }

    private void CheckAction(GameAction gameAction, string actionName)
    {
        
        if (global::Godot.Input.IsActionJustPressed(actionName))
            InputEvents.Enqueue(new ActionIntent(Id, gameAction, ActionPhase.Pressed));
        if (global::Godot.Input.IsActionJustReleased(actionName))
            InputEvents.Enqueue(new ActionIntent(Id, gameAction, ActionPhase.Released));
    }
}