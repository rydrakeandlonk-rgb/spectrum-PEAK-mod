using System;
using UnityEngine;
using Zorro.Core.Serizalization;

namespace Peak.Afflictions;

[Serializable]
public class Affliction_Blind : Affliction
{
	public override AfflictionType GetAfflictionType()
	{
		return AfflictionType.Blind;
	}

	public override void Stack(Affliction incomingAffliction)
	{
		totalTime = incomingAffliction.totalTime;
		timeElapsed = 0f;
		character.AddIllegalStatus("BLIND", totalTime);
	}

	public override void OnApplied()
	{
		character.AddIllegalStatus("BLIND", totalTime);
		((Component)character.refs.customization.refs.blindRenderer).gameObject.SetActive(true);
	}

	public override void OnRemoved()
	{
		((Component)character.refs.customization.refs.blindRenderer).gameObject.SetActive(false);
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
