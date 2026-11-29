using System;
using UnityEngine;

[Serializable]
public class CookingBehavior_AdjustStatusInstantly : AdditionalCookingBehavior
{
	public CharacterAfflictions.STATUSTYPE statusType;

	public float amount;

	protected override void TriggerBehaviour(int cookedAmount)
	{
		if (Object.op_Implicit((Object)(object)itemCooking.item.holderCharacter))
		{
			itemCooking.item.holderCharacter.refs.afflictions.AdjustStatus(statusType, amount);
		}
	}
}
