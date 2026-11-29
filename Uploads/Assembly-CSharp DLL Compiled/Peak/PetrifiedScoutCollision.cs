using System;
using Photon.Pun;
using UnityEngine;

namespace Peak;

public class PetrifiedScoutCollision : MonoBehaviour
{
	public PhotonView photonView;

	public float minBreakVelocity;

	private void OnCollisionEnter(Collision collision)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (!photonView.IsMine)
		{
			return;
		}
		int layer = collision.gameObject.layer;
		if ((LayerMask.op_Implicit(HelperFunctions.terrainMapMask) & (1 << layer)) != 0)
		{
			Vector3 relativeVelocity = collision.relativeVelocity;
			if (relativeVelocity.magnitude > minBreakVelocity)
			{
				photonView.RPC("RPC_BreakPetrifiedScout", (RpcTarget)0, Array.Empty<object>());
				PhotonNetwork.Destroy(((Component)photonView).gameObject);
			}
		}
	}
}
