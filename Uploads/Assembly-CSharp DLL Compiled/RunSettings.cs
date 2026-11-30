using System;
using System.Collections.Generic;
using System.Linq;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using Zorro.Core;
using Zorro.Core.CLI;
using Zorro.Core.Serizalization;

public static class RunSettings
{
	public enum SETTINGTYPE
	{
		Fog = 100,
		HungerRate = 200,
		FallDamage = 300,
		EtcDamage = 400,
		PetrificationDamage = 450,
		ColdNight = 500,
		ItemWeight = 600,
		FlaresAtPeak = 700,
		ClimbingStaminaUsage = 800,
		RevivalAllowed = 900,
		Hazard_Jellyfish = 1000,
		Hazard_Urchins = 1100,
		Hazard_ExplodingMushrooms = 1200,
		Hazard_Rain = 1250,
		Hazard_Bees = 1300,
		Hazard_Zombies = 1400,
		Hazard_Beetles = 1500,
		Hazard_Spiders = 1600,
		Hazard_SporeClouds = 1700,
		Hazard_Wind = 1800,
		Hazard_Storm = 1900,
		Hazard_FlashPlant = 1950,
		Hazard_Geysers = 2000,
		Hazard_Tornado = 2100,
		Hazard_Scorpions = 2125,
		Hazard_Antlion = 2150,
		Hazard_Tumbleweeds = 2175,
		Hazard_Thorns = 2200,
		Hazard_Dynamite = 2300,
		Hazard_Heat = 2400,
		Hazard_NapberryHypno = 2500,
		Hazard_Mandrake = 2600,
		Hazard_Scoutmaster = 2700,
		Hazard_Condors = 2750,
		Hazard_TheLavaRises = 2800,
		Hazard_TheGloomRises = 2850,
		Hazard_SleepyGloom = 2900,
		Hazard_FrogTongues = 3000,
		Hazard_Ravens = 3100,
		Hazard_BigGhost = 3200,
		Hazard_Flytraps = 3300,
		Hazard_ArrowTraps = 3400,
		Hazard_SpikeTraps = 3500,
		Hazard_SwingingSpikeballs = 3600,
		Hazard_Sawblades = 3700,
		Hazard_SpinnySpikes = 3750,
		Hazard_EtcTraps = 3775,
		Hazard_PetrifyingStones = 3800,
		Hazard_TrapChest = 3900,
		MiniRun = 10000,
		MiniRunBiome = 10050,
		GameMode = 10100,
		HelpingHand = 10200,
		GrappleMode = 20000,
		ChaosItems = 20010,
		TimeScale = 30000,
		Hazard_Monkey = 60030,
		Hazard_Octopus = 60040,
		Hazard_Deer = 60050,
		Hazard_Demon = 60060,
		Hazard_OreVein = 60070,
		Romance_BingBong = 80000,
		Romance_Scoutmaster = 80010,
		Firearms = 80020,
		MonkeyMode = 80030
	}

	public class RunSetting
	{
		public string id;

		public int defaultValue;

		public int maxValue;

		public int currentValue;

		public RunSetting(string id, int defaultValue, int maxValue)
		{
			this.id = id;
			this.defaultValue = defaultValue;
			this.maxValue = maxValue;
			currentValue = defaultValue;
		}
	}

	private static Dictionary<string, RunSetting> defaultRunSettings = new Dictionary<string, RunSetting>();

	private static Dictionary<string, RunSetting> runSettingsDict = new Dictionary<string, RunSetting>();

	public static string[] alphabetizedIndices;

	private static List<ushort> bannedItemIDs = new List<ushort>();

	public const bool PRINT_DEBUG_LOGS = false;

	public const string ITEM_PREFIX = "Item_";

	public static List<Item> ModifiableItemPrefabs = new List<Item>();

	private static bool _isCustomRun;

	private static SpawnPool[] includedSpawnPools = new SpawnPool[11]
	{
		SpawnPool.LuggageBeach,
		SpawnPool.LuggageJungle,
		SpawnPool.LuggageTundra,
		SpawnPool.LuggageCaldera,
		SpawnPool.LuggageClimber,
		SpawnPool.LuggageAncient,
		SpawnPool.LuggageCursed,
		SpawnPool.LuggageMesa,
		SpawnPool.LuggageRoots,
		SpawnPool.LuggageGloom,
		SpawnPool.LuggageCitadel
	};

