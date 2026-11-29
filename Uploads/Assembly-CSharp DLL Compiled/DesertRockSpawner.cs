using System.Collections;
using UnityEngine;

public class DesertRockSpawner : LevelGenStep
{
	public GameObject[] blockerObjects;

	public GameObject[] enterenceObjects;

	private Transform enterences;

	private Transform inside;

	public override void Clear()
	{
		GetRefs();
		for (int i = 0; i < enterences.childCount; i++)
		{
			Transform child = enterences.GetChild(i);
			for (int num = child.childCount - 1; num >= 0; num--)
			{
				Object.DestroyImmediate((Object)(object)((Component)child.GetChild(num)).gameObject);
			}
		}
	}

	public void Run()
	{
		IEnumerator enumerator = Execute();
		while (enumerator.MoveNext())
		{
		}
	}

	public override void ExecuteImmediately()
	{
		Run();
	}

	public override IEnumerator Execute()
	{
		bool spawnTemple = Random.value < 0.5f;
		Clear();
		int enterenceID = Random.Range(0, enterences.childCount);
		for (int i = 0; i < enterences.childCount; i++)
		{
			Transform child = enterences.GetChild(i);
			if ((i == enterenceID) & spawnTemple)
			{
				HelperFunctions.InstantiatePrefab(enterenceObjects[Random.Range(0, enterenceObjects.Length)], child.position, child.rotation, child).transform.localScale = Vector3.one * 2f;
				inside.position = new Vector3(child.position.x, inside.position.y, child.position.z);
			}
			else
			{
				HelperFunctions.InstantiatePrefab(blockerObjects[Random.Range(0, blockerObjects.Length)], child.position, child.rotation, child).transform.localScale = Vector3.one * 2f;
			}
			yield return null;
		}
	}

	private void GetRefs()
	{
		enterences = ((Component)this).transform.Find("Enterences");
		inside = ((Component)this).transform.Find("Inside");
	}
}
