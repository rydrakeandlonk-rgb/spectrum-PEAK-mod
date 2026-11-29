using System;
using UnityEngine;

[Serializable]
public class CookingBehavior_DisableAnimator : AdditionalCookingBehavior
{
	public Animator animator;

	protected override void TriggerBehaviour(int cookedAmount)
	{
		((Behaviour)animator).enabled = false;
	}
}
