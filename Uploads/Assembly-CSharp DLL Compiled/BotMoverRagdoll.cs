using UnityEngine;

public class BotMoverRagdoll : MonoBehaviour
{
	private Bot bot;

	public float movementSpeed;

	private Rigidbody rig_g;

	private Vector3 angularVel;

	public float rotSpring = 15f;

	public float rotDamp = 35f;

	private void Awake()
	{
		bot = ((Component)this).GetComponent<Bot>();
		rig_g = ((Component)this).GetComponent<Rigidbody>();
	}

	private void Start()
	{
	}

	private void FixedUpdate()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		float fixedDeltaTime = Time.fixedDeltaTime;
		rig_g.AddForce(((Component)this).transform.forward * (bot.MovementInput.y * (movementSpeed * fixedDeltaTime)), (ForceMode)5);
		Vector3 up = Vector3.up;
		Vector3 lookDirection = bot.LookDirection;
		Vector3 val = Vector3.Cross(((Component)this).transform.up, up);
		Vector3 val2 = val.normalized * Vector3.Angle(((Component)this).transform.up, up);
		val = Vector3.Cross(((Component)this).transform.forward, lookDirection);
		Vector3 val3 = val.normalized * Vector3.Angle(((Component)this).transform.forward, lookDirection);
		rig_g.angularVelocity = FRILerp.PLerp(rig_g.angularVelocity, (val3 + val2) * rotSpring, rotDamp, fixedDeltaTime);
	}
}
