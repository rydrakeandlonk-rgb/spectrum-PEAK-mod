using System.Collections.Generic;
using UnityEngine;
using pworld.Scripts.Extensions;

namespace Knot;

public class KnotUnmaker : MonoBehaviour
{
	public TiedKnotVisualizer visualizer;

	public float grabDistance = 0.05f;

	public float dragAngle = 45f;

	public float eraseSpeed = 0.1f;

	private float elapsed;

	public bool grabbing;

	public Color lineColor;

	public Color good;

	public Color bad;

	public float minDistToDrag = 1f;

	public float maxDistToDrag = 10f;

	public void Update()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		MouseToPlaneRaycast(out var position);
		if (visualizer.knot == null || visualizer.knot.Count == 0)
		{
			grabbing = false;
			elapsed = 0f;
			return;
		}
		if (Input.GetKeyDown((KeyCode)324))
		{
			List<TiedKnotVisualizer.KnotPart> knot = visualizer.knot;
			float num = Vector3.Distance(knot[knot.Count - 1].position, position);
			Debug.Log((object)$"Try Erase Grab {num} < {grabDistance}");
			if (num < grabDistance)
			{
				Debug.Log((object)"Grabbing");
				grabbing = true;
			}
		}
		if (Input.GetKey((KeyCode)324) && grabbing)
		{
			if (visualizer.knot.Count < 2)
			{
				visualizer.knot.Clear();
				grabbing = false;
				return;
			}
			Vector3 val = ExtSwizzle.xyo(position);
			List<TiedKnotVisualizer.KnotPart> knot2 = visualizer.knot;
			Vector3 val2 = val - ExtSwizzle.xyo(knot2[knot2.Count - 1].position);
			Vector3 val3 = Vector3.zero;
			int num2 = Mathf.Min(10, visualizer.knot.Count) - 1;
			for (int i = 0; i < num2; i++)
			{
				Vector3 val4 = val3;
				List<TiedKnotVisualizer.KnotPart> knot3 = visualizer.knot;
				int num3 = i + 2;
				Vector3 val5 = ExtSwizzle.xyo(knot3[knot3.Count - num3].position);
				List<TiedKnotVisualizer.KnotPart> knot4 = visualizer.knot;
				val3 = val4 + (val5 - ExtSwizzle.xyo(knot4[knot4.Count - 1].position));
			}
			val3 /= (float)num2;
			float num4 = Vector3.Angle(val2, val3);
			object arg = num4;
			List<TiedKnotVisualizer.KnotPart> knot5 = visualizer.knot;
			Debug.Log((object)$"try Erasing, angle: {arg}, Erase Speed {knot5[knot5.Count - 1].quality}");
			float num5 = Mathf.InverseLerp(0f, dragAngle, num4);
			lineColor = Color.Lerp(good, bad, num5);
			if (num4 < dragAngle)
			{
				float num6 = eraseSpeed * (1f - Mathf.InverseLerp(0f, dragAngle, num4));
				float num7 = num6;
				float num8 = minDistToDrag;
				float num9 = maxDistToDrag;
				List<TiedKnotVisualizer.KnotPart> knot6 = visualizer.knot;
				num6 = num7 * Mathf.InverseLerp(num8, num9, Vector3.Distance(knot6[knot6.Count - 1].position, position));
				float num10 = elapsed;
				float deltaTime = Time.deltaTime;
				List<TiedKnotVisualizer.KnotPart> knot7 = visualizer.knot;
				elapsed = num10 + deltaTime * (knot7[knot7.Count - 1].quality ? num6 : (num6 * 0.1f));
				List<TiedKnotVisualizer.KnotPart> knot8 = visualizer.knot;
				Vector3 position2 = knot8[knot8.Count - 2].position;
				List<TiedKnotVisualizer.KnotPart> knot9 = visualizer.knot;
				float num11 = Vector3.Distance(position2, knot9[knot9.Count - 1].position);
				if (elapsed > num11)
				{
					Debug.Log((object)$"Removing endKnot, knotDist: {num11}");
					visualizer.knot.RemoveAt(visualizer.knot.Count - 1);
					visualizer.Refresh();
					elapsed -= num11;
				}
			}
		}
		if (Input.GetKeyUp((KeyCode)324))
		{
			Debug.Log((object)"Stop Grabbing");
			grabbing = false;
		}
	}

	public bool MouseToPlaneRaycast(out Vector3 position)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		Ray val = Camera.main.ScreenPointToRay(Input.mousePosition);
		Plane val2 = new Plane(((Component)Camera.main).transform.forward, ((Object)(object)KnotTemplateBoss.me != (Object)null) ? KnotTemplateBoss.me.displayRoot.position : Vector3.zero);
		float num = default;
		if (val2.Raycast(val, ref num))
		{
			position = val.direction * num + val.origin;
			return true;
		}
		position = Vector3.zero;
		return false;
	}
}
