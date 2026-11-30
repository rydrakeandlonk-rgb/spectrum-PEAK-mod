using System.Collections.Generic;
using System.Linq;
using Peak.Network;
using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
	public int index;

	public bool startPassedOut;

	public static List<SpawnPoint> allSpawnPoints = new List<SpawnPoint>();

	public static SpawnPoint LocalSpawnPoint => GetSpawnPoint(NetCode.Session.SeatNumber);

	public static SpawnPoint GetSpawnPoint(int actorNumber)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		int spawnIndex = (actorNumber - 1) % allSpawnPoints.Count + 1;
		SpawnPoint spawnPoint = allSpawnPoints.FirstOrDefault((SpawnPoint s) => s.index == spawnIndex);
		if (spawnPoint == null)
		{
			spawnPoint = allSpawnPoints.FirstOrDefault();
		}
		if ((Object)(object)spawnPoint == (Object)null)
		{
			spawnPoint = new GameObject("DummySpawnPoint").AddComponent<SpawnPoint>();
		}
		return spawnPoint;
	}

	private void Awake()
	{
		allSpawnPoints.Add(this);
	}

	private void OnDestroy()
	{
		allSpawnPoints.Remove(this);
	}

	private void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.blue;
		Gizmos.DrawSphere(((Component)this).transform.position, 0.5f);
	}
}
