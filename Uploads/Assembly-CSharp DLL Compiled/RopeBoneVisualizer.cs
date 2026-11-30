using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Peak.Math;
using Photon.Pun;
using Unity.Mathematics;
using UnityEngine;
using Zorro.Core;
using pworld.Scripts.Extensions;

public class RopeBoneVisualizer : MonoBehaviour
{
	private static readonly int RopeCutoff = Shader.PropertyToID("_RopeCutoff");

	public Material ghostMaterial;

	public Material ropeMaterial;

	public GameObject boneRoot;

	public List<Transform> bones;

	public float segmentMod = 1f;

	public bool withRotOfStartPos;

	private readonly List<RopeSyncData.SegmentData> localSegmentData = new List<RopeSyncData.SegmentData>();

	private readonly List<RopeSyncData.SegmentData> remoteRenderingPoints = new List<RopeSyncData.SegmentData>();

	private readonly List<RopeSyncData.SegmentData> fullPositionData = new List<RopeSyncData.SegmentData>();

	private SkinnedMeshRenderer meshRenderer;

	private Rope rope;

	private float sinceLastPackage;

	[NonSerialized]
	private List<RopeSyncData.SegmentData> targetPoints = new List<RopeSyncData.SegmentData>();

	private PhotonView view;

	public Transform StartTransform { get; set; }

	public Optionable<bool> ManuallyUpdateNextFrame
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	private void Awake()
	{
		view = ((Component)this).GetComponentInParent<PhotonView>();
		rope = ((Component)this).GetComponent<Rope>();
		bones = PExt.PGetComponentsInChildrenButNotMe<Transform>(boneRoot, false).ToList();
		bones.Reverse();
		meshRenderer = ((Component)this).GetComponentInChildren<SkinnedMeshRenderer>();
		CheckVisible();
		ghostMaterial = Object.Instantiate<Material>(ghostMaterial);
		ropeMaterial = Object.Instantiate<Material>(ropeMaterial);
	}

	private void OnDestroy()
	{
		Object.Destroy((Object)(object)ropeMaterial);
		Object.Destroy((Object)(object)ghostMaterial);
	}

	private void LateUpdate()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		CheckVisible();
		if (targetPoints.Count != remoteRenderingPoints.Count)
		{
			return;
		}
		float num = 1f / (float)PhotonNetwork.SerializationRate;
		sinceLastPackage += Time.deltaTime;
		if (ManuallyUpdateNextFrame.IsSome)
		{
			if (!ManuallyUpdateNextFrame.Value)
			{
				return;
			}
			ManuallyUpdateNextFrame = Optionable<bool>.Some(false);
		}
		float num2 = sinceLastPackage / num;
		for (int i = 0; i < remoteRenderingPoints.Count; i++)
		{
			Vector3 val = Vector3.Lerp(float3.op_Implicit(remoteRenderingPoints[i].position), float3.op_Implicit(targetPoints[i].position), num2 * 0.5f);
			Quaternion rotation = Quaternion.Lerp(remoteRenderingPoints[i].rotation, targetPoints[i].rotation, num2 * 0.5f);
			remoteRenderingPoints[i] = new RopeSyncData.SegmentData
			{
				position = float3.op_Implicit(val),
				rotation = rotation
			};
		}
		if (view.IsMine)
		{
			RefreshLocalSegmentData();
		}
		List<RopeSyncData.SegmentData> list = (view.IsMine ? localSegmentData : remoteRenderingPoints);
		fullPositionData.Clear();
		if ((Object)(object)StartTransform != (Object)null && rope.attachmenState == Rope.ATTACHMENT.inSpool)
		{
			fullPositionData.Add(new RopeSyncData.SegmentData
			{
				position = float3.op_Implicit(StartTransform.position),
				rotation = StartTransform.rotation
			});
		}
		if (list.Count > 0)
		{
			fullPositionData.Add(list[0]);
		}
		for (int num3 = list.Count - 1; num3 >= 1; num3--)
		{
			fullPositionData.Add(list[num3]);
		}
		fullPositionData.Reverse();
		((Renderer)meshRenderer).sharedMaterial.SetFloat(RopeCutoff, (Mathf.Floor((float)fullPositionData.Count) - segmentMod) * (1f / (float)(bones.Count - 1)));
		if (fullPositionData.Count != 0)
		{
			if (rope.attachmenState == Rope.ATTACHMENT.inSpool)
			{
				RenderInSpool();
			}
			else
			{
				RenderInNotSpool();
			}
			RenderInSpool();
		}
	}

	private void RenderInNotSpool()
	{
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		for (int i = 0; i < bones.Count; i++)
		{
			Transform val = bones[i];
			if (i > fullPositionData.Count - 1 && i > 0)
			{
				if (num == 0 && (Object)(object)StartTransform != (Object)null)
				{
					val.position = StartTransform.position;
					Vector3 val2 = val.position - bones[i - 1].position;
					if (!val2.NearZero())
					{
						val.rotation = ExtQuaternion.LookRotationPrioUp(Vector3.up, -val2);
					}
					num++;
				}
				else
				{
					val.position = bones[i - 1].position;
					val.rotation = bones[i - 1].rotation;
					num++;
					val.localScale = Vector3.zero;
				}
			}
			else
			{
				val.rotation = ExtQuaternion.LookRotationPrioUp(Vector3.up + Vector3.forward * 0.05f, -ExtQuaternion.GetUp(fullPositionData[i].rotation));
				val.localScale = Vector3.one;
				val.position = ExtDataTypes.PToV3(fullPositionData[i].position);
			}
		}
	}

	private void RenderInSpool()
	{
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		for (int i = 0; i < bones.Count; i++)
		{
			Transform val = bones[i];
			if (i > fullPositionData.Count - 3 && i > 0)
			{
				if (num == 0 && (Object)(object)StartTransform != (Object)null)
				{
					val.position = StartTransform.position;
					if (withRotOfStartPos)
					{
						val.rotation = StartTransform.rotation;
					}
					else
					{
						Vector3 val2 = val.position - bones[i - 1].position;
						val.rotation = ExtQuaternion.LookRotationPrioUp(Vector3.up, -val2);
					}
					num++;
				}
				else
				{
					val.position = bones[i - 1].position;
					val.rotation = bones[i - 1].rotation;
					num++;
					val.localScale = Vector3.zero;
				}
			}
			else
			{
				val.rotation = ExtQuaternion.LookRotationPrioUp(Vector3.up + Vector3.forward * 0.05f, -ExtQuaternion.GetUp(fullPositionData[i].rotation));
				val.localScale = Vector3.one;
				val.position = ExtDataTypes.PToV3(fullPositionData[i].position);
			}
		}
	}

	public void OnDrawGizmosSelected()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		foreach (Transform bone in bones)
		{
			DrawArrow.ForGizmo(bone.position, bone.up, Color.green, 0.25f);
			DrawArrow.ForGizmo(bone.position, bone.forward, Color.blue, 0.25f);
			DrawArrow.ForGizmo(bone.position, bone.right, Color.red, 0.25f);
		}
	}

	private void RefreshLocalSegmentData()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		List<Transform> ropeSegments = rope.GetRopeSegments();
		localSegmentData.Clear();
		foreach (Transform item in ropeSegments)
		{
			localSegmentData.Add(new RopeSyncData.SegmentData
			{
				position = float3.op_Implicit(item.position),
				rotation = item.rotation
			});
		}
	}

	private void CheckVisible()
	{
		((Renderer)meshRenderer).sharedMaterial = ((rope.attachmenState == Rope.ATTACHMENT.inSpool) ? ghostMaterial : ropeMaterial);
	}

	public void SetData(RopeSyncData data)
	{
		if (rope.creatorLeft)
		{
			return;
		}
		sinceLastPackage = 0f;
		targetPoints.Clear();
		RopeSyncData.SegmentData[] segments = data.segments;
		foreach (RopeSyncData.SegmentData item in segments)
		{
			targetPoints.Add(item);
		}
		int num = data.segments.Length;
		int count = remoteRenderingPoints.Count;
		if (num < count)
		{
			int num2 = count - num;
			for (int j = 0; j < num2; j++)
			{
				ExtCollections.RemoveLast<RopeSyncData.SegmentData>(remoteRenderingPoints);
			}
		}
		else if (num > count)
		{
			int num3 = num - count;
			for (int k = 0; k < num3; k++)
			{
				int num4 = count + k;
				remoteRenderingPoints.Add(data.segments[num4]);
			}
		}
	}
}
