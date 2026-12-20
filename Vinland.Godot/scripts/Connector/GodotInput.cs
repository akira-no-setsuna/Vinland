using Godot;
using Vinland.Core.Connectors.Input;
using Vinland.Core.Entities.Controller;
using Vinland.Core.Infrastructure.Channels;

namespace Vinland.Godot.Connector;

public class GodotInputSource(ChannelHub channelHub, Node2D owner, long id) : InputSource(channelHub, id)
{
    protected override ActionState ReadSnapshot()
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
            
            // Поменяй LookDirection на имя твоего поля в ActionState
            // Если в Core ось Y направлена вверх, поставь -lookDir.Y
            LookDirection = new System.Numerics.Vector2(lookDir.X, lookDir.Y)
        };
    }

    protected override void ReadEvents()
    {
        CheckAction(GameAction.Attack, "attack");
    }

    private void CheckAction(GameAction gameAction, string actionName)
    {
        if (Input.IsActionJustPressed(actionName))
            InputEvents.Enqueue(new ActionIntent(Id, gameAction, ActionPhase.Pressed));

        if (Input.IsActionJustReleased(actionName))
            InputEvents.Enqueue(new ActionIntent(Id, gameAction, ActionPhase.Released));
    }
}