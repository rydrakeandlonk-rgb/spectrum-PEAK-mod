using Peak.Afflictions;
using Photon.Pun;
using UnityEngine;

public class Action_RaycastDart : ItemAction
{
	public float maxDistance;

	public float dartCollisionSize;

	[SerializeReference]
	public Affliction[] afflictionsOnHit;

	public Transform spawnTransform;

	public GameObject dartVFX;

	private HelperFunctions.LayerType layerMaskType;

	private RaycastHit lineHit;

	private RaycastHit[] sphereHits;

	public SFX_Instance shotSFX;

	public override void RunAction()
	{
		FireDart();
	}

	private void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(spawnTransform.position, dartCollisionSize);
	}

	private void FireDart()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)shotSFX))
		{
			shotSFX.Play(((Component)this).transform.position);
		}
		Physics.Raycast(spawnTransform.position, ((Component)MainCamera.instance).transform.forward, ref lineHit, maxDistance, LayerMask.op_Implicit(HelperFunctions.terrainMapMask), (QueryTriggerInteraction)1);
		if (!Object.op_Implicit((Object)(object)lineHit.collider))
		{
			lineHit.distance = maxDistance;
			lineHit.point = spawnTransform.position + ((Component)MainCamera.instance).transform.forward * maxDistance;
		}
		sphereHits = Physics.SphereCastAll(spawnTransform.position, dartCollisionSize, ((Component)MainCamera.instance).transform.forward, lineHit.distance, LayerMask.GetMask(new string[1] { "Character" }), (QueryTriggerInteraction)1);
		RaycastHit[] array = sphereHits;
		for (int i = 0; i < array.Length; i++)
		{
			RaycastHit val = array[i];
			if (Object.op_Implicit((Object)(object)val.collider))
			{
				Character componentInParent = ((Component)val.collider).GetComponentInParent<Character>();
				if (Object.op_Implicit((Object)(object)componentInParent) && (Object)(object)componentInParent != (Object)(object)character)
				{
					DartImpact(componentInParent, spawnTransform.position, val.point);
					return;
				}
			}
		}
		DartImpact(null, spawnTransform.position, lineHit.point);
	}

	private void DartImpact(Character hitCharacter, Vector3 origin, Vector3 endpoint)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)hitCharacter))
		{
			((MonoBehaviourPun)this).photonView.RPC("RPC_DartImpact", (RpcTarget)0, new object[3]
			{
				((MonoBehaviourPun)hitCharacter).photonView.ViewID,
				origin,
				endpoint
			});
		}
		else
		{
			((MonoBehaviourPun)this).photonView.RPC("RPC_DartImpact", (RpcTarget)0, new object[3] { -1, origin, endpoint });
		}
	}

	[PunRPC]
	private void RPC_DartImpact(int characterID, Vector3 origin, Vector3 endpoint)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (characterID != -1)
		{
			Character component = ((Component)PhotonNetwork.GetPhotonView(characterID)).gameObject.GetComponent<Character>();
			if ((Object)(object)component != (Object)null && ((MonoBehaviourPun)component).photonView.IsMine)
			{
				Affliction[] array = afflictionsOnHit;
				foreach (Affliction affliction in array)
				{
					component.refs.afflictions.AddAffliction(affliction);
				}
			}
		}
		Object.Instantiate<GameObject>(dartVFX, endpoint, Quaternion.identity);
		GamefeelHandler.instance.AddPerlinShakeProximity(endpoint, 5f);
	}
}
