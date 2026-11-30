using UnityEngine;
using UnityEngine.UI;

public class UIWheelSlice : MonoBehaviour
{
	public Button button;

	private float offsetRotation = 22.5f;

	public Vector3 GetUpVector()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		return Quaternion.Euler(0f, 0f, offsetRotation) * ((Component)this).transform.up;
	}
}
