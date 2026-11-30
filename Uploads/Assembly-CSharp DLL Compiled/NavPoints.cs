using System.Collections.Generic;
using UnityEngine;

public class NavPoints : MonoBehaviour
{
	public static NavPoints instance;

	public bool drawGizmos;

	private List<NavPoint> points = new List<NavPoint>();

	private void Awake()
	{
		instance = this;
		points = new List<NavPoint>();
		points.AddRange(((Component)this).GetComponentsInChildren<NavPoint>());
	}

	private void OnDrawGizmos()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (!drawGizmos)
		{
			return;
		}
		Gizmos.color = Color.blue;
		foreach (NavPoint point in points)
		{
			foreach (NavPoint connection in point.connections)
			{
				Gizmos.DrawLine(((Component)point).transform.position, ((Component)connection).transform.position);
			}
		}
	}

	public void ConnectPoints()
	{
		points = new List<NavPoint>();
		points.AddRange(((Component)this).GetComponentsInChildren<NavPoint>());
		foreach (NavPoint point in points)
		{
			CheckPoint(point);
		}
		foreach (NavPoint point2 in points)
		{
			point2.MirrorConnections();
		}
	}

	private void CheckPoint(NavPoint point)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		point.connections = new List<NavPoint>();
		float num = float.PositiveInfinity;
		List<NavPoint> list = new List<NavPoint>();
		foreach (NavPoint point2 in points)
		{
			if ((Object)(object)point2 == (Object)(object)point)
			{
				continue;
			}
			RaycastHit val = HelperFunctions.LineCheck(((Component)point).transform.position + Vector3.up, ((Component)point2).transform.position + Vector3.up, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
			if (!Object.op_Implicit((Object)(object)val.transform))
			{
				list.Add(point2);
				float num2 = Vector3.Distance(((Component)point).transform.position, ((Component)point2).transform.position);
				if (num2 < num)
				{
					num = num2;
				}
			}
		}
		float num3 = num * 1.5f;
		foreach (NavPoint item in list)
		{
			if (Vector3.Distance(((Component)point).transform.position, ((Component)item).transform.position) < num3)
			{
				point.connections.Add(item);
			}
		}
	}

	internal NavPoint GetNavPoint(Vector3 destination, Vector3 currentPos)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		NavPoint result = null;
		float num = float.PositiveInfinity;
		foreach (NavPoint point in points)
		{
			float num2 = Vector3.Distance(currentPos, ((Component)point).transform.position);
			if (!(num2 > num) && !(Vector3.Angle(destination - currentPos, ((Component)point).transform.position - currentPos) > 90f))
			{
				num = num2;
				result = point;
			}
		}
		return result;
	}
}