	public static bool initialized { get; private set; }

	public static string GRAPPLE_MODE_ITEM => "RescueHook_Infinite";

	public static bool blockingAchievements
	{
		get
		{
			if ((Object)(object)Character.localCharacter != (Object)null && !Character.localCharacter.inAirport)
			{
				return IsCustomRun;
			}
			return false;
		}
	}

	public static bool IsCustomRun
	{
		get
		{
			return _isCustomRun;
		}
		set
		{
			_isCustomRun = value;
			Log($"Set custom run to {value}");
		}
	}

	public static RunSettingSyncData SyncData
	{
		get
		{
			RunSettingSyncData result = default;
			result.SetData(runSettingsDict, IsCustomRun);
			return result;
		}
	}

	public static bool isMiniRun => GetValue(SETTINGTYPE.MiniRun) > 0;

	private static void InitializeDefaultValues()
	{
		Log("Initializing default values");
		AddDefaultSetting(SETTINGTYPE.Fog, 1, 1);
		AddDefaultSetting(SETTINGTYPE.HungerRate, 2, 3);
		AddDefaultSetting(SETTINGTYPE.FallDamage, 2, 3);
		AddDefaultSetting(SETTINGTYPE.EtcDamage, 2, 3);
		AddDefaultSetting(SETTINGTYPE.PetrificationDamage, 2, 3);
		AddDefaultSetting(SETTINGTYPE.ColdNight, 0, 1);
		AddDefaultSetting(SETTINGTYPE.ItemWeight, 1, 2);
		AddDefaultSetting(SETTINGTYPE.FlaresAtPeak, 1, 1);
		AddDefaultSetting(SETTINGTYPE.ClimbingStaminaUsage, 2, 3);
		AddDefaultSetting(SETTINGTYPE.RevivalAllowed, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_Jellyfish, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_Urchins, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_ExplodingMushrooms, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_Rain, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_Bees, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_Zombies, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_Beetles, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_Spiders, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_SporeClouds, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_Wind, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_Storm, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_FlashPlant, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_Geysers, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_Tornado, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_Antlion, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_Scorpions, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_Tumbleweeds, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_Condors, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_TheLavaRises, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_Thorns, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_Dynamite, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_Heat, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_NapberryHypno, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_Mandrake, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_Scoutmaster, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_TheGloomRises, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_SleepyGloom, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_FrogTongues, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_Ravens, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_BigGhost, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_Flytraps, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_ArrowTraps, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_SpikeTraps, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_SwingingSpikeballs, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_Sawblades, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_SpinnySpikes, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_EtcTraps, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_PetrifyingStones, 1, 1);
		AddDefaultSetting(SETTINGTYPE.Hazard_TrapChest, 1, 1);
		AddDefaultSetting(SETTINGTYPE.MiniRun, 0, 1);
		AddDefaultSetting(SETTINGTYPE.MiniRunBiome, 0, 3);
		AddDefaultSetting(SETTINGTYPE.GameMode, 0, 1);
		AddDefaultSetting(SETTINGTYPE.GrappleMode, 0, 1);
		AddDefaultSetting(SETTINGTYPE.ChaosItems, 0, 1);
		AddDefaultSetting(SETTINGTYPE.HelpingHand, 0, 1);
		AddDefaultSetting(SETTINGTYPE.TimeScale, 0, 1);
	}

	public static void Init()
	{
		if (!initialized)
		{
			InitializeDefaultValues();
			InitializeDefaultItemValues();
			InitAlphabetizedIndicesLINQ();
			SetValuesToDefault();
			LoadFromDisk();
			initialized = true;
		}
	}

	private static void InitAlphabetizedIndicesLINQ()
	{
		alphabetizedIndices = (from s in defaultRunSettings
			select s.Key into s1
			orderby s1
			select s1).ToArray();
	}

	private static void InitializeDefaultItemValues()
	{
		InitModifiableItemNames();
		foreach (KeyValuePair<ushort, Item> item in SingletonAsset<ItemDatabase>.Instance.itemLookup)
		{
			if (Object.op_Implicit((Object)(object)item.Value))
			{
				AddDefaultSetting("Item_" + ((Object)((Component)item.Value).gameObject).name, 1, 1);
			}
		}
	}

	private static string GetPlayerPrefsKey(string id, bool item = false)
	{
		return "RunSetting_" + id;
	}

