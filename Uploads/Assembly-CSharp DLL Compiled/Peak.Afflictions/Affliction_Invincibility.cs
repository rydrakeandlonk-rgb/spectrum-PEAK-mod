using System;
using UnityEngine;
using Zorro.Core.Serizalization;

namespace Peak.Afflictions;

[Serializable]
public class Affliction_Invincibility : Affliction
{
	private Color gold = new Color(0.9f, 0.59f, 0.035f);

	public bool isFromMilk;

	public bool isFromAmulet;

	internal override void UpdateEffectNetworked()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		character.refs.customization.PulseStatus(gold, Mathf.Clamp01(totalTime - timeElapsed));
	}

	public override AfflictionType GetAfflictionType()
	{
		return AfflictionType.Invincibility;
	}

	public override void Stack(Affliction incomingAffliction)
	{
		totalTime = incomingAffliction.totalTime;
		timeElapsed = 0f;
		character.data.RecalculateInvincibility();
		isFromMilk = isFromMilk || (incomingAffliction as Affliction_Invincibility).isFromMilk;
		PlayVFX();
	}

	public override void OnApplied()
	{
		character.data.RecalculateInvincibility();
		PlayVFX();
	}

	private void PlayVFX()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (isFromAmulet)
		{
			Object.Instantiate<TurtleShell>(character.refs.turtleShell, ((Component)character.GetBodypartRig(BodypartType.Hip)).transform.position, Quaternion.identity).Initialize(character);
		}
	}

	public override void OnRemoved()
	{
		character.data.RecalculateInvincibility();
	}

	public override void Serialize(BinarySerializer serializer)
	{
		serializer.WriteFloat(totalTime);
		serializer.WriteBool(isFromMilk);
		serializer.WriteBool(isFromAmulet);
	}

	public override void Deserialize(BinaryDeserializer serializer)
	{
		totalTime = serializer.ReadFloat();
		isFromMilk = serializer.ReadBool();
		isFromAmulet = serializer.ReadBool();
	}

	public Affliction_Invincibility()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
	}
}
