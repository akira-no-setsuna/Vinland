using Microsoft.Extensions.DependencyInjection;
using Vinland.Core.Connectors.Input;
using Vinland.Core.Infrastructure.Bootstrap;
using Vinland.Core.Infrastructure.Channels;
using Vinland.Godot.Connector.Input;

namespace Vinland.Godot.Connector;

public sealed class GameModules : IExternalModules
{
    public void RegisterServices(IServiceCollection services)
    {
        //TODO: Hardcore
        services.AddSingleton<InputSource>(sp =>
            new GodotInputSource(sp.GetRequiredService<ChannelHub>(), 1));
    }
}