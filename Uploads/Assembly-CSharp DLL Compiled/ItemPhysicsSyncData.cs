using Unity.Mathematics;
using UnityEngine;
using Zorro.Core.Serizalization;

public struct ItemPhysicsSyncData : IBinarySerializable
{
	public float3 position;

	public Quaternion rotation;

	public float3 linearVelocity;

	public float3 angularVelocity;

	public void Serialize(BinarySerializer serializer)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		serializer.WriteFloat3(position);
		serializer.WriteQuaternion(rotation);
		serializer.WriteHalf3((half3)linearVelocity);
		serializer.WriteHalf3((half3)angularVelocity);
	}

	public void Deserialize(BinaryDeserializer deserializer)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		position = deserializer.ReadFloat3();
		rotation = deserializer.ReadQuaternion();
		linearVelocity = float3.op_Implicit(deserializer.ReadHalf3());
		angularVelocity = float3.op_Implicit(deserializer.ReadHalf3());
	}
}
