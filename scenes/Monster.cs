using Godot;
using System;

public partial class Monster : RigidBody2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public bool SelectableFromLocation(Vector2 position)
	{
		var selectionArea = GetNode<CollisionPolygon2D>("SelectionArea/SelectionShape2D");
		Vector2 localPoint = selectionArea.ToLocal(position);
		return Geometry2D.IsPointInPolygon(localPoint, selectionArea.Polygon); 
	}

}
