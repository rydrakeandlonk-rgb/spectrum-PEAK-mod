using System.Collections.Generic;
using System.Linq;
using Photon.Pun;
using Unity.Mathematics;
using UnityEngine;
using pworld.Scripts.Extensions;

public class RopeRendering : MonoBehaviour
{
	public Transform startPos;

	public LineRenderer lineRenderer;

	private Rope rope;

	private PhotonView view;

	private List<float3> remoteRenderingPoints = new List<float3>();

	private List<float3> targetPoints = new List<float3>();

	private float sinceLastPackage;

	public bool hide = true;

	private void Awake()
	{
		view = ((Component)this).GetComponentInParent<PhotonView>();
		rope = ((Component)this).GetComponent<Rope>();
		lineRenderer = ((Component)this).GetComponentInChildren<LineRenderer>();
	}

	private void LateUpdate()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		if (!hide && targetPoints.Count == remoteRenderingPoints.Count)
		{
			float num = 1f / (float)PhotonNetwork.SerializationRate;
			sinceLastPackage += Time.deltaTime;
			float num2 = sinceLastPackage / num;
			for (int i = 0; i < remoteRenderingPoints.Count; i++)
			{
				Vector3 val = Vector3.Lerp(float3.op_Implicit(remoteRenderingPoints[i]), float3.op_Implicit(targetPoints[i]), num2 * 0.5f);
				remoteRenderingPoints[i] = float3.op_Implicit(val);
			}
			List<float3> list = (view.IsMine ? rope.GetRopeSegments().Select((Transform transform1) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				return float3.op_Implicit(transform1.position);
			}).ToList() : remoteRenderingPoints);
			List<Vector3> list2 = new List<Vector3>();
			if ((Object)(object)startPos != (Object)null && rope.attachmenState == Rope.ATTACHMENT.inSpool)
			{
				list2.Add(startPos.position);
			}
			if (list.Count > 0)
			{
				list2.Add(float3.op_Implicit(list[0]));
			}
			for (int num3 = list.Count - 1; num3 >= 1; num3--)
			{
				list2.Add(float3.op_Implicit(list[num3]));
			}
			lineRenderer.positionCount = list2.Count;
			lineRenderer.SetPositions(list2.ToArray());
			if (rope.IsActive() && list2.Count > 1)
			{
				((Renderer)lineRenderer).enabled = true;
			}
			else
			{
				((Renderer)lineRenderer).enabled = false;
			}
		}
	}

	public void SetData(RopeSyncData data)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		sinceLastPackage = 0f;
		targetPoints = data.segments.Select((RopeSyncData.SegmentData segmentData) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return segmentData.position;
		}).ToList();
		int num = data.segments.Length;
		int count = remoteRenderingPoints.Count;
		if (num < count)
		{
			int num2 = count - num;
			for (int num3 = 0; num3 < num2; num3++)
			{
				ExtCollections.RemoveLast<float3>(remoteRenderingPoints);
			}
		}
		else if (num > count)
		{
			int num4 = num - count;
			for (int num5 = 0; num5 < num4; num5++)
			{
				int num6 = count + num5;
				remoteRenderingPoints.Add(data.segments[num6].position);
			}
		}
	}
}
