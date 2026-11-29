using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

public class GrassChunk : GrassDataProvider
{
	public List<GrassPoint> GrassPoints;

	public bool isDirty = true;

	private void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.cyan;
		Gizmos.DrawWireCube(((Component)this).transform.position + Vector3.one * 50f, Vector3.one * GrassChunking.CHUNK_SIZE);
	}

	public override bool IsDirty()
	{
		return isDirty;
	}

	public override ComputeBuffer GetData()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		ComputeBuffer val = new ComputeBuffer(GrassPoints.Count, UnsafeUtility.SizeOf<GrassPoint>());
		val.SetData<GrassPoint>(GrassPoints);
		isDirty = false;
		return val;
	}

	public void SetData(List<GrassPoint> grassPoints)
	{
		GrassPoints = grassPoints;
		isDirty = true;
	}
}
