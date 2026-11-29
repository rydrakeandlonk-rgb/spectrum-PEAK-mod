using System;
using Zorro.Core.Serizalization;

namespace Peak.Afflictions;

[Serializable]
public class Affliction_AddBonusStamina : Affliction
{
	public float staminaAmount;

	public Affliction_AddBonusStamina()
	{
	}

	public Affliction_AddBonusStamina(float staminaAmount, float totalTime)
		: base(totalTime)
	{
		this.staminaAmount = staminaAmount;
	}

	public override AfflictionType GetAfflictionType()
	{
		return AfflictionType.AddBonusStamina;
	}

	public override void Stack(Affliction incomingAffliction)
	{
		OnApplied();
	}

	public override void OnApplied()
	{
		if (character.IsLocal)
		{
			character.AddExtraStamina(staminaAmount);
		}
	}

	public override void Serialize(BinarySerializer serializer)
	{
		serializer.WriteFloat(staminaAmount);
		serializer.WriteFloat(totalTime);
	}

	public override void Deserialize(BinaryDeserializer serializer)
	{
		staminaAmount = serializer.ReadFloat();
		totalTime = serializer.ReadFloat();
	}
}
