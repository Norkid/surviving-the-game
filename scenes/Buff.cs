using Godot;
using System;

[GlobalClass]
public partial class Buff : Resource
{
    [Export] public string Id { get; set; } = string.Empty;
    [Export] public int Level { get; set; } = 1;
    [Export] public float Duration { get; set; } = 0f;
    [Export] public float RemainingDuration { get; set; } = 0f;

    [Export] public int MaxHealthBaseFlat { get; set; } = 0;
    [Export] public float MaxHealthMultiplier { get; set; } = 1f;
    [Export] public int MaxHealthFlatBuff { get; set; } = 0;

    [Export] public int HealthBaseFlat { get; set; } = 0;
    [Export] public float HealthMultiplier { get; set; } = 1f;
    [Export] public int HealthFlatBuff { get; set; } = 0;

    [Export] public int MaxManaBaseFlat { get; set; } = 0;
    [Export] public float MaxManaMultiplier { get; set; } = 1f;
    [Export] public int MaxManaFlatBuff { get; set; } = 0;

    [Export] public int ManaBaseFlat { get; set; } = 0;
    [Export] public float ManaMultiplier { get; set; } = 1f;
    [Export] public int ManaFlatBuff { get; set; } = 0;

    [Export] public int SpeedBaseFlat { get; set; } = 0;
    [Export] public float SpeedMultiplier { get; set; } = 1f;
    [Export] public int SpeedFlatBuff { get; set; } = 0;

    [Export] public Vector2 ScaleBaseFlat { get; set; } = Vector2.Zero;
    [Export] public float ScaleMultiplier { get; set; } = 1f;
    [Export] public Vector2 ScaleFlatBuff { get; set; } = Vector2.Zero;

    [Export] public float ThreatLevelBaseFlat { get; set; } = 0f;
    [Export] public float ThreatLevelMultiplier { get; set; } = 1f;
    [Export] public float ThreatLevelFlatBuff { get; set; } = 0f;
}
