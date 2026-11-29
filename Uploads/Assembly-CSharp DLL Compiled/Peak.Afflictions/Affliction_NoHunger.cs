using System;
using UnityEngine;
using Zorro.Core.Serizalization;

namespace Peak.Afflictions;

[Serializable]
public class Affliction_NoHunger : Affliction
{
	private Color pulseColor
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return Affliction_BingBongShield.gold;
		}
	}

	public override AfflictionType GetAfflictionType()
	{
		return AfflictionType.NoHunger;
	}

	internal override void UpdateEffectNetworked()
	{
	}

	public override void Stack(Affliction incomingAffliction)
	{
		timeElapsed = 0f;
	}

	public override void Serialize(BinarySerializer serializer)
	{
		serializer.WriteFloat(totalTime);
	}

	public override void Deserialize(BinaryDeserializer serializer)
	{
		totalTime = serializer.ReadFloat();
	}
}
