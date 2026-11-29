using System;
using UnityEngine;
using Zorro.Core.Serizalization;

namespace Peak.Afflictions;

[Serializable]
public class Affliction_Sunscreen : Affliction
{
	public Affliction_Sunscreen()
	{
	}

	public Affliction_Sunscreen(float totalTime)
		: base(totalTime)
	{
		base.totalTime = totalTime;
	}

	protected override void UpdateEffect()
	{
	}

	internal override void UpdateEffectNetworked()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		character.refs.customization.PulseStatus(Color.white);
	}

	public override void Serialize(BinarySerializer serializer)
	{
		serializer.WriteFloat(totalTime);
	}

	public override void Deserialize(BinaryDeserializer serializer)
	{
		totalTime = serializer.ReadFloat();
	}

	public override AfflictionType GetAfflictionType()
	{
		return AfflictionType.Sunscreen;
	}

	public override void OnApplied()
	{
		if (character.IsLocal)
		{
			character.data.wearingSunscreen = true;
			GUIManager.instance.StartSunscreen();
		}
	}

	public override void OnRemoved()
	{
		if (character.IsLocal)
		{
			character.data.wearingSunscreen = false;
			GUIManager.instance.EndSunscreen();
		}
	}

	public override void Stack(Affliction incomingAffliction)
	{
		timeElapsed = 0f;
	}
}
