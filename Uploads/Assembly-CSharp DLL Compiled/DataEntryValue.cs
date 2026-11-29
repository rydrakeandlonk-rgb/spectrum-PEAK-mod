using System;
using Zorro.Core.Serizalization;

public abstract class DataEntryValue : IBinarySerializable
{
	public void Serialize(BinarySerializer serializer)
	{
		SerializeValue(serializer);
	}

	public void Deserialize(BinaryDeserializer deserializer)
	{
		DeserializeValue(deserializer);
	}

	public virtual void Init()
	{
	}

	public abstract void SerializeValue(BinarySerializer serializer);

	public abstract void DeserializeValue(BinaryDeserializer deserializer);

	public static byte GetTypeValue(Type type)
	{
		if (type == typeof(IntItemData))
		{
			return 1;
		}
		if (type == typeof(OptionableIntItemData))
		{
			return 2;
		}
		if (type == typeof(BoolItemData))
		{
			return 3;
		}
		if (type == typeof(FloatItemData))
		{
			return 4;
		}
		if (type == typeof(OptionableBoolItemData))
		{
			return 5;
		}
		if (type == typeof(BackpackData))
		{
			return 6;
		}
		if (type == typeof(ColorItemData))
		{
			return 7;
		}
		return 0;
	}

	public static bool TryCopy(DataEntryValue incomingValue, out DataEntryValue copy)
	{
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		switch (GetTypeValue(incomingValue.GetType()))
		{
		case 1:
			copy = new IntItemData
			{
				Value = ((IntItemData)incomingValue).Value
			};
			return true;
		case 2:
		{
			OptionableIntItemData optionableIntItemData = (OptionableIntItemData)incomingValue;
			bool hasData2 = optionableIntItemData.HasData;
			OptionableIntItemData optionableIntItemData2 = new OptionableIntItemData();
			optionableIntItemData2.HasData = hasData2;
			if (hasData2)
			{
				optionableIntItemData2.Value = optionableIntItemData.Value;
			}
			copy = optionableIntItemData2;
			return true;
		}
		case 3:
			copy = new BoolItemData
			{
				Value = ((BoolItemData)incomingValue).Value
			};
			return true;
		case 4:
			copy = new FloatItemData
			{
				Value = ((FloatItemData)incomingValue).Value
			};
			return true;
		case 5:
		{
			OptionableBoolItemData optionableBoolItemData = (OptionableBoolItemData)incomingValue;
			bool hasData = optionableBoolItemData.HasData;
			OptionableBoolItemData optionableBoolItemData2 = new OptionableBoolItemData();
			optionableBoolItemData2.HasData = hasData;
			if (hasData)
			{
				optionableBoolItemData2.Value = optionableBoolItemData.Value;
			}
			copy = optionableBoolItemData2;
			return true;
		}
		case 6:
			copy = null;
			return false;
		case 7:
			copy = new ColorItemData
			{
				Value = ((ColorItemData)incomingValue).Value
			};
			return true;
		default:
			copy = null;
			return false;
		}
	}

	public static DataEntryValue GetNewFromValue(byte value)
	{
		return value switch
		{
			1 => (DataEntryValue)new IntItemData(), 
			2 => new OptionableIntItemData(), 
			3 => new BoolItemData(), 
			4 => new FloatItemData(), 
			5 => new OptionableBoolItemData(), 
			6 => new BackpackData(), 
			7 => new ColorItemData(), 
			_ => throw new NotImplementedException(), 
		};
	}
}
