using ExitGames.Client.Photon;
using Zorro.Core.Serizalization;
using Zorro.PhotonUtility;

public class SyncLavaRisingPackage : CustomCommandPackage<CustomCommandType>
{
	public bool Started;

	public bool Ended;

	public float Time;

	public float TimeWaited;

	public SyncLavaRisingPackage()
	{
	}

	public SyncLavaRisingPackage(bool started, bool ended, float time, float timeWaited)
	{
		Started = started;
		Ended = ended;
		Time = time;
		TimeWaited = timeWaited;
	}

	protected override void SerializeData(BinarySerializer binarySerializer)
	{
		binarySerializer.WriteBool(Started);
		binarySerializer.WriteBool(Ended);
		binarySerializer.WriteFloat(Time);
		binarySerializer.WriteFloat(TimeWaited);
	}

	public override void DeserializeData(BinaryDeserializer binaryDeserializer)
	{
		Started = binaryDeserializer.ReadBool();
		Ended = binaryDeserializer.ReadBool();
		Time = binaryDeserializer.ReadFloat();
		TimeWaited = binaryDeserializer.ReadFloat();
	}

	public override CustomCommandType GetCommandType()
	{
		return CustomCommandType.SyncLavaRising;
	}

	public override SendOptions GetSendOptions()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return SendOptions.SendReliable;
	}
}
