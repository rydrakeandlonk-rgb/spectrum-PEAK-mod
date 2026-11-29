using System;
using UnityEngine;
using Zorro.Core.Serizalization;

namespace Peak.Afflictions;

[Serializable]
public class Affliction_LowGravity : Affliction
{
	public int lowGravAmount = 1;

	private bool warning;

	public override AfflictionType GetAfflictionType()
	{
		return AfflictionType.LowGravity;
	}

	public Affliction_LowGravity()
	{
	}

	public Affliction_LowGravity(int lowGravAmount, float totalTime)
		: base(totalTime)
	{
		this.lowGravAmount = lowGravAmount;
	}

	public override void Stack(Affliction incomingAffliction)
	{
		totalTime = incomingAffliction.totalTime;
		if (incomingAffliction is Affliction_LowGravity affliction_LowGravity)
		{
			lowGravAmount = Mathf.Max(affliction_LowGravity.lowGravAmount, lowGravAmount);
		}
		timeElapsed = 0f;
		character.data.RecalculateLowGrav();
	}

	public override bool Tick()
	{
		if (timeElapsed + 1.5f > totalTime)
		{
			if (!warning)
			{
				character.refs.afflictions.WarnStopWhirlwind();
				warning = true;
			}
		}
		else
		{
			warning = false;
		}
		return base.Tick();
	}

	public override void OnApplied()
	{
		character.data.RecalculateLowGrav();
		character.refs.afflictions.StartWhirlwind();
	}

	public override void OnRemoved()
	{
		character.data.RecalculateLowGrav();
		character.refs.afflictions.StopWhirlwind();
		character.data.sinceGrounded = 0f;
	}

	public override void Serialize(BinarySerializer serializer)
	{
		serializer.WriteFloat(totalTime);
		serializer.WriteInt(lowGravAmount);
	}

	public override void Deserialize(BinaryDeserializer serializer)
	{
		totalTime = serializer.ReadFloat();
		lowGravAmount = serializer.ReadInt();
	}
}
