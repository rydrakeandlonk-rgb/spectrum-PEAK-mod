using System;
using UnityEngine;
using Zorro.Core.Serizalization;

namespace Peak.Afflictions;

[Serializable]
public class Affliction_AdjustDrowsyOverTime : Affliction
{
	public float statusPerSecond;

	public Affliction_AdjustDrowsyOverTime()
	{
	}

	public Affliction_AdjustDrowsyOverTime(float statusPerSecond, float totalTime)
		: base(totalTime)
	{
		this.statusPerSecond = statusPerSecond;
		base.totalTime = totalTime;
	}

	protected override void UpdateEffect()
	{
		character.refs.afflictions.AdjustStatus(CharacterAfflictions.STATUSTYPE.Drowsy, statusPerSecond * Time.deltaTime);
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

	public override AfflictionType GetAfflictionType()
	{
		return AfflictionType.DrowsyOverTime;
	}

	public override void Stack(Affliction incomingAffliction)
	{
		totalTime += incomingAffliction.totalTime;
		if (incomingAffliction is Affliction_AdjustDrowsyOverTime affliction_AdjustDrowsyOverTime)
		{
			statusPerSecond = Mathf.Max(affliction_AdjustDrowsyOverTime.statusPerSecond, statusPerSecond);
		}
	}
}
