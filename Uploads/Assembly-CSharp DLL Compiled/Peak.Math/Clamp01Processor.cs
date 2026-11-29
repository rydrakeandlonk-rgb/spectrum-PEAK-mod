using UnityEngine;
using UnityEngine.InputSystem;

namespace Peak.Math;

public class Clamp01Processor : InputProcessor<Vector2>
{
	public override Vector2 Process(Vector2 value, InputControl control)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return Vector2.ClampMagnitude(value, 1f);
	}
}
