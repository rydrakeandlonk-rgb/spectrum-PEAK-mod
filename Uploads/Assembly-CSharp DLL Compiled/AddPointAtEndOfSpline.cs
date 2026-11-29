using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;
using pworld.Scripts.Extensions;

public class AddPointAtEndOfSpline : MonoBehaviour
{
	public void SetAllZ(float v)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		SplineContainer component = ((Component)this).GetComponent<SplineContainer>();
		List<BezierKnot> list = component.Spline.Knots.ToList();
		for (int i = 0; i < list.Count; i++)
		{
			BezierKnot val = list[i];
			val.Position = ExtSwizzle.xyn(val.Position, v);
			list[i] = val;
		}
		component.Spline.Knots = list;
	}

	private void GO()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		SplineContainer component = ((Component)this).GetComponent<SplineContainer>();
		BezierKnot val = component.Spline.Knots.Last();
		List<BezierKnot> list = component.Spline.Knots.ToList();
		BezierKnot val2 = list[list.Count - 2];
		Spline spline = component.Spline;
		Vector3 val3 = ExtDataTypes.PToV3(val.Position);
		Vector3 val4 = ExtDataTypes.PToV3(val.Position) - ExtDataTypes.PToV3(val2.Position);
		spline.Add(float3.op_Implicit(val3 + val4.normalized), (TangentMode)0);
		PExt.SaveObj((Object)(object)component);
	}

	private void Start()
	{
	}

	private void Update()
	{
	}
}
