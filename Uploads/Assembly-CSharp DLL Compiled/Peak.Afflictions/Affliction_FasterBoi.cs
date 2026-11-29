using System;
using UnityEngine;
using Zorro.Core.Serizalization;

namespace Peak.Afflictions;

[Serializable]
public class Affliction_FasterBoi : Affliction
{
	public float moveSpeedMod = 1f;

	public float climbSpeedMod = 1f;

	public float drowsyOnEnd;

	private float cachedDrowsy;

	public float climbDelay;

	public override AfflictionType GetAfflictionType()
	{
		return AfflictionType.FasterBoi;
	}

	public override void Stack(Affliction incomingAffliction)
	{
		totalTime = Mathf.Max(totalTime, incomingAffliction.totalTime);
	}

	protected override void UpdateEffect()
	{
		if (character.data.isClimbing)
		{
			climbDelay = 0f;
			bonusTime = 0f;
		}
		character.refs.afflictions.AdjustStatus(CharacterAfflictions.STATUSTYPE.Drowsy, -1f * Time.deltaTime);
	}

	public override void OnApplied()
	{
		base.OnApplied();
		character.refs.movement.movementModifier += moveSpeedMod;
		character.refs.climbing.climbSpeedMod += climbSpeedMod;
		character.refs.ropeHandling.climbSpeedMod += climbSpeedMod;
		character.refs.vineClimbing.climbSpeedMod += climbSpeedMod;
		if (character.IsLocal)
		{
			GUIManager.instance.StartEnergyDrink();
		}
		cachedDrowsy = character.refs.afflictions.GetCurrentStatus(CharacterAfflictions.STATUSTYPE.Drowsy);
		character.refs.afflictions.SubtractStatus(CharacterAfflictions.STATUSTYPE.Drowsy, 0.5f);
		bonusTime = climbDelay;
	}

	public override void OnRemoved()
	{
		base.OnRemoved();
		character.refs.movement.movementModifier -= moveSpeedMod;
		character.refs.climbing.climbSpeedMod -= climbSpeedMod;
		character.refs.ropeHandling.climbSpeedMod -= climbSpeedMod;
		character.refs.vineClimbing.climbSpeedMod -= climbSpeedMod;
		character.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Drowsy, drowsyOnEnd);
		if (character.IsLocal)
		{
			GUIManager.instance.EndEnergyDrink();
		}
	}

	public override void Serialize(BinarySerializer serializer)
	{
		serializer.WriteFloat(totalTime);
		serializer.WriteFloat(moveSpeedMod);
		serializer.WriteFloat(climbSpeedMod);
		serializer.WriteFloat(drowsyOnEnd);
		serializer.WriteFloat(cachedDrowsy);
		serializer.WriteFloat(climbDelay);
	}

	public override void Deserialize(BinaryDeserializer serializer)
	{
		totalTime = serializer.ReadFloat();
		moveSpeedMod = serializer.ReadFloat();
		climbSpeedMod = serializer.ReadFloat();
		drowsyOnEnd = serializer.ReadFloat();
		cachedDrowsy = serializer.ReadFloat();
		climbDelay = serializer.ReadFloat();
		bonusTime = climbDelay;
	}
}
