using System;

[Serializable]
public class CookingBehavior_ModifyEtcStats : AdditionalCookingBehavior
{
	public bool canPocket;

	public bool canBackpack;

	protected override void TriggerBehaviour(int cookedAmount)
	{
		itemCooking.item.UIData.canPocket = canPocket;
		itemCooking.item.UIData.canBackpack = canBackpack;
	}
}
