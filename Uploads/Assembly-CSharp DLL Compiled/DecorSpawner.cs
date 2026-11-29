using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DecorSpawner : LevelGenStep
{
	public GameObject[] props;

	[Range(0f, 1f)]
	public float overallSpawnChance;

	public Vector2Int minMaxSpawn;

	public Transform[] spawnPoints;

	private List<GameObject> spawnedObjects = new List<GameObject>();

	[Header("Spawn Customization")]
	public Vector2 scaleMinMax = Vector2.one;

	public override void ExecuteImmediately()
	{
		IEnumerator enumerator = Execute();
		while (enumerator.MoveNext())
		{
		}
	}

	public override IEnumerator Execute()
	{
		Clear();
		IEnumerator spawnRoutine = Spawn();
		while (spawnRoutine.MoveNext())
		{
			yield return null;
		}
	}

	private IEnumerator Spawn()
	{
		if (!(overallSpawnChance < 0.999f) || !(Random.value > overallSpawnChance))
		{
			int maxSpawns = Random.Range(minMaxSpawn.x, minMaxSpawn.y);
			if (maxSpawns > spawnPoints.Length)
			{
				maxSpawns = spawnPoints.Length;
			}
			if (maxSpawns < 0)
			{
				maxSpawns = 0;
			}
			List<Vector3> validSpawns = new List<Vector3>();
			for (int i = 0; i < spawnPoints.Length; i++)
			{
				validSpawns.Add(spawnPoints[i].position);
			}
			for (int j = 0; j < maxSpawns; j++)
			{
				int index = Random.Range(0, validSpawns.Count);
				GameObject val = HelperFunctions.SpawnPrefab(props[Random.Range(0, props.Length)], validSpawns[index], HelperFunctions.GetRandomRotationWithUp(Vector3.up), ((Component)this).transform);
				Transform transform = val.transform;
				transform.localScale *= Random.RandomRange(scaleMinMax.x, scaleMinMax.y);
				validSpawns.RemoveAt(index);
				spawnedObjects.Add(val);
				yield return null;
			}
		}
	}

	public override void Clear()
	{
		for (int i = 0; i < spawnedObjects.Count; i++)
		{
			Object.DestroyImmediate((Object)(object)spawnedObjects[i]);
		}
		spawnedObjects.Clear();
	}

	public void getSpawnSpots()
	{
		LazyGizmo[] componentsInChildren = ((Component)this).GetComponentsInChildren<LazyGizmo>();
		spawnPoints = new Transform[componentsInChildren.Length];
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			spawnPoints[i] = ((Component)componentsInChildren[i]).transform;
		}
	}

	public DecorSpawner()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
	}
}
