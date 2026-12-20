namespace Vinland.Core.Entities.Controller;

public readonly record struct ActionState(
    bool MoveLeft,
    bool MoveRight,
    bool MoveUp,
    bool MoveDown,
    
    Vector2 LookDirection
)
{
    public Vector2 MoveDirection
    {
        get
        {
            Vector2 dir = new(
                (MoveRight ? 1f : 0f) - (MoveLeft ? 1f : 0f),
                (MoveDown ? 1f : 0f) - (MoveUp ? 1f : 0f)
            );

            return dir.LengthSquared() > 0
                ? Vector2.Normalize(dir)
                : Vector2.Zero;
        }
        init
        {
            const float threshold = 0.01f;
            MoveLeft = value.X < -threshold;
            MoveRight = value.X > threshold;
            MoveUp = value.Y < -threshold;
            MoveDown = value.Y > threshold;
        }
    }
}