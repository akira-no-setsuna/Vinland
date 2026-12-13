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

    public Channel<HostCommand> Host { get; } = Channel.CreateBounded<HostCommand>(
        new BoundedChannelOptions(512)
        {
            FullMode = BoundedChannelFullMode.DropOldest
        });

    public Channel<CoreCommand> Core { get; } = Channel.CreateBounded<CoreCommand>(
        new BoundedChannelOptions(512)
        {
            FullMode = BoundedChannelFullMode.DropOldest
        });
}