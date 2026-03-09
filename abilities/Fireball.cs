using Godot;
using System;

[GlobalClass]
public partial class Fireball : Ability
{

  public Fireball()
  {
      TargetKind = TargetingMode.Position;
  }
  
  public override void Activate(Pc Caster, AbilityTarget target)
  { 
    if (target.Kind == TargetKind)
    {
      // Parent under a world node that renders in world space
        var effectsParent = Caster.GetNode<Node2D>("/root/Main/Effects");

        Vector2 source = Caster.GlobalPosition;
        Vector2 targetPos = target.Position;

        CreateProjectile(
            parent: effectsParent,
            source: source,
            target: targetPos,
            speed: 400
        );
    }
  }
}
