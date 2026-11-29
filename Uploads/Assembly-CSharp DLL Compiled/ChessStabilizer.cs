using UnityEngine;

public class ChessStabilizer : MonoBehaviour
{
	public bool startKinematic;

	public Item item;

	private Vector3 startingPos;

	private Quaternion startingRot;

	private float groundTimer;

	public float torqueStrength = 10f;

	public float dampingStrength = 5f;

	private void Start()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		startingPos = ((Component)this).transform.position;
		startingRot = ((Component)this).transform.rotation;
		if (startKinematic)
		{
			item.SetKinematic(value: true);
		}
	}

	private void FixedUpdate()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		if (item.itemState != ItemState.Ground || item.rig.isKinematic)
		{
			return;
		}
		Vector3 up = ((Component)this).transform.up;
		Vector3 val = Vector3.Cross(up, Vector3.up);
		Vector3 normalized = val.normalized;
		float num = Vector3.Angle(up, Vector3.up);
		Vector3 val2 = normalized * num * torqueStrength;
		Vector3 val3 = -item.rig.angularVelocity * dampingStrength;
		item.rig.AddTorque(val2 + val3, (ForceMode)5);
		groundTimer += Time.fixedDeltaTime;
		if (!(groundTimer > 2f))
		{
			return;
		}
		val = item.rig.linearVelocity;
		if (val.sqrMagnitude < 0.5f)
		{
			val = item.rig.angularVelocity;
			if (val.sqrMagnitude < 0.5f && Vector3.Angle(((Component)this).transform.up, Vector3.up) < 2f)
			{
				item.SetKinematic(value: true);
			}
		}
	}
}
