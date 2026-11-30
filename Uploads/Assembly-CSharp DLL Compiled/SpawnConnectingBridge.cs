using UnityEngine;

public class SpawnConnectingBridge : CustomSpawnCondition
{
	public static Transform parent;

	public TreePlatform[] treePlatforms;

	public override bool CheckCondition(PropSpawner.SpawnData data)
	{
		parent = ((Component)this).transform.parent;
		treePlatforms = ((Component)parent).GetComponentsInChildren<TreePlatform>();
		return true;
	}
}
