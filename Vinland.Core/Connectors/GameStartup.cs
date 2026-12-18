using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Vinland.Core.Connectors.Input;
using Vinland.Core.Connectors.Main;
using Vinland.Core.Connectors.Physics;
using Vinland.Core.Infrastructure.Bootstrap;
using Vinland.Core.Infrastructure.Services;

namespace Vinland.Core.Connectors;

public class GameStartup
{
    private readonly InputSource _inputSource;
    private readonly LogicManager _logic;

    private readonly MainManager _main;

    private readonly PhysicsManager _physics;

    // DI
    private readonly IServiceProvider _services;
    private readonly ThreadManager _threadManager;

    public GameStartup(IExternalModules modules)
    {
        Logger.Configure();

        _services = Bootstrapper.ConfigureServices(modules);

        _logic = _services.GetRequiredService<LogicManager>();
        _physics = _services.GetRequiredService<PhysicsManager>();
        _main = _services.GetRequiredService<MainManager>();

        _threadManager = _services.GetRequiredService<ThreadManager>();
        _inputSource = _services.GetRequiredService<InputSource>();

        Log.Information("=== Initializing game ===");

        _threadManager.Start([_logic]);
        
        _main.Init();
    }


    public void Update(float delta)
    {
        _inputSource.Update();
        _main.Update(delta);
    }

    public void FixedUpdate(float delta)
    {
        _physics.Update(delta);
    }
}