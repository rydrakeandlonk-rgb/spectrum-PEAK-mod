using UnityEngine;

public class AvaragePosition : MonoBehaviour
{
	public Transform p1;

	public Transform p2;

	private void Update()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).transform.position = (p1.position + p2.position) / 2f;
	}
}
