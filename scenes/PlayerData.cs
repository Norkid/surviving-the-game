using Godot;
using System;

public partial class PlayerData : Resource
{
	[Export] public int MaxHealth;
	[Export] public int Health;
	[Export] public int MaxMana;
	[Export] public int Mana;
	[Export] public int Speed;
	[Export] public Vector2 Scale;
	[Export] public float ThreatLevel;
}
