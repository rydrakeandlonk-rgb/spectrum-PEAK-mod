using System;
using UnityEngine;
using UnityEngine.Serialization;

[Serializable]
public class DrawPool
{
	public Material material;

	public Mesh mesh;

	[HideInInspector]
	public Matrix4x4[] matricies;

	[FormerlySerializedAs("pool")]
	public GameObject transformsParent;
}
