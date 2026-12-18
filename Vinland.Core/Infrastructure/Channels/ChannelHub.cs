using System.Collections.Concurrent;
using System.Threading.Channels;
using Vinland.Core.Connectors.Input;
using Vinland.Core.Entities.Controller;

namespace Vinland.Core.Infrastructure.Channels;

public class ChannelHub
{
    // Controller
    public ConcurrentDictionary<long, ActionState> ActionStates { get; } = new();
    public Channel<ActionIntent> ActionIntents { get; } = Channel.CreateBounded<ActionIntent>(
        new BoundedChannelOptions(64)
        {
            FullMode = BoundedChannelFullMode.DropOldest,
            SingleReader = true,
        });

    public Channel<IToMain> Main { get; } = Channel.CreateBounded<IToMain>(
        new BoundedChannelOptions(512)
        {
            FullMode = BoundedChannelFullMode.DropOldest
        });

    public Channel<IToLogic> Logic { get; } = Channel.CreateBounded<IToLogic>(
        new BoundedChannelOptions(512)
        {
            FullMode = BoundedChannelFullMode.DropOldest
        });
    
    public Channel<IToPhysics> Physics { get; } = Channel.CreateBounded<IToPhysics>(
        new BoundedChannelOptions(512)
        {
            FullMode = BoundedChannelFullMode.DropOldest
        });
}