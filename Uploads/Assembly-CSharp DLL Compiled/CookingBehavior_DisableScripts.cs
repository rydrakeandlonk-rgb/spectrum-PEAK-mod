using System;
using UnityEngine;

[Serializable]
public class CookingBehavior_DisableScripts : AdditionalCookingBehavior
{
	public MonoBehaviour[] scriptsToDisable;

	protected override void TriggerBehaviour(int cookedAmount)
	{
		MonoBehaviour[] array = scriptsToDisable;
		foreach (MonoBehaviour val in array)
		{
			if ((Object)(object)val != (Object)null)
			{
				((Behaviour)val).enabled = false;
			}
		}
	}
}
