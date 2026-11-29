using System;
using System.Collections.Generic;
using System.Linq;
using Photon.Pun;
using UnityEngine;
using Zorro.Core;

public class LootData : MonoBehaviour
{
	public Rarity Rarity;

	public SpawnPool spawnLocations;

	public List<ItemRarityOverride> rarityOverrides = new List<ItemRarityOverride>();

	public bool banInSolo;

	public bool excludeFromCustomRunSelection;

	public bool excludeBasedOnCustomRunSetting;

	public RunSettings.SETTINGTYPE excludeIfSettingDisabled;

	public GameObject useOtherItemForSpawningValidity;

	private static Dictionary<ushort, int> cachedSpawnPoolCopy = new Dictionary<ushort, int>();

	private static Dictionary<ushort, int> cachedSpawnPoolWorking = new Dictionary<ushort, int>();

	private static List<ushort> cachedInvalidSpawns = new List<ushort>();

	public static Dictionary<SpawnPool, Dictionary<ushort, int>> AllSpawnWeightData = null;

	public static Dictionary<Rarity, int> RarityWeights = new Dictionary<Rarity, int>
	{
		{
			Rarity.Common,
			100
		},
		{
			Rarity.Uncommon,
			50
		},
		{
			Rarity.Rare,
			35
		},
		{
			Rarity.Epic,
			20
		},
		{
			Rarity.Legendary,
			15
		},
		{
			Rarity.Mythic,
			6
		},
		{
			Rarity.RidiculouslyRare,
			3
		}
	};

