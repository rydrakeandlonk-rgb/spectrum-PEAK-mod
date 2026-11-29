using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;
using pworld.Scripts.Extensions;

namespace Knot;

public class TiedKnotVisualizer : MonoBehaviour
{
	public struct KnotPart(bool quality, Vector3 position, int part)
	{
		public bool quality = quality;

		public Vector3 position = position;

		public int part = part;
	}

	private LineRenderer lr;

	public int count;

	public bool splineIt;

	public List<KnotPart> knot = new List<KnotPart>();

	private void Awake()
	{
		lr = ((Component)this).GetComponent<LineRenderer>();
	}

	public void Refresh()
	{
		Visualize(knot);
	}

	public void Go()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		foreach (KnotPart item in knot)
		{
			Debug.Log((object)$"Quality: {item.quality}, Position: {item.position}");
		}
	}

	public void Visualize(List<KnotPart> knot)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		this.knot = knot;
		List<Vector3> list = knot.Select((KnotPart knotPoint) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return knotPoint.position;
		}).ToList();
		if (!splineIt)
		{
			lr.positionCount = list.Count;
			lr.SetPositions(list.ToArray());
			return;
		}
		Spline val = new Spline();
		val.Knots = ((IEnumerable<Vector3>)list).Select((Func<Vector3, BezierKnot>)((Vector3 knotPoint) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return new BezierKnot(float3.op_Implicit(knotPoint));
		})).ToArray();
		List<Vector3> list2 = new List<Vector3>();
		float num = 1f / (float)count;
		for (int num2 = 0; num2 < count; num2++)
		{
			float num3 = num * (float)num2;
			float3 val2 = SplineUtility.EvaluatePosition<Spline>(val, num3);
			list2.Add(ExtDataTypes.PToV3(val2));
		}
		lr.positionCount = count;
		lr.SetPositions(list2.ToArray());
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Clear()
	{
		knot.Clear();
		Refresh();
	}
}
