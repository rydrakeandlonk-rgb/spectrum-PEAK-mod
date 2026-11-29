using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Peak.LevelGeneration;

public class PhysicsSimStep : LevelGenStep
{
	private const float startUpTime = 5f;

	[SerializeField]
	private List<PropSpawner> spawnersToSim;

	[SerializeField]
	private float timeoutRealSeconds = 10f;

	[SerializeField]
	private float timeoutSimSeconds = 60f;

	[SerializeField]
	[Range(1f, 1500f)]
	private float maxAllowedDisplacement = 1000f;

	[Tooltip("Temporarily reduces collider scale during sim to force objects closer together")]
	[SerializeField]
	[Range(0.5f, 1f)]
	private float scaleAdjust = 0.95f;

	[SerializeField]
	private bool deleteOutOfBoundsProps;

	private float realToSimStep => timeoutSimSeconds / timeoutRealSeconds;

	public override void ExecuteImmediately()
	{
		IEnumerator enumerator = Execute();
		while (enumerator.MoveNext())
		{
		}
	}

	public override IEnumerator Execute()
	{
		Physics.simulationMode = (SimulationMode)2;
		List<MeshCollider> meshColliders = new List<MeshCollider>();
		List<Rigidbody> rbs = new List<Rigidbody>();
		List<Vector3> initialPositions = new List<Vector3>();
		List<Vector3> initialScales = new List<Vector3>();
		List<Transform> colliderRoots = new List<Transform>();
		MeshCollider componentInChildren = default;
		Rigidbody val = default;
		foreach (PropSpawner item in spawnersToSim)
		{
			foreach (GameObject spawnedProp in item.SpawnedProps)
			{
				if (!spawnedProp.TryGetComponent<MeshCollider>(ref componentInChildren))
				{
					componentInChildren = spawnedProp.GetComponentInChildren<MeshCollider>();
					if ((Object)(object)componentInChildren == (Object)null)
					{
						continue;
					}
				}
				Transform transform = ((Component)componentInChildren).transform;
				colliderRoots.Add(transform);
				initialScales.Add(transform.localScale);
				transform.localScale *= scaleAdjust;
				componentInChildren.convex = true;
				meshColliders.Add(componentInChildren);
				if (!((Component)componentInChildren).TryGetComponent<Rigidbody>(ref val))
				{
					val = ((Component)componentInChildren).gameObject.AddComponent<Rigidbody>();
				}
				val.useGravity = true;
				val.isKinematic = false;
				rbs.Add(val);
				initialPositions.Add(val.position);
			}
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		float realTimeout = realtimeSinceStartup + timeoutRealSeconds;
		float simTime = 0f;
		bool hasPassedStartupTime = false;
		while (simTime < 5f || (AnyAreMoving(rbs) && Time.realtimeSinceStartup < realTimeout && simTime < timeoutSimSeconds))
		{
			if (simTime > 5f && !hasPassedStartupTime)
			{
				hasPassedStartupTime = true;
			}
			Physics.Simulate(Time.fixedDeltaTime);
			simTime += Time.fixedDeltaTime;
			LimitMaxDisplacement(rbs, initialPositions);
			yield return null;
		}
		for (int i = 0; i < meshColliders.Count; i++)
		{
			if (deleteOutOfBoundsProps && rbs[i].isKinematic)
			{
				Object.DestroyImmediate((Object)(object)((Component)rbs[i]).gameObject);
				continue;
			}
			rbs[i].isKinematic = true;
			meshColliders[i].convex = false;
			Object.DestroyImmediate((Object)(object)rbs[i]);
			colliderRoots[i].localScale = initialScales[i];
		}
		Physics.simulationMode = (SimulationMode)0;
	}

	private void LimitMaxDisplacement(List<Rigidbody> rbs, List<Vector3> initialPositions)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < rbs.Count; i++)
		{
			if (!rbs[i].isKinematic && !(Vector3.Distance(rbs[i].position, initialPositions[i]) < maxAllowedDisplacement))
			{
				rbs[i].isKinematic = true;
			}
		}
	}

	private bool AnyAreMoving(List<Rigidbody> rigidbodies)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		foreach (Rigidbody rigidbody in rigidbodies)
		{
			Vector3 val = rigidbody.linearVelocity;
			if (!(val.magnitude > 0.1f))
			{
				val = rigidbody.angularVelocity;
				if (!(val.magnitude > 0.1f))
				{
					continue;
				}
			}
			return true;
		}
		return false;
	}

	public override void Clear()
	{
		foreach (PropSpawner item in spawnersToSim)
		{
			item.Clear();
		}
	}
}
