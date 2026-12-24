using Serilog;
using Vinland.Core.Entities.Controller;
using Vinland.Core.Infrastructure.Channels;

namespace Vinland.Core.Connectors.Main.Input;

public interface IInputSource
{
    protected long Id { get; }
    protected ChannelHub Hub { get; set; }
    public Queue<ActionIntent> InputEvents { get; init; }

    public void Update()
    {
        ReadEvents();
        Hub.ActionStates[Id] = InputSnapshot();
    }
    
    public ActionState InputSnapshot();
    protected void ReadEvents();
}