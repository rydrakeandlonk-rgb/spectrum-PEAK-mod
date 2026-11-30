using UnityEngine;

public struct RigidbodySyncData(Rigidbody rig)
{
	public Vector3 position = rig.position;

	public Quaternion rotation = rig.rotation;
}
