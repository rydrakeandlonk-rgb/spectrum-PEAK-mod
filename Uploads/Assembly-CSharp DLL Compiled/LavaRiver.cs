using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;

public class LavaRiver : CustomSpawnCondition
{
	[Serializable]
	public class LavaRiverFrame
	{
		public Vector3 position;

		public Vector3 up;

		public Vector3 forward;
	}

	public float spawnVel = 5f;

	public float gravity = 10f;

	public float wallStick;

	public float drag = 0.8f;

	public float timeStep = 0.02f;

	public int maxSteps = 1000;

	public float maxLength = 500f;

	public bool spawnLights = true;

	private int steps;

	public float prefDistancePerFrame = 0.3f;

	public GameObject endRock;

	public GameObject splash;

	public GameObject spawnAlongSpline;

	public GameObject[] detailsAlongSpline;

	public int stepsAlongSpline;

	private Transform splineObjectParent;

	public List<LavaRiverFrame> frames = new List<LavaRiverFrame>();

	public override bool CheckCondition(PropSpawner.SpawnData data)
	{
		Spawn();
		return true;
	}

	private void OnDrawGizmosSelected()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < frames.Count; i++)
		{
			Gizmos.color = Color.Lerp(Color.blue, Color.red, (float)i / (float)frames.Count);
			Gizmos.DrawSphere(frames[i].position, 0.1f);
			Gizmos.DrawLine(frames[i].position, frames[i].position + frames[i].up * 0.5f);
		}
	}

	public void Spawn()
	{
		GenerateData();
		Apply();
		AddLights();
		addAlongSpline();
		if ((Object)(object)spawnAlongSpline != (Object)null)
		{
			SpawnItemsAlongSpline();
		}
	}

	private void AddLights()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		Transform val = ((Component)this).transform.Find("BakedLight");
		if ((Object)(object)val == (Object)null)
		{
			return;
		}
		GameObject gameObject = ((Component)val).gameObject;
		Transform val2 = ((Component)this).transform.Find("BakedLights");
		for (int num = val2.childCount - 1; num >= 0; num--)
		{
			Object.DestroyImmediate((Object)(object)((Component)val2.GetChild(num)).gameObject);
		}
		if (spawnLights)
		{
			for (int i = 0; i < frames.Count; i += 3)
			{
				Object.Instantiate<GameObject>(gameObject, frames[i].position + frames[i].up * 4f, Quaternion.identity, val2).SetActive(true);
			}
		}
	}

	private void addAlongSpline()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (detailsAlongSpline.Length == 0)
		{
			return;
		}
		Transform val = ((Component)this).transform.Find("DetailObjects");
		for (int num = val.childCount - 1; num >= 0; num--)
		{
			Object.DestroyImmediate((Object)(object)((Component)val.GetChild(num)).gameObject);
		}
		for (int i = 0; i < frames.Count; i += stepsAlongSpline)
		{
			for (int j = 0; j < detailsAlongSpline.Length; j++)
			{
				Object.Instantiate<GameObject>(detailsAlongSpline[j], frames[i].position, quaternion.op_Implicit(quaternion.identity), val).SetActive(true);
			}
		}
		for (int k = 0; k < detailsAlongSpline.Length; k++)
		{
			detailsAlongSpline[k].SetActive(false);
		}
	}

	private void SpawnItemsAlongSpline()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		splineObjectParent = ((Component)this).transform.Find("SpawnedObjects");
		if ((Object)(object)splineObjectParent == (Object)null)
		{
			splineObjectParent = new GameObject("SpawnedObjects").transform;
			splineObjectParent.SetParent(((Component)this).transform);
		}
		for (int num = splineObjectParent.childCount - 1; num >= 0; num--)
		{
			Object.DestroyImmediate((Object)(object)((Component)splineObjectParent.GetChild(num)).gameObject);
		}
		for (int i = 0; i < frames.Count; i++)
		{
			Object.Instantiate<GameObject>(spawnAlongSpline, frames[i].position, Quaternion.LookRotation(frames[i].forward), splineObjectParent).SetActive(true);
		}
		spawnAlongSpline.SetActive(false);
	}

	private void GenerateData()
	{
		Simulate();
		Simplify();
		SmoothUps();
		SmoothUps();
		SmoothUps();
		SmoothUps();
		SmoothUps();
	}

	public void Apply()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Expected Obj, but got Unknown
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		SplineContainer componentInChildren = ((Component)this).GetComponentInChildren<SplineContainer>();
		((Component)componentInChildren).transform.position = Vector3.zero;
		((Component)componentInChildren).transform.rotation = Quaternion.identity;
		for (int num = componentInChildren.Splines.Count - 1; num >= 0; num--)
		{
			SplineUtility.RemoveSplineAt<SplineContainer>(componentInChildren, num);
		}
		Spline val = new Spline();
		foreach (LavaRiverFrame frame in frames)
		{
			Quaternion rotationWithUp = HelperFunctions.GetRotationWithUp(frame.forward, frame.up);
			val.Add(new BezierKnot(float3.op_Implicit(frame.position), float3.op_Implicit(Vector3.zero), float3.op_Implicit(Vector3.zero), quaternion.op_Implicit(rotationWithUp)), (TangentMode)0);
		}
		for (int i = 0; i < val.Count; i++)
		{
			val.SetKnot(i, new BezierKnot(val[i].Position, val[i].TangentIn, val[i].TangentOut, quaternion.op_Implicit(Quaternion.Euler(Vector3.left))), (BezierTangent)1);
		}
		SplineUtility.AddSpline<SplineContainer>(componentInChildren, val);
		SplineExtrude component = ((Component)componentInChildren).GetComponent<SplineExtrude>();
		((Component)component).GetComponent<MeshFilter>().mesh = new Mesh();
		component.Capped = true;
		component.Rebuild();
		if ((Object)(object)splash != (Object)null)
		{
			splash.transform.position = frames[frames.Count - 1].position;
		}
		if ((Object)(object)endRock != (Object)null)
		{
			endRock.transform.position = frames[frames.Count - 1].position;
			endRock.transform.rotation = Random.rotation;
		}
	}

	private void Simulate()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		frames = new List<LavaRiverFrame>();
		steps = maxSteps;
		Vector3 vel = ((Component)this).transform.forward * spawnVel;
		Vector3 pos = ((Component)this).transform.position + ((Component)this).transform.up * 0.1f + ((Component)this).transform.forward * 0.1f;
		Vector3 up = ((Component)this).transform.up;
		Vector3 lastPos = pos;
		while (SimulationStep())
		{
		}
		bool SimulationStep()
		{
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			steps--;
			if (steps < 0)
			{
				return false;
			}
			if (vel.magnitude < 0.01f)
			{
				return false;
			}
			if (Vector3.Distance(((Component)this).transform.position, pos) > maxLength)
			{
				return false;
			}
			vel += Vector3.down * gravity * timeStep;
			vel += up * (0f - wallStick) * timeStep;
			vel *= drag;
			Vector3 val = pos + vel * timeStep;
			RaycastHit val2 = HelperFunctions.LineCheck(lastPos, val, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
			if (Object.op_Implicit((Object)(object)val2.transform))
			{
				up = val2.normal;
				val = val2.point + val2.normal * 0.05f;
				vel = Vector3.ProjectOnPlane(vel, val2.normal);
			}
			pos = val;
			frames.Add(new LavaRiverFrame
			{
				position = pos,
				up = up,
				forward = vel.normalized
			});
			lastPos = pos;
			return true;
		}
	}

	public void SmoothUps()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 1; i < frames.Count - 1; i++)
		{
			LavaRiverFrame lavaRiverFrame = frames[i - 1];
			LavaRiverFrame lavaRiverFrame2 = frames[i];
			LavaRiverFrame lavaRiverFrame3 = frames[i + 1];
			Vector3 val = lavaRiverFrame.up + lavaRiverFrame2.up + lavaRiverFrame3.up;
			Vector3 normalized = val.normalized;
			lavaRiverFrame2.up = normalized;
		}
	}

	public void Simplify()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 1; i < frames.Count; i++)
		{
			LavaRiverFrame lavaRiverFrame = frames[i - 1];
			LavaRiverFrame lavaRiverFrame2 = frames[i];
			if (Vector3.Distance(lavaRiverFrame.position, lavaRiverFrame2.position) < prefDistancePerFrame)
			{
				frames.RemoveAt(i);
				i--;
			}
		}
	}

	public void Clear()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		frames.Clear();
		SplineContainer componentInChildren = ((Component)this).GetComponentInChildren<SplineContainer>();
		((Component)componentInChildren).transform.position = Vector3.zero;
		((Component)componentInChildren).transform.rotation = Quaternion.identity;
		for (int num = componentInChildren.Splines.Count - 1; num >= 0; num--)
		{
			SplineUtility.RemoveSplineAt<SplineContainer>(componentInChildren, num);
		}
		((Component)componentInChildren).GetComponent<SplineExtrude>().Rebuild();
		endRock.transform.position = ((Component)this).transform.position;
		if ((Object)(object)splash != (Object)null)
		{
			splash.transform.position = ((Component)this).transform.position;
		}
		if ((Object)(object)splineObjectParent != (Object)null)
		{
			for (int num2 = splineObjectParent.childCount - 1; num2 >= 0; num2--)
			{
				Object.DestroyImmediate((Object)(object)((Component)splineObjectParent.GetChild(num2)).gameObject);
			}
		}
	}
}
