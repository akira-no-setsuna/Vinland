using System;
using Godot;
using Serilog;
using Vinland.Core.Entities;
using Vinland.Core.Infrastructure.Channels;
using Vinland.Godot.Connector;
using Vinland.Godot.Infrastructure;

namespace Vinland.Godot.Entities;

[GlobalClass]
public partial class GodotEntity : CharacterBody2D
{
    public long Id { get; private set; }
    public EntityKind Kind { get; private set; }
    
    [Export] private AnimatedSprite2D _sprite;
    [Export] private Node2D _pivot;
    
    protected ChannelHub Hub;
    protected Vector2 LookDirection;

    private bool _isInitialized;
    public void Init(long id, EntityKind kind, ChannelHub channelHub)
    {
        Id = id;
        Kind = kind;
        Hub = channelHub;
        
        _isInitialized = true;
    }
    
    public override void _Ready()
    {
        if (!_isInitialized)
            Log.Error("Godot Entity not initialized");
    }
    
    public override void _PhysicsProcess(double delta)
    {
        MoveAndSlide();
        Hub.ActionStates.TryGetValue(Id, out var state);
        LookDirection = state.LookDirection.ToGodot();
        
        _pivot.Rotation = LookDirection.Angle();
        _sprite.FlipH = LookDirection.X < 0;
    }
}

