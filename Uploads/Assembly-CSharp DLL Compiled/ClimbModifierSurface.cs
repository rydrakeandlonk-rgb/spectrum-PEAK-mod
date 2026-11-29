using System;
using UnityEngine;

public class ClimbModifierSurface : MonoBehaviour
{
	public bool onlySlideDown;

	public float speedMultiplier = 1f;

	public float slipModifier;

	public float staminaUsageMultiplier = 1f;

	public bool applyStatus;

	public CharacterAfflictions.STATUSTYPE statusType;

	public bool applyPetrify;

	public float statusAmount = 0.5f;

	public float statusCooldown = 0.5f;

	private float lastTriggerTime;

	public bool staticClimbCost;

	public Action<Character> onClimbAction;

	internal bool hasAlwaysClimbableRange;

	internal float alwaysClimbableRange;

	public void OnClimb(Character character)
	{
		onClimbAction?.Invoke(character);
		if (!applyStatus || !character.IsLocal || Time.time < lastTriggerTime + statusCooldown)
		{
			return;
		}
		if (applyPetrify)
		{
			if (RunSettings.GetValue(RunSettings.SETTINGTYPE.Hazard_PetrifyingStones) != 0)
			{
				character.refs.afflictions.AddPetrify(Mathf.RoundToInt(statusAmount));
			}
		}
		else
		{
			character.refs.afflictions.AddStatus(statusType, statusAmount);
		}
		lastTriggerTime = Time.time;
	}

	public void OnClimbEnter()
	{
	}

	public void OnClimbExit()
	{
	}

	internal float OverrideClimbAngle(Character character, float climbAngle)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (hasAlwaysClimbableRange && Vector3.Distance(((Component)this).transform.position, character.Center) < alwaysClimbableRange)
		{
			return 90f;
		}
		return climbAngle;
	}
}
