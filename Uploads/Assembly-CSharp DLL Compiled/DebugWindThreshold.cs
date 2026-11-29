using System;
using System.Collections.Generic;
using UnityEngine;

public class DebugWindThreshold : MonoBehaviour
{
	[Serializable]
	public class WindNode
	{
		public float wind;

		public Vector3 position;

		public WindNode(Vector3 position)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			this.position = position;
			wind = LightVolume.Instance().SamplePositionAlpha(position, false);
		}

		public void DrawGizmo_HeatMap(float amt)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			Color color;
			if (amt == 1f)
			{
				color = Color.red;
			}
			else
			{
				color = ((amt != 0f) ? Color.Lerp(Color.yellow, Color.red, amt) : Color.green);
			}
			color.a = 0.5f;
			Gizmos.color = color;
			Gizmos.DrawSphere(position, 1f);
		}
	}

	[Range(0f, 1f)]
	public float lowerThreshold;

	[Range(0f, 1f)]
	public float thresholdMargin;

	public Collider zone;

	public float nodeSpacing = 5f;

	public const float MIN_NODE_SPACING = 2f;

	public List<WindNode> nodes = new List<WindNode>();

	public Vector3 min;

	public Vector3 max;

	public void GenerateMap()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		ClearMap();
		Bounds bounds = zone.bounds;
		min = bounds.min;
		bounds = zone.bounds;
		max = bounds.max;
		Vector3 val = min;
		while (val.z < max.z)
		{
			while (val.y < max.y)
			{
				while (val.x < max.x)
				{
					nodes.Add(new WindNode(val));
					val.x += nodeSpacing;
				}
				val.y += nodeSpacing;
				val.x = min.x;
			}
			val.z += nodeSpacing;
			val.y = min.y;
			val.x = min.x;
		}
	}

	public void ClearMap()
	{
		nodes.Clear();
	}

	private void OnDrawGizmosSelected()
	{
		for (int i = 0; i < nodes.Count; i++)
		{
			float num = 0f;
			if (nodes[i].wind > lowerThreshold + thresholdMargin)
			{
				num = 1f;
			}
			else
			{
				num = ((!(nodes[i].wind < lowerThreshold)) ? Util.RangeLerp(0f, 1f, lowerThreshold, lowerThreshold + thresholdMargin, nodes[i].wind) : 0f);
			}
			nodes[i].DrawGizmo_HeatMap(num);
		}
	}
}
