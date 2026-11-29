using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;
using pworld.Scripts.Extensions;

namespace Knot;

[ExecuteInEditMode]
public class KnotTemplate : MonoBehaviour, ISerializationCallbackReceiver
{
	public float widthMul = 0.1f;

	public float minWidth = 0.001f;

	public LineRenderer lr;

	public SplineContainer splineContainer;

	public Transform colliderRoot;

	private Mesh lineMesh;

	private float counter;

	[NonSerialized]
	private bool registered;

	public bool editorRefresh;

	private float timeToRefresh;

	private void Awake()
	{
		if (Application.isPlaying)
		{
			SplineToLineRenderer();
			LineRendererToMeshColliders();
		}
	}

	private void Update()
	{
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
		Register();
	}

	public void SplineToLineRenderer()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Expected Obj, but got Unknown
		if (!((Object)(object)splineContainer == (Object)null))
		{
			List<Vector3> list = new List<Vector3>();
			float num = 1f / (float)lr.positionCount;
			List<Keyframe> list2 = new List<Keyframe>();
			((Component)lr).transform.localPosition = Vector3.zero;
			((Component)lr).transform.localRotation = Quaternion.identity;
			for (int i = 0; i < lr.positionCount; i++)
			{
				float num2 = num * (float)i;
				float3 val = SplineUtility.EvaluatePosition<Spline>(splineContainer.Spline, num2);
				float num3 = val.z + ((Component)splineContainer).transform.localPosition.z;
				num3 *= num3;
				Vector3 val2 = ((Component)splineContainer).transform.TransformVector(Vector3.one);
				float magnitude = val2.magnitude;
				num3 *= magnitude;
				val = float3.op_Implicit(((Component)splineContainer).transform.TransformPoint(ExtDataTypes.PToV3(val)));
				val = float3.op_Implicit(((Component)lr).transform.InverseTransformPoint(float3.op_Implicit(val)));
				list.Add(ExtSwizzle.xyn(ExtDataTypes.PToV3(val), (0f - num2) * 0.1f));
				list2.Add(new Keyframe(num2, Mathf.Max(minWidth, num3 * widthMul)));
			}
			lr.widthCurve = new AnimationCurve
			{
				keys = list2.ToArray()
			};
			lr.SetPositions(list.ToArray());
		}
	}

	private void LineRendererToMeshColliders()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected Obj, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		Debug.Log((object)"LineRendererToMeshColliders");
		lineMesh = new Mesh();
		lr.BakeMesh(lineMesh, Camera.main, true);
		ExtTransform.KillAllChildren(colliderRoot, true, false, false);
		for (int i = 0; i < Mathf.FloorToInt((float)lineMesh.triangles.Length / 3f) / 2 && i <= lineMesh.triangles.Length; i++)
		{
			GameObject val = new GameObject($"{i}");
			List<int> list = new List<int>();
			List<Vector3> list2 = new List<Vector3>();
			val.transform.parent = colliderRoot;
			val.transform.localPosition = ExtDataTypes.ToVec(0);
			for (int j = 0; j < 2; j++)
			{
				int num = i * 2 + j;
				for (int k = 0; k < 3; k++)
				{
					Vector3 item = lineMesh.vertices[lineMesh.triangles[num * 3 + k]];
					list2.Add(item);
					list.Add(list2.Count - 1);
				}
			}
			Mesh val2 = new Mesh();
			val2.vertices = list2.ToArray();
			val2.triangles = list.ToArray();
			PExt.RecalculateAll(val2);
			val.AddComponent<MeshCollider>().sharedMesh = val2;
		}
	}

	private void Register()
	{
		if (!registered)
		{
			registered = true;
		}
	}
}