	public static void SaveToDisk()
	{
		foreach (KeyValuePair<string, RunSetting> item in runSettingsDict)
		{
			PlayerPrefs.SetInt(GetPlayerPrefsKey(item.Key), item.Value.currentValue);
		}
		PlayerPrefs.Save();
	}

	[ConsoleCommand]
	public static void Test()
	{
		int value = GetValue("FallDamage");
		Log($"Current value of FallDamage is {value}");
		SetValue("FallDamage", (value == 0) ? 1 : 0);
		SaveToDisk();
	}

	[ConsoleCommand]
	public static void ResetAll()
	{
		SetValuesToDefault();
		SaveToDisk();
	}

	[ConsoleCommand]
	public static void Increment(SETTINGTYPE type, bool saveToDisk = true)
	{
		int value = GetValue(type, forceGetCustomValue: true);
		value++;
		if (value > GetMaxValue(type))
		{
			value = 0;
		}
		SetValue(type, value);
		if (saveToDisk)
		{
			SaveToDisk();
		}
	}

	public static void IncrementItem(Item item, bool saveToDisk = true)
	{
		int itemValue = GetItemValue(item, forceGetCustomValue: true);
		itemValue++;
		if (itemValue > 1)
		{
			itemValue = 0;
		}
		SetItemValue(item, itemValue);
		if (saveToDisk)
		{
			SaveToDisk();
		}
	}

	[ConsoleCommand]
	public static void PrintValue(SETTINGTYPE type)
	{
		GetValue(type, forceGetCustomValue: true);
	}

	public static void LoadFromDisk()
	{
		int currentValue = 0;
		foreach (KeyValuePair<string, RunSetting> defaultRunSetting in defaultRunSettings)
		{
			if (TryGetSettingValueFromDisk(defaultRunSetting.Key, out currentValue))
			{
				SetValue(defaultRunSetting.Key, currentValue);
			}
		}
	}

	private static int GetValue(string key, bool forceGetCustomValue = false)
	{
		if ((!IsCustomRun || GameUtils.instance.m_inAirport) && !forceGetCustomValue && defaultRunSettings.TryGetValue(key, out var value))
		{
			return value.currentValue;
		}
		if (runSettingsDict.TryGetValue(key, out var value2))
		{
			return value2.currentValue;
		}
		return -1;
	}

	private static int GetMaxValue(string key)
	{
		if (runSettingsDict.TryGetValue(key, out var value))
		{
			return value.maxValue;
		}
		return 0;
	}

	private static int GetDefaultValue(string key)
	{
		if (runSettingsDict.TryGetValue(key, out var value))
		{
			return value.defaultValue;
		}
		return 0;
	}

	public static int GetValue(SETTINGTYPE setting, bool forceGetCustomValue = false)
	{
		return GetValue(setting.ToString(), forceGetCustomValue);
	}

	public static int GetMaxValue(SETTINGTYPE setting)
	{
		return GetMaxValue(setting.ToString());
	}

	public static int GetDefaultValue(SETTINGTYPE setting)
	{
		return GetDefaultValue(setting.ToString());
	}

	public static int GetItemValue(Item item, bool forceGetCustomValue = false)
	{
		return GetItemValue(((Object)((Component)item).gameObject).name, forceGetCustomValue);
	}

	public static int GetItemValue(string itemName, bool forceGetCustomValue = false)
	{
		return GetValue("Item_" + itemName, forceGetCustomValue);
	}

	private static bool TryGetSettingValueFromDisk(string id, out int currentValue)
	{
		string playerPrefsKey = GetPlayerPrefsKey(id);
		if (PlayerPrefs.HasKey(playerPrefsKey))
		{
			currentValue = PlayerPrefs.GetInt(playerPrefsKey);
			return true;
		}
		currentValue = -1;
		return false;
	}

	public static bool SetItemValue(Item item, int value)
	{
		return SetItemValue(((Object)((Component)item).gameObject).name, value);
	}

	public static bool SetItemValue(string itemName, int value)
	{
		bool result = SetValue("Item_" + itemName, value);
		UpdateBannedItems();
		return result;
	}

	public static bool SetValue(SETTINGTYPE settingType, int value)
	{
		return SetValue(settingType.ToString(), value);
	}

