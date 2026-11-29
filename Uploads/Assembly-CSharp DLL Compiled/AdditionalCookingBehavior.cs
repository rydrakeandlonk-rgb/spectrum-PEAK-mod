using System;

[Serializable]
public abstract class AdditionalCookingBehavior
{
	public int cookedAmountToTrigger = 1;

	internal ItemCooking itemCooking;

	public bool onlyOnce;

	private bool triggered;

	public void Cook(ItemCooking sourceScript, int cookedAmount)
	{
		itemCooking = sourceScript;
		if ((!onlyOnce || !triggered) && cookedAmount >= cookedAmountToTrigger)
		{
			TriggerBehaviour(cookedAmount);
			triggered = true;
		}
	}

	protected virtual void TriggerBehaviour(int cookedAmount)
	{
	}
}
