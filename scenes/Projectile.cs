using Godot;
using System;

public partial class Projectile : Node2D
{
[Export] public Texture2D TravelTexture { get; set; }
    [Export] public Texture2D ImpactTexture { get; set; }

    [Export] public int Speed { get; set; } = 300;
    [Export] public float ArrivalThreshold { get; set; } = 4f; // pixels
    [Export] public float ImpactLifetime { get; set; } = 0.5f; // seconds to show impact sprite

    // Optional: follow a moving target instead of a fixed position
    [Export] public NodePath TargetNodePath { get; set; }

    private Node2D _targetNode;
    private Sprite2D _sprite;
    private bool _impacting;

    public Vector2 Source { get; private set; }
    public Vector2 Target { get; private set; }

    public override void _Ready()
    {
        _sprite = GetNode<Sprite2D>("Sprite2D");

        if (TargetNodePath != null && !TargetNodePath.IsEmpty)
            _targetNode = GetNodeOrNull<Node2D>(TargetNodePath);

        if (TravelTexture != null)
            _sprite.Texture = TravelTexture;

        GlobalPosition = Source; // set by Init() before adding to tree
    }

    public void Init(Vector2 source, Vector2 target, int? speed = null, Texture2D travel = null, Texture2D impact = null)
    {
        Source = source;
        Target = target;
        if (travel != null) TravelTexture = travel;
        if (impact != null) ImpactTexture = impact;
        if (speed.HasValue) Speed = speed.Value;

        // If already in tree and sprite exists, update now
        if (IsInsideTree())
        {
            GlobalPosition = Source;
            if (_sprite != null && TravelTexture != null)
                _sprite.Texture = TravelTexture;
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_impacting)
            return;

        Vector2 targetPos = _targetNode != null ? _targetNode.GlobalPosition : Target;
        Vector2 to = targetPos - GlobalPosition;

        float dist = to.Length();
        if (dist <= ArrivalThreshold)
        {
            OnArrive();
            return;
        }

        Vector2 dir = to.Normalized();
        GlobalPosition += dir * Speed * (float)delta;

        // Optional: face movement direction
        Rotation = dir.Angle() - MathF.PI / 2;
    }

    private async void OnArrive()
    {
        _impacting = true;

        if (ImpactTexture != null)
            _sprite.Texture = ImpactTexture;

        if (ImpactLifetime <= 0f)
        {
            QueueFree();
            return;
        }

        await ToSignal(GetTree().CreateTimer(ImpactLifetime), Timer.SignalName.Timeout);
        QueueFree();
    }
}
