using ConcurrentCollections;
using Godot;
using Serilog;

namespace Vinland.Godot.Entities.EntityExtensions;

public partial class ObserverArea : Area2D
{
    public float Radius { get; set; } = 10f;
    public float Interval { get; set; } = 0.2f;
    public ConcurrentHashSet<long> Targets { get; set; } = new();

    private readonly ConcurrentHashSet<long> _candidates = new();

    private GodotEntity _owner = null!;
    private double _visibilityAccumulator;

    public override void _Ready()
    {
        _owner = GetParent<GodotEntity>();

        if (Radius <= 0f)
        {
            Log.Warning("Observer {ObserverName} {ObserverId} has non-positive Radius {Radius}; area will not detect anything",
                _owner.Kind, _owner.Id, Radius);
        }

        var shape = new CircleShape2D { Radius = Radius };
        var collision = new CollisionShape2D { Shape = shape };
        AddChild(collision);

        CollisionMask = 1 << 0;

        BodyEntered += OnBodyEntered;
        BodyExited += OnBodyExited;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_candidates.Count == 0)
            return;

        _visibilityAccumulator += delta;
        if (_visibilityAccumulator < Interval)
            return;

        _visibilityAccumulator -= Interval;

        foreach (var id in _candidates)
        {
            if (!GodotEntityRegistry.TryGet(id, out var entity))
            {
                _candidates.TryRemove(id);
                if (Targets.TryRemove(id))
                    Log.Debug("Observer {ObserverName} {ObserverId} dropped missing target {TargetId}",
                        _owner.Kind, _owner.Id, id);
                continue;
            }

            if (HasLineOfSight(entity))
            {
                if (Targets.Add(id))
                    Log.Debug("Observer {ObserverName} {ObserverId} acquired target {TargetName} {TargetId}",
                        _owner.Kind, _owner.Id, entity.Kind, entity.Id);
            }
            else
            {
                if (Targets.TryRemove(id))
                    Log.Debug("Observer {ObserverName} {ObserverId} lost target {TargetName} {TargetId} (LOS)",
                        _owner.Kind, _owner.Id, entity.Kind, entity.Id);
            }
        }
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is not GodotEntity entity || entity == _owner)
            return;
        
        _candidates.Add(entity.Id);
    }

    private void OnBodyExited(Node2D body)
    {
        if (body is not GodotEntity entity || entity == _owner)
            return;

        _candidates.TryRemove(entity.Id);

        if (Targets.TryRemove(entity.Id))
            Log.Debug("Observer {ObserverName} {ObserverId} lost target {TargetName} {TargetId} (exit)",
                _owner.Kind, _owner.Id, entity.Kind, entity.Id);
    }

    private bool HasLineOfSight(CharacterBody2D target)
    {
        var spaceState = GetWorld2D().DirectSpaceState;
        
        var query = PhysicsRayQueryParameters2D.Create(GlobalPosition, target.GlobalPosition);

        query.Exclude = [_owner.GetRid()];
        query.CollideWithAreas = false;
        query.CollideWithBodies = true;

        var hit = spaceState.IntersectRay(query);
        
        return hit.Count == 0 || hit["collider"].As<GodotObject>() == target;
    }
}