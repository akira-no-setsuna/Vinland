using Vinland.Core.Connectors.Input;
using Vinland.Core.Entities.Controller;
using Vinland.Core.Infrastructure.Channels;

namespace Vinland.Godot.Connector.Input;

public class GodotInputSource(ChannelHub channelHub, long id) : InputSource(channelHub, id)
{
    protected override ActionState ReadSnapshot() 
    {
        return new ActionState
        {
            MoveUp = global::Godot.Input.IsActionPressed("move_up"),
            MoveDown = global::Godot.Input.IsActionPressed("move_down"),
            MoveLeft = global::Godot.Input.IsActionPressed("move_left"),
            MoveRight = global::Godot.Input.IsActionPressed("move_right")
        };
    }

    protected override void ReadEvents()
    {
        CheckAction(GameAction.Attack, "attack");
    }

    private void CheckAction(GameAction gameAction, string actionName)
    {
        if (global::Godot.Input.IsActionJustPressed(actionName))
            InputEvents.Enqueue(new ActionIntent(Id, gameAction, ActionPhase.Pressed));

        if (global::Godot.Input.IsActionJustReleased(actionName))
            InputEvents.Enqueue(new ActionIntent(Id, gameAction, ActionPhase.Released));
    }
}