using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class SingleItemSpawner : MonoBehaviour, ISpawner
{
	public bool isKinematic;

	public GameObject prefab;

	public int playersInRoomRequirement;

	public int belowAscentRequirement = -1;

	public virtual List<PhotonView> TrySpawnItems()
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		if (belowAscentRequirement != -1 && Ascents.currentAscent >= belowAscentRequirement)
		{
			return new List<PhotonView>();
		}
		bool flag = this.HasSpawnTracking(out var tracker);
		if (flag && tracker.HasSpawnHistory)
		{
			List<PhotonView> list = tracker.SpawnAndTrackFromItemHistory();
			_ = list.Count;
			_ = 1;
			{
				foreach (PhotonView item in list)
				{
					InitializePhysics(item);
				}
				return list;
			}
		}
		if (playersInRoomRequirement > PhotonNetwork.PlayerList.Length)
		{
			return new List<PhotonView>();
		}
		PhotonView component = PhotonNetwork.InstantiateItemRoom(((Object)prefab).name, ((Component)this).transform.position + Vector3.up * 0.1f, ((Component)this).transform.rotation, true).GetComponent<PhotonView>();
		InitializePhysics(component);
		List<PhotonView> list2 = new List<PhotonView> { component };
		if (flag)
		{
			tracker.TrackSpawnedItems(list2);
		}
		return list2;
	}

	private void InitializePhysics(PhotonView newItem)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (isKinematic)
		{
			newItem.RPC("SetKinematicRPC", (RpcTarget)3, new object[3]
			{
				true,
				((Component)newItem).transform.position,
				((Component)newItem).transform.rotation
			});
		}
	}

	private void OnDrawGizmos()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)prefab != (Object)null)
		{
			Gizmos.color = Color.blue;
			Gizmos.DrawWireSphere(((Component)this).transform.position, 0.25f);
		}
	}
}
