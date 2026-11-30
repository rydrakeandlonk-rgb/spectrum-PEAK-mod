using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Photon.Pun;
using UnityEngine;
using pworld.Scripts;
using pworld.Scripts.Extensions;

public class ShakyRock : MonoBehaviour
{
	public float fallTime = 5f;

	public float amount = 1f;

	public float shakeScale = 15f;

	public Transform mesh;

	public float shakeAmount = 10f;

	public bool drawGizmos;

	public float pushOutForce = 10f;

	private bool isFalling;

	private bool isFinished;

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

	private void Awake()
	{
		meshCollider = ((Component)this).GetComponent<MeshCollider>();
		rig = ((Component)this).GetComponent<Rigidbody>();
		view = ((Component)this).GetComponent<PhotonView>();
		rig.useGravity = false;
		rig.isKinematic = true;
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void FixedUpdate()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		if (isFinished || !isFalling)
		{
			return;
		}
		if (!once)
		{
			rig.AddForce(Vector3.back * pushOutForce, (ForceMode)2);
			once = true;
		}
		Bounds bounds = ((Collider)meshCollider).bounds;
		Vector3 center = bounds.center;
		bounds = ((Collider)meshCollider).bounds;
		Vector3 extents = bounds.extents;
		if ((from c in Physics.OverlapSphere(center, extents.magnitude / 2f)
			where (Object)(object)c != (Object)(object)meshCollider
			select c).ToList().Count > 0)
		{
			return;
		}
		bounds = ((Collider)meshCollider).bounds;
		Vector3 center2 = bounds.center;
		bounds = ((Collider)meshCollider).bounds;
		Vector3 val = default;
		float num = default;
		foreach (Collider item in (from c in Physics.OverlapBox(center2, bounds.extents, ((Component)this).transform.rotation)
			where (Object)(object)c != (Object)(object)meshCollider
			select c).ToList())
		{
			if (Physics.ComputePenetration((Collider)(object)meshCollider, ((Component)meshCollider).transform.position, ((Component)meshCollider).transform.rotation, item, ((Component)item).transform.position, ((Component)item).transform.rotation, ref val, ref num))
			{
				return;
			}
		}
		scaleOnChange = ((Component)meshCollider).transform.lossyScale;
		positionOnChange = ((Component)meshCollider).transform.position;
		rotationOnChange = ((Component)meshCollider).transform.rotation;
		isFinished = true;
		rig.excludeLayers = LayerMask.op_Implicit(0);
	}

	private void OnCollisionEnter(Collision other)
	{
		if (!isShaking && !isFalling && !isFinished)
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

	private void OnDrawGizmosSelected()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		if (!drawGizmos)
		{
			return;
		}
		if (isFinished)
		{
			Gizmos.DrawWireMesh(meshCollider.sharedMesh, positionOnChange, rotationOnChange, scaleOnChange);
		}
		meshCollider = ((Component)this).GetComponent<MeshCollider>();
		Bounds bounds = ((Collider)meshCollider).bounds;
		Vector3 center = bounds.center;
		bounds = ((Collider)meshCollider).bounds;
		Vector3 extents = bounds.extents;
		List<Collider> list = (from c in Physics.OverlapSphere(center, extents.magnitude / 2f)
			where (Object)(object)c != (Object)(object)meshCollider
			select c).ToList();
		Gizmos.color = ((list.Count > 0) ? Color.red : Color.green);
		bounds = ((Collider)meshCollider).bounds;
		Vector3 center2 = bounds.center;
		bounds = ((Collider)meshCollider).bounds;
		extents = bounds.extents;
		Gizmos.DrawWireSphere(center2, extents.magnitude / 2f);
		if (list.Count > 0)
		{
			return;
		}
		bounds = ((Collider)meshCollider).bounds;
		Vector3 center3 = bounds.center;
		bounds = ((Collider)meshCollider).bounds;
		List<Collider> list2 = (from c in Physics.OverlapBox(center3, bounds.extents, ((Component)this).transform.rotation)
			where (Object)(object)c != (Object)(object)meshCollider
			select c).ToList();
		Gizmos.color = ((list2.Count > 0) ? Color.red : Color.green);
		bounds = ((Collider)meshCollider).bounds;
		Vector3 center4 = bounds.center;
		bounds = ((Collider)meshCollider).bounds;
		Gizmos.DrawWireCube(center4, bounds.size);
		Vector3 val = default;
		float num = default;
		foreach (Collider item in list2)
		{
			if (Physics.ComputePenetration((Collider)(object)meshCollider, ((Component)meshCollider).transform.position, ((Component)meshCollider).transform.rotation, item, ((Component)item).transform.position, ((Component)item).transform.rotation, ref val, ref num))
			{
				Gizmos.color = Color.red;
				Gizmos.DrawWireMesh(meshCollider.sharedMesh, ((Component)meshCollider).transform.position, ((Component)meshCollider).transform.rotation, ((Component)meshCollider).transform.lossyScale);
				return;
			}
		}
		Gizmos.color = Color.green;
		Gizmos.DrawWireMesh(meshCollider.sharedMesh, ((Component)meshCollider).transform.position, ((Component)meshCollider).transform.rotation, ((Component)meshCollider).transform.lossyScale);
	}

	private void Go2()
	{
		GamefeelHandler.instance.AddPerlinShake(shakeAmount);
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
			rig.AddForce(Vector3.back * pushOutForce, (ForceMode)2);
		}
	}

	private void Go()
	{
		isFalling = true;
		rig.useGravity = true;
		rig.isKinematic = false;
	}

	public ShakyRock()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
	}
}
