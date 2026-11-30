using ExitGames.Client.Photon;
using Zorro.Core.Serizalization;
using Zorro.PhotonUtility;

public class SyncPersistentPlayerDataPackage : CustomCommandPackage<CustomCommandType>
{
	public int ActorNumber;

	public PersistentPlayerData Data { get; set; }

	protected override void SerializeData(BinarySerializer binarySerializer)
	{
		binarySerializer.WriteInt(ActorNumber);
		Data.Serialize(binarySerializer);
	}

	public override void DeserializeData(BinaryDeserializer binaryDeserializer)
	{
		ActorNumber = binaryDeserializer.ReadInt();
		Data = IBinarySerializable.DeserializeClass<PersistentPlayerData>(binaryDeserializer);
	}

	public override CustomCommandType GetCommandType()
	{
		return CustomCommandType.SyncPersistentPlayerData;
	}

	public override SendOptions GetSendOptions()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return SendOptions.SendReliable;
	}
}
