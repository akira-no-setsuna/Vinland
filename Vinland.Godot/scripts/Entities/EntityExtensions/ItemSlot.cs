using Godot;
using Vinland.Godot.Infrastructure;
using Vinland.Godot.Items;

namespace Vinland.Godot.Entities.EntityExtensions;

[GlobalClass]
public partial class ItemSlot : Node2D
{
    public GodotItem Item
    {
        get;
        set
        {
            field = value; 
            this.ClearChildren();
            AddChild(value);
        }
    }
}