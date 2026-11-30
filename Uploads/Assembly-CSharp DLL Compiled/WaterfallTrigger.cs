using UnityEngine;

public class WaterfallTrigger : MonoBehaviour
{
	public float force = 5f;

	public float drag = 0.9f;

	public bool ragdoll;

	public float ragdollLength = 1f;

	private void OnTriggerStay(Collider other)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		Character componentInParent = ((Component)other).gameObject.GetComponentInParent<Character>();
		if (Object.op_Implicit((Object)(object)componentInParent))
		{
			if (ragdoll)
			{
				componentInParent.Fall(ragdollLength);
			}
			Rigidbody attachedRigidbody = other.attachedRigidbody;
			if (Object.op_Implicit((Object)(object)attachedRigidbody))
			{
				Vector3 val = ((Component)other).transform.position - ((Component)this).transform.position;
				attachedRigidbody.AddForce(val * force, (ForceMode)1);
				attachedRigidbody.AddForce(((Component)this).transform.forward * force / 4f, (ForceMode)5);
				attachedRigidbody.linearVelocity *= drag;
			}
		}
	}
}
