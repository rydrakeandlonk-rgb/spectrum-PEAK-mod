using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class RopeClimbingAPI : MonoBehaviour
{
	private Rope rope;

	private void Awake()
	{
		rope = ((Component)this).GetComponent<Rope>();
	}

	public float GetMove()
	{
		return -1f * (1f / rope.GetTotalLength());
	}

	public float GetPercentFromSegmentIndex(int segmentIndex)
	{
		if (rope.SegmentCount <= 1)
		{
			return 0f;
		}
		return (float)segmentIndex / ((float)rope.SegmentCount - 1f);
	}

	public float GetAngleAtPercent(float percent)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Transform segmentFromPercent = GetSegmentFromPercent(percent);
		Debug.DrawLine(((Component)segmentFromPercent).transform.position, ((Component)segmentFromPercent).transform.position + segmentFromPercent.up, Color.red);
		return ((Component)segmentFromPercent).GetComponent<RopeSegment>().GetAngle();
	}

	public Matrix4x4 GetSegmentMatrixFromPercent(float percent)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		int index = Mathf.RoundToInt(Mathf.Lerp(0f, (float)(rope.SegmentCount - 1), percent));
		Transform val = rope.GetRopeSegments()[index];
		return Matrix4x4.TRS(val.position, val.rotation, Vector3.one);
	}

	public Vector3 GetUp(float ropePercent)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Transform segmentFromPercent = GetSegmentFromPercent(ropePercent);
		Vector3 val = segmentFromPercent.up;
		if (Vector3.Angle(Vector3.up, segmentFromPercent.up) > 90f)
		{
			val *= -1f;
		}
		return val;
	}

	public float UpMult(float percent)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return (!(Vector3.Angle(Vector3.up, GetSegmentFromPercent(percent).up) < 90f)) ? 1 : (-1);
	}

	public Vector3 GetPosition(float percent)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		percent = Mathf.Clamp01(percent);
		float num = percent * (float)(rope.SegmentCount - 1);
		int num2 = Mathf.FloorToInt(num);
		int num3 = num2;
		if (num2 == 0)
		{
			num2 = 1;
		}
		if (percent < 1f)
		{
			num3 = num2 + 1;
		}
		float num4 = num - (float)num2;
		List<Transform> ropeSegments = rope.GetRopeSegments();
		num2 = math.clamp(num2, 0, ropeSegments.Count - 1);
		num3 = math.clamp(num3, num2, ropeSegments.Count - 1);
		return Vector3.Lerp(ropeSegments[num2].position, ropeSegments[num3].position, num4);
	}

	public Transform GetSegmentFromPercent(float percent)
	{
		percent = Mathf.Clamp01(percent);
		float num = percent * (float)(rope.SegmentCount - 1);
		int num2 = Mathf.FloorToInt(num);
		int num3 = num2;
		if (num2 == 0)
		{
			num2 = 1;
		}
		if (percent < 1f)
		{
			num3 = num2 + 1;
		}
		float num4 = num - (float)num2;
		List<Transform> ropeSegments = rope.GetRopeSegments();
		num2 = math.clamp(num2, 0, ropeSegments.Count - 1);
		num3 = math.clamp(num3, num2, ropeSegments.Count - 1);
		return ropeSegments[(num4 > 0.5f) ? num3 : num2];
	}
}
