using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.ObjectPool;
using Serilog;
using Vinland.Core.Connectors.Input;
using Vinland.Core.Connectors.Main;
using Vinland.Core.Connectors.Physics;
using Vinland.Core.ECS.Services;
using Vinland.Core.ECS.Systems;
using Vinland.Core.Infrastructure.Channels;
using Vinland.Core.Infrastructure.Services;

namespace Vinland.Core.Infrastructure.Bootstrap;

public static class Bootstrapper
{
    private static void RegisterCoreServices(IServiceCollection services)
    {
        services.AddSingleton<LogicManager>();
        services.AddSingleton<ChannelHub>();
        services.AddSingleton<ThreadManager>();
        services.AddSingleton<CommandBuffer>();
        services.AddSingleton<ObjectPoolProvider, DefaultObjectPoolProvider>();
        services.AddSingleton<Clock>();

        // ECS Systems
        services.AddSingleton<CommandReaderSystem>();
        services.AddSingleton<BrainSystem>();
        services.AddSingleton<MovementSystem>();
        services.AddSingleton<PerceptionSystem>();

        // ECS Services
        services.AddSingleton<EntityLifecycleService>();
        services.AddSingleton<PositionSyncService>();
        services.AddSingleton<PerceptionResponseService>();
        services.AddSingleton<InventoryService>();

        services.AddSingleton<EntityRegistry>();
    }

    public static IServiceProvider ConfigureServices(IExternalModules modules)
    {
        var services = new ServiceCollection();
        RegisterCoreServices(services);
        modules?.RegisterServices(services);

        var registered = services.Select(d => d.ServiceType).ToHashSet();
        var missing = RuntimeContract.Required.Where(t => !registered.Contains(t)).ToArray();

        if (missing.Length > 0)
            Log.Error("Host has not registered required services: {@MissingServices}",
                missing.Select(t => t.Name));

        return services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateOnBuild = true,
            ValidateScopes = true
        });
    }

    private static class RuntimeContract
    {
        public static readonly Type[] Required =
        [
            typeof(MainManager),
            typeof(PhysicsManager)
        ];
    }
}