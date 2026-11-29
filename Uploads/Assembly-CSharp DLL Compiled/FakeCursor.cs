using UnityEngine;
using UnityEngine.InputSystem;

public class FakeCursor : MonoBehaviour
{
	public Transform target;

	private void Update()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = ((InputControl<Vector2>)(object)((Pointer)Mouse.current).position).ReadValue();
		Transform parent = target.parent;
		Vector2 val2 = default;
		RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(object)((parent is RectTransform) ? parent : null), val, (Camera)null, ref val2);
		target.localPosition = Vector2.op_Implicit(val2);
	}
}
