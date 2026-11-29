using UnityEngine;

public class Campfire_Set_Segment : PropSpawnerMod
{
	public Segment Segment;

	public override void ModifyObject(GameObject spawned, PropSpawner.SpawnData spawnData)
	{
		spawned.GetComponentInChildren<Campfire>().advanceToSegment = Segment;
	}
}
