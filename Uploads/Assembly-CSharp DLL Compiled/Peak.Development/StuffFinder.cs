using System;
using System.Collections.Generic;
using System.Linq;
using Peak.Island;
using UnityEngine;
using Zorro.Core;
using Zorro.Core.CLI;

namespace Peak.Development;

public class StuffFinder : MonoBehaviour
{
	public enum StuffType
	{
		Amulet,
		Item,
		Luggage,
		Mob,
		Bug
	}

	public struct ActiveStuffSearch
	{
		internal StuffType Stuff;
	}

	[SerializeField]
	private StuffTrackingHUD trackingHUDPrefab;

	private static StuffFinder _instance;

	private static ISpawner[] _allSpawners;

	private static List<ActiveStuffSearch> _searches;

	private static Dictionary<GameObject, StuffTrackingHUD> _trackedStuff;

	private int _lastSegmentTracked;

	private List<GameObject> pruneCache = new List<GameObject>();

	private IEnumerable<GameObject> AllTrackableObjects
	{
		get
		{
			foreach (ActiveStuffSearch search in _searches)
			{
				switch (search.Stuff)
				{
				case StuffType.Amulet:
				{
					ISpawner[] allSpawners = _allSpawners;
					for (int num = 0; num < allSpawners.Length; num++)
					{
						if (allSpawners[num] is Spawner spawner && !((Object)(object)spawner.spawnedObjectPrefab == (Object)null) && ((Object)spawner.spawnedObjectPrefab).name.Contains("Amulet"))
						{
							yield return ((Component)spawner).gameObject;
						}
					}
					break;
				}
				case StuffType.Item:
					foreach (Item aLL_ITEM in Item.ALL_ITEMS)
					{
						if (!((Object)(object)aLL_ITEM == (Object)null))
						{
							yield return ((Component)aLL_ITEM).gameObject;
						}
					}
					break;
				case StuffType.Luggage:
				{
					ISpawner[] allSpawners = _allSpawners;
					for (int num = 0; num < allSpawners.Length; num++)
					{
						if (allSpawners[num] is Luggage luggage)
						{
							yield return ((Component)luggage).gameObject;
						}
					}
					break;
				}
				case StuffType.Mob:
				{
					List<GameObject> allMobs = (from m in Object.FindObjectsByType<Mob>((FindObjectsInactive)1, (FindObjectsSortMode)0)
						select ((Component)m).gameObject).ToList();
					foreach (GameObject item in allMobs)
					{
						yield return item;
					}
					IEnumerable<GameObject> enumerable2 = from mobItem in Object.FindObjectsByType<MobItem>((FindObjectsInactive)1, (FindObjectsSortMode)0)
						select ((Component)mobItem).gameObject;
					foreach (GameObject item2 in enumerable2)
					{
						if (!allMobs.Contains(item2))
						{
							yield return item2;
						}
					}
					break;
				}
				case StuffType.Bug:
				{
					IEnumerable<GameObject> enumerable = from bug in Object.FindObjectsByType<BugPhobia>((FindObjectsSortMode)0)
						select ((Component)bug).gameObject;
					foreach (GameObject item3 in enumerable)
					{
						yield return item3;
					}
					break;
				}
				}
			}
		}
	}

	private void Awake()
	{
		_instance = this;
		_searches = new List<ActiveStuffSearch>();
		_trackedStuff = new Dictionary<GameObject, StuffTrackingHUD>();
	}

	public void SelfDestruct()
	{
		Debug.Log((object)"StuffFinder is self-destructing.");
		foreach (StuffTrackingHUD value in _trackedStuff.Values)
		{
			Object.Destroy((Object)(object)value);
		}
		_instance = null;
		_allSpawners = null;
		_searches = null;
		_trackedStuff = null;
	}

	private void Update()
	{
		pruneCache.Clear();
		foreach (var (val2, stuffTrackingHUD2) in _trackedStuff)
		{
			if ((Object)(object)val2 == (Object)null)
			{
				pruneCache.Add(val2);
				if (Object.op_Implicit((Object)(object)stuffTrackingHUD2))
				{
					Object.Destroy((Object)(object)((Component)stuffTrackingHUD2).gameObject);
				}
			}
		}
		if (pruneCache.Any())
		{
			foreach (GameObject item in pruneCache)
			{
				_trackedStuff.Remove(item);
			}
			RefreshTracking();
		}
		else if (MapHandler.Exists && _lastSegmentTracked < (int)MapHandler.CurrentSegmentNumber)
		{
			RefreshTracking();
		}
		if (!_searches.Any() || _searches[0].Stuff != StuffType.Mob)
		{
			return;
		}
		foreach (var (_, voiceThief2) in VoiceThief.Assignments)
		{
			if (Object.op_Implicit((Object)(object)voiceThief2) && !_trackedStuff.ContainsKey(((Component)voiceThief2).gameObject))
			{
				AssignTracker(((Component)voiceThief2).gameObject);
			}
		}
	}

	private void AssignTracker(GameObject target)
	{
		StuffTrackingHUD stuffTrackingHUD = Object.Instantiate<StuffTrackingHUD>(trackingHUDPrefab, ((Component)this).transform);
		stuffTrackingHUD.Track(target);
		_trackedStuff.Add(target, stuffTrackingHUD);
	}

	private void RefreshTracking()
	{
		_allSpawners = (MapHandler.Exists ? ((Component)((Component)Singleton<MapHandler>.Instance).transform).GetComponentsInChildren<ISpawner>() : Array.Empty<ISpawner>());
		ClearTracking();
		foreach (GameObject allTrackableObject in AllTrackableObjects)
		{
			if (allTrackableObject.activeInHierarchy && !_trackedStuff.ContainsKey(allTrackableObject))
			{
				AssignTracker(allTrackableObject);
			}
		}
		if (MapHandler.Exists)
		{
			_lastSegmentTracked = (int)MapHandler.CurrentSegmentNumber;
		}
	}

	[ConsoleCommand]
	public static void Find(StuffType stuff)
	{
		_searches.Clear();
		_searches.Add(new ActiveStuffSearch
		{
			Stuff = stuff
		});
		_instance.RefreshTracking();
		ResetFilter();
	}

	[ConsoleCommand]
	public static void Filter(string filterString)
	{
		StuffTrackingHUD.Filter = filterString.ToLowerInvariant();
	}

	[ConsoleCommand]
	public static void ResetFilter()
	{
		StuffTrackingHUD.Filter = string.Empty;
	}

	[ConsoleCommand]
	public static void Clear()
	{
		_searches.Clear();
		ResetFilter();
		_instance.RefreshTracking();
	}

	private static void ClearTracking()
	{
		BlastTrackers(_trackedStuff.Values);
		_trackedStuff.Clear();
	}

	private static void BlastTrackers(IEnumerable<StuffTrackingHUD> trackers)
	{
		foreach (StuffTrackingHUD tracker in trackers)
		{
			if (Object.op_Implicit((Object)(object)tracker))
			{
				int childCount = ((Component)tracker).transform.childCount;
				for (int i = 0; i < childCount; i++)
				{
					Object.Destroy((Object)(object)((Component)((Component)tracker).transform.GetChild(i)).gameObject);
				}
				Object.Destroy((Object)(object)((Component)tracker).gameObject);
			}
		}
	}
}
