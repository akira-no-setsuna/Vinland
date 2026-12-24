namespace Vinland.Core.Entities.Controller;

public readonly record struct ActionIntent(
    long Id,
    GameAction Action,
    ActionPhase Phase
);

public enum GameAction
{
    FirstAttack,
    SecondAttack,
    EnterBlock,
    ExitBlock,
    Dodge,
    Pause
}

public enum ActionPhase : byte
{
    Pressed = 1,
    Released = 2
}