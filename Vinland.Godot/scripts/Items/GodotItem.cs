using Godot;
using Serilog;
using Vinland.Core.Entities;
using Vinland.Core.Infrastructure.Channels;
using Vinland.Godot.Entities;

namespace Vinland.Godot.Items;

[GlobalClass]
public partial class GodotItem : Node2D
{
    public new GodotEntity Owner { get; set; }
    public Weapon Kind { get; set; }
    public bool IsBusy { get; set; }
    
    [Export] public Node2D Visual;
    [Export] public AnimationPlayer _animationPlayer;
    
    private bool _isInitialized;

    public void Init(GodotEntity owner, Weapon kind)
    {
        Owner = owner;
        Kind = kind;
        
        _isInitialized = true;
    }
    
    public override void _Ready()
    {
        if (!_isInitialized)
            Log.Error("Godot Entity not initialized");
    }
    
    public override void _PhysicsProcess(double delta)
    {
        bool isLookingLeft = Mathf.Cos(GlobalRotation) < 0f;
        Scale = new Vector2(1f, isLookingLeft ? -1f : 1f);
    }
}