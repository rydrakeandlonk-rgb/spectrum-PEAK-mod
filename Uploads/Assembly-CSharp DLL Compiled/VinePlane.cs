using System.Collections.Generic;
using UnityEngine;

public class VinePlane : MonoBehaviour
{
	public enum VineType
	{
		Normal,
		Poison,
		Thorns
	}

	public SkinnedMeshRenderer skinnedMeshRenderer;

	public SkinnedMeshRenderer skinnedMeshRendererLeaves;

	public MeshCollider meshCollider;

	private Mesh bakedMesh;

	public Transform bonesParent;

	public float raycastStartLength = 1f;

	public float raycastEndLength = 5f;

	public LayerMask mask;

	public float distanceToCorner = 5f;

	public Transform centerBone;

	public Material vineMatNormal;

	public Material vineMatPoison;

	public Material vineMatThorns;

	public Material editingMaterial;

	public VineType vineType;

	public float lift = 0.1f;

	public float planeLiftAmount = 0.5f;

	public float planeLiftPow = 5f;

	public bool liveEdit;

	public List<Vector3> defaultPositions = new List<Vector3>();

	public List<Quaternion> defaultRotations = new List<Quaternion>();

	private void Start()
	{
		UpdateCollider();
	}

	private void OnValidate()
	{
		if (!Application.isPlaying && liveEdit)
		{
			Blast();
		}
	}

	public void Blast()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		((Collider)meshCollider).enabled = false;
		RestoreDefaults();
		RaycastHit val3 = default;
		for (int i = 0; i < bonesParent.childCount; i++)
		{
			Transform child = bonesParent.GetChild(i);
			Vector3 val = ((Component)child).transform.position + ((Component)child).transform.up * raycastStartLength;
			Vector3 val2 = ((Component)child).transform.position - ((Component)child).transform.up * (raycastStartLength + raycastEndLength);
			if (Physics.Linecast(val, val2, ref val3, mask.value, (QueryTriggerInteraction)1))
			{
				if (((Component)child).gameObject.activeSelf)
				{
					((Component)child).transform.position = val3.point + ((Component)this).transform.up * lift * GetDistanceFromCorner(i);
				}
				else
				{
					((Component)child).transform.position = val3.point;
				}
				Plane val4 = new Plane(((Component)this).transform.up, ((Component)this).transform.position);
				if (((Component)child).gameObject.activeSelf)
				{
					float num = Mathf.Pow(Mathf.Clamp01(Mathf.Abs(val4.GetDistanceToPoint(((Component)child).transform.position) / raycastEndLength)), planeLiftPow);
					Transform transform = ((Component)child).transform;
					transform.position += ((Component)this).transform.up * num * planeLiftAmount;
				}
			}
		}
		if (!liveEdit)
		{
			Bake();
		}
		else
		{
			((Renderer)skinnedMeshRenderer).material = editingMaterial;
		}
	}

	public void Bake()
	{
		((Collider)meshCollider).enabled = true;
		liveEdit = false;
		UpdateCollider();
		if (vineType == VineType.Normal)
		{
			((Renderer)skinnedMeshRenderer).material = vineMatNormal;
		}
		else if (vineType == VineType.Thorns)
		{
			((Renderer)skinnedMeshRenderer).material = vineMatThorns;
		}
		else if (vineType == VineType.Poison)
		{
			((Renderer)skinnedMeshRenderer).material = vineMatPoison;
		}
		((Renderer)skinnedMeshRendererLeaves).material = ((Renderer)skinnedMeshRenderer).material;
	}

	private float GetDistanceFromCorner(int index)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		return Mathf.InverseLerp(distanceToCorner, 0f, Vector3.Distance(bonesParent.GetChild(index).position, centerBone.position));
	}

	private void RestoreDefaultsButton()
	{
		RestoreDefaults();
		Bake();
	}

	private void RestoreDefaults()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < bonesParent.childCount; i++)
		{
			bonesParent.GetChild(i).localPosition = defaultPositions[i];
			bonesParent.GetChild(i).localRotation = defaultRotations[i];
		}
		for (int j = 0; j < bonesParent.childCount; j++)
		{
			if (Mathf.Abs(bonesParent.GetChild(j).localPosition.y) > 3.9f)
			{
				((Component)bonesParent.GetChild(j)).gameObject.SetActive(false);
			}
			else
			{
				((Component)bonesParent.GetChild(j)).gameObject.SetActive(true);
			}
		}
	}

	private void SetDefaultsBECAREFUL()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		defaultPositions.Clear();
		defaultRotations.Clear();
		for (int i = 0; i < bonesParent.childCount; i++)
		{
			defaultPositions.Add(bonesParent.GetChild(i).localPosition);
			defaultRotations.Add(bonesParent.GetChild(i).localRotation);
		}
		Bake();
	}

	private void UpdateCollider()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		((Renderer)skinnedMeshRenderer).ResetBounds();
		bakedMesh = new Mesh();
		skinnedMeshRenderer.BakeMesh(bakedMesh, true);
		meshCollider.sharedMesh = null;
		meshCollider.sharedMesh = bakedMesh;
	}

	private void OnDrawGizmos()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		Plane val = new Plane(((Component)this).transform.up, ((Component)this).transform.position);
		for (int i = 0; i < bonesParent.childCount; i++)
		{
			if (((Component)bonesParent.GetChild(i)).gameObject.activeSelf)
			{
				float num = Mathf.Abs(val.GetDistanceToPoint(((Component)bonesParent.GetChild(i)).transform.position));
				Gizmos.color = new Color(num, num, num);
				Gizmos.DrawSphere(((Component)bonesParent.GetChild(i)).transform.position, 0.1f);
			}
		}
	}
}
