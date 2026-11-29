using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CookingBehavior_EnableDisableObjects : AdditionalCookingBehavior
{
	public List<GameObject> objectsToEnable;

	public List<GameObject> objectsToDisable;

	protected override void TriggerBehaviour(int cookedAmount)
	{
		foreach (GameObject item in objectsToEnable)
		{
			item.SetActive(true);
		}
		foreach (GameObject item2 in objectsToDisable)
		{
			item2.SetActive(false);
		}
	}
}
