using System.Collections.Generic;
using UnityEngine;

public class MapGenerator : MonoBehaviour
{
	public int seed;

	public List<MapGenerationStage> stages;

	public void GenerateAll()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (seed != 0)
		{
			Debug.Log((object)"Set Seed");
			Random.InitState(seed);
		}
		for (int i = 0; i < stages.Count; i++)
		{
			if (((Component)stages[i]).gameObject.activeInHierarchy)
			{
				stages[i].Generate();
				Debug.Log((object)(i + " " + ((object)Random.state/*cast due to constrained. prefix*/).GetHashCode()));
			}
		}
	}

	public void ClearAll()
	{
		for (int i = 0; i < stages.Count; i++)
		{
			if (((Component)stages[i]).gameObject.activeInHierarchy)
			{
				stages[i].ClearSpawnedObjects();
			}
		}
	}
}
