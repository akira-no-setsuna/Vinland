namespace Vinland.Core.Entities.Controller;

public readonly record struct ActionState(
    Vector2 MoveDirection,
    Vector2 LookDirection
);