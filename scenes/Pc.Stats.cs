using Godot;
using System;
using System.Collections.Generic;

public partial class Pc
{

  private void SetStartingStatsFromBase()
  {
    if (PcBaseStats == null)
    {
      throw new InvalidOperationException("PcBaseStats is required but was not assigned on Pc.");
    }

    UpdateStats();
  }

  public void AddBuff(Buff buff)
  {
    if (buff == null) return;

    if (_buffs.ContainsKey(buff.Id))
    {
      UpdateBuff(buff);
      return;
    }

    _buffs[buff.Id] = buff;
    UpdateStats();
  }

  public void RemoveBuff(Buff buff)
  {
    if (buff == null) return;
    _buffs.Remove(buff.Id);
    UpdateStats();
  }

  private void UpdateBuff(Buff buff)
  {
    if (buff == null) return;

    Buff currentBuff = _buffs[buff.Id];

    if (buff.Level > currentBuff.Level)
    {
      _buffs[buff.Id] = buff;
      UpdateStats();
    }
    else if (buff.Level == currentBuff.Level && buff.Duration > currentBuff.RemainingDuration)
    {
      _buffs[buff.Id] = buff;
    }
  }

  public void UpdateStats()
  {

    int maxHealthBaseFlat = 0;
    float maxHealthMult = 1f;
    int maxHealthFlatBuff = 0;

    int maxManaBaseFlat = 0;
    float maxManaMult = 1f;
    int maxManaFlatBuff = 0;

    int speedBaseFlat = 0;
    float speedMult = 1f;
    int speedFlatBuff = 0;

    Vector2 scaleBaseFlat = Vector2.Zero;
    float scaleMult = 1f;
    Vector2 scaleFlatBuff = Vector2.Zero;

    float threatBaseFlat = 0f;
    float threatMult = 1f;
    float threatFlatBuff = 0f;

    foreach (Buff buff in _buffs.Values)
    {
      maxHealthBaseFlat += buff.MaxHealthBaseFlat;
      maxHealthMult *= buff.MaxHealthMultiplier;
      maxHealthFlatBuff += buff.MaxHealthFlatBuff;

      maxManaBaseFlat += buff.MaxManaBaseFlat;
      maxManaMult *= buff.MaxManaMultiplier;
      maxManaFlatBuff += buff.MaxManaFlatBuff;

      speedBaseFlat += buff.SpeedBaseFlat;
      speedMult *= buff.SpeedMultiplier;
      speedFlatBuff += buff.SpeedFlatBuff;

      scaleBaseFlat += buff.ScaleBaseFlat;
      scaleMult *= buff.ScaleMultiplier;
      scaleFlatBuff += buff.ScaleFlatBuff;

      threatBaseFlat += buff.ThreatLevelBaseFlat;
      threatMult *= buff.ThreatLevelMultiplier;
      threatFlatBuff += buff.ThreatLevelFlatBuff;
    }

    int newMaxHealth = Mathf.Max(1, Mathf.RoundToInt((PcBaseStats.MaxHealth + maxHealthBaseFlat) * maxHealthMult + maxHealthFlatBuff));

    int newMaxMana = Mathf.Max(0, Mathf.RoundToInt((PcBaseStats.MaxMana + maxManaBaseFlat) * maxManaMult + maxManaFlatBuff));

    int newSpeed = Mathf.Max(0, Mathf.RoundToInt((PcBaseStats.Speed + speedBaseFlat) * speedMult + speedFlatBuff));
    Vector2 newScale = (PcBaseStats.Scale + scaleBaseFlat) * scaleMult + scaleFlatBuff;
    float newThreat = (PcBaseStats.ThreatLevel + threatBaseFlat) * threatMult + threatFlatBuff;

    currentStats.MaxHealth = newMaxHealth;
    currentStats.MaxMana = newMaxMana;
    currentStats.Speed = newSpeed;
    Scale = newScale;
    currentStats.ThreatLevel = newThreat;

  }
}