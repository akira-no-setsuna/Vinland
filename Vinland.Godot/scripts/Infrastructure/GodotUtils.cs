using Godot;

namespace Vinland.Godot.Infrastructure;

public static class GodotUtils
{
    public static void ClearChildren(this Node node)
    {
        foreach (var child in node.GetChildren())
        {
            child.QueueFree();
        }
    }
}