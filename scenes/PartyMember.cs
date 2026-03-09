using Godot;
using System;

public partial class PartyMember : Node
{
	[Export] public Pc Character;
  [Export] public PcHud Hud; // your HUD script

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Hud.Ability += Character.OnAbilityCast;
		Hud.SetAbilities(Character.abilities);
	
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
