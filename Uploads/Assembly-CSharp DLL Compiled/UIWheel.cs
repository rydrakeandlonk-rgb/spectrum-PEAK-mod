using UnityEngine;
using Zorro.ControllerSupport;
using Zorro.Core;

public class UIWheel : MonoBehaviour
{
	public float maxCursorDistance;

	protected virtual Vector2 GetCursorOrigin()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(((Component)this).transform.position.x, ((Component)this).transform.position.y);
	}

	protected virtual void Update()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)InputHandler.GetCurrentUsedInputScheme() == 1)
		{
			TestGamepadInput();
		}
	}

	protected void TestGamepadInput()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Vector2 wheelNavigationVector = Singleton<UIInputHandler>.Instance.wheelNavigationVector;
		TestSelectSliceGamepad(wheelNavigationVector);
	}

	protected virtual void TestSelectSliceGamepad(Vector2 gamepadVector)
	{
	}
}
