using System;
using Zorro.Core.Serizalization;

namespace Peak.Afflictions;

[Serializable]
public class Affliction_PreventPoisonHealing : Affliction
{
	public Affliction_PreventPoisonHealing()
	{
	}

	public Affliction_PreventPoisonHealing(float totalTime)
		: base(totalTime)
	{
	}

	public override AfflictionType GetAfflictionType()
	{
		return AfflictionType.PreventPoisonHealing;
	}

	public override void Serialize(BinarySerializer serializer)
	{
		serializer.WriteFloat(totalTime);
	}

	public override void Deserialize(BinaryDeserializer serializer)
	{
		totalTime = serializer.ReadFloat();
	}

	public override void Stack(Affliction incomingAffliction)
	{
		totalTime = incomingAffliction.totalTime;
	}
}
