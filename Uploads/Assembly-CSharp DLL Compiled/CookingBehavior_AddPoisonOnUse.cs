using System;
using System.Linq;
using UnityEngine;

[Serializable]
public class CookingBehavior_AddPoisonOnUse : AdditionalCookingBehavior
{
	public bool onUse;

	public bool onConsume;

	protected override void TriggerBehaviour(int cookedAmount)
	{
		Action_ModifyStatus action_ModifyStatus = ((Component)itemCooking.item).gameObject.GetComponents<Action_ModifyStatus>().FirstOrDefault((Action_ModifyStatus a) => a.statusType == CharacterAfflictions.STATUSTYPE.Poison);
		if (!Object.op_Implicit((Object)(object)action_ModifyStatus))
		{
			action_ModifyStatus = ((Component)itemCooking.item).gameObject.AddComponent<Action_ModifyStatus>();
			action_ModifyStatus.OnConsumed = onConsume;
			action_ModifyStatus.OnCastFinished = onUse;
			action_ModifyStatus.statusType = CharacterAfflictions.STATUSTYPE.Poison;
		}
		action_ModifyStatus.changeAmount += 0.1f;
	}
}
