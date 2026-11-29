using System;

[Serializable]
public class CookingBehavior_SummonScoutmaster : AdditionalCookingBehavior
{
	public float chaseTime = 3600f;

	protected override void TriggerBehaviour(int cookedAmount)
	{
		if (Scoutmaster.GetPrimaryScoutmaster(out var scoutmaster))
		{
			scoutmaster.SetCurrentTarget(itemCooking.holderCharacter, chaseTime);
		}
	}
}
