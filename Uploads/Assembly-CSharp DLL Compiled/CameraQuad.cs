using UnityEngine;

[ExecuteInEditMode]
[DefaultExecutionOrder(100000)]
public class CameraQuad : MonoBehaviour
{
	public float distance = 0.01f;

	private Camera cam;

	private void LateUpdate()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		if (!Object.op_Implicit((Object)(object)cam))
		{
			cam = Camera.main;
		}
		float num = cam.nearClipPlane + distance;
		Vector3 val = cam.ViewportToWorldPoint(new Vector3(0f, 0f, num));
		Vector3 val2 = cam.ViewportToWorldPoint(new Vector3(0f, 1f, num));
		Vector3 val3 = cam.ViewportToWorldPoint(new Vector3(1f, 0f, num));
		float num2 = Vector3.Distance(val, val2);
		float num3 = Vector3.Distance(val, val3);
		((Component)this).transform.localScale = new Vector3(num3, num2, 1f);
		((Component)this).transform.SetPositionAndRotation(((Component)cam).transform.position + ((Component)cam).transform.forward * num, ((Component)cam).transform.rotation);
	}
}
