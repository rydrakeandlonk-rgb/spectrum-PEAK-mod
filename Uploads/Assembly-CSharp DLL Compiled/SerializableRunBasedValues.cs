using System;
using System.Collections.Generic;
using Zorro.Core;
using Zorro.Core.Serizalization;

public struct SerializableRunBasedValues : IBinarySerializable
{
	internal Dictionary<RUNBASEDVALUETYPE, int> runBasedInts;

	internal Dictionary<RUNBASEDVALUETYPE, float> runBasedFloats;

	internal List<ushort> runBasedFruitsEaten;

	internal List<ushort> shroomBerriesEaten;

	internal List<ushort> nonToxicMushroomsEaten;

	internal List<ushort> gourmandRequirementsEaten;

	internal List<ACHIEVEMENTTYPE> achievementsEarnedThisRun;

	internal List<int> completedAscentsThisRun;

	internal List<ACHIEVEMENTTYPE> steamAchievementsPreviouslyUnlocked;

	public static SerializableRunBasedValues ConstructNew()
	{
		SerializableRunBasedValues result = default;
		result.Allocate();
		result.PrimeExistingAchievements();
		return result;
	}

	private void Allocate()
	{
		runBasedInts = new Dictionary<RUNBASEDVALUETYPE, int>();
		runBasedFloats = new Dictionary<RUNBASEDVALUETYPE, float>();
		runBasedFruitsEaten = new List<ushort>();
		shroomBerriesEaten = new List<ushort>();
		nonToxicMushroomsEaten = new List<ushort>();
		gourmandRequirementsEaten = new List<ushort>();
		achievementsEarnedThisRun = new List<ACHIEVEMENTTYPE>();
		completedAscentsThisRun = new List<int>();
		steamAchievementsPreviouslyUnlocked = new List<ACHIEVEMENTTYPE>();
	}

	internal void PrimeExistingAchievements()
	{
		steamAchievementsPreviouslyUnlocked.Clear();
		foreach (ACHIEVEMENTTYPE value in Enum.GetValues(typeof(ACHIEVEMENTTYPE)))
		{
			if (AchievementManager.IsRealAchievement(value) && Singleton<AchievementManager>.Instance.IsAchievementUnlocked(value))
			{
				steamAchievementsPreviouslyUnlocked.Add(value);
			}
		}
	}

	public void Serialize(BinarySerializer serializer)
	{
		SerializeRunBasedValues(serializer);
		SerializeUshortList(runBasedFruitsEaten, serializer);
		SerializeUshortList(shroomBerriesEaten, serializer);
		SerializeUshortList(gourmandRequirementsEaten, serializer);
		SerializeAchievementList(achievementsEarnedThisRun, serializer);
	}

	public void Deserialize(BinaryDeserializer deserializer)
	{
		Allocate();
		DeserializeRunBasedValues(deserializer);
		runBasedFruitsEaten = DeserializeUshortList(deserializer);
		shroomBerriesEaten = DeserializeUshortList(deserializer);
		gourmandRequirementsEaten = DeserializeUshortList(deserializer);
		achievementsEarnedThisRun = DeserializeAchievementList(deserializer);
		PrimeExistingAchievements();
	}

	public void SerializeRunBasedValues(BinarySerializer serializer)
	{
		int count = runBasedInts.Count;
		serializer.WriteInt(count);
		foreach (KeyValuePair<RUNBASEDVALUETYPE, int> runBasedInt in runBasedInts)
		{
			serializer.WriteInt((int)runBasedInt.Key);
			serializer.WriteInt(runBasedInt.Value);
		}
		int count2 = runBasedFloats.Count;
		serializer.WriteInt(count2);
		foreach (KeyValuePair<RUNBASEDVALUETYPE, float> runBasedFloat in runBasedFloats)
		{
			serializer.WriteInt((int)runBasedFloat.Key);
			serializer.WriteFloat(runBasedFloat.Value);
		}
	}

	public void DeserializeRunBasedValues(BinaryDeserializer deserializer)
	{
		runBasedInts.Clear();
		int num = deserializer.ReadInt();
		for (int i = 0; i < num; i++)
		{
			RUNBASEDVALUETYPE key = (RUNBASEDVALUETYPE)deserializer.ReadInt();
			int value = deserializer.ReadInt();
			runBasedInts.TryAdd(key, value);
		}
		runBasedFloats.Clear();
		int num2 = deserializer.ReadInt();
		for (int j = 0; j < num2; j++)
		{
			RUNBASEDVALUETYPE key2 = (RUNBASEDVALUETYPE)deserializer.ReadInt();
			float value2 = deserializer.ReadFloat();
			runBasedFloats.TryAdd(key2, value2);
		}
	}

	public void SerializeUshortList(List<ushort> list, BinarySerializer serializer)
	{
		if (list == null)
		{
			list = new List<ushort>();
		}
		serializer.WriteInt(list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			serializer.WriteUshort(list[i]);
		}
	}

	public List<ushort> DeserializeUshortList(BinaryDeserializer deserializer)
	{
		List<ushort> list = new List<ushort>();
		int num = deserializer.ReadInt();
		for (int i = 0; i < num; i++)
		{
			list.Add(deserializer.ReadUShort());
		}
		return list;
	}

	public void SerializeAchievementList(List<ACHIEVEMENTTYPE> list, BinarySerializer serializer)
	{
		if (list == null)
		{
			list = new List<ACHIEVEMENTTYPE>();
		}
		serializer.WriteInt(list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			serializer.WriteInt((int)list[i]);
		}
	}

	public List<ACHIEVEMENTTYPE> DeserializeAchievementList(BinaryDeserializer deserializer)
	{
		List<ACHIEVEMENTTYPE> list = new List<ACHIEVEMENTTYPE>();
		int num = deserializer.ReadInt();
		for (int i = 0; i < num; i++)
		{
			list.Add((ACHIEVEMENTTYPE)deserializer.ReadInt());
		}
		return list;
	}
}
