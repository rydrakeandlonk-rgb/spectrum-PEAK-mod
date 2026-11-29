using System;
using UnityEngine;

[Serializable]
public class CookingBehavior_EnableScripts : AdditionalCookingBehavior
{
	public MonoBehaviour[] scriptsToEnable;

	protected override void TriggerBehaviour(int cookedAmount)
	{
		MonoBehaviour[] array = scriptsToEnable;
		foreach (MonoBehaviour val in array)
		{
			if ((Object)(object)val != (Object)null)
			{
				((Behaviour)val).enabled = true;
			}
		}
	}
}
