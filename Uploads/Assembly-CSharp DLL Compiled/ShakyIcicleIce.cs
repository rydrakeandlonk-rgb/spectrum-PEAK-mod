using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Photon.Pun;
using UnityEngine;
using pworld.Scripts;
using pworld.Scripts.Extensions;

public class ShakyIcicleIce : MonoBehaviour
{
	public float fallTime = 5f;

	public float amount = 1f;

	public float shakeScale = 15f;

	public Transform mesh;

	public float shakeAmount = 10f;

	public bool drawGizmos;

	public float pushOutForce = 10f;

	private bool isFalling;

	private bool isInTheClear;

	private bool isShaking;

	private MeshCollider meshCollider;

	private Transform model;

	private bool once;

	private Vector3 positionOnChange;

	private Rigidbody rig;

	private Quaternion rotationOnChange;

	private Vector3 scaleOnChange;

	private float tickTime;

	private Vector3 velocity = Vector3.zero;

	private PhotonView view;

	public Vector3 innerCheck;

	private HashSet<Collider> ignoreColliders = new HashSet<Collider>();

	public Transform fractureRoot;

	private bool isFractured;

	private void Awake()
	{
		meshCollider = ((Component)this).GetComponent<MeshCollider>();
		rig = ((Component)this).GetComponent<Rigidbody>();
		view = ((Component)this).GetComponent<PhotonView>();
		((Component)fractureRoot).gameObject.SetActive(false);
		rig.useGravity = false;
		rig.isKinematic = true;
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void SetIgnoreColliders()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		ignoreColliders = new HashSet<Collider>();
		Bounds bounds = ((Collider)meshCollider).bounds;
		Vector3 center = bounds.center;
		bounds = ((Collider)meshCollider).bounds;
		HashSet<Collider> hashSet = (from c in Physics.OverlapBox(center, bounds.extents, ((Component)this).transform.rotation)
			where (Object)(object)c != (Object)(object)meshCollider
			select c).ToHashSet();
		Vector3 val = ((Component)this).transform.TransformVector(innerCheck);
		Vector3 val2 = ((Component)this).transform.position + -((Component)this).transform.up * val.y;
		Vector3 val3 = default;
		float num = default;
		foreach (Collider item in hashSet)
		{
			if (Physics.ComputePenetration((Collider)(object)meshCollider, ((Component)meshCollider).transform.position, ((Component)meshCollider).transform.rotation, item, ((Component)item).transform.position, ((Component)item).transform.rotation, ref val3, ref num))
			{
				ignoreColliders.Add(item);
			}
			else if ((from c in Physics.OverlapBox(val2, val, ((Component)this).transform.rotation)
				where (Object)(object)c != (Object)(object)meshCollider
				select c).ToList().Count > 0)
			{
				ignoreColliders.Add(item);
			}
		}
	}

