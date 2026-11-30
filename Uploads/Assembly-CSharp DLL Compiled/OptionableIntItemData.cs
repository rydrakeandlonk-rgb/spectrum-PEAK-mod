using Zorro.Core.Serizalization;

public class OptionableIntItemData : DataEntryValue
{
	public bool HasData;

	public int Value;

	public override void SerializeValue(BinarySerializer serializer)
	{
		serializer.WriteBool(HasData);
		if (HasData)
		{
			serializer.WriteInt(Value);
		}
	}

	public override void DeserializeValue(BinaryDeserializer deserializer)
	{
		HasData = deserializer.ReadBool();
		if (HasData)
		{
			Value = deserializer.ReadInt();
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
