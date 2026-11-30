using System;
using UnityEngine;

[Serializable]
public class SpawnObject
{
	public int maxCount;

	public GameObject prefab;

	public Vector3 inversion;

	public Vector3 randomRot;

	public Vector3 randomScale;

	public float uniformScale;

	public float scaleMultiplier = 1f;

	public Vector3 posJitter;
}
