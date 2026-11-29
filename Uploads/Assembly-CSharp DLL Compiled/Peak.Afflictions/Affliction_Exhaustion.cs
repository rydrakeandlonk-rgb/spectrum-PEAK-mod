using System;
using UnityEngine;
using Zorro.Core.Serizalization;

namespace Peak.Afflictions;

[Serializable]
public class Affliction_Exhaustion : Affliction
{
	public float drainAmount;

	public override AfflictionType GetAfflictionType()
	{
		return AfflictionType.Exhausted;
	}

	protected override void UpdateEffect()
	{
		base.UpdateEffect();
		float usage = drainAmount / totalTime * Time.deltaTime;
		character.UseStamina(usage);
	}

	public override void Stack(Affliction incomingAffliction)
	{
		totalTime = Mathf.Max(timeElapsed, incomingAffliction.totalTime);
	}

	public override void Serialize(BinarySerializer serializer)
	{
		serializer.WriteFloat(totalTime);
		serializer.WriteFloat(drainAmount);
	}

	public override void Deserialize(BinaryDeserializer serializer)
	{
		totalTime = serializer.ReadFloat();
		drainAmount = serializer.ReadFloat();
	}
}
