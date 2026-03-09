using Godot;
using System;

public enum InputMode { Unselected, Selected, Targeting }
public enum TargetingMode {None, Position, Pc, Enemy}


public partial class ClickController : Node2D
{

	[Signal]
	public delegate void SendTargetEventHandler(int sourceID, Node2D targetEntity, Vector2 position);
	[Signal]
	public delegate void UpdateMovementTargetEventHandler(int sourceID, Vector2 position);

	// State
    private InputMode _inputMode = InputMode.Unselected;
    private Pc _selectedPc;
    private Ability _pendingAbility;
		private TargetingMode _targetMode = TargetingMode.None;


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void OnActivateTargeting(Pc character, Ability ability)
	{
		_pendingAbility = ability;
		_selectedPc = character; //We switch selectedPc when any Pc starts targeting.
		_inputMode = InputMode.Targeting;
		_targetMode = ability.TargetKind;
	}

	public override void _UnhandledInput(InputEvent @event)
  {
    // Use IsActionPressed to only accept single taps as input instead of mouse drags.
		if (@event.IsActionPressed("click"))
		{
			GD.Print("Handling click in ClickController");
			GD.Print("InputMode: ", _inputMode);
			
			var targetPosition = GetGlobalMousePosition();
			switch(_inputMode)
      {
 				case InputMode.Targeting:
					switch(_targetMode)
					{
						case TargetingMode.Position:
							//EmitSignal()
							return;
						case TargetingMode.Pc:
							foreach (Pc targetPc in GetTree().GetNodesInGroup("AllPc"))
							{
								if (targetPc.SelectableFromLocation(targetPosition))
								{
									//We assume only selectedPc can be targeting. 
									// Or rather that we always update _selectedPc 
									EmitSignal(SignalName.SendTarget, _selectedPc, targetPc, targetPosition);
									break;
								}
							}
							return;
						case TargetingMode.Enemy:
							foreach (Monster targetMonster in GetTree().GetNodesInGroup("AllMonsters"))
							{
								if (targetMonster.SelectableFromLocation(targetPosition))
								{
									EmitSignal(SignalName.SendTarget, _selectedPc.PcCharacterID(), targetMonster, targetPosition);
									break;
								}
							}
							return;
						default:
							return;
					}    	
				
				case InputMode.Selected:
					foreach (Pc targetPc in GetTree().GetNodesInGroup("AllPc"))
					{
						if (targetPc.SelectableFromLocation(targetPosition))
						{
							_selectedPc = targetPc;
							GD.Print("Updated _selectedPc: ", _selectedPc.PcCharacterID());
							return;
						}
					}
					GD.Print("Sending movement command");
					EmitSignal(SignalName.UpdateMovementTarget, _selectedPc.PcCharacterID(), targetPosition);

					return;


				case InputMode.Unselected:
					foreach (Pc targetPc in GetTree().GetNodesInGroup("AllPc"))
					{
						if (targetPc.SelectableFromLocation(targetPosition))
						{
							_inputMode = InputMode.Selected;
							_selectedPc = targetPc;
							break;
						}
					}
					return;
				default:
					GD.PrintErr("Reached default on ClickController.InputMode. Have you forgot to implement a case?");
					return;
			   
			}
		}
  }


}
