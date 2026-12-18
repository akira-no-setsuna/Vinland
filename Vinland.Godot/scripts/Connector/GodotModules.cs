using System.Collections.Generic;
using Godot;
using Microsoft.Extensions.DependencyInjection;
using Vinland.Core.Connectors.Input;
using Vinland.Core.Connectors.Main;
using Vinland.Core.Connectors.Physics;
using Vinland.Core.Infrastructure.Bootstrap;
using Vinland.Core.Infrastructure.Channels;
using Vinland.Godot.Connector.Input;
using Vinland.Godot.Main;
using Vinland.Godot.Physics;
using PhysicsConnector = Vinland.Godot.Physics.PhysicsConnector;

namespace Vinland.Godot.Connector;

public sealed class GodotModules(Dictionary<long, CharacterBody2D> entitiesBody, Node2D level) : IExternalModules
{
    public void RegisterServices(IServiceCollection services)
    {
        //TODO: Hardcore
        services.AddSingleton<InputSource>(sp =>
            new GodotInputSource(sp.GetRequiredService<ChannelHub>(), 1));
        services.AddSingleton<PhysicsManager>(sp =>
            new PhysicsConnector(sp.GetRequiredService<ChannelHub>(), level, entitiesBody));
        services.AddSingleton<MainManager>(sp =>
            new GodotMainManager(sp.GetRequiredService<ChannelHub>(), level, entitiesBody));
    }
}