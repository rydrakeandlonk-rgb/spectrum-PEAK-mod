using UnityEngine;
using Zorro.Core.Serizalization;

namespace Peak.Afflictions;

public class Affliction_HealAll : Affliction
{
	public float maxHealing;

	private static CharacterAfflictions.STATUSTYPE[] statusesToHeal = new CharacterAfflictions.STATUSTYPE[6]
	{
		CharacterAfflictions.STATUSTYPE.Injury,
		CharacterAfflictions.STATUSTYPE.Spores,
		CharacterAfflictions.STATUSTYPE.Poison,
		CharacterAfflictions.STATUSTYPE.Cold,
		CharacterAfflictions.STATUSTYPE.Hot,
		CharacterAfflictions.STATUSTYPE.Drowsy
	};

	public override AfflictionType GetAfflictionType()
	{
		return AfflictionType.HealAll;
	}

	public override void Stack(Affliction incomingAffliction)
	{
	}

	public override void Serialize(BinarySerializer serializer)
	{
		serializer.WriteFloat(maxHealing);
	}

	public override void Deserialize(BinaryDeserializer serializer)
	{
		maxHealing = serializer.ReadFloat();
	}

	public static float GetTotalPotentialHeal(Character targetCharacter, float maxHealing)
	{
		float num = 0f;
		CharacterAfflictions.STATUSTYPE[] array = statusesToHeal;
		foreach (CharacterAfflictions.STATUSTYPE statusType in array)
		{
			float currentStatus = targetCharacter.refs.afflictions.GetCurrentStatus(statusType);
			if (currentStatus > 0f)
			{
				float num2 = Mathf.Min(currentStatus, maxHealing - num);
				num = Mathf.Min(maxHealing, num + num2);
				if (num == maxHealing)
				{
					return num;
				}
			}
		}
		return num;
	}

	public override void OnApplied()
	{
		float num = 0f;
		CharacterAfflictions.STATUSTYPE[] array = statusesToHeal;
		foreach (CharacterAfflictions.STATUSTYPE statusType in array)
		{
			float currentStatus = character.refs.afflictions.GetCurrentStatus(statusType);
			if (currentStatus > 0f)
			{
				float num2 = Mathf.Min(currentStatus, maxHealing - num);
				character.refs.afflictions.SubtractStatus(statusType, num2);
				num = Mathf.Min(maxHealing, num + num2);
				if (num == maxHealing)
				{
					break;
				}
			}
		}
	}
}
