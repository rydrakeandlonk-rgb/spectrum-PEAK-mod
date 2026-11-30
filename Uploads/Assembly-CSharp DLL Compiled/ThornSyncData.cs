using System.Collections.Generic;
using Zorro.Core.Serizalization;

public struct ThornSyncData : IBinarySerializable
{
	public List<ushort> stuckThornIndices;

	public void Serialize(BinarySerializer serializer)
	{
		serializer.WriteInt(stuckThornIndices.Count);
		for (int i = 0; i < stuckThornIndices.Count; i++)
		{
			serializer.WriteUshort(stuckThornIndices[i]);
		}
	}

	public void Deserialize(BinaryDeserializer deserializer)
	{
		stuckThornIndices = new List<ushort>();
		int num = deserializer.ReadInt();
		for (ushort num2 = 0; num2 < num; num2++)
		{
			stuckThornIndices.Add(deserializer.ReadUShort());
		}
	}
}
