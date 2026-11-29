using System.Collections;
using Photon.Pun;
using UnityEngine;

public class DebugItemSpawner : MonoBehaviour
{
	private IEnumerator Start()
	{
		ISpawner spawner = ((Component)this).GetComponent<ISpawner>();
		if (spawner == null || !PhotonNetwork.IsMasterClient)
		{
			Object.Destroy((Object)(object)this);
			yield break;
		}
		while (!PhotonNetwork.InRoom || !Object.op_Implicit((Object)(object)Character.localCharacter))
		{
			yield return null;
		}
		spawner.TrySpawnItems();
	}
}
