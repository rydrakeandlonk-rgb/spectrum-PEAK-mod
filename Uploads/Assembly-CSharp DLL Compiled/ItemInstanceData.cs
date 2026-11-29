using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zorro.Core.Serizalization;

public class ItemInstanceData : IBinarySerializable
{
	public Guid guid;

	public Dictionary<DataEntryKey, DataEntryValue> data = new Dictionary<DataEntryKey, DataEntryValue>();

	public ItemInstanceData()
	{
	}

	public ItemInstanceData(Guid guid)
	{
		this.guid = guid;
	}

	public ItemInstanceData Copy()
	{
		ItemInstanceData itemInstanceData = new ItemInstanceData(Guid.NewGuid());
		foreach (KeyValuePair<DataEntryKey, DataEntryValue> datum in data)
		{
			DataEntryKey key = datum.Key;
			if (DataEntryValue.TryCopy(datum.Value, out var copy))
			{
				DataEntryValue value = copy;
				itemInstanceData.data.Add(key, value);
			}
			else
			{
				Debug.Log((object)$"Failed to copy {datum.Value.GetType()}");
			}
		}
		return itemInstanceData;
	}

	public void Serialize(BinarySerializer serializer)
	{
		List<KeyValuePair<DataEntryKey, DataEntryValue>> list = data.ToList();
		byte b = (byte)list.Count;
		serializer.WriteByte(b);
		foreach (KeyValuePair<DataEntryKey, DataEntryValue> item in list)
		{
			DataEntryKey key = item.Key;
			DataEntryValue value = item.Value;
			serializer.WriteByte((byte)key);
			serializer.WriteByte(DataEntryValue.GetTypeValue(value.GetType()));
			value.Serialize(serializer);
		}
	}

	public void Deserialize(BinaryDeserializer deserializer)
	{
		byte b = deserializer.ReadByte();
		data = new Dictionary<DataEntryKey, DataEntryValue>(b);
		for (int i = 0; i < b; i++)
		{
			DataEntryKey key = (DataEntryKey)deserializer.ReadByte();
			DataEntryValue newFromValue = DataEntryValue.GetNewFromValue(deserializer.ReadByte());
			newFromValue.Init();
			newFromValue.Deserialize(deserializer);
			data.Add(key, newFromValue);
		}
	}

	public bool HasData(DataEntryKey key)
	{
		return data.ContainsKey(key);
	}

	public bool TryGetDataEntry<T>(DataEntryKey key, out T value) where T : DataEntryValue
	{
		bool flag = data.TryGetValue(key, out var value2);
		if (flag)
		{
			value = (T)value2;
			return flag;
		}
		value = null;
		return flag;
	}

	public T RegisterNewEntry<T>(DataEntryKey key) where T : DataEntryValue, new()
	{
		T val = new T();
		val.Init();
		data.Add(key, val);
		return val;
	}

	public T RegisterEntry<T>(DataEntryKey key, T value) where T : DataEntryValue, new()
	{
		value.Init();
		data.Add(key, value);
		return value;
	}
}
