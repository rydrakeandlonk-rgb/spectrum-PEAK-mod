using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class BerryBush : Spawner
{
	public bool debug;

	public Vector2 possibleBerries;

	public float randomPow = 1f;

	public override List<PhotonView> SpawnItems(List<Transform> spawnSpots)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		List<PhotonView> list = new List<PhotonView>();
		if (!PhotonNetwork.IsMasterClient)
		{
			return list;
		}
		List<Transform> list2 = new List<Transform>(spawnSpots);
		GameObject val = null;
		val = ((spawnMode != SpawnMode.SingleItem) ? LootData.GetRandomItem(spawnPool) : spawnedObjectPrefab);
		float value = Random.value;
		value = Mathf.Pow(value, randomPow);
		int num = Mathf.RoundToInt(Mathf.Lerp(possibleBerries.x, possibleBerries.y, value));
		for (int i = 0; i < spawnSpots.Count && i < num; i++)
		{
			int index = Random.Range(0, list2.Count);
			if (!((Object)(object)val == (Object)null))
			{
				Item component = PhotonNetwork.InstantiateItemRoom(((Object)val).name, list2[index].position, Quaternion.identity, true).GetComponent<Item>();
				list.Add(((Component)component).GetComponent<PhotonView>());
				if (Object.op_Implicit((Object)(object)spawnUpTowardsTarget))
				{
					Transform transform = component.transform;
					Vector3 val2 = spawnUpTowardsTarget.position - component.transform.position;
					transform.up = val2.normalized;
					component.transform.Rotate(Vector3.up, Random.Range(0f, 360f), (Space)1);
				}
				if (spawnTransformIsSpawnerTransform)
				{
					component.transform.rotation = list2[index].rotation;
					component.transform.Rotate(Vector3.up, Random.Range(0f, 360f), (Space)1);
				}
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
		}
		return list;
	}

	public void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.magenta;
		for (int i = 0; i < spawnSpots.Count; i++)
		{
			Gizmos.DrawSphere(spawnSpots[i].position, 0.25f);
		}
	}
}
