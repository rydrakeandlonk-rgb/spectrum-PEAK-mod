using System;
using System.Collections.Generic;
using UnityEngine;

namespace Peak;

public class StatusFieldBase : MonoBehaviour
{
	[Serializable]
	public class StatusFieldStatus
	{
		public CharacterAfflictions.STATUSTYPE statusType;

		public float statusAmountPerSecond;
	}

	public CharacterAfflictions.STATUSTYPE statusType;

	public float statusAmountPerSecond;

	public float statusAmountOnEntry;

	private float lastEnteredTime;

	public float entryCooldown = 1f;

	public float delayBeforeStatusOverTime;

	public bool doNotApplyIfStatusesMaxed;

	public List<StatusFieldStatus> additionalStatuses;

	private bool inflicting;

	protected bool characterInField;

	public virtual bool CharacterInField(Character c)
	{
		return false;
	}

	public virtual void TickStatus()
	{
		IncreaseStatus(statusAmountPerSecond * Time.deltaTime);
	}

	protected void IncreaseStatus(float amt)
	{
		Character.localCharacter.refs.afflictions.AdjustStatus(statusType, amt);
		foreach (StatusFieldStatus additionalStatus in additionalStatuses)
		{
			Character.localCharacter.refs.afflictions.AdjustStatus(additionalStatus.statusType, amt);
		}
	}

	protected virtual void Update()
	{
		if (Object.op_Implicit((Object)(object)Character.localCharacter))
		{
			characterInField = CharacterInField(Character.localCharacter);
			if (characterInField)
			{
				if (doNotApplyIfStatusesMaxed && Character.localCharacter.refs.afflictions.statusSum >= 1f)
				{
					inflicting = false;
					return;
				}
				if (Time.time - lastEnteredTime > delayBeforeStatusOverTime)
				{
					TickStatus();
				}
				if (!inflicting && statusAmountOnEntry != 0f && Time.time - lastEnteredTime > entryCooldown)
				{
					Character.localCharacter.refs.afflictions.AdjustStatus(statusType, statusAmountOnEntry);
					lastEnteredTime = Time.time;
				}
				inflicting = true;
			}
			else
			{
				inflicting = false;
			}
		}
		else
		{
			inflicting = false;
		}
	}
}
