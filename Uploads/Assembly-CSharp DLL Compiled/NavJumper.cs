using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using pworld.Scripts.Extensions;

public class NavJumper : MonoBehaviour
{
	public int castsPerJump = 100;

	public float maxDistance = 3f;

	public float castRadius = 1f;

	public float castHeight = 100f;

	private int fails;

	private void Start()
	{
	}

	private void Jump()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		List<RaycastHit> list = new List<RaycastHit>();
		RaycastHit item = default;
		for (int i = 0; i < castsPerJump; i++)
		{
			if (Physics.Raycast(((Component)this).transform.position + ExtSwizzle.xny(ExtMath.RandInsideUnitCircle() * castRadius, castHeight), Vector3.down * castHeight, ref item))
			{
				list.Add(item);
			}
		}
		list = list.Where((RaycastHit hit) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return Vector3.Angle(hit.normal, Vector3.up) < 50f;
		}).ToList();
		list = list.Where((RaycastHit hit) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Vector3.Distance(hit.point, ((Component)this).transform.position) < maxDistance;
		}).ToList();
		list = list.Where((RaycastHit hit) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			return hit.point.z > ((Component)this).transform.position.z && hit.point.y > ((Component)this).transform.position.y;
		}).ToList();
		list = list.Where((RaycastHit hit) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			return hit.point.y > ((Component)this).transform.position.y;
		}).ToList();
		if (list.Count != 0)
		{
			RaycastHit val = list.OrderByDescending((RaycastHit hit) =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				return hit.point.z;
			}).First();
			Debug.DrawLine(((Component)this).transform.position + Vector3.up, val.point + Vector3.up, Color.green, 10f);
			((Component)this).transform.position = val.point;
		}
	}

	private void Update()
	{
	}
}
