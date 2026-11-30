using Zorro.Core.Serizalization;

public class OptionableBoolItemData : DataEntryValue
{
	public bool HasData;

	public bool Value;

	public override void SerializeValue(BinarySerializer serializer)
	{
		serializer.WriteBool(HasData);
		if (HasData)
		{
			serializer.WriteBool(Value);
		}
	}

	public override void DeserializeValue(BinaryDeserializer deserializer)
	{
		HasData = deserializer.ReadBool();
		if (HasData)
		{
			Value = deserializer.ReadBool();
		}
	}

	public override string ToString()
	{
		if (!HasData)
		{
			return "No Data";
		}
		return Value.ToString();
	}
}
