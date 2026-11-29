using System;
using ExitGames.Client.Photon;
using Photon.Pun;
using Unity.Collections;
using Zorro.Core;
using Zorro.Core.Serizalization;

public static class CustomTypeRPCSerialization
{
	public static void Initialize()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		//IL_002c: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		//IL_0059: Expected Obj, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		//IL_0086: Expected Obj, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		//IL_00b3: Expected Obj, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected Obj, but got Unknown
		//IL_00e0: Expected Obj, but got Unknown
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected Obj, but got Unknown
		//IL_010d: Expected Obj, but got Unknown
		PhotonPeer.RegisterType(typeof(PhotonView), byte.MaxValue, (SerializeMethod)SerializePhotonView, (DeserializeMethod)DeserializePhotonView);
		PhotonPeer.RegisterType(typeof(ItemInstanceData), (byte)254, (SerializeMethod)SerializeItemData, (DeserializeMethod)DeserializeItemData);
		PhotonPeer.RegisterType(typeof(BackpackReference), (byte)253, (SerializeMethod)SerializeBackpackRef, (DeserializeMethod)DeserializeBackpackRef);
		PhotonPeer.RegisterType(typeof(ReconnectData), (byte)252, (SerializeMethod)SerializeReconnectData, (DeserializeMethod)DeserializeReconnectData);
		PhotonPeer.RegisterType(typeof(CharacterStats.SyncData), (byte)251, (SerializeMethod)SerializeScoutReport, (DeserializeMethod)DeserializeScoutReport);
		PhotonPeer.RegisterType(typeof(SerializableRunBasedValues), (byte)250, (SerializeMethod)SerializeAchievementProgress, (DeserializeMethod)DeserializeAchievementProgress);
	}

	public static object DeserializeAchievementProgress(byte[] buffer)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		BinaryDeserializer val = new BinaryDeserializer(buffer, (Allocator)2);
		SerializableRunBasedValues serializableRunBasedValues = IBinarySerializable.Deserialize<SerializableRunBasedValues>(val);
		val.Dispose();
		return serializableRunBasedValues;
	}

	public static byte[] SerializeAchievementProgress(object obj)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (!(obj is SerializableRunBasedValues serializableRunBasedValues))
		{
			throw new InvalidCastException("Called SerializeAchievementProgress on " + obj.GetType().Name);
		}
		BinarySerializer val = new BinarySerializer(500, (Allocator)2);
		serializableRunBasedValues.Serialize(val);
		byte[] result = NativeArrayExtensions.ToByteArray(val.buffer);
		val.Dispose();
		return result;
	}

	private static object DeserializeScoutReport(byte[] buffer)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		BinaryDeserializer val = new BinaryDeserializer(buffer, (Allocator)2);
		CharacterStats.SyncData syncData = IBinarySerializable.Deserialize<CharacterStats.SyncData>(val);
		val.Dispose();
		return syncData;
	}

	private static byte[] SerializeScoutReport(object obj)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (!(obj is CharacterStats.SyncData syncData))
		{
			throw new InvalidCastException("Called SerializeScoutReport on " + obj.GetType().Name);
		}
		BinarySerializer val = new BinarySerializer(3000, (Allocator)2);
		syncData.Serialize(val);
		byte[] result = NativeArrayExtensions.ToByteArray(val.buffer);
		val.Dispose();
		return result;
	}

	public static object DeserializeReconnectData(byte[] buffer)
	{
		return ReconnectData.Deserialize(buffer);
	}

	public static byte[] SerializeReconnectData(object customObject)
	{
		if (customObject is ReconnectData reconnectData)
		{
			return reconnectData.Serialize();
		}
		throw new Exception("Could not serialize reconnect data, type: " + customObject.GetType().Name);
	}

	private static object DeserializeBackpackRef(byte[] serializedcustomobject)
	{
		return IBinarySerializable.GetFromManagedArray<BackpackReference>(serializedcustomobject);
	}

	private static byte[] SerializeBackpackRef(object customobject)
	{
		return IBinarySerializable.ToManagedArray<BackpackReference>((BackpackReference)customobject);
	}

	private static object DeserializeItemData(byte[] serializedcustomobject)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		NativeArray<byte> val = ArrayExtensions.ToNativeArray<byte>(serializedcustomobject, (Allocator)2);
		BinaryDeserializer val2 = new BinaryDeserializer(val);
		Guid guid = val2.ReadGuid();
		if (!ItemInstanceDataHandler.TryGetInstanceData(guid, out var o))
		{
			o = new ItemInstanceData(guid);
			ItemInstanceDataHandler.AddInstanceData(o);
		}
		o.Deserialize(val2);
		val.Dispose();
		return o;
	}

	private static byte[] SerializeItemData(object d)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected Obj, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		ItemInstanceData itemInstanceData = (ItemInstanceData)d;
		BinarySerializer val = new BinarySerializer(24, (Allocator)2);
		val.WriteGuid(itemInstanceData.guid);
		itemInstanceData.Serialize(val);
		byte[] result = NativeArrayExtensions.ToByteArray(val.buffer);
		val.Dispose();
		return result;
	}

	public static object DeserializePhotonView(byte[] data)
	{
		return PhotonView.Find(BitConverter.ToInt32(data));
	}

	public static byte[] SerializePhotonView(object customType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return BitConverter.GetBytes(((PhotonView)customType).ViewID);
	}
}
