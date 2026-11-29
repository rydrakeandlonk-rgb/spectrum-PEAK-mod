using UnityEngine;

public class Action_MoraleBoost : ItemAction
{
	public float boostRadius;

	public float baselineStaminaBoost;

	public float staminaBoostPerAdditionalScout;

	public override void RunAction()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		MoraleBoost.SpawnMoraleBoost(((Component)this).transform.position, boostRadius, baselineStaminaBoost, staminaBoostPerAdditionalScout, sendToAll: true);
	}
}
