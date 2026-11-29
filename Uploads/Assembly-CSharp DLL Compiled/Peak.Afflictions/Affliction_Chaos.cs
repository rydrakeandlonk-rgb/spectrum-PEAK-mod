using System;
using System.Collections.Generic;
using UnityEngine;
using Zorro.Core.Serizalization;

namespace Peak.Afflictions;

[Serializable]
public class Affliction_Chaos : Affliction
{
	public float statusAmountAverage;

	public float statusAmountStandardDeviation;

	public float averageBonusStamina;

	public float standardDeviationBonusStamina;

	public Affliction_Chaos()
	{
	}

	public Affliction_Chaos(float statusAmountAverage, float statusAmountStandardDeviation, float averageBonusStamina, float standardDeviationBonusStamina)
	{
		this.statusAmountAverage = statusAmountAverage;
		this.statusAmountStandardDeviation = statusAmountStandardDeviation;
		this.averageBonusStamina = averageBonusStamina;
		this.standardDeviationBonusStamina = standardDeviationBonusStamina;
	}

	public override void OnApplied()
	{
		if (!character.IsLocal)
		{
			return;
		}
		List<CharacterAfflictions.STATUSTYPE> list = new List<CharacterAfflictions.STATUSTYPE>
		{
			CharacterAfflictions.STATUSTYPE.Cold,
			CharacterAfflictions.STATUSTYPE.Hot,
			CharacterAfflictions.STATUSTYPE.Poison,
			CharacterAfflictions.STATUSTYPE.Drowsy,
			CharacterAfflictions.STATUSTYPE.Injury,
			CharacterAfflictions.STATUSTYPE.Hunger,
			CharacterAfflictions.STATUSTYPE.Spores,
			CharacterAfflictions.STATUSTYPE.Curse
		};
		character.refs.afflictions.ClearAllStatus(excludeCurse: false);
		float num = Mathf.Clamp(Util.GenerateNormalDistribution(statusAmountAverage, statusAmountStandardDeviation), 0f, 1f);
		float num2 = num;
		while (num2 > 0.05f && list.Count != 0)
		{
			int index = Random.Range(0, list.Count);
			CharacterAfflictions.STATUSTYPE sTATUSTYPE = list[index];
			float num3 = 0f;
			if (list.Count == 1)
			{
				num3 = num2;
			}
			else
			{
				num3 = num * Util.GenerateNormalDistribution(0.3f, 0.5f);
				if (sTATUSTYPE == CharacterAfflictions.STATUSTYPE.Curse)
				{
					num3 *= 0.5f;
				}
			}
			num3 = Mathf.Min(num3, num2);
			if (!(num3 < 0.025f))
			{
				character.refs.afflictions.AddStatus(sTATUSTYPE, num3, fromRPC: false, playEffects: true, notify: true, ignoreInvincibility: true);
				list.RemoveAt(index);
				switch (sTATUSTYPE)
				{
				case CharacterAfflictions.STATUSTYPE.Hot:
					list.Remove(CharacterAfflictions.STATUSTYPE.Cold);
					break;
				case CharacterAfflictions.STATUSTYPE.Cold:
					list.Remove(CharacterAfflictions.STATUSTYPE.Hot);
					break;
				}
				num2 -= num3;
			}
		}
		float extraStamina = Mathf.Clamp(Util.GenerateNormalDistribution(averageBonusStamina, standardDeviationBonusStamina), 0f, 1f);
		character.SetExtraStamina(extraStamina);
		character.refs.afflictions.RemoveAffliction(this);
	}

	public override AfflictionType GetAfflictionType()
	{
		return AfflictionType.Chaos;
	}

	public override void Stack(Affliction incomingAffliction)
	{
	}

	public override void Serialize(BinarySerializer serializer)
	{
		serializer.WriteFloat(statusAmountAverage);
		serializer.WriteFloat(statusAmountStandardDeviation);
		serializer.WriteFloat(averageBonusStamina);
		serializer.WriteFloat(standardDeviationBonusStamina);
	}

	public override void Deserialize(BinaryDeserializer serializer)
	{
		statusAmountAverage = serializer.ReadFloat();
		statusAmountStandardDeviation = serializer.ReadFloat();
		averageBonusStamina = serializer.ReadFloat();
		standardDeviationBonusStamina = serializer.ReadFloat();
	}
}
