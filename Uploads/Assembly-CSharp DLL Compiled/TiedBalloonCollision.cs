using Photon.Pun;
using UnityEngine;

public class TiedBalloonCollision : MonoBehaviour
{
	public TiedBalloon tiedBalloon;

	private void OnCollisionEnter(Collision collision)
	{
		if (((MonoBehaviourPun)tiedBalloon).photonView.IsMine && Object.op_Implicit((Object)(object)((Component)collision.collider).GetComponent<StickyCactus>()))
		{
			tiedBalloon.Pop();
		}
	}
}
