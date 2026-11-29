using System;

[Serializable]
public class CookingBehavior_ModifyBugleWobble : AdditionalCookingBehavior
{
	public float changePerCooking;

	public int maxCooking;

	public BugleSFX source;

	protected override void TriggerBehaviour(int cookedAmount)
	{
		for (int i = 0; i < cookedAmount && i <= maxCooking; i++)
		{
			source.pitchWobble += changePerCooking;
		}
	}
}
