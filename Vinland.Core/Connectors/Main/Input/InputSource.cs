using Serilog;
using Vinland.Core.Entities.Controller;
using Vinland.Core.Infrastructure.Channels;

namespace Vinland.Core.Connectors.Main.Input;

public abstract class InputSource(ChannelHub channelHub, long id)
{
    protected readonly long Id = id;

    protected readonly Queue<ActionIntent> InputEvents = new();

    public void Update()
    {
        var snapshot = ReadSnapshot();
        ReadEvents();

        channelHub.ActionStates[Id] = snapshot;

        while (InputEvents.TryDequeue(out var evt))
            if (!channelHub.ActionIntents.Writer.TryWrite(evt))
                Log.Warning("Failed to write input event.");
    }

    public void Release()
    {
        channelHub.ActionStates[Id] = new ActionState();
    }

    protected abstract ActionState ReadSnapshot();
    protected abstract void ReadEvents();
}