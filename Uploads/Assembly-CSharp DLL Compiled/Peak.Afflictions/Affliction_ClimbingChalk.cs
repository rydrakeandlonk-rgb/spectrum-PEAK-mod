using System;
using UnityEngine;
using Zorro.Core.Serizalization;

namespace Peak.Afflictions;

[Serializable]
public class Affliction_ClimbingChalk : Affliction
{
	public float climbStaminaMultiplier;

	public override AfflictionType GetAfflictionType()
	{
		return AfflictionType.ClimbingChalk;
	}

	public override void Stack(Affliction incomingAffliction)
	{
		totalTime = Mathf.Max(totalTime, incomingAffliction.totalTime);
		if (incomingAffliction is Affliction_ClimbingChalk affliction_ClimbingChalk)
		{
			climbStaminaMultiplier = Mathf.Min(affliction_ClimbingChalk.climbStaminaMultiplier, climbStaminaMultiplier);
		}
		timeElapsed = 0f;
	}

	public override void OnApplied()
	{
	}

	public override void OnRemoved()
	{
	}

	public override void Serialize(BinarySerializer serializer)
	{
		serializer.WriteFloat(totalTime);
		serializer.WriteFloat(climbStaminaMultiplier);
	}

	public override void Deserialize(BinaryDeserializer serializer)
	{
		totalTime = serializer.ReadFloat();
		climbStaminaMultiplier = serializer.ReadFloat();
	}
}
