using System;
using UnityEngine;
using Zorro.Core.Serizalization;

namespace Peak.Afflictions;

[Serializable]
public class Affliction_BingBongShield : Affliction
{
	public static readonly Color gold = new Color(0.9f, 0.59f, 0.035f);

	internal override void UpdateEffectNetworked()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		character.refs.customization.PulseStatus(gold);
	}

	public override AfflictionType GetAfflictionType()
	{
		return AfflictionType.BingBongShield;
	}

	public override void Stack(Affliction incomingAffliction)
	{
		timeElapsed = 0f;
		character.data.RecalculateInvincibility();
	}

	public override void OnApplied()
	{
		character.data.RecalculateInvincibility();
	}

	public override void OnRemoved()
	{
		character.data.RecalculateInvincibility();
	}

	public override void Serialize(BinarySerializer serializer)
	{
		serializer.WriteFloat(totalTime);
	}

	public override void Deserialize(BinaryDeserializer serializer)
	{
		totalTime = serializer.ReadFloat();
	}

	static Affliction_BingBongShield()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
	}
}
