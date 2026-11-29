using System;

[Serializable]
public class CookingBehavior_Wreck : AdditionalCookingBehavior
{
	protected override void TriggerBehaviour(int cookedAmount)
	{
		itemCooking.Wreck();
	}
}
