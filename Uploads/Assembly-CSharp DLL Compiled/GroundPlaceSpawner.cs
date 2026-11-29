using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
using UnityEngine.Serialization;

public class GroundPlaceSpawner : Spawner
{
	[FormerlySerializedAs("possibleBerries")]
	public Vector2 possibleItems;

	public override List<PhotonView> SpawnItems(List<Transform> spawnSpots)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		List<PhotonView> list = new List<PhotonView>();
		if (!PhotonNetwork.IsMasterClient)
		{
			return list;
		}
		List<Transform> list2 = new List<Transform>(spawnSpots);
		GameObject val = spawns.GetSpawns(1)[0];
		int num = Random.Range(Mathf.FloorToInt(possibleItems.x), Mathf.FloorToInt(possibleItems.y + 1f));
		RaycastHit val2 = default;
		for (int i = 0; i < spawnSpots.Count && i < num; i++)
		{
			int index = Random.Range(0, list2.Count);
			if (Physics.Raycast(list2[index].position, -((Component)this).transform.up, ref val2, 100f, LayerMask.op_Implicit(HelperFunctions.GetMask(HelperFunctions.LayerType.TerrainMap))))
			{
				Item component = PhotonNetwork.InstantiateItemRoom(((Object)val).name, val2.point, HelperFunctions.GetRandomRotationWithUp(val2.normal), true).GetComponent<Item>();
				list.Add(((Component)component).GetComponent<PhotonView>());
				component.SetKinematicNetworked(value: true, component.transform.position, component.transform.rotation);
			}
			list2.RemoveAt(index);
		}
		return list;
	}
}
