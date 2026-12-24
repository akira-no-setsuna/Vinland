using Godot;
using Serilog;
using Vinland.Core.Infrastructure.Channels;

namespace Vinland.Godot.Entities.EntityExtensions;

public interface IAgent
{
    NavigationAgent2D Agent { get; set; }
}

public static class AgentExtensions
{
    private const float DefaultMoveSpeed = 16.0f;
    
    public static void ApplyNavigation(this GodotEntity entity, float speed = DefaultMoveSpeed)
    { 
        if (entity is not IAgent agent)
        {
            Log.Warning(
                "ApplyNavigation failed: {EntityType} (Id={Id}) is not IAgent",
                entity.GetType().Name, entity.Id);
            return;
        }

        if (agent.Agent == null)
        {
            Log.Warning(
                "ApplyNavigation failed: Agent is null for {EntityType} (Id={Id})",
                entity.GetType().Name, entity.Id);
            return;
        }

        if (agent.Agent.IsNavigationFinished())
            return;

        var nextPathPosition = agent.Agent.GetNextPathPosition();
        var direction = (nextPathPosition - entity.GlobalPosition).Normalized();
        
        entity.Velocity = direction * speed;
    }
    
    public static void SetTarget(this GodotEntity entity, GodotEntity target)
    {
        if (target == null)
        {
            Log.Warning(
                "SetTarget failed: target is null for {EntityType} (Id={Id})",
                entity.GetType().Name, entity.Id);
            return;
        }

        entity.SetTarget(target.GlobalPosition);
    }

    public static void SetTarget(this GodotEntity entity, Vector2 position)
    {
        if (entity is not IAgent agent)
        {
            Log.Warning(
                "SetTarget failed: {EntityType} (Id={Id}) is not IAgent",
                entity.GetType().Name, entity.Id);
            return;
        }

        if (agent.Agent == null)
        {
            Log.Warning(
                "SetTarget failed: Agent is null for {EntityType} (Id={Id})",
                entity.GetType().Name, entity.Id);
            return;
        }

        agent.Agent.TargetPosition = position;

        Log.Verbose("{Name} {Id} set navigation target to {Position}",
            entity.GetType().Name, entity.Id, position);
    }
}