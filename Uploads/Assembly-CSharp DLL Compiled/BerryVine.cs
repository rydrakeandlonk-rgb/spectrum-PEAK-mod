using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class BerryVine : Spawner
{
	public Vector2 possibleBerries;

	public Vector3 spawnOffsetWorldSpace;

	public float randomPow = 1f;

	protected override List<Transform> GetSpawnSpots()
	{
		Collider[] componentsInChildren = ((Component)this).GetComponentsInChildren<Collider>();
		List<Transform> list = new List<Transform>();
		for (int i = 1; i < componentsInChildren.Length - 1; i++)
		{
			list.Add(((Component)componentsInChildren[i]).transform);
		}
		return list;
	}

	public override List<PhotonView> SpawnItems(List<Transform> spawnSpots)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		List<PhotonView> list = new List<PhotonView>();
		if (!PhotonNetwork.IsMasterClient)
		{
			return list;
		}
		List<Transform> list2 = new List<Transform>(spawnSpots);
		GameObject val = spawns.GetSpawns(1)[0];
		float value = Random.value;
		value = Mathf.Pow(value, randomPow);
		int num = Mathf.RoundToInt(Mathf.Lerp(possibleBerries.x, possibleBerries.y, value));
		for (int i = 0; i < spawnSpots.Count && i < num; i++)
		{
			int index = Random.Range(0, list2.Count);
			Item component = PhotonNetwork.InstantiateItemRoom(((Object)val).name, list2[index].position + spawnOffsetWorldSpace, Quaternion.identity, true).GetComponent<Item>();
			list.Add(((Component)component).GetComponent<PhotonView>());
			if (Object.op_Implicit((Object)(object)spawnUpTowardsTarget))
			{
				Transform transform = component.transform;
				Vector3 val2 = spawnUpTowardsTarget.position - component.transform.position;
				transform.up = val2.normalized;
			}
			component.transform.rotation = Quaternion.Euler(0f, (float)Random.Range(0, 360), 0f);
			if ((Object)(object)component != (Object)null)
			{
				((Component)component).GetComponent<PhotonView>().RPC("SetKinematicRPC", (RpcTarget)3, new object[3]
				{
					true,
					component.transform.position,
					component.transform.rotation
				});
			}
			list2.RemoveAt(index);
		}
		return list;
	}
}
