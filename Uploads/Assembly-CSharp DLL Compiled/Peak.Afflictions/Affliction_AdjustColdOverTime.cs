using System;
using UnityEngine;
using Zorro.Core.Serizalization;

namespace Peak.Afflictions;

[Serializable]
public class Affliction_AdjustColdOverTime : Affliction
{
	public float statusPerSecond;

	public Affliction_AdjustColdOverTime()
	{
	}

	public Affliction_AdjustColdOverTime(float statusPerSecond, float totalTime)
		: base(totalTime)
	{
		this.statusPerSecond = statusPerSecond;
		base.totalTime = totalTime;
	}

	protected override void UpdateEffect()
	{
		character.refs.afflictions.AdjustStatus(CharacterAfflictions.STATUSTYPE.Cold, statusPerSecond * Time.deltaTime);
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
		return AfflictionType.ColdOverTime;
	}

	public override void OnApplied()
	{
		if (character.IsLocal && statusPerSecond < 0f)
		{
			GUIManager.instance.StartHeat();
		}
	}

	public override void OnRemoved()
	{
		if (character.IsLocal && statusPerSecond < 0f)
		{
			GUIManager.instance.EndHeat();
		}
	}

	public override void Stack(Affliction incomingAffliction)
	{
		totalTime += incomingAffliction.totalTime;
		if (incomingAffliction is Affliction_AdjustColdOverTime affliction_AdjustColdOverTime)
		{
			statusPerSecond = Mathf.Max(affliction_AdjustColdOverTime.statusPerSecond, statusPerSecond);
		}
	}
}
