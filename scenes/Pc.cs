using Godot;
using System;
using System.Collections.Generic;
using System.ComponentModel;

public partial class Pc : CharacterBody2D
{
	public struct CurrentStats
	{
		public int Health;
		public int MaxHealth;
		public int Mana;
		public int MaxMana;
		public int Speed;
		public float ThreatLevel;
	}

	public CurrentStats currentStats;

	[Signal] 
	public delegate void ActivateTargetingEventHandler(Pc SourcePc, Ability ability);


	[Export] private PlayerData PcBaseStats;
	[Export] private int _characterID;
	[Export] public string SpriteFolderPath { get; set; } = "res://art/PC/";
	private Sprite2D _sprite;

	private Vector2 _target;
	private NavigationAgent2D _navAgent;
	private Line2D _path;
	private readonly Dictionary<string, Buff> _buffs = new();
	[Export] public Ability[] abilities;


	public override void _Ready()
	{
		SetStartingStatsFromBase();

    _target = GlobalPosition;
		_navAgent = GetNode<NavigationAgent2D>("NavigationAgent2D");
		_navAgent.NavigationLayers = 2u;
		_path = GetNode<Line2D>("PathOverlay");
		_path.TopLevel = true; // Interpret Line2D points in global/world space.
	
		// Load sprite from folder
    _sprite = GetNode<Sprite2D>("Sprite2D");
    LoadSprite("idle"); // or pass sprite name you want
	}


	private void LoadSprite(string spriteName)
	{
		string path = $"{SpriteFolderPath}{spriteName}.png";
		var texture = GD.Load<Texture2D>(path);
		
		if (texture != null)
		{
				_sprite.Texture = texture;
		}
		else
		{
				GD.PushWarning($"Failed to load sprite: {path}");
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		//If the current target location is reachable and we haven't reached it yet, we move towards it.
		if (_navAgent.IsTargetReachable())
		{
			if (_navAgent.DistanceToTarget() > 10)
			{
				var nextLocation = _navAgent.GetNextPathPosition();
				Vector2 direction = GlobalPosition.DirectionTo(nextLocation).Normalized();
				Velocity = direction * currentStats.Speed * (float)delta;
			
				MoveAndSlide();
				UpdatePath();
			}
		}
	}

	private void UpdatePath()
	{
		var path = _navAgent.GetCurrentNavigationPath(); // PackedVector2Array of global points
		_path.Points = path;
		_path.Visible = path.Length > 1;
	}

	public void UpdateTargetLocation(int characterID, Vector2 newTarget)
	{
		if (characterID == _characterID)
		{
			_navAgent.TargetPosition = newTarget;
			UpdatePath();
		}
		
	}

	public void OnAbilityCast(int abilityID)
	{
		var ability = abilities[abilityID];
		if (ability.IsActive())
		{
			ability.Deactivate(this);
		}
		else if (!ability.RequiresTarget())
		{
			ability.Activate(this, AbilityTarget.NoTarget());
			GD.Print($"Ability {ability.AbilityID()} activated");
		}
		else
		{
			// Enter targeting mode
			EmitSignal(SignalName.ActivateTargeting, this, ability);
			GD.Print("Select a target (click). Press Esc to cancel.");
			// Optional: show targeting cursor/reticle
		}
		
		
	}

	public int PcCharacterID() => _characterID;
	public bool SelectableFromLocation(Vector2 position)
	{
		var selectionArea = GetNode<CollisionPolygon2D>("SelectionArea/SelectionShape");
		Vector2 localPoint = selectionArea.ToLocal(position);
		return Geometry2D.IsPointInPolygon(localPoint, selectionArea.Polygon); 
	}

}