	private bool CheckInTheClear()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		Bounds bounds = ((Collider)meshCollider).bounds;
		Vector3 center = bounds.center;
		bounds = ((Collider)meshCollider).bounds;
		HashSet<Collider> hashSet = (from c in Physics.OverlapBox(center, bounds.extents, ((Component)this).transform.rotation)
			where (Object)(object)c != (Object)(object)meshCollider
			select c).ToHashSet();
		if (hashSet.Count == 0 || !hashSet.Any((Collider c) => ignoreColliders.Contains(c)))
		{
			scaleOnChange = ((Component)meshCollider).transform.lossyScale;
			positionOnChange = ((Component)meshCollider).transform.position;
			rotationOnChange = ((Component)meshCollider).transform.rotation;
			return true;
		}
		return false;
	}

	private void FixedUpdate()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (!isFalling || isFractured)
		{
			return;
		}
		if (!once)
		{
			once = true;
		}
		if (!isInTheClear)
		{
			isInTheClear = CheckInTheClear();
			if (isInTheClear)
			{
				ignoreColliders.Clear();
				rig.excludeLayers = LayerMask.op_Implicit(0);
			}
		}
		if (CheckBoundingBox(out var _, out var _, out var _))
		{
			isFractured = true;
			((Component)mesh).gameObject.SetActive(false);
			Object.Destroy((Object)(object)meshCollider);
			Object.Destroy((Object)(object)((Component)this).GetComponent<MeshRenderer>());
			((Component)fractureRoot).gameObject.SetActive(true);
			Object.Destroy((Object)(object)rig);
		}
	}

	private void OnCollisionEnter(Collision other)
	{
		if (!isShaking && !isFalling)
		{
			Character componentInParent = other.gameObject.GetComponentInParent<Character>();
			if (Object.op_Implicit((Object)(object)componentInParent) && componentInParent.IsLocal)
			{
				view.RPC("ShakeRock", (RpcTarget)0, Array.Empty<object>());
			}
		}
	}

	private void OnCollisionStay(Collision other)
	{
		if (!isShaking)
		{
			return;
		}
		Character componentInParent = other.gameObject.GetComponentInParent<Character>();
		if (Object.op_Implicit((Object)(object)componentInParent) && componentInParent.IsLocal)
		{
			tickTime += Time.deltaTime;
			if ((double)tickTime > 0.1)
			{
				tickTime = 0f;
				GamefeelHandler.instance.AddPerlinShake(shakeAmount);
			}
		}
	}

	private bool CheckInnerBox(out Vector3 halfExtends, out Vector3 innerCheckPosition)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		halfExtends = ((Component)this).transform.TransformVector(innerCheck);
		innerCheckPosition = ((Component)this).transform.position + -((Component)this).transform.up * halfExtends.y;
		return (from c in (from c in Physics.OverlapBox(innerCheckPosition, halfExtends, ((Component)this).transform.rotation)
				where (Object)(object)c != (Object)(object)meshCollider
				select c).ToList()
			where !ignoreColliders.Contains(c)
			select c).ToList().Count > 0;
	}

	public bool CheckBoundingBox(out Vector3 halfExtends, out Vector3 position, out List<Collider> colliders)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		Bounds bounds = ((Collider)meshCollider).bounds;
		halfExtends = bounds.extents;
		bounds = ((Collider)meshCollider).bounds;
		position = bounds.center;
		colliders = (from c in Physics.OverlapBox(position, halfExtends, ((Component)this).transform.rotation)
			where (Object)(object)c != (Object)(object)meshCollider
			select c).ToList();
		colliders = colliders.Where((Collider c) => !ignoreColliders.Contains(c)).ToList();
		return colliders.Count > 0;
	}

	public bool ConvexMeshCollision(List<Collider> colliders)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = default;
		float num = default;
		foreach (Collider collider in colliders)
		{
			if (Physics.ComputePenetration((Collider)(object)meshCollider, ((Component)meshCollider).transform.position, ((Component)meshCollider).transform.rotation, collider, ((Component)collider).transform.position, ((Component)collider).transform.rotation, ref val, ref num))
			{
				return true;
			}
		}
		return false;
	}

	private void OnDrawGizmosSelected()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		if (!drawGizmos || isFractured)
		{
			return;
		}
		meshCollider = ((Component)this).GetComponent<MeshCollider>();
		if (isInTheClear)
		{
			Gizmos.DrawWireMesh(meshCollider.sharedMesh, positionOnChange, rotationOnChange, scaleOnChange);
		}
		foreach (Collider ignoreCollider in ignoreColliders)
		{
			Vector3 position = ((Component)this).transform.position;
			Bounds bounds = ignoreCollider.bounds;
			Debug.DrawLine(position, bounds.center);
		}
		CheckInTheClear();
		Gizmos.color = (CheckInnerBox(out var halfExtends, out var innerCheckPosition) ? Color.red : Color.green);
		Gizmos.DrawCube(innerCheckPosition, halfExtends * 2f);
		Gizmos.color = (CheckBoundingBox(out var halfExtends2, out var position2, out var colliders) ? Color.red : Color.green);
		Gizmos.DrawWireCube(position2, halfExtends2 * 2f);
		Gizmos.color = (ConvexMeshCollision(colliders) ? Color.red : Color.green);
		Gizmos.DrawWireMesh(meshCollider.sharedMesh, ((Component)meshCollider).transform.position, ((Component)meshCollider).transform.rotation, ((Component)meshCollider).transform.lossyScale);
	}

	[PunRPC]
	private void ShakeRock()
	{
		isShaking = true;
		((MonoBehaviour)this).StartCoroutine(RockShake());
		IEnumerator RockShake()
		{
			float duration = 0f;
			while (duration < fallTime)
			{
				Vector3 val = Vector2.op_Implicit(Vector2.zero);
				val.x += Perlin.Noise(Time.time * shakeScale, 0f, 0f) - 0.5f;
				val.y += Perlin.Noise(0f, Time.time * shakeScale, 0f) - 0.5f;
				val.z += Perlin.Noise(0f, 0f, Time.time * shakeScale) - 0.5f;
				val *= amount * Time.deltaTime;
				duration += Time.deltaTime;
				mesh.localPosition = val;
				yield return null;
			}
			isShaking = false;
			mesh.localPosition = ExtDataTypes.ToVec(0);
			isFalling = true;
			rig.useGravity = true;
			rig.isKinematic = false;
		}
	}

	private void Go()
	{
		isFalling = true;
		rig.useGravity = true;
		rig.isKinematic = false;
	}

	public ShakyIcicleIce()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
	}
}
