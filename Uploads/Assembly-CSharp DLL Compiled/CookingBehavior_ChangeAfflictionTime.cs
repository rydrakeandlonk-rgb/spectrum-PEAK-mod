using System;

[Serializable]
public class CookingBehavior_ChangeAfflictionTime : AdditionalCookingBehavior
{
	public Action_ApplyAffliction action;

	public float change;

	protected override void TriggerBehaviour(int cookedAmount)
	{
		action.affliction.totalTime += change;
	}
}
