using Serilog;
using Vinland.Core.Entities.Controller;
using Vinland.Core.Infrastructure.Channels;

namespace Vinland.Core.Connectors.Main.Input;

public interface IInputSource
{
    public long Id { get; set; }
    protected ChannelHub Hub { get; set; }
    public Queue<ActionIntent> InputEvents { get; init; }

    public void Update()
    {
        ReadEvents();
        Hub.ActionStates[Id] = InputSnapshot();
        
        // while (InputEvents.TryDequeue(out var intent))
            // Hub.ActionIntents.Writer.TryWrite(intent);

    }
    
    public ActionState InputSnapshot();
    protected void ReadEvents();
}