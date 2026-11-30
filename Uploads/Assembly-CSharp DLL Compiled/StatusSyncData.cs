using System.Collections.Generic;
using Zorro.Core.Serizalization;

public struct StatusSyncData : IBinarySerializable
{
	public List<float> statusList;

	public void Serialize(BinarySerializer serializer)
	{
		serializer.WriteInt(statusList.Count);
		for (int i = 0; i < statusList.Count; i++)
		{
			serializer.WriteFloat(statusList[i]);
		}
	}

	public void Deserialize(BinaryDeserializer deserializer)
	{
		int num = deserializer.ReadInt();
		statusList = new List<float>();
		for (int i = 0; i < num; i++)
		{
			statusList.Add(deserializer.ReadFloat());
		}
	}
}
