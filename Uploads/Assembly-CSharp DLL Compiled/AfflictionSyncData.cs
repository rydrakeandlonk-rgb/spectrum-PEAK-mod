using System.Collections.Generic;
using Peak.Afflictions;
using Zorro.Core.Serizalization;

public struct AfflictionSyncData : IBinarySerializable
{
	public List<Affliction> afflictions;

	public void Serialize(BinarySerializer serializer)
	{
		if (afflictions == null)
		{
			afflictions = new List<Affliction>();
		}
		serializer.WriteInt(afflictions.Count);
		for (int i = 0; i < afflictions.Count; i++)
		{
			serializer.WriteInt((int)afflictions[i].GetAfflictionType());
			afflictions[i].Serialize(serializer);
		}
	}

	public void Deserialize(BinaryDeserializer deserializer)
	{
		afflictions = new List<Affliction>();
		int num = deserializer.ReadInt();
		for (int i = 0; i < num; i++)
		{
			Affliction affliction = Affliction.CreateBlankAffliction((Affliction.AfflictionType)deserializer.ReadInt());
			if (affliction == null)
			{
				break;
			}
			affliction.Deserialize(deserializer);
			afflictions.Add(affliction);
		}
	}
}