	private static bool SetValue(string settingID, int value)
	{
		if (runSettingsDict.TryGetValue(settingID, out var value2))
		{
			value = Mathf.Clamp(value, 0, value2.maxValue);
			value2.currentValue = value;
			if (settingID == "HelpingHand")
			{
				Log($"Successfully set value {settingID} to {value}");
			}
			return true;
		}
		return false;
	}

	private static void SetValuesToDefault()
	{
		runSettingsDict.Clear();
		foreach (KeyValuePair<string, RunSetting> defaultRunSetting in defaultRunSettings)
		{
			RunSetting value = new RunSetting(defaultRunSetting.Key, defaultRunSetting.Value.defaultValue, defaultRunSetting.Value.maxValue);
			runSettingsDict.TryAdd(defaultRunSetting.Key, value);
		}
	}

	private static void AddDefaultSetting(SETTINGTYPE id, int defaultValue, int maxValue)
	{
		AddDefaultSetting(id.ToString(), defaultValue, maxValue);
	}

	private static void AddDefaultSetting(string id, int defaultValue, int maxValue)
	{
		RunSetting value = new RunSetting(id, defaultValue, maxValue);
		Log($"Adding default setting {id} with value {defaultValue}");
		defaultRunSettings.TryAdd(id, value);
	}

	private static void InitModifiableItemNames()
	{
		ModifiableItemPrefabs = new List<Item>();
		LootData lootData = default;
		foreach (Item value in SingletonAsset<ItemDatabase>.Instance.itemLookup.Values)
		{
			if (ModifiableItemPrefabs.Contains(value) || !((Component)value).TryGetComponent<LootData>(ref lootData))
			{
				continue;
			}
			SpawnPool[] array = includedSpawnPools;
			foreach (SpawnPool spawnPool in array)
			{
				if (lootData.spawnLocations.HasFlag(spawnPool) && !lootData.excludeFromCustomRunSelection)
				{
					ModifiableItemPrefabs.Add(value);
					break;
				}
			}
		}
	}

	public static void Log(string message)
	{
	}

	public static List<ParameterAutocomplete> GetAutocompleteOptions(string parameterText)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		List<ParameterAutocomplete> list = new List<ParameterAutocomplete>();
		foreach (SETTINGTYPE value in Enum.GetValues(typeof(SETTINGTYPE)))
		{
			if (value.ToString().ToLower().StartsWith(parameterText.ToLower()))
			{
				list.Add(new ParameterAutocomplete(value.ToString().Trim()));
			}
		}
		return list;
	}

	public static byte[] GetSerializedRunSettings()
	{
		if (!Object.op_Implicit((Object)(object)GameUtils.instance))
		{
			return Array.Empty<byte>();
		}
		return IBinarySerializable.ToManagedArray<RunSettingSyncData>(SyncData);
	}

	public static void PushRunSettings(Player player = null)
	{
		if (Object.op_Implicit((Object)(object)GameUtils.instance))
		{
			byte[] array = IBinarySerializable.ToManagedArray<RunSettingSyncData>(SyncData);
			if (player != null)
			{
				GameUtils.instance.photonView.RPC("RPC_SyncRunSettings", player, new object[1] { array });
			}
			else
			{
				GameUtils.instance.photonView.RPC("RPC_SyncRunSettings", (RpcTarget)1, new object[1] { array });
			}
		}
	}

	public static void UpdateBannedItems()
	{
		bannedItemIDs.Clear();
		foreach (KeyValuePair<ushort, Item> item in SingletonAsset<ItemDatabase>.Instance.itemLookup)
		{
			if (!IsItemEnabled(((Object)((Component)item.Value).gameObject).name))
			{
				bannedItemIDs.Add(item.Key);
			}
		}
	}

	public static bool IsItemEnabled(string itemObjectName)
	{
		if (!runSettingsDict.ContainsKey("Item_" + itemObjectName))
		{
			return true;
		}
		return GetItemValue(itemObjectName) > 0;
	}

	public static bool IsItemEnabled(ushort id)
	{
		if (!IsCustomRun)
		{
			return true;
		}
		return !bannedItemIDs.Contains(id);
	}

	public static void SetDataFromSyncData(RunSettingSyncData syncData)
	{
		IsCustomRun = syncData.isCustomRun;
		foreach (KeyValuePair<string, int> settingValue in syncData.settingValues)
		{
			SetValue(settingValue.Key, settingValue.Value);
		}
		GlobalEvents.TriggerRunSettingsUpdated();
	}
}
