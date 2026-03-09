using Godot;
using System;

/**
TimedAbility is used for creating effects that last a certain amount of time. 
The effect itself will create a timer and remove itself once the time is up. 
The effects may also be cancelled ahead of time.

*/
public abstract partial class TimedAbility : Ability
{
}
