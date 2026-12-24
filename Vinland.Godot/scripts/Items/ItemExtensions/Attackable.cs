using System.Collections.Generic;
using Godot;
using Serilog;
using Vinland.Core.Infrastructure.Channels;
using Vinland.Godot.Entities;

namespace Vinland.Godot.Items.ItemExtensions;

public interface IAttackable
{
    string AttackName { get; }
}

public static class AttackableExtensions
{
    private const float BLADE_ANGLE_OFFSET = 0f;
    private const float HIT_TOLERANCE_RADIANS = 0.26f;
    private const float MIN_HANDLE_RADIUS = 12f;
    private const float MIN_SWING_DELTA_RADIANS = 0.03f;
    private const float MIN_REVERSAL_DELTA_RADIANS = 0.03f;
    
    public static async void Attack(this GodotItem item)
    {
        if (item is not IAttackable attackable)
        {
            Log.Warning(
                "{Name} attack failed: {EntityType} is not IAttackable",
                item.Name, item.GetType().Name);
            return;
        }

        if (item._animationPlayer == null)
        {
            Log.Warning(
                "Animation failed: Player is null for {EntityType} (item {Item})",
                item.GetType().Name, item.Name);
            return;
        }

        if (item.IsBusy)
            return;

        var area = item.GetNodeOrNull<Area2D>("Area2D");
        if (area == null)
        {
            Log.Warning("Attack failed: Area2D not found on {Item}", item.Name);
            return;
        }

        Node2D animatedNode = item.Visual?.GetNodeOrNull<Sprite2D>("Sprite2D") ?? item.Visual;
        if (animatedNode == null)
        {
            Log.Warning("Attack failed: Animated visual node not found on {Item}", item.Name);
            return;
        }

        item.IsBusy = true;
        var hitTargets = new HashSet<Node>();

        try
        {
            // Анимация теперь сама управляет area.Monitoring (включает в начале и выключает в конце)
            item._animationPlayer.Play(attackable.AttackName);

            await item.ToSignal(item.GetTree(), SceneTree.SignalName.PhysicsFrame);
            await item.ToSignal(item.GetTree(), SceneTree.SignalName.PhysicsFrame);

            float prevBladeAngle = GetBladeDirection(animatedNode).Angle();
            float swingDirection = 0f;
            bool swingActive = false;
            bool swingFinished = false;

            while (item.IsInsideTree() && item._animationPlayer.IsPlaying())
            {
                await item.ToSignal(item.GetTree(), SceneTree.SignalName.PhysicsFrame);
                
                if (swingFinished)
                    continue;

                Vector2 bladeDir = GetBladeDirection(animatedNode);
                float currentBladeAngle = bladeDir.Angle();
                float deltaAngle = Mathf.AngleDifference(prevBladeAngle, currentBladeAngle);
                prevBladeAngle = currentBladeAngle;

                if (!swingActive)
                {
                    if (Mathf.Abs(deltaAngle) > MIN_SWING_DELTA_RADIANS)
                    {
                        swingDirection = Mathf.Sign(deltaAngle);
                        swingActive = true;
                    }
                }
                else if (deltaAngle * swingDirection < -MIN_REVERSAL_DELTA_RADIANS)
                {
                    swingFinished = true;
                    continue;
                }
                
                if (swingActive && area.Monitoring)
                    ProcessOverlaps(area, item, currentBladeAngle, swingDirection, hitTargets);
            }
        }
        finally
        {
            item.IsBusy = false;
            area.Monitoring = false;
        }
    }

    private static Vector2 GetBladeDirection(Node2D animatedNode)
    {
        Vector2 dir = animatedNode.GlobalTransform.X.Normalized();
        return dir.Rotated(BLADE_ANGLE_OFFSET);
    }

    private static void ProcessOverlaps(
        Area2D area,
        GodotItem item,
        float currentBladeAngle,
        float swingDirection,
        HashSet<Node> hitTargets)
    {
        Vector2 handlePos = item.GlobalPosition;

        foreach (Node2D body in area.GetOverlappingBodies())
            TryHit(body, item, handlePos, currentBladeAngle, swingDirection, hitTargets);

        foreach (Area2D otherArea in area.GetOverlappingAreas())
            TryHit(otherArea, item, handlePos, currentBladeAngle, swingDirection, hitTargets);
    }

    private static void TryHit(
        Node2D target,
        GodotItem item,
        Vector2 handlePos,
        float currentBladeAngle,
        float swingDirection,
        HashSet<Node> hitTargets)
    {
        if (hitTargets.Contains(target))
            return;
        
        long ownerId = item.Owner?.Id ?? -1;
        
        if (target is GodotEntity targetEntity && targetEntity.Id == ownerId)
        {
            return;
        }

        Vector2 toTarget = target.GlobalPosition - handlePos;
        if (toTarget.LengthSquared() < MIN_HANDLE_RADIUS * MIN_HANDLE_RADIUS)
            return;

        float targetAngle = toTarget.Angle();
        float angleDiff = Mathf.AngleDifference(currentBladeAngle, targetAngle);

        if (swingDirection != 0f)
        {
            if (swingDirection > 0f && angleDiff < -HIT_TOLERANCE_RADIANS)
                return;

            if (swingDirection < 0f && angleDiff > HIT_TOLERANCE_RADIANS)
                return;
        }

        if (!hitTargets.Add(target))
            return;
        
        if (target is GodotEntity entity)
        {
            item.Owner?.Hub.Logic.Writer.TryWrite(new Hit(entity.Id, item.Owner.Id, item.Kind));
            
            Log.Debug(
                "{OwnerName} {OwnerId} hit {TargetName} {TargetId} with {ItemName}",
                item.Owner?.Kind.ToString() ?? "Unknown",
                ownerId,
                entity.Kind,
                entity.Id,
                item.Kind
            );
        }
    }
}