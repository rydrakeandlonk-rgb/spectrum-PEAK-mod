using UnityEngine;

[ExecuteAlways]
public class DistanceCheck : MonoBehaviour
{
	public Transform object1;

	public Transform object2;

	public float distance;

	private void Update()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)object1 == (Object)null) && !((Object)(object)object2 == (Object)null))
		{
			distance = Vector3.Distance(object1.position, object2.position);
		}
	}
}
