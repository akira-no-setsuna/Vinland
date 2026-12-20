using System.Collections.Generic;
using Godot;
using Vinland.Core.Connectors;
using Vinland.Godot.Connector;

namespace Vinland.Godot;

public partial class Manager : Node2D
{
    private GameStartup _startup;

    public override void _Ready()
    {
        _startup = new GameStartup(new GodotModules(new Dictionary<long, CharacterBody2D>(), this));
    }

    public override void _Process(double delta)
    {
        _startup.Update((float)delta);
    }

    public override void _PhysicsProcess(double delta)
    {
        _startup.FixedUpdate((float)delta);
    }
}