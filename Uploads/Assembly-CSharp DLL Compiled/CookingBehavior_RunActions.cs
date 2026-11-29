using System;

[Serializable]
public class CookingBehavior_RunActions : AdditionalCookingBehavior
{
	public ItemAction[] actionsToRun;

	protected override void TriggerBehaviour(int cookedAmount)
	{
		ItemAction[] array = actionsToRun;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].RunAction();
		}
	}
}
