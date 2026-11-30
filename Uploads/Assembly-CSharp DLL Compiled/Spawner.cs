using System;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.Serialization;
using Zorro.Core;

public class Spawner : MonoBehaviourPunCallbacks, ISpawner
{
	public enum SpawnMode
	{
		SingleItem,
		SpawnPool,
		HeightBasedSpawnPools,
		Guidebook
	}

	public enum SpawnPointMode
	{
		SingleList,
		WeightedLists
	}

	[Serializable]
	public class HeightBasedSpawnListEntry
	{
		public SpawnPool spawnPool;

		public float minimumHeight;

		public float minimumZ;

		public bool hasBiomeRequirement;

		public Biome.BiomeType biomeRequirement;
	}

	[Serializable]
	public class WeightedSpawnPointEntry
	{
		public List<Transform> spawnSpots;

		public int weight;

		[SerializeField]
		internal float percentageOdds;
	}

	public int playersInRoomRequirement;

	public int belowAscentRequirement = -1;

	public bool normalRunsOnly;

	public SpawnMode spawnMode = SpawnMode.SpawnPool;

	[FormerlySerializedAs("spawnCountMode")]
	public SpawnPointMode spawnPointMode;

	private bool _hasTriedToSpawn;

	private bool _hasSuccessfullySpawned;

	private bool _tryingAgainIfPlayerCountChanges;

	[Range(0f, 1f)]
	public float baseSpawnChance;

	public GameObject spawnedObjectPrefab;

	public SpawnList spawns;

	public SpawnPool spawnPool;

	public bool canRepeatSpawns;

	public List<Transform> spawnSpots;

	public List<WeightedSpawnPointEntry> weightedSpawnSpots = new List<WeightedSpawnPointEntry>();

	public Transform spawnUpTowardsTarget;

	public bool spawnTransformIsSpawnerTransform;

	public bool spawnAwayFromUpTarget;

	public bool centerItemsVisually;

	public bool spawnOnStart;

	public bool isKinematic = true;

	public bool spawnWithForce;

	public float spawnForce;

	public float spawnTorque;

	public List<HeightBasedSpawnListEntry> heightBasedSpawnPools;

	public GameObject fallbackSpawn;

	protected bool isWeightedSpawnPoints => spawnPointMode == SpawnPointMode.WeightedLists;

	private bool isSpawnPool => spawnMode == SpawnMode.SpawnPool;

	private bool isSingleItem => spawnMode == SpawnMode.SingleItem;

	private bool isHeightBasedSpawnPool => spawnMode == SpawnMode.HeightBasedSpawnPools;

	public bool hasSpawnList
	{
		get
		{
			if (isSpawnPool && (Object)(object)spawns != (Object)null)
			{
				return spawnPool == SpawnPool.None;
			}
			return false;
		}
	}

	private bool hasMultipleFlagsSet
	{
		get
		{
			int num = 0;
			foreach (SpawnPool value in Enum.GetValues(typeof(SpawnPool)))
			{
				if (value != SpawnPool.None && spawnPool.HasFlag(value))
				{
					if (num >= 1)
					{
						return true;
					}
					num++;
				}
			}
			return false;
		}
	}

	public void ForceSpawn()
	{
		TrySpawnItems();
	}

	public List<PhotonView> TrySpawnItems()
	{
		_hasTriedToSpawn = true;
		List<PhotonView> list = new List<PhotonView>();
		if (!PhotonNetwork.IsMasterClient)
		{
			return list;
		}
		if (belowAscentRequirement != -1 && Ascents.currentAscent >= belowAscentRequirement)
		{
			return list;
		}
		bool flag = this.HasSpawnTracking(out var tracker);
		if (flag && tracker.HasSpawnHistory)
		{
			_hasSuccessfullySpawned = true;
			List<PhotonView> list2 = tracker.SpawnAndTrackFromItemHistory();
			if (list2 == null)
			{
				return null;
			}
			{
				foreach (PhotonView item in list2)
				{
					InitializePhysics(((Component)item).GetComponent<Item>());
				}
				return list2;
			}
		}
		if (!spawnOnStart)
		{
			return list;
		}
		if (playersInRoomRequirement > PhotonNetwork.PlayerList.Length)
		{
			return list;
		}
		if (normalRunsOnly && RunSettings.IsCustomRun)
		{
			return list;
		}
		if (Random.Range(0f, 1f) <= baseSpawnChance)
		{
			list.AddRange(SpawnItems(GetSpawnSpots()));
		}
		if (flag)
		{
			tracker.TrackSpawnedItems(list);
		}
		_hasSuccessfullySpawned = true;
		return list;
	}

	public override void OnPlayerEnteredRoom(Player newPlayer)
	{
		if (_hasTriedToSpawn && !_hasSuccessfullySpawned && playersInRoomRequirement <= PhotonNetwork.PlayerList.Length)
		{
			TrySpawnItems();
		}
	}

	protected virtual List<Transform> GetSpawnSpots()
	{
		return spawnPointMode switch
		{
			SpawnPointMode.SingleList => spawnSpots, 
			SpawnPointMode.WeightedLists => weightedSpawnSpots.RandomSelection((WeightedSpawnPointEntry w) => w.weight).spawnSpots, 
			_ => new List<Transform>(), 
		};
	}

