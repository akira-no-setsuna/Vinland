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
    public ChannelHub Hub  { get; private set; }
    
    [Export] private AnimatedSprite2D _sprite;
    [Export] private Node2D _pivot;
    
    protected Vector2 LookDirection;

    private float durationSeconds = 0.2f;
    private Vector2 _knockbackVelocity = Vector2.Zero;
    private float _knockbackDeceleration;
    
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
        Velocity += _knockbackVelocity;
        MoveAndSlide();
        
        if (_knockbackVelocity != Vector2.Zero)
        {
            _knockbackVelocity = _knockbackVelocity.MoveToward(
                Vector2.Zero, 
                _knockbackDeceleration * (float)delta
            );
        }
            
        Hub.ActionStates.TryGetValue(Id, out var state);
        LookDirection = state.LookDirection.ToGodot();
        
        _pivot.Rotation = LookDirection.Angle();
        _sprite.FlipH = LookDirection.X < 0;
    }
    
    public void ApplyKnockback(Vector2 direction, float distanceMeters)
    {
        if (distanceMeters <= 0f || durationSeconds <= 0f)
            return;

        float distancePixels = distanceMeters * VectorConvertor.PPM;
        float initialSpeed = (2f * distancePixels) / durationSeconds;

        _knockbackDeceleration = initialSpeed / durationSeconds;
        _knockbackVelocity = direction.Normalized() * initialSpeed;
    }
}
