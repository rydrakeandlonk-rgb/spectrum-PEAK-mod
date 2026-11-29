using System.Collections;
using Photon.Pun;

public class DestroyBasedOnPlayerCount : MonoBehaviourPun
{
	public int destroyIfPlayerCountIsLessThan;

	private IEnumerator Start()
	{
		while (!PhotonNetwork.InRoom)
		{
			yield return null;
		}
		if (PhotonNetwork.IsMasterClient && PhotonNetwork.PlayerList.Length < destroyIfPlayerCountIsLessThan)
		{
			PhotonNetwork.Destroy(((MonoBehaviourPun)this).photonView);
		}
	}
}
