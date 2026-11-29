using System;
using Zorro.Core.Serizalization;

namespace Peak.Afflictions;

[Serializable]
public class Affliction_ClearAllStatus : Affliction
{
	public bool excludeCurse;

	public bool includePetrify;

	public override AfflictionType GetAfflictionType()
	{
		return AfflictionType.ClearAllStatus;
	}

	public override void Stack(Affliction incomingAffliction)
	{
		OnApplied();
	}

	public override void OnApplied()
	{
		if (character.IsLocal)
		{
			character.refs.afflictions.ClearAllStatus(excludeCurse, !includePetrify);
		}
	}

	public override void Serialize(BinarySerializer serializer)
	{
		serializer.WriteBool(excludeCurse);
		serializer.WriteBool(includePetrify);
	}

	public override void Deserialize(BinaryDeserializer serializer)
	{
		excludeCurse = serializer.ReadBool();
		includePetrify = serializer.ReadBool();
	}
}
