using Photon.Pun;
using UnityEngine;

public class BackpackStabilizer : MonoBehaviour
{
	public Item backpack;

	private Vector3 startingPos;

	private Quaternion startingRot;

	private float timeSinceSpawned;

	private const float failsafeTime = 0.5f;

	private const float failsafeDistance = 5f;

	public float torqueStrength = 10f;

	private void Start()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		startingPos = ((Component)this).transform.position;
		startingRot = ((Component)this).transform.rotation;
	}

	private void FixedUpdate()
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (((MonoBehaviourPun)backpack).photonView.IsMine && backpack.itemState == ItemState.Ground && backpack.lastThrownAmount < 0.15f && timeSinceSpawned < 0.5f)
		{
			timeSinceSpawned += Time.fixedDeltaTime;
			_ = timeSinceSpawned;
			_ = 0.5f;
			if (Vector3.Distance(((Component)this).transform.position, startingPos) > 5f)
			{
				ResetPosition();
			}
		}
		if (backpack.itemState == ItemState.Ground)
		{
			Vector3 up = ((Component)this).transform.up;
			Vector3 val = Vector3.Cross(up, Vector3.up);
			Vector3 normalized = val.normalized;
			float num = Vector3.Angle(up, Vector3.up);
			Vector3 val2 = normalized * (num * torqueStrength);
			backpack.rig.AddTorque(val2, (ForceMode)5);
		}
	}

	private void ResetPosition()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		((MonoBehaviourPun)backpack).photonView.RPC("SetKinematicAndResetSyncData", (RpcTarget)0, new object[3] { true, startingPos, startingRot });
	}

	private void Teleport()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Transform transform = ((Component)this).transform;
		transform.position += Vector3.up * 6f;
	}
}
