using UnityEngine;

public class FogCutoutZone : MonoBehaviour
{
	public float min = 10f;

	public float max = 100f;

	public float amount = 1f;

	public float transitionPoint;

	private void OnDrawGizmosSelected()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = new Color(1f, 1f, 1f, amount);
		Gizmos.DrawWireSphere(((Component)this).transform.position, min);
		Gizmos.DrawWireSphere(((Component)this).transform.position, max);
		Gizmos.color = new Color(1f, 0f, 0f, 0.5f);
		Gizmos.DrawCube(((Component)this).transform.position + Vector3.forward * transitionPoint, new Vector3(300f, 9999f, 0.1f));
	}
}
