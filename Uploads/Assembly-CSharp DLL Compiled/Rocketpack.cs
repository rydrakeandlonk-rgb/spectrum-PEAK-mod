using System;
using System.Collections;
using Peak;
using Photon.Pun;
using UnityEngine;

public class Rocketpack : ItemComponent
{
	public const float DEFAULT_FUSE_TIME = 3f;

	public Backpack backpack;

	public PhotonView view;

	public bool lit;

	public bool fired;

	public PhysicsMaterial slipperyPhysMat;

	public Collider groundCollider;

	public GameObject explosionPrefab;

	public float flyawayForce = 100f;

	public float flyAwayTorque = 100f;

	public RocketFX rocketFX;

	public void Light()
	{
		view.RPC("RPCA_Light", (RpcTarget)0, Array.Empty<object>());
	}

	[PunRPC]
	public void RPCA_Light()
	{
		((MonoBehaviour)this).StartCoroutine(LightRoutine());
		IEnumerator LightRoutine()
		{
			lit = true;
			rocketFX.RocketLight();
			backpack.RPCLightRocket();
			yield return (object)new WaitForSeconds(2.9f);
			backpack.blockInteraction = true;
			yield return (object)new WaitForSeconds(0.1f);
			rocketFX.RocketFire();
			backpack.rig.isKinematic = false;
			groundCollider.material = slipperyPhysMat;
			float t = 0f;
			while (t < 3f)
			{
				t += Time.fixedDeltaTime;
				backpack.rig.AddForce(((Component)this).transform.up * flyawayForce, (ForceMode)1);
				Rigidbody rig = backpack.rig;
				Vector3 up = ((Component)this).transform.up;
				Vector3 linearVelocity = backpack.rig.linearVelocity;
				rig.AddTorque(Vector3.Cross(up, linearVelocity.normalized) * flyAwayTorque);
				yield return (object)new WaitForFixedUpdate();
			}
			rocketFX.RocketExtinguish();
			lit = false;
			Object.Instantiate<GameObject>(explosionPrefab, ((Component)this).transform.position, Quaternion.identity);
			if (PhotonNetwork.IsMasterClient)
			{
				PhotonNetwork.Destroy(((Component)this).gameObject);
			}
		}
	}

	public override void OnInstanceDataSet()
	{
	}
}
