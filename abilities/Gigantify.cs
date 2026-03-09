using Godot;
using System;

[GlobalClass]
public partial class Gigantify : Ability
{
    public override void Activate(Pc Caster, AbilityTarget target)
    { 
      _isActive = true;
      Caster.Scale *= 2;
    }
  public override void Deactivate(Pc Caster)
  {
    if (!_isActive) return;
    _isActive = false;
    Caster.Scale *= 0.5f;
  }

}