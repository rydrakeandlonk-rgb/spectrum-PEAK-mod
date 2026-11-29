using System.Collections;
using Photon.Pun;
using UnityEngine;

public class DestroyFlareDuringAscentChallenge : MonoBehaviourPun
{
	private IEnumerator Start()
	{
		while (!PhotonNetwork.InRoom)
		{
			yield return null;
		}
		if (!Ascents.shouldSpawnFlare)
		{
			PhotonNetwork.Destroy(((Component)this).gameObject);
		}
	}
}
