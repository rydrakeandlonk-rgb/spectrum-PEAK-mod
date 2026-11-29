using Photon.Pun;
using UnityEngine;

namespace Peak;

public class GhostBallExplosionField : MonoBehaviour
{
	private GhostBall ghostBall;

	private void Awake()
	{
		ghostBall = ((Component)this).GetComponent<GhostBall>();
	}

	public void TickStatus()
	{
		_ = PhotonNetwork.IsMasterClient;
	}
}
