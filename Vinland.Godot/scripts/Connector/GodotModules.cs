using System.Collections.Generic;
using Godot;
using Microsoft.Extensions.DependencyInjection;
using Vinland.Core.Connectors.Input;
using Vinland.Core.Connectors.Main;
using Vinland.Core.Connectors.Physics;
using Vinland.Core.Infrastructure.Bootstrap;
using Vinland.Core.Infrastructure.Channels;
using Vinland.Godot.Main;
using PhysicsConnector = Vinland.Godot.Physics.PhysicsConnector;

namespace Vinland.Godot.Connector;

public sealed class GodotModules(Node2D level) : IExternalModules
{
    public void RegisterServices(IServiceCollection services)
    {
        //TODO: Hardcore
        services.AddSingleton<PhysicsManager>(sp =>
            new PhysicsConnector(sp.GetRequiredService<ChannelHub>(), level));
        services.AddSingleton<MainManager>(sp =>
            new GodotMainManager(sp.GetRequiredService<ChannelHub>(), level));
    }
}