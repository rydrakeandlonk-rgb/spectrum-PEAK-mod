using UnityEngine;

public class CenterOfMass : MonoBehaviour
{
	public bool onlyOnGround;

	private Item item;

	public Transform centerOfMassTransform;

	public Vector3 localCenterOfMass;

	public float angularDamping = 3f;

	private Rigidbody rb;

	private void Start()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (onlyOnGround)
		{
			item = ((Component)this).GetComponent<Item>();
			if (item.itemState != ItemState.Ground)
			{
				return;
			}
		}
		rb = ((Component)this).GetComponent<Rigidbody>();
		rb.centerOfMass = localCenterOfMass;
		rb.angularDamping = angularDamping;
		if (Object.op_Implicit((Object)(object)centerOfMassTransform))
		{
			rb.centerOfMass = centerOfMassTransform.localPosition;
		}
	}

	private void FixedUpdate()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (!onlyOnGround || item.itemState == ItemState.Ground)
		{
			if (Object.op_Implicit((Object)(object)centerOfMassTransform))
			{
				rb.centerOfMass = centerOfMassTransform.localPosition;
			}
			else
			{
				rb.centerOfMass = localCenterOfMass;
			}
			rb.angularDamping = angularDamping;
		}
	}

	private void OnDrawGizmosSelected()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)rb))
		{
			Gizmos.color = Color.green;
			Gizmos.DrawWireSphere(rb.worldCenterOfMass, 0.5f);
		}
	}
}
