using System;
using UnityEngine;
using Zorro.Core.Serizalization;

namespace Peak.Afflictions;

[Serializable]
public class Affliction_PoisonOverTime : Affliction
{
	public float delayBeforeEffect;

	public float statusPerSecond;

	public override void OnApplied()
	{
	}

	public Affliction_PoisonOverTime(float totalTime, float delay, float statusPerSecond)
		: base(totalTime)
	{
		base.totalTime = totalTime + delay;
		delayBeforeEffect = delay;
		this.statusPerSecond = statusPerSecond;
	}

	public override void Serialize(BinarySerializer serializer)
	{
		serializer.WriteFloat(totalTime);
		serializer.WriteFloat(delayBeforeEffect);
		serializer.WriteFloat(statusPerSecond);
	}

	public override void Deserialize(BinaryDeserializer serializer)
	{
		totalTime = serializer.ReadFloat();
		delayBeforeEffect = serializer.ReadFloat();
		statusPerSecond = serializer.ReadFloat();
	}

	public override void Stack(Affliction incomingAffliction)
	{
		totalTime += incomingAffliction.totalTime;
	}

	public Affliction_PoisonOverTime()
	{
	}

	public override AfflictionType GetAfflictionType()
	{
		return AfflictionType.PoisonOverTime;
	}

	protected override void UpdateEffect()
	{
		if (timeElapsed > delayBeforeEffect)
		{
			character.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Poison, statusPerSecond * Time.deltaTime);
		}
	}
}
