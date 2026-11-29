using System;

[Serializable]
public class CookingBehavior_Explode : AdditionalCookingBehavior
{
	public bool dontRunIfOutOfFuel;

	protected override void TriggerBehaviour(int cookedAmount)
	{
		if (!dontRunIfOutOfFuel || !(itemCooking.item.GetData<FloatItemData>(DataEntryKey.Fuel).Value <= 0f))
		{
			itemCooking.Explode();
		}
	}
}
