using UnityEngine;

[ExecuteInEditMode]
public class FollowSceneCam1 : MonoBehaviour
{
	private void OnDrawGizmosSelected()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)Camera.current != (Object)null)
		{
			((Component)this).transform.position = ((Component)Camera.current).transform.position;
		}
	}
}
