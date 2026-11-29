using System.Globalization;
using Zorro.Core.Serizalization;

public class FloatItemData : DataEntryValue
{
	public float Value;

	public override void SerializeValue(BinarySerializer serializer)
	{
		serializer.WriteFloat(Value);
	}

	public override void DeserializeValue(BinaryDeserializer deserializer)
	{
		Value = deserializer.ReadFloat();
	}

	public override string ToString()
	{
		return Value.ToString(CultureInfo.InvariantCulture);
	}
}
