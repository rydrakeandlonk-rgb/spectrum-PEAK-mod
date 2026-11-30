using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class RespawnRandomScout : MonoBehaviour
{
	private void Start()
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		if (PhotonNetwork.IsMasterClient)
		{
			List<Character> list = new List<Character>();
			foreach (Character allCharacter in Character.AllCharacters)
			{
				if (allCharacter.data.dead || allCharacter.data.fullyPassedOut)
				{
					list.Add(allCharacter);
				}
			}
			((MonoBehaviourPun)list.RandomSelection((Character c) => 1)).photonView.RPC("RPCA_ReviveAtPosition", (RpcTarget)0, new object[3]
			{
				((Component)this).transform.position,
				false,
				-1
			});
		}
		Object.Destroy((Object)(object)((Component)this).gameObject);
	}
}
