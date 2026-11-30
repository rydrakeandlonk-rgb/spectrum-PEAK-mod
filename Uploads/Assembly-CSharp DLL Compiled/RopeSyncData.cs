using Unity.Mathematics;
using UnityEngine;
using Zorro.Core.Serizalization;

public struct RopeSyncData : IBinarySerializable
{
	public struct SegmentData : IBinarySerializable
	{
		public float3 position;

		public Quaternion rotation;

		public void Serialize(BinarySerializer serializer)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			serializer.WriteFloat3(position);
			serializer.WriteQuaternion(rotation);
		}

		public void Deserialize(BinaryDeserializer deserializer)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			position = deserializer.ReadFloat3();
			rotation = deserializer.ReadQuaternion();
		}
	}

	public SegmentData[] segments;

	public bool isVisible;

	public bool updateVisualizerManually;

	public void Serialize(BinarySerializer serializer)
	{
		serializer.WriteBool(isVisible);
		serializer.WriteBool(updateVisualizerManually);
		if (segments == null)
		{
			serializer.WriteUshort((ushort)0);
			return;
		}
		ushort num = (ushort)segments.Length;
		serializer.WriteUshort(num);
		for (int i = 0; i < num; i++)
		{
			segments[i].Serialize(serializer);
		}
	}

	public void Deserialize(BinaryDeserializer deserializer)
	{
		isVisible = deserializer.ReadBool();
		updateVisualizerManually = deserializer.ReadBool();
		ushort num = deserializer.ReadUShort();
		segments = new SegmentData[num];
		for (int i = 0; i < num; i++)
		{
			segments[i] = IBinarySerializable.Deserialize<SegmentData>(deserializer);
		}
	}
}
