using Godot;
using System;


public readonly struct AbilityTarget
{
    public TargetingMode Kind { get; }
    public Vector2 Position { get; }
    public Pc Pc { get; }
    public Monster Monster { get; }

    private AbilityTarget(TargetingMode kind, Vector2 pos, Pc pc, Monster monster)
    {
        Kind = kind; Position = pos; Pc = pc; Monster = monster;
    }

    public static AbilityTarget NoTarget() => new(TargetingMode.None, Vector2.Zero, null, null);
    public static AbilityTarget TargetPosition(Vector2 p) => new(TargetingMode.Position, p, null, null);
    public static AbilityTarget TargetPc(Vector2 p, Pc pc)          => new(TargetingMode.Pc, p, pc, null);
    public static AbilityTarget TargetMonster(Vector2 p, Monster m)  => new(TargetingMode.Enemy, p, null, m);
}

[GlobalClass]
public abstract partial class Ability : Resource
{
  [Export] private string _abilityID;
  [Export] private int _manaCost;
  [Export] private int _manaCostOverTime;
  [Export] private bool _requiresTarget;
  [Export] private float _cooldown;
  [Export] public PackedScene ProjectileScene { get; set; }
  public TargetingMode TargetKind { get; set; }
  public bool _isActive { get; protected set; } = false;


  public abstract void Activate(Pc Caster, AbilityTarget target);

  public string AbilityID() => _abilityID;
  public int ManaCost() => _manaCost;
  public int ManaCostOverTime() => _manaCostOverTime;
  public bool RequiresTarget() => _requiresTarget;

  public float Cooldown() => _cooldown;

  public virtual bool IsActive() => _isActive;
  public virtual void Deactivate(Pc Caster) { /* no-op by default */ }
  

  // Helper to spawn a Projectile
  protected Projectile CreateProjectile(
      Node2D parent,
      Vector2 source,
      Vector2 target,
      int? speed = null,
      Texture2D travel = null,
      Texture2D impact = null
      )
  {
      if (ProjectileScene == null)
      {
          GD.PushError($"{GetType().Name}: ProjectileScene is not assigned.");
          return null;
      }

      var inst = ProjectileScene.Instantiate<Projectile>();
      parent.AddChild(inst);
      inst.Init(source, target, speed, travel, impact);
      return inst;
  }
  

}
