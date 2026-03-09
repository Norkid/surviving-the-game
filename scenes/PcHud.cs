using Godot;
using System;

public partial class PcHud : CanvasLayer
{
	[Signal]
  public delegate void AbilityEventHandler(int abilityID);
	
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	public void SetAbilities(Ability[] abilities)
	{
		if (abilities.Length == 4)
		{
			for (int i = 0; i < 4; i++)
			{
				SetAbility(i, abilities[i]);
			}

		}
	}
	private void SetAbility(int index, Ability ability)
	{
		
		GetNode<TextureButton>($"Ability {index+1}").Disabled = (ability == null);
		if (ability != null)
		{
			//Currently sets unpressed and pressed arts and has no checks for missing textures.
			GetNode<TextureButton>($"Ability {index+1}").TextureNormal = (Texture2D)GD.Load($"res://art/PC/HUD/Abilities/{ability.AbilityID()}/normal.png");
			GetNode<TextureButton>($"Ability {index+1}").TexturePressed = (Texture2D)GD.Load($"res://art/PC/HUD/Abilities/{ability.AbilityID()}/pressed.png");
		}
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void OnAbilityPressed(int abilityID)
	{
		//string ability = _slottedAbilities[abilityID];
		EmitSignal(SignalName.Ability, abilityID);
	}



}
