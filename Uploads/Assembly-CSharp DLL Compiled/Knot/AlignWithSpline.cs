using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Splines;
using pworld.Scripts.Extensions;

namespace Knot;

public class AlignWithSpline : MonoBehaviour
{
	public class TiedKnot
	{
		public class KnotPoint
		{
			public Vector3 position;

			public float templateProgress;

			public bool inside;
		}

		public List<KnotPoint> knotPoints = new List<KnotPoint>();
	}

	public SplineContainer splineContainer;

	public float knotProgress;

	public float minKnotPointDistance = 0.001f;

	public float lastKnotPointProgress;

	private TiedKnot tiedKnot = new TiedKnot();

	public TiedKnotVisualizer tiedKnotVisualizer;

	public float knotProgressRange = 0.025f;

	public Vector2 knotProgressRangeRelation = new Vector2(-2f, 1f);

	public float test = -0.3f;

	public float KnotStepSize => knotProgressRange * 2f;

	public Vector2 KnotProgressRangeRelation
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return knotProgressRangeRelation * knotProgressRange;
		}
	}

	public void DistanceToSpline(Vector3 position, out float closest, out float atSplineProgress)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		position = ExtSwizzle.xyo(position);
		int num = 200;
		float num2 = 1f / (float)num;
		closest = float.MaxValue;
		atSplineProgress = 0f;
		for (int i = 0; i < num; i++)
		{
			float num3 = num2 * (float)i;
			Vector3 val = ExtSwizzle.xyo(ExtDataTypes.PToV3(SplineUtility.EvaluatePosition<Spline>(splineContainer.Spline, num3))) - position;
			if (val.magnitude < closest)
			{
				closest = val.magnitude;
				atSplineProgress = num3;
			}
		}
	}

	private void EvaluateKnot(TiedKnot tiedKnot)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		float templateProgress = tiedKnot.knotPoints[0].templateProgress;
		Vector2 val = KnotProgressRangeRelation;
		val.x += knotProgress;
		val.y += knotProgress;
		Vector2 val2 = val;
		val2.x += KnotStepSize;
		val2.y += KnotStepSize;
		if (templateProgress > val.y && templateProgress > val2.y)
		{
			Debug.LogError((object)"");
		}
		_ = val.x;
	}

	private void TieRope2()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		Plane val = new Plane(((Component)Camera.main).transform.forward, ((Component)splineContainer).transform.position);
		Ray val2 = Camera.main.ScreenPointToRay(Input.mousePosition);
		float num = default;
		if (val.Raycast(val2, ref num))
		{
			Vector3 val3 = val2.direction * num + val2.origin;
			tiedKnot.knotPoints.Add(new TiedKnot.KnotPoint
			{
				position = ExtSwizzle.xyo(val3),
				templateProgress = lastKnotPointProgress,
				inside = false
			});
		}
	}

	private void TieRope()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		Plane val = new Plane(((Component)Camera.main).transform.forward, ((Component)splineContainer).transform.position);
		Ray val2 = Camera.main.ScreenPointToRay(Input.mousePosition);
		RaycastHit[] array = Physics.RaycastAll(val2);
		float num = default;
		if (array.Length != 0)
		{
			IOrderedEnumerable<RaycastHit> orderedEnumerable = array.OrderBy((RaycastHit h) =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				return Mathf.Abs(h.textureCoord.x - lastKnotPointProgress);
			});
			foreach (RaycastHit item in orderedEnumerable)
			{
				RaycastHit current = item;
				Debug.Log((object)$"{Time.frameCount} Hit: {current.textureCoord.x}");
			}
			RaycastHit val3 = orderedEnumerable.First();
			if (tiedKnot.knotPoints.Count > 0)
			{
				List<TiedKnot.KnotPoint> knotPoints = tiedKnot.knotPoints;
				if (Vector3.Distance(knotPoints[knotPoints.Count - 1].position, val3.point) < minKnotPointDistance)
				{
					return;
				}
			}
			lastKnotPointProgress = val3.textureCoord.x;
			tiedKnot.knotPoints.Add(new TiedKnot.KnotPoint
			{
				position = ExtSwizzle.xyo(val3.point),
				templateProgress = lastKnotPointProgress,
				inside = true
			});
			Debug.Log((object)$"Added: {val3.textureCoord.x}");
		}
		else if (val.Raycast(val2, ref num))
		{
			Vector3 val4 = val2.direction * num + val2.origin;
			tiedKnot.knotPoints.Add(new TiedKnot.KnotPoint
			{
				position = ExtSwizzle.xyo(val4),
				templateProgress = lastKnotPointProgress,
				inside = false
			});
		}
	}

	private void Update()
	{
		if (Input.GetKeyDown((KeyCode)323))
		{
			tiedKnot = new TiedKnot();
		}
		else if (Input.GetKey((KeyCode)323))
		{
			TieRope();
		}
		Input.GetKeyUp((KeyCode)323);
	}

	private void FixedUpdate()
	{
	}

	public AlignWithSpline()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
	}
}
