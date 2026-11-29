using System;
using UnityEngine;
using Zorro.Core.Serizalization;

namespace Peak.Afflictions;

[Serializable]
public class Affliction_AdjustStatusOverTime : Affliction
{
	public float statusPerSecond;

	public override AfflictionType GetAfflictionType()
	{
		return AfflictionType.AdjustStatusOverTime;
	}

	public override void Stack(Affliction incomingAffliction)
	{
		totalTime += incomingAffliction.totalTime;
		if (incomingAffliction is Affliction_AdjustStatusOverTime affliction_AdjustStatusOverTime)
		{
			statusPerSecond = Mathf.Max(affliction_AdjustStatusOverTime.statusPerSecond, statusPerSecond);
		}
	}

	public override void Serialize(BinarySerializer serializer)
	{
		serializer.WriteFloat(statusPerSecond);
		serializer.WriteFloat(totalTime);
	}

	public override void Deserialize(BinaryDeserializer serializer)
	{
		statusPerSecond = serializer.ReadFloat();
		totalTime = serializer.ReadFloat();
	}
}
