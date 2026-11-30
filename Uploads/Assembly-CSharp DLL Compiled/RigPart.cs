using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class RigPart
{
	[HideInInspector]
	public bool justCreated;

	public BodypartType partType;

	public float mass = 10f;

	public float spring = 10f;

	public Transform transform;

	public List<RigCreatorColliderData> colliders = new List<RigCreatorColliderData>();

	public RigCreatorRigidbody rigHandler;

	public Rigidbody rig;

	public ConfigurableJoint joint;

	public RigCreatorJoint jointHandler;
}
