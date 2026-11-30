using System;
using System.Collections.Generic;
using Zorro.Core.Serizalization;

[Serializable]
public struct RunSettingSyncData : IBinarySerializable
{
	public Dictionary<string, int> settingValues;

	public bool isCustomRun { get; private set; }

	public void SetData(Dictionary<string, RunSettings.RunSetting> dict, bool isCustomRun)
	{
		settingValues = new Dictionary<string, int>();
		foreach (KeyValuePair<string, RunSettings.RunSetting> item in dict)
		{
			settingValues.Add(item.Key, item.Value.currentValue);
		}
		this.isCustomRun = isCustomRun;
	}

	public void Serialize(BinarySerializer serializer)
	{
		if (settingValues == null)
		{
			settingValues = new Dictionary<string, int>();
		}
		serializer.WriteBool(isCustomRun);
		int count = settingValues.Count;
		serializer.WriteUshort((ushort)count);
		for (ushort num = 0; num < RunSettings.alphabetizedIndices.Length; num++)
		{
			int value = 0;
			settingValues.TryGetValue(RunSettings.alphabetizedIndices[num], out value);
			serializer.WriteUshort(num);
			serializer.WriteInt(value);
		}
	}

	public void Deserialize(BinaryDeserializer deserializer)
	{
		isCustomRun = deserializer.ReadBool();
		settingValues = new Dictionary<string, int>();
		settingValues.Clear();
		ushort num = deserializer.ReadUShort();
		for (int i = 0; i < num; i++)
		{
			ushort num2 = deserializer.ReadUShort();
			string key = RunSettings.alphabetizedIndices[num2];
			int value = deserializer.ReadInt();
			settingValues.Add(key, value);
		}
	}
}
