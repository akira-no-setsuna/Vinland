using Godot;
using Serilog;
using Vinland.Core.Entities;
using Vinland.Core.Infrastructure.Channels;
using Vinland.Godot.Infrastructure;

namespace Vinland.Godot.Entities;

public partial class GodotEntity : CharacterBody2D
{
    public long Id { get; private set; }
    protected ChannelHub Hub;

    private bool _isInitialized;
    public void Init(long id, ChannelHub channelHub)
    {
        Id = id;
        Hub = channelHub;
        
        _isInitialized = true;
    }

    public override void _Ready()
    {
        if (!_isInitialized)
            Log.Error("Godot Entity not initialized");
    }
}

