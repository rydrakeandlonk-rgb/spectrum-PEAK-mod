using System;
using Peak;

[Serializable]
public class CookingBehavior_EarlyWorm : AdditionalCookingBehavior
{
	public EarlyWorm script;

	protected override void TriggerBehaviour(int cookedAmount)
	{
		script.Cook();
	}
}
