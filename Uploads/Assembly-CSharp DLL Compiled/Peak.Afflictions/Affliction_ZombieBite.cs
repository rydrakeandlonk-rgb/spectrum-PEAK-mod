using System;
using UnityEngine;
using Zorro.Core.Serizalization;

namespace Peak.Afflictions;

[Serializable]
public class Affliction_ZombieBite : Affliction
{
	public float delayBeforeEffect;

	public float statusPerSecond;

	public override void OnApplied()
	{
	}

	public Affliction_ZombieBite(float totalTime, float delay, float statusPerSecond)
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
	}

	public Affliction_ZombieBite()
	{
	}

	public override AfflictionType GetAfflictionType()
	{
		return AfflictionType.ZombieBite;
	}

	protected override void UpdateEffect()
	{
		if (character.refs.afflictions.GetCurrentStatus(CharacterAfflictions.STATUSTYPE.Spores) < 0.025f)
		{
			totalTime = 0f;
		}
		else if (timeElapsed > delayBeforeEffect)
		{
			character.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Spores, statusPerSecond * Time.deltaTime);
		}
	}
}
