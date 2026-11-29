using UnityEngine;

public class ItemMoveZone : MonoBehaviour
{
	public float forceMultiplier = 1f;

	private void OnTriggerStay(Collider other)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)((Component)other.attachedRigidbody).GetComponent<Item>() != (Object)null)
		{
			other.attachedRigidbody.MovePosition(other.attachedRigidbody.position + ((Component)this).transform.forward * forceMultiplier * Time.fixedDeltaTime);
		}
	}
}
