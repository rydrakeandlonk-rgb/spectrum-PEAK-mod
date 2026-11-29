using UnityEngine;

public class FollowTransform : MonoBehaviour
{
	public Transform t;

	private void LateUpdate()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)t))
		{
			((Component)this).transform.position = t.position;
		}
	}
}
