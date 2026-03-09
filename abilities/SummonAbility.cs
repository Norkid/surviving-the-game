using Godot;
using System;

/**
SummonAbility is used for creating semi-permanent objects or creatures that require no upkeep
SummonAbility may still be unsummoned or have limits to amount of summons (for example creatures
will be resummoned starting from lowest HP/oldest once cap is reached)

*/
public abstract partial class SummonAbility : Ability
{
}
