using Photon.Pun;
using UnityEngine;

public class ScoutmasterSpawner : MonoBehaviourPunCallbacks
{
	private void Awake()
	{
		if (PhotonNetwork.InRoom)
		{
			SpawnScoutmaster();
		}
	}

	public override void OnJoinedRoom()
	{
		SpawnScoutmaster();
	}

	private void SpawnScoutmaster()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (PhotonNetwork.IsMasterClient)
		{
			Debug.Log((object)"SPAWN SCOUTMASTER");
			PhotonNetwork.InstantiateRoomObject("Character_Scoutmaster", ((Component)this).transform.position, ((Component)this).transform.rotation, (byte)0, (object[])null).GetComponent<Character>().data.spawnPoint = ((Component)this).transform;
		}
	}
}
