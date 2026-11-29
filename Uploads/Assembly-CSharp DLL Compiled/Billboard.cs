using UnityEngine;

public class Billboard : MonoBehaviour
{
	private void LateUpdate()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = ((Component)MainCamera.instance).transform.position - ((Component)this).transform.position;
		if (!(val.sqrMagnitude < 0.001f))
		{
			((Component)this).transform.rotation = Quaternion.LookRotation(-val);
		}
	}
}
