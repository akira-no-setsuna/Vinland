using System.Collections.Generic;
using Godot;
using Vinland.Core.Connectors.Main.Input;
using Vinland.Core.Entities.Controller;
using Vinland.Core.Infrastructure.Channels;

namespace Vinland.Godot.Connector;

public class GodotInput(ChannelHub channelHub, Node2D owner, long id) : IInputSource
{
    public long Id { get; } = id;
    public ChannelHub Hub { get; set; } = channelHub;
    public Queue<ActionIntent> InputEvents { get; init; } = new();

    public ActionState InputSnapshot()
    {
        var viewport = owner.GetViewport();
        var playerScreenPos = owner.GetGlobalTransformWithCanvas().Origin;
        var mousePos = viewport.GetMousePosition();

        var lookDir = (mousePos - playerScreenPos).Normalized();

        return new ActionState
        {
            MoveUp = Input.IsActionPressed("move_up"),
            MoveDown = Input.IsActionPressed("move_down"),
            MoveLeft = Input.IsActionPressed("move_left"),
            MoveRight = Input.IsActionPressed("move_right"),
            
            LookDirection = lookDir.ToNet()
        };
    }

    void IInputSource.ReadEvents()
    {
        CheckAction(GameAction.FirstAttack, "attack");
    }

    private void CheckAction(GameAction gameAction, string actionName)
    {
        if (Input.IsActionJustPressed(actionName))
            InputEvents.Enqueue(new ActionIntent(Id, gameAction, ActionPhase.Pressed));
        if (Input.IsActionJustReleased(actionName))
            InputEvents.Enqueue(new ActionIntent(Id, gameAction, ActionPhase.Released));
    }
}