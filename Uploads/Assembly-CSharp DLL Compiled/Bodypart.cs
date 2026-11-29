using System;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-1)]
public class Bodypart : MonoBehaviour
{
	public enum FrictionType
	{
		Unspecified,
		Grippy,
		Slippery
	}

	private Character character;

	public BodypartType partType;

	public FrictionType frictionType;

	private Rigidbody rig;

	internal Bodypart jointParent;

	private Quaternion startLocal = Quaternion.identity;

	private Vector3 localCenterOfMass;

	private ConfigurableJoint joint;

	private Quaternion targetRotation = Quaternion.identity;

	private Quaternion lastTargetRotation = Quaternion.identity;

	private Vector3 targetForward;

	private Vector3 targetUp;

	private Vector3 targetOffsetRelativeToHip;

	internal List<RigCreatorCollider> colliders = new List<RigCreatorCollider>();

	public Vector3 forcesToAdd;

	private bool _tfIsCached;

	private Transform _tfCached;

	private bool started;

	private Vector3 prevPos;

	private Quaternion prevRot;

	public Action<Collision> collisionEnterAction;

	public Action<Collision> collisionStayAction;

	public Transform transform
	{
		get
		{
			if (!_tfIsCached)
			{
				_tfCached = ((Component)this).transform;
				_tfIsCached = true;
			}
			return _tfCached;
		}
	}

	public Rigidbody Rig
	{
		get
		{
			if ((Object)(object)rig == (Object)null)
			{
				rig = ((Component)this).GetComponent<Rigidbody>();
			}
			return rig;
		}
	}

	private void Awake()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		startLocal = transform.localRotation;
		prevPos = transform.position;
		prevRot = transform.rotation;
		rig = ((Component)this).GetComponent<Rigidbody>();
	}

	public void Start()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (!started)
		{
			started = true;
			character = ((Component)this).GetComponentInParent<Character>();
			joint = ((Component)this).GetComponent<ConfigurableJoint>();
			if (Object.op_Implicit((Object)(object)joint))
			{
				jointParent = ((Component)((Joint)joint).connectedBody).GetComponent<Bodypart>();
			}
			if (Object.op_Implicit((Object)(object)rig))
			{
				rig.maxAngularVelocity = 50f;
			}
			localCenterOfMass = HelperFunctions.GetCenterOfMass(transform);
		}
	}

	internal void RegisterCollider(RigCreatorCollider rigCreatorCollider)
	{
		colliders.Add(rigCreatorCollider);
	}

	internal void InitBodypart(BodypartType setPartType)
	{
		partType = setPartType;
	}

	private Vector3 WorldCenterOfMass()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return transform.position;
	}

	public void SaveAnimationData()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)this != (Object)(object)character.refs.hip)
		{
			targetOffsetRelativeToHip = WorldCenterOfMass() - character.refs.hip.transform.position;
		}
		targetRotation = transform.localRotation;
		Quaternion rotation = transform.rotation;
		targetForward = rotation * Vector3.forward;
		targetUp = rotation * Vector3.up;
	}

	public void ResetTransform()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		transform.SetPositionAndRotation(rig.position, rig.rotation);
	}

	internal void Animate(float force, float torque)
	{
		if (rig.isKinematic)
		{
			SnapToAnim();
			return;
		}
		FollowRotation_Joint();
		FollowRotation_Rotation(torque);
		FollowRotation_Position(force);
	}

	public void SnapToAnim()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		Start();
		Vector3 val = WorldTargetPos() - WorldCenterOfMass();
		Transform val2 = transform;
		val2.position += val;
		if (targetForward != Vector3.zero && targetUp != Vector3.zero)
		{
			transform.rotation = Quaternion.LookRotation(targetForward, targetUp);
		}
		if (!rig.isKinematic)
		{
			rig.linearVelocity = Vector3.zero;
			rig.angularVelocity = Vector3.zero;
		}
	}

	private void DrawDebug()
	{
	}

	private void FollowRotation_Joint()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)joint))
		{
			joint.SetTargetRotationLocal(targetRotation, startLocal);
		}
	}

	private void FollowRotation_Rotation(float torque)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		Vector3 forward = transform.forward;
		Vector3 up = transform.up;
		Vector3 val = Vector3.Cross(forward, targetForward);
		Vector3 val2 = Vector3.Cross(up, targetUp);
		Vector3 val3 = val.normalized * Vector3.Angle(forward, targetForward) + val2.normalized * Vector3.Angle(up, targetUp);
		rig.AddTorque(val3 * torque, (ForceMode)5);
	}

	private void FollowRotation_Position(float force)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)character) && !((Object)(object)this == (Object)(object)character.refs.hip) && !(targetOffsetRelativeToHip == Vector3.zero))
		{
			Vector3 val = (WorldTargetPos() - WorldCenterOfMass()) * force * rig.mass;
			forcesToAdd += val;
			if (Object.op_Implicit((Object)(object)jointParent))
			{
				Vector3 val2 = val;
				val2 *= -0.5f;
				jointParent.AddForce(val2, (ForceMode)0);
				character.refs.hip.AddForce(val2, (ForceMode)0);
			}
		}
	}

	private Vector3 WorldTargetPos()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		return character.refs.hip.transform.position + targetOffsetRelativeToHip;
	}

	internal void Drag(float drag, bool ignoreRagdoll = false)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (!ignoreRagdoll)
		{
			drag = Mathf.Lerp(1f, drag, character.data.currentRagdollControll);
		}
		if (!rig.isKinematic)
		{
			Rigidbody val = rig;
			val.linearVelocity *= drag;
			Rigidbody val2 = rig;
			val2.angularVelocity *= drag;
		}
	}

	internal void ParasolDrag(float drag, float xzDrag, bool ignoreRagdoll = false)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		if (!ignoreRagdoll)
		{
			drag = Mathf.Lerp(1f, drag, character.data.currentRagdollControll);
		}
		if (!rig.isKinematic && rig.linearVelocity.y < 0f)
		{
			rig.linearVelocity = new Vector3(rig.linearVelocity.x * xzDrag, rig.linearVelocity.y * drag, rig.linearVelocity.z * xzDrag);
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (!((Object)(object)character == (Object)null) && !((Object)(object)((Component)collision.collider).transform.root == (Object)(object)transform.root))
		{
			collisionEnterAction?.Invoke(collision);
			character.refs.movement.OnCollision(collision, collisionEnter: true, this);
		}
	}

	private void OnCollisionStay(Collision collision)
	{
		if (Object.op_Implicit((Object)(object)character) && !((Object)(object)((Component)collision.collider).transform.root == (Object)(object)transform.root))
		{
			collisionStayAction?.Invoke(collision);
			character.refs.movement.OnCollision(collision, collisionEnter: false, this);
		}
	}

	internal void Gravity(Vector3 gravity)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		AddForce(gravity, (ForceMode)5);
	}

	public void AddForce(Vector3 force, ForceMode forceMode)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (!rig.isKinematic)
		{
			if ((int)forceMode == 5)
			{
				force *= rig.mass;
			}
			forcesToAdd += force;
		}
	}

	internal void ToggleUseGravity(bool useGrav)
	{
		if (rig.useGravity != useGrav)
		{
			rig.useGravity = useGrav;
		}
	}

	internal void ApplyForces()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (!rig.isKinematic)
		{
			rig.AddForce(forcesToAdd, (ForceMode)0);
		}
		forcesToAdd = Vector3.zero;
	}

	internal void AddMovementForce(float movementForce)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)character))
		{
			Vector3 worldMovementInput_Lerp = character.data.worldMovementInput_Lerp;
			AddForce(movementForce * worldMovementInput_Lerp, (ForceMode)5);
		}
	}

	internal void SetPhysicsMaterial(FrictionType setFrictionType, PhysicsMaterial slipperyMat, PhysicsMaterial normalMat)
	{
		foreach (RigCreatorCollider collider in colliders)
		{
			if (frictionType == FrictionType.Grippy)
			{
				((Collider)collider.col).sharedMaterial = normalMat;
			}
			else if (frictionType == FrictionType.Slippery)
			{
				((Collider)collider.col).sharedMaterial = slipperyMat;
			}
			else if (setFrictionType == FrictionType.Grippy)
			{
				((Collider)collider.col).sharedMaterial = normalMat;
			}
			else
			{
				((Collider)collider.col).sharedMaterial = slipperyMat;
			}
		}
	}

	public Bodypart()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
	}
}
