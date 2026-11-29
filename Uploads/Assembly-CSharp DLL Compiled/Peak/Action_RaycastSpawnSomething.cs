using Photon.Pun;
using UnityEngine;

namespace Peak;

public class Action_RaycastSpawnSomething : ItemAction
{
	public Transform rayOrigin;

	public LayerMask hitLayerMask;

	public float maxDistance;

	public float backOffFromHitDistance;

	public GameObject prefabToSpawn;

	private RaycastHit raycastResult;

	public bool setShootableBasedOnRaycast;

	public QueryTriggerInteraction queryTriggerInteraction;

	private bool hitRecentRaycast;

	private void FixedUpdate()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		hitRecentRaycast = Physics.Raycast(rayOrigin.position, ((Component)MainCamera.instance).transform.forward, ref raycastResult, maxDistance, LayerMask.op_Implicit(hitLayerMask), queryTriggerInteraction);
		if (setShootableBasedOnRaycast)
		{
			item.UIData.isShootable = hitRecentRaycast;
		}
	}

	public override void RunAction()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = ((!hitRecentRaycast) ? (rayOrigin.position + ((Component)MainCamera.instance).transform.forward * (maxDistance - backOffFromHitDistance)) : (raycastResult.point - ((Component)MainCamera.instance).transform.forward * backOffFromHitDistance));
		PhotonNetwork.Instantiate(((Object)prefabToSpawn.gameObject).name, val, Quaternion.identity, (byte)0, (object[])null);
	}
}
