using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SpawnList : MonoBehaviour
{
	public List<SpawnEntry> items;

	private void RefreshPercentageOdds()
	{
		int num = 0;
		foreach (SpawnEntry item in items)
		{
			num += item.weight;
		}
		foreach (SpawnEntry item2 in items)
		{
			item2.percentageOdds = (float)item2.weight / (float)num;
			item2.percentageOdds = (float)Mathf.FloorToInt(item2.percentageOdds * 1000f) / 10f;
		}
	}

	private void SortByWeight()
	{
		items = items.OrderByDescending((SpawnEntry item) => item.weight).ToList();
	}

	public GameObject GetSingleSpawn()
	{
		return items.RandomSelection((SpawnEntry i) => i.weight).prefab;
	}

	public List<GameObject> GetSpawns(int count, bool canRepeat = true)
	{
		List<SpawnEntry> list = new List<SpawnEntry>(items);
		List<GameObject> list2 = new List<GameObject>();
		for (int i = 0; i < count; i++)
		{
			SpawnEntry spawnEntry = list.RandomSelection((SpawnEntry spawnEntry2) => spawnEntry2.weight);
			if (spawnEntry != null)
			{
				list2.Add(spawnEntry.prefab);
				if (!canRepeat)
				{
					if (list.Count <= 1)
					{
						list = new List<SpawnEntry>(items);
					}
					list.Remove(spawnEntry);
				}
			}
			else
			{
				list2.Add(null);
			}
		}
		return list2;
	}

	private void FindReferencesInScene()
	{
		Spawner[] array = Object.FindObjectsOfType<Spawner>();
		bool flag = false;
		Spawner[] array2 = array;
		foreach (Spawner spawner in array2)
		{
			if (((Object)((Component)spawner.spawns).gameObject).name == ((Object)((Component)this).gameObject).name)
			{
				Debug.Log((object)("Found " + ((Object)((Component)this).gameObject).name + " on " + ((Object)((Component)spawner).gameObject).name));
				flag = true;
			}
		}
		if (!flag)
		{
			Debug.Log((object)(((Object)((Component)this).gameObject).name + " not present in scene."));
		}
	}
}
