using UnityEngine;

namespace Peak;

public class LookWithCamera : MonoBehaviour
{
	private void LateUpdate()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).transform.forward = ((Component)MainCamera.instance).transform.forward;
	}
}
