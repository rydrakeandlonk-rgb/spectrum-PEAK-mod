using Zorro.Core.Serizalization;

public class BoolItemData : DataEntryValue
{
	public bool Value;

	public override void SerializeValue(BinarySerializer serializer)
	{
		serializer.WriteBool(Value);
	}

	public override void DeserializeValue(BinaryDeserializer deserializer)
	{
		Value = deserializer.ReadBool();
	}

	public override string ToString()
	{
		return Value.ToString();
	}
}
