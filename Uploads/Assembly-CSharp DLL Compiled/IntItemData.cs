using Zorro.Core.Serizalization;

public class IntItemData : DataEntryValue
{
	public int Value;

	public override void SerializeValue(BinarySerializer serializer)
	{
		serializer.WriteInt(Value);
	}

	public override void DeserializeValue(BinaryDeserializer deserializer)
	{
		Value = deserializer.ReadInt();
	}

	public override string ToString()
	{
		return Value.ToString();
	}
}
