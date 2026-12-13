namespace Vinland.Core.Entities.Controller;

public readonly record struct ActionIntent(
    long Id,
    GameAction Action,
    ActionPhase Phase
);

public enum GameAction : byte
{
    Attack = 1,
    Dodge = 2,
    Pause = 3
}

public enum ActionPhase : byte
{
    Pressed = 1,
    Released = 2
}