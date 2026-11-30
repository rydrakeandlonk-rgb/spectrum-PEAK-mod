using System;
using UnityEngine;

[Serializable]
public class RopeRender
{
	public float wobble = 1f;

	public float scrollSpeed = 1f;

	public float scale = 0.3f;

	public AnimationCurve wobbleCurve;

	public AnimationCurve wobbleOverLineCurve;

	public void DisplayRope(Vector3 from, Vector3 to, float time, LineRenderer line)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		((Renderer)line).enabled = true;
		float num = Mathf.Lerp(1f, 0f, time);
		for (int i = 0; i < line.positionCount; i++)
		{
			float num2 = (float)i / ((float)line.positionCount - 1f);
			Vector3 val = Vector3.Lerp(from, to, num2);
			float num3 = (float)i * scale;
			float num4 = time * scrollSpeed;
			float num5 = Mathf.Cos(num3 + num4);
			val += num5 * ((Component)line).transform.up * num * wobbleCurve.Evaluate(time) * wobbleOverLineCurve.Evaluate(num2);
			line.SetPosition(i, val);
		}
	}

	internal void StopRend(LineRenderer line)
	{
		((Renderer)line).enabled = false;
	}
}