	public virtual List<PhotonView> SpawnItems(List<Transform> spawnSpots)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		List<PhotonView> list = new List<PhotonView>();
		if (!PhotonNetwork.IsMasterClient)
		{
			return list;
		}
		if (spawnSpots.Count == 0)
		{
			return list;
		}
		List<GameObject> objectsToSpawn = GetObjectsToSpawn(spawnSpots.Count, canRepeatSpawns);
		for (int i = 0; i < spawnSpots.Count && i < objectsToSpawn.Count; i++)
		{
			if (!((Object)(object)objectsToSpawn[i] == (Object)null))
			{
				Item component = PhotonNetwork.InstantiateItemRoom(((Object)objectsToSpawn[i]).name, spawnSpots[i].position, spawnSpots[i].rotation, true).GetComponent<Item>();
				list.Add(((Component)component).GetComponent<PhotonView>());
				if (Object.op_Implicit((Object)(object)spawnUpTowardsTarget))
				{
					Transform transform = component.transform;
					Vector3 val = spawnUpTowardsTarget.position - component.transform.position;
					transform.up = val.normalized;
				}
				if (centerItemsVisually)
				{
					Vector3 val2 = spawnSpots[i].position - component.Center();
					Transform transform2 = component.transform;
					transform2.position += val2;
				}
				OffsetSpawn(component);
				InitializePhysics(component);
			}
		}
		return list;
	}

	protected void InitializePhysics(Item newItem)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		newItem.ForceSyncForFrames();
		if ((Object)(object)newItem != (Object)null)
		{
			if (isKinematic || newItem.CarryWeight < 0)
			{
				((Component)newItem).GetComponent<PhotonView>().RPC("SetKinematicRPC", (RpcTarget)3, new object[3]
				{
					true,
					newItem.transform.position,
					newItem.transform.rotation
				});
			}
			else if (spawnWithForce)
			{
				Vector3 val = newItem.transform.position - spawnUpTowardsTarget.position;
				Vector3 val2 = val.normalized + Vector3.up;
				((Component)newItem).GetComponent<PhotonView>().RPC("ApplyForceRPC", (RpcTarget)3, new object[2]
				{
					val2 * spawnForce,
					Random.onUnitSphere * spawnTorque
				});
			}
		}
	}

	protected virtual void OffsetSpawn(Item item)
	{
	}

	protected SpawnPool GetSpawnPool()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (isHeightBasedSpawnPool)
		{
			for (int num = heightBasedSpawnPools.Count - 1; num >= 0; num--)
			{
				HeightBasedSpawnListEntry heightBasedSpawnListEntry = heightBasedSpawnPools[num];
				if (num == 0 || (((Component)this).transform.position.z > heightBasedSpawnListEntry.minimumZ && (!heightBasedSpawnListEntry.hasBiomeRequirement || Singleton<MapHandler>.Instance.BiomeIsPresent(heightBasedSpawnListEntry.biomeRequirement))))
				{
					return heightBasedSpawnListEntry.spawnPool;
				}
			}
		}
		return spawnPool;
	}

	protected virtual List<GameObject> GetObjectsToSpawn(int spawnCount, bool canRepeat = false)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (isSingleItem)
		{
			List<GameObject> list = new List<GameObject>();
			for (int i = 0; i < spawnCount; i++)
			{
				list.Add(spawnedObjectPrefab);
			}
			return list;
		}
		if (isSpawnPool)
		{
			return LootData.GetRandomItems(spawnPool, spawnCount, canRepeat, fallbackSpawn);
		}
		if (isHeightBasedSpawnPool)
		{
			for (int num = heightBasedSpawnPools.Count - 1; num >= 0; num--)
			{
				HeightBasedSpawnListEntry heightBasedSpawnListEntry = heightBasedSpawnPools[num];
				if (num == 0 || (((Component)this).transform.position.z > heightBasedSpawnListEntry.minimumZ && (!heightBasedSpawnListEntry.hasBiomeRequirement || Singleton<MapHandler>.Instance.BiomeIsPresent(heightBasedSpawnListEntry.biomeRequirement))))
				{
					return LootData.GetRandomItems(heightBasedSpawnListEntry.spawnPool, spawnCount, canRepeat, fallbackSpawn);
				}
			}
		}
		List<GameObject> list2 = new List<GameObject>();
		for (int j = 0; j < spawnCount; j++)
		{
			list2.Add(null);
		}
		return list2;
	}

	private void FindOutdatedSpawners()
	{
		bool flag = false;
		Spawner[] array = Object.FindObjectsOfType<Spawner>();
		string text = "";
		Spawner[] array2 = array;
		foreach (Spawner spawner in array2)
		{
			if (spawner.hasSpawnList)
			{
				text = text + "Found outdated spawner: " + ((Object)((Component)spawner).gameObject).name + "\n";
				flag = true;
			}
		}
	}

	[ContextMenu("Test Weighted Spawn Points")]
	private void TestWeightedSpawnPoints()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int num = 1000;
		for (int i = 0; i < num; i++)
		{
			WeightedSpawnPointEntry item = weightedSpawnSpots.RandomSelection((WeightedSpawnPointEntry w) => w.weight);
			int key = weightedSpawnSpots.IndexOf(item);
			if (dictionary.ContainsKey(key))
			{
				dictionary[key]++;
			}
			else
			{
				dictionary.Add(key, 1);
			}
		}
		string text = $"Test spawned {num} times.\n";
		foreach (int key2 in dictionary.Keys)
		{
			text += $"Chose #{key2} {dictionary[key2]} times. ({(float)dictionary[key2] / (float)num * 100f}%)\n";
		}
	}

	public void DebugSpawnRates()
	{
		SpawnPool spawnPool = GetSpawnPool();
		if (spawnPool != SpawnPool.None)
		{
			LootData.PrintOdds(spawnPool);
		}
	}
}
