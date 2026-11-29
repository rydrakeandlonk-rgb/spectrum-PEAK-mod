using System;
using UnityEngine;
using Zorro.Core.Serizalization;

namespace Peak.Afflictions;

[Serializable]
public class Affliction_InfiniteStamina : Affliction
{
	[SerializeReference]
	public Affliction drowsyAffliction;

	public float climbDelay;

	public Affliction_InfiniteStamina(float totalTime)
		: base(totalTime)
	{
	}

	public Affliction_InfiniteStamina()
	{
	}

	public override AfflictionType GetAfflictionType()
	{
		return AfflictionType.InfiniteStamina;
	}

	public override void Stack(Affliction incomingAffliction)
	{
		if (incomingAffliction is Affliction_InfiniteStamina affliction_InfiniteStamina)
		{
			if (incomingAffliction.totalTime > totalTime - timeElapsed)
			{
				timeElapsed = 0f;
				totalTime = incomingAffliction.totalTime;
			}
			totalTime = Mathf.Max(totalTime, incomingAffliction.totalTime);
			if (drowsyAffliction != null)
			{
				drowsyAffliction.totalTime += affliction_InfiniteStamina.drowsyAffliction.totalTime;
			}
		}
	}

	public override void OnApplied()
	{
		if (character.IsLocal)
		{
			GUIManager.instance.StartSugarRush();
			character.infiniteStam = true;
		}
	}

	public override void OnRemoved()
	{
		if (character.IsLocal)
		{
			GUIManager.instance.EndSugarRush();
			if (drowsyAffliction != null)
			{
				character.refs.afflictions.AddAffliction(drowsyAffliction);
			}
			character.infiniteStam = false;
		}
	}

	public override void Serialize(BinarySerializer serializer)
	{
		serializer.WriteFloat(totalTime);
		serializer.WriteFloat(climbDelay);
		bool flag = drowsyAffliction != null;
		serializer.WriteBool(flag);
		if (flag)
		{
			drowsyAffliction.Serialize(serializer);
		}
	}

	public override void Deserialize(BinaryDeserializer serializer)
	{
		totalTime = serializer.ReadFloat();
		climbDelay = serializer.ReadFloat();
		bonusTime = climbDelay;
		if (serializer.ReadBool())
		{
			drowsyAffliction = new Affliction_AdjustDrowsyOverTime();
			drowsyAffliction.Deserialize(serializer);
		}
	}

	protected override void UpdateEffect()
	{
		if (character.data.isClimbing)
		{
			climbDelay = 0f;
			bonusTime = 0f;
		}
	}
}