	public static List<Item> GetAllItemsInPool(SpawnPool pool)
	{
		List<Item> list = new List<Item>();
		PopulateLootData();
		if (AllSpawnWeightData.TryGetValue(pool, out var value))
		{
			foreach (KeyValuePair<ushort, int> item2 in value)
			{
				if (ItemDatabase.TryGetItem(item2.Key, out var item))
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public bool IsValidToSpawn()
	{
		if (banInSolo)
		{
			if (PhotonNetwork.OfflineMode)
			{
				return false;
			}
			if (PhotonNetwork.InRoom && PhotonNetwork.CurrentRoom.PlayerCount <= 1)
			{
				return false;
			}
		}
		if (excludeBasedOnCustomRunSetting && RunSettings.IsCustomRun && RunSettings.GetValue(excludeIfSettingDisabled) == 0)
		{
			return false;
		}
		return true;
	}

	private void PrintOdds()
	{
		PopulateLootData();
		Item component = ((Component)this).GetComponent<Item>();
		string text = ((Object)((Component)this).gameObject).name + " appears in pools:\n";
		foreach (KeyValuePair<SpawnPool, Dictionary<ushort, int>> allSpawnWeightDatum in AllSpawnWeightData)
		{
			if (allSpawnWeightDatum.Value.ContainsKey(component.itemID))
			{
				text += $"{allSpawnWeightDatum.Key.ToString()} ({GetPercentageOdds(component.itemID, allSpawnWeightDatum.Key)}%)\n";
			}
		}
	}

	public void TestSpawning()
	{
		string text = "Test 1:\n";
		foreach (GameObject randomItem2 in GetRandomItems(SpawnPool.All, 100, canRepeat: true))
		{
			text = text + randomItem2.GetComponent<Item>().GetName() + "\n";
		}
		text = "Test 2:\n";
		for (int i = 0; i < 100; i++)
		{
			GameObject randomItem = GetRandomItem(SpawnPool.All);
			text = text + randomItem.GetComponent<Item>().GetName() + "\n";
		}
	}

	public static void PrintOdds(SpawnPool pool)
	{
		PopulateLootData();
		string text = pool.ToString() + " contains items:\n";
		List<Item> list = new List<Item>();
		if (!AllSpawnWeightData.TryGetValue(pool, out var value))
		{
			return;
		}
		foreach (KeyValuePair<ushort, int> item2 in value)
		{
			if (ItemDatabase.TryGetItem(item2.Key, out var item))
			{
				list.Add(item);
			}
		}
		list = list.OrderByDescending((Item i) => GetPercentageOdds(i.itemID, pool)).ToList();
		foreach (Item item3 in list)
		{
			LootData component = ((Component)item3).GetComponent<LootData>();
			text = ((!Object.op_Implicit((Object)(object)component)) ? (text + $"{((Object)((Component)item3).gameObject).name} ({GetPercentageOdds(item3.itemID, pool)}%)\n") : (text + $"{((Object)((Component)item3).gameObject).name} ({GetPercentageOdds(item3.itemID, pool)}% ({component.Rarity.ToString()}))\n"));
		}
	}

	public static GameObject GetRandomItem(SpawnPool spawnPool, bool debug = false)
	{
		if (AllSpawnWeightData == null)
		{
			PopulateLootData();
		}
		if (AllSpawnWeightData.TryGetValue(spawnPool, out var value))
		{
			ItemDatabase.TryGetItem(value.RandomSelection((KeyValuePair<ushort, int> i) => i.Value).Key, out var item);
			return ((Component)item).gameObject;
		}
		return null;
	}

	public static List<GameObject> GetRandomItems(SpawnPool spawnPool, int count, bool canRepeat = false, GameObject fallback = null)
	{
		if (AllSpawnWeightData == null)
		{
			PopulateLootData();
		}
		if (RunSettings.GetValue(RunSettings.SETTINGTYPE.ChaosItems) == 1)
		{
			spawnPool = SpawnPool.All;
		}
		if (AllSpawnWeightData.TryGetValue(spawnPool, out var value))
		{
			cachedSpawnPoolCopy = new Dictionary<ushort, int>(value);
			ValidateSpawnPoolDictionary(cachedSpawnPoolCopy);
			List<GameObject> list = new List<GameObject>();
			if (cachedSpawnPoolCopy.Count == 0)
			{
				for (int i = 0; i < count; i++)
				{
					list.Add(fallback);
				}
				return list;
			}
			cachedSpawnPoolWorking = new Dictionary<ushort, int>(cachedSpawnPoolCopy);
			for (int j = 0; j < count; j++)
			{
				if (cachedSpawnPoolWorking.Count == 0)
				{
					if (!Object.op_Implicit((Object)(object)fallback))
					{
						break;
					}
					list.Add(fallback);
					continue;
				}
				ushort key = cachedSpawnPoolWorking.RandomSelection((KeyValuePair<ushort, int> kvp) => kvp.Value).Key;
				if (ItemDatabase.TryGetItem(key, out var item))
				{
					list.Add(((Component)item).gameObject);
					if (!canRepeat)
					{
						cachedSpawnPoolWorking.Remove(key);
					}
				}
				if (cachedSpawnPoolWorking.Count == 0)
				{
					cachedSpawnPoolWorking = new Dictionary<ushort, int>(cachedSpawnPoolCopy);
				}
			}
			return list;
		}
		return null;
	}

	private static void ValidateSpawnPoolDictionary(Dictionary<ushort, int> spawnPoolDictionary)
	{
		cachedInvalidSpawns.Clear();
		foreach (ushort key in spawnPoolDictionary.Keys)
		{
			if (ItemDatabase.TryGetItem(key, out var item) && !item.IsValidToSpawn())
			{
				cachedInvalidSpawns.Add(key);
			}
		}
		foreach (ushort cachedInvalidSpawn in cachedInvalidSpawns)
		{
			spawnPoolDictionary.Remove(cachedInvalidSpawn);
		}
	}

	public static float GetPercentageOdds(ushort itemID, SpawnPool pool)
	{
		if (AllSpawnWeightData.ContainsKey(pool))
		{
			int num = 0;
			int num2 = 0;
			foreach (KeyValuePair<ushort, int> item in AllSpawnWeightData[pool])
			{
				num += item.Value;
				if (item.Key == itemID)
				{
					num2 = item.Value;
				}
			}
			return (float)Mathf.FloorToInt((float)num2 / (float)num * 1000f) / 10f;
		}
		return 0f;
	}

	public static void PopulateLootData()
	{
		AllSpawnWeightData = new Dictionary<SpawnPool, Dictionary<ushort, int>>();
		Array values = Enum.GetValues(typeof(SpawnPool));
		foreach (KeyValuePair<ushort, Item> item in SingletonAsset<ItemDatabase>.Instance.itemLookup)
		{
			LootData component = ((Component)item.Value).GetComponent<LootData>();
			if (!Object.op_Implicit((Object)(object)component))
			{
				continue;
			}
			foreach (SpawnPool item2 in values)
			{
				if (item2 != SpawnPool.None && component.spawnLocations.HasFlag(item2))
				{
					int value = RarityWeights[component.Rarity];
					if (!AllSpawnWeightData.ContainsKey(item2))
					{
						AllSpawnWeightData.Add(item2, new Dictionary<ushort, int> { { item.Key, value } });
					}
					else
					{
						AllSpawnWeightData[item2].Add(item.Key, value);
					}
				}
			}
		}
	}
}
