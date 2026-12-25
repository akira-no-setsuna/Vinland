using Godot;
using Vinland.Core.Connectors.Main.Input;
using Vinland.Core.Entities.Controller;
using Vinland.Core.Infrastructure.Channels;
using Vinland.Godot.Connector;
using Vinland.Godot.Entities.EntityExtensions;
using Vinland.Godot.Items;
using Vinland.Godot.Items.ItemExtensions;

namespace Vinland.Godot.Entities;

public partial class Player : GodotEntity, IItemHolder
{
    [Export] public EntityExtensions.ItemSlot FirstSlot { get; set; }

    private IInputSource _input;

    public override void _Ready()
    {
        base._Ready();
        _input = new GodotInput(Hub, this, Id);
    }

    public override void _PhysicsProcess(double delta)
    {
        _input.Update();
        InputProcess();
        
        base._PhysicsProcess(delta);
    }

    private void InputProcess()
    {
        while (_input.InputEvents.TryDequeue(out var inputEvent))
            switch (inputEvent.Action)
            {
                case GameAction.FirstAttack:
                    FirstSlot.Item.Attack();
                    break;
            }
    }
}