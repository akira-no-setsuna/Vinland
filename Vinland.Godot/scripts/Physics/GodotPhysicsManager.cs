using System.Collections.Generic;
using System.Linq;
using Godot;
using Serilog;
using Vinland.Core.Connectors.Physics;
using Vinland.Core.Infrastructure.Channels;
using Vinland.Godot.Connector;
using Vinland.Godot.Entities;
using Vinland.Godot.Infrastructure;
using Vector2 = System.Numerics.Vector2;

namespace Vinland.Godot.Physics;

public class PhysicsConnector(ChannelHub hub, Node2D level) : Core.Connectors.Physics.PhysicsManager(hub)
{
    private const float MIN_RAYCAST_DISTANCE_SQ = 0.001f;
    private const ulong REPORT_INTERVAL_MS = 5_000;

    // Set Velocity: Registry miss
    private readonly Dictionary<long, int> _missingSetVelocity = new();
    private ulong _lastSetVelocityReportMs = 0;

    // Set Velocity: Skip
    private readonly HashSet<long> _missingRayCastOrigins = new();
    private readonly HashSet<long> _missingRayCastTargets = new();
    private int _skippedOriginsAcc;
    private int _skippedTargetsAcc;
    private int _degenerateRaysAcc;
    private ulong _lastRayCastReportMs = 0;

    public override void FixedUpdate(float deltaTime)
    {
        foreach (var entry in GodotEntityRegistry.Current())
        {
            if (!GodotObject.IsInstanceValid(entry.Value))
                continue;

            var body = entry.Value;
            var agent = body.GetNodeOrNull<NavigationAgent2D>("NavigationAgent2D");

            if (agent != null && !agent.IsNavigationFinished())
            {
                var nextPathPosition = agent.GetNextPathPosition();
                var direction = (nextPathPosition - body.GlobalPosition).Normalized();
                body.Velocity = direction * 16.0f;
            }

            body.MoveAndSlide();
        }
    }

    protected override PositionSnapshot PositionSnapshot()
    {
        List<long> entities = new();
        List<Vector2> positions = new();

        foreach (var entity in GodotEntityRegistry.Current())
        {
            entities.Add(entity.Key);
            positions.Add(entity.Value.Position.ToNet());
        }

        return new PositionSnapshot(entities, positions);
    }

    protected override void Spawn(SpawnCommand spawn) =>
        Log.Verbose("SpawnCommand is not implemented");

    protected override void Despawn(DespawnCommand despawn) =>
        Log.Verbose("DespawnCommand is not implemented");

    protected override void SetVelocity(SetVelocity cmd)
    {
        if (!GodotEntityRegistry.TryGet(cmd.Id, out var entityBody))
        {
            RecordMissingSetVelocity(cmd.Id);
            return;
        }

        if (!GodotObject.IsInstanceValid(entityBody))
        {
            GodotEntityRegistry.Remove(cmd.Id);
            Log.Warning(
                "SetVelocity: entity {Id} was in registry but Godot body is invalid — " +
                "removed from registry (possible lifecycle leak)",
                cmd.Id);
            return;
        }

        entityBody.Velocity = cmd.Velocity.ToGodot();

        if (_missingSetVelocity.Remove(cmd.Id, out var prevCount))
        {
            Log.Debug(
                "SetVelocity: entity {Id} recovered after {Misses} missed ticks",
                cmd.Id, prevCount);
        }
    }

    private void RecordMissingSetVelocity(long id)
    {
        _missingSetVelocity.TryGetValue(id, out var c);
        _missingSetVelocity[id] = c + 1;

        var now = Time.GetTicksMsec();
        if (_lastSetVelocityReportMs != 0 &&
            now - _lastSetVelocityReportMs < REPORT_INTERVAL_MS)
            return;

        _lastSetVelocityReportMs = now;

        var ids = string.Join(", ", _missingSetVelocity.Keys.OrderBy(x => x));
        var counts = string.Join(", ",
            _missingSetVelocity.OrderBy(kv => kv.Key)
                               .Select(kv => $"{kv.Key}×{kv.Value}"));

        Log.Warning(
            "SetVelocity: {Count} entities not found in body registry " +
            "(physics is processing commands before main thread has added the " +
            "entity to GodotEntityRegistry). IDs: [{Ids}]. Misses since last report: {Counts}",
            _missingSetVelocity.Count, ids, counts);

        Log.Verbose(
            "SetVelocity missing entity ID → miss-count: {Details}",
            _missingSetVelocity);

        _missingSetVelocity.Clear();
    }
    
