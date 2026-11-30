using ExitGames.Client.Photon;
using Zorro.Core.Serizalization;
using Zorro.PhotonUtility;

public class SyncMapHandlerDebugCommandPackage : CustomCommandPackage<CustomCommandType>
{
	public int[] PlayerToTeleport;

	public Segment Segment;

	public SyncMapHandlerDebugCommandPackage()
	{
	}

	public SyncMapHandlerDebugCommandPackage(Segment segment, int[] playersToTeleport)
	{
		Segment = segment;
		PlayerToTeleport = playersToTeleport;
	}

	protected override void SerializeData(BinarySerializer binarySerializer)
	{
		binarySerializer.WriteByte((byte)Segment);
		binarySerializer.WriteByte((byte)PlayerToTeleport.Length);
		int[] playerToTeleport = PlayerToTeleport;
		foreach (int num in playerToTeleport)
		{
			binarySerializer.WriteInt(num);
		}
	}

	public override void DeserializeData(BinaryDeserializer binaryDeserializer)
	{
		Segment = (Segment)binaryDeserializer.ReadByte();
		byte b = binaryDeserializer.ReadByte();
		PlayerToTeleport = new int[b];
		for (int i = 0; i < b; i++)
		{
			PlayerToTeleport[i] = binaryDeserializer.ReadInt();
		}
	}

	public override CustomCommandType GetCommandType()
	{
		return CustomCommandType.SyncMapHandlerDebugCommand;
	}

	public override SendOptions GetSendOptions()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return SendOptions.SendReliable;
	}
}
