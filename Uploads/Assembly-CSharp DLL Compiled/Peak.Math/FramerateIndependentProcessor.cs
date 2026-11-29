using UnityEngine;
using UnityEngine.InputSystem;

namespace Peak.Math;

public class FramerateIndependentProcessor : InputProcessor<Vector2>
{
	public bool UseScaledTime;

	public bool DivideInstead;

	public override Vector2 Process(Vector2 value, InputControl control)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		float num = (UseScaledTime ? Time.deltaTime : Time.unscaledDeltaTime);
		if (DivideInstead)
		{
			num = 1f / num;
		}
		return num * value;
	}
}