    protected override void RayCast(RayCastRequest request)
    {
        if (request.Requests.Count == 0)
            return;

        var spaceState = level.GetWorld2D().DirectSpaceState;
        var results = new List<RayCastResult>(request.Requests.Count);

        var raysCast = 0;

        foreach (var rc in request.Requests)
        {
            if (!GodotEntityRegistry.TryGet(rc.Origin, out var originBody))
            {
                _skippedOriginsAcc++;
                _missingRayCastOrigins.Add(rc.Origin);
                results.Add(new RayCastResult(rc.Origin, new List<long>()));
                continue;
            }

            if (!GodotObject.IsInstanceValid(originBody))
            {
                _skippedOriginsAcc++;
                _missingRayCastOrigins.Add(rc.Origin);
                Log.Warning(
                    "RayCast origin {Id} present in registry but Godot body is invalid — " +
                    "skipping request (possible lifecycle leak)",
                    rc.Origin);
                results.Add(new RayCastResult(rc.Origin, new List<long>()));
                continue;
            }

            var from = originBody.GlobalPosition;
            var visible = new List<long>(rc.Targets.Count);

            foreach (var targetId in rc.Targets)
            {
                if (!GodotEntityRegistry.TryGet(targetId, out var targetBody))
                {
                    _skippedTargetsAcc++;
                    _missingRayCastTargets.Add(targetId);
                    continue;
                }

                if (!GodotObject.IsInstanceValid(targetBody))
                {
                    _skippedTargetsAcc++;
                    _missingRayCastTargets.Add(targetId);
                    GodotEntityRegistry.Remove(targetId);
                    Log.Warning(
                        "RayCast target {Id} present in registry but Godot body is invalid — " +
                        "removed from registry",
                        targetId);
                    continue;
                }

                var to = targetBody.GlobalPosition;

                if (from.DistanceSquaredTo(to) <= MIN_RAYCAST_DISTANCE_SQ)
                {
                    _degenerateRaysAcc++;
                    visible.Add(targetId);
                    continue;
                }

                var query = PhysicsRayQueryParameters2D.Create(from, to);
                query.Exclude = [originBody.GetRid()];
                query.CollideWithAreas = false;
                query.CollideWithBodies = true;

                raysCast++;
                var hit = spaceState.IntersectRay(query);

                if (hit.Count == 0 || hit["rid"].AsRid() == targetBody.GetRid())
                    visible.Add(targetId);
            }

            results.Add(new RayCastResult(rc.Origin, visible));
        }
        
        hub.Logic.Writer.TryWrite(new RayCastResponse(results));

        FlushRayCastReportIfDue(raysCast, request.Requests.Count);
    }

    private void FlushRayCastReportIfDue(int raysCastInBatch, int requestsInBatch)
    {
        if (_skippedOriginsAcc == 0 &&
            _skippedTargetsAcc == 0 &&
            _degenerateRaysAcc == 0)
            return;

        var now = Time.GetTicksMsec();
        if (_lastRayCastReportMs != 0 &&
            now - _lastRayCastReportMs < REPORT_INTERVAL_MS)
            return;

        _lastRayCastReportMs = now;

        Log.Warning(
            "RayCast: skipped {Origins} origins, {Targets} targets, {Degenerate} degenerate rays " +
            "since last report (last batch: {Rays} rays / {Requests} requests). " +
            "Missing origins: [{OriginIds}]; missing targets: [{TargetIds}]",
            _skippedOriginsAcc, _skippedTargetsAcc, _degenerateRaysAcc,
            raysCastInBatch, requestsInBatch,
            string.Join(", ", _missingRayCastOrigins.OrderBy(x => x)),
            string.Join(", ", _missingRayCastTargets.OrderBy(x => x)));

        Log.Verbose(
            "RayCast missing origin IDs: {Origins}, missing target IDs: {Targets}",
            _missingRayCastOrigins, _missingRayCastTargets);

        _skippedOriginsAcc = 0;
        _skippedTargetsAcc = 0;
        _degenerateRaysAcc = 0;
        _missingRayCastOrigins.Clear();
        _missingRayCastTargets.Clear();
    }
    
    protected override void SetTarget(SetTarget setTarget)
    {
        if (!GodotEntityRegistry.TryGet(setTarget.AgentID, out var body)) return;

        var agent = body.GetNodeOrNull<NavigationAgent2D>("NavigationAgent2D");
        if (agent == null) return;

        GodotEntityRegistry.TryGet(setTarget.TargetID, out var target);
        agent.TargetPosition = target.GlobalPosition;
    }
}