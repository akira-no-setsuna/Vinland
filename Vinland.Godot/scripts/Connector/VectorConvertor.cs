using Vector2GD = Godot.Vector2;
using Vector2Net = System.Numerics.Vector2;

namespace Vinland.Godot.Connector;

public static class VectorConvertor
{
    public const float PPM = 16f;

    public static Vector2GD ToGodot(this Vector2Net v)
    {
        return new Vector2GD(v.X * PPM, v.Y * PPM);
    }

    public static Vector2Net ToNet(this Vector2GD v)
    {
        return new Vector2Net(v.X / PPM, v.Y / PPM);
    }
    
    public static Vector2GD ToGodotDir(this Vector2Net v) => new(v.X, v.Y);

    public static Vector2Net ToNetDir(this Vector2GD v) => new(v.X, v.Y);
}
