using System;
using UnityEngine;

namespace Peak;

public class VoidBiome : MonoBehaviour
{
	public static VoidBiome instance;

	public MapHandler.MapSegment segment;

	public Transform[] spawnPoints;

	public bool isActive { get; private set; }

	public static bool VoidBiomeActive
	{
		get
		{
			if (Object.op_Implicit((Object)(object)instance))
			{
				return instance.isActive;
			}
			return false;
		}
	}

	public static int SoulFreedStatus { get; private set; } = -1;

	private void Awake()
	{
		instance = this;
	}

	public void Activate()
	{
		isActive = true;
		GlobalEvents.OnSoulFreed = (Action<int>)Delegate.Combine(GlobalEvents.OnSoulFreed, new Action<int>(SetSoulState));
	}

	public void Deactivate()
	{
		((Component)this).gameObject.SetActive(false);
		isActive = false;
		SoulFreedStatus = -1;
		GlobalEvents.OnSoulFreed = (Action<int>)Delegate.Remove(GlobalEvents.OnSoulFreed, new Action<int>(SetSoulState));
	}

	private void SetSoulState(int state)
	{
		SoulFreedStatus = state;
	}

	public Transform GetSpawnPoint(int playerNum)
	{
		if (spawnPoints.Length == 0)
		{
			return null;
		}
		int num = playerNum % spawnPoints.Length;
		return spawnPoints[num];
	}

	public Vector3 GetSpawnPosition(int playerNum)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (spawnPoints.Length == 0)
		{
			return Vector3.zero;
		}
		return GetSpawnPoint(playerNum).position;
	}
}
