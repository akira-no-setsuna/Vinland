using Vinland.Core.Connectors.Input;
using Vinland.Core.Entities.Controller;
using Vinland.Core.Infrastructure.Channels;

namespace Vinland.Core.Entities;

public class PlayerController
{
    private ActionState _last;
    private readonly ChannelHub _channelHub;
    private readonly long _playerID;

    public PlayerController(ChannelHub channelHub, long playerID)
    {
        _channelHub = channelHub;
        _playerID = playerID;

        _channelHub.ActionStates.TryAdd(_playerID, new ActionState());
    }


    public void Update(float speed)
    {
        if (_channelHub.ActionStates.TryGetValue(_playerID, out var input))
            _last = input;
        
        var command = new SetVelocity(_playerID, _last.MoveDirection * speed);
        _channelHub.Core.Writer.TryWrite(command);
    }
}