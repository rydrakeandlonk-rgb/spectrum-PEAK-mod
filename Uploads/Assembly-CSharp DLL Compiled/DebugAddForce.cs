using Photon.Pun;
using UnityEngine;

public class DebugAddForce : ItemComponent
{
	public float force;

	public override void OnInstanceDataSet()
	{
	}

	private void FixedUpdate()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (item.itemState == ItemState.Ground && ((MonoBehaviourPun)item).photonView.IsMine && !item.rig.isKinematic)
		{
			item.rig.linearVelocity = Vector3.right * force;
		}
	}
}
