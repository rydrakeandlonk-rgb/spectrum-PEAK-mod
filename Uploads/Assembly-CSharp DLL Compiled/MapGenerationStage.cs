using System;
using System.Collections.Generic;
using UnityEngine;

public class MapGenerationStage : MonoBehaviour
{
	public enum SpawnMode
	{
		SingleObject,
		SpawnList
	}

	public class GenerationNode
	{
		public Vector2 position;

		public float probability;

		public bool valid;

		public GenerationNode(Vector2 pos, float defaultProbability)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			position = pos;
			probability = defaultProbability;
			valid = true;
		}
	}

	[Serializable]
	public class GenerationProximityPassData
	{
		public MapGenerationStage previousStage;

		public float hardAvoidanceRadius;

		public Vector2 minMaxProximity;

		public float correlation;
	}

	public BoxCollider spawnRange;

	public float nodeSpacing = 1f;

	[Range(0f, 1f)]
	public float defaultDensity;

	public Vector2 minMaxDensity = new Vector2(0f, 1f);

	public float randomizedNodeOffset;

	public bool useCurveX;

	public AnimationCurve curveX;

	public bool useCurveZ;

	public AnimationCurve curveZ;

	public List<GenerationProximityPassData> proximityPassData;

	public bool useMinimumHeightLimit;

	public float minimumHeightLimit;

	public bool useMaximumHeightLimit;

	public float maximumHeightLimit;

	public SpawnMode spawnMode;

	public GameObject objectPrefab;

	public SpawnList spawnList;

	public bool randomizeRotation = true;

	public bool randomizeRotationOnNormalPlane = true;

	public bool raycastDownward = true;

	public List<string> allowedTags;

	public Vector2 heightVariation;

	public Vector2 scaleVariation;

	public Color testGizmoColor = Color.red;

	public float testGizmoSize = 0.5f;

	public List<List<GenerationNode>> nodeMap = new List<List<GenerationNode>>();

	public List<GameObject> spawnedObjects;

	private RaycastHit hit;

	private bool singleObject => spawnMode == SpawnMode.SingleObject;

	private void OnDrawGizmosSelected()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		if (useMinimumHeightLimit)
		{
			Gizmos.color = new Color(1f, 0.21f, 0f, 0.49f);
			Gizmos.DrawCube(((Component)this).transform.position + new Vector3(0f, minimumHeightLimit, 0f), new Vector3(1000f, 0.01f, 1000f));
		}
		if (useMaximumHeightLimit)
		{
			Gizmos.color = new Color(0f, 1f, 0.96f, 0.49f);
			Gizmos.DrawCube(((Component)this).transform.position + new Vector3(0f, maximumHeightLimit, 0f), new Vector3(1000f, 0.01f, 1000f));
		}
	}

	public void Generate(int seed = 0)
	{
		ClearSpawnedObjects();
		GenerateNodeMap();
		RunProximityPasses();
		SpawnObjectsFromNodeMap();
	}

	public void ClearSpawnedObjects()
	{
		for (int num = ((Component)this).transform.childCount - 1; num >= 0; num--)
		{
			Object.DestroyImmediate((Object)(object)((Component)((Component)this).transform.GetChild(num)).gameObject);
		}
		spawnedObjects.Clear();
	}

	private void GenerateNodeMap()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		if (nodeSpacing == 0f)
		{
			Debug.LogError((object)"NODE SPACING IS ZERO! THIS WOULD RESULT IN INFINITE SPAWNING!");
			return;
		}
		Bounds bounds = ((Collider)spawnRange).bounds;
		float x = bounds.min.x;
		bounds = ((Collider)spawnRange).bounds;
		Vector2 val = new Vector2(x, bounds.min.z);
		bounds = ((Collider)spawnRange).bounds;
		float x2 = bounds.max.x;
		bounds = ((Collider)spawnRange).bounds;
		Vector2 val2 = new Vector2(x2, bounds.max.z);
		Vector2 val3 = new Vector2(val.x, val.y);
		nodeMap.Clear();
		while (val3.y <= val2.y)
		{
			List<GenerationNode> list = new List<GenerationNode>();
			nodeMap.Add(list);
			while (val3.x <= val2.x)
			{
				Vector2 val4 = new Vector2(val3.x, val3.y);
				if (randomizedNodeOffset > 0f)
				{
					val4 += new Vector2(Random.Range(0f - randomizedNodeOffset, randomizedNodeOffset), Random.Range(0f - randomizedNodeOffset, randomizedNodeOffset));
				}
				list.Add(new GenerationNode(new Vector2(val4.x, val4.y), defaultDensity));
				val3.x += nodeSpacing;
			}
			val3.x = val.x;
			val3.y += nodeSpacing;
		}
	}

	private void SpawnObjectsFromNodeMap()
	{
		RunActionOnAllNodes(TrySpawnObject);
	}

	private void SpawnObject(Vector3 spot, Vector3 normal)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		GameObject val;
		if (singleObject)
		{
			val = ((!Object.op_Implicit((Object)(object)objectPrefab)) ? new GameObject() : Object.Instantiate<GameObject>(objectPrefab));
		}
		else
		{
			val = ((singleObject || !Object.op_Implicit((Object)(object)spawnList)) ? new GameObject() : Object.Instantiate<GameObject>(spawnList.GetSingleSpawn()));
		}
		if (randomizeRotation)
		{
			if (randomizeRotationOnNormalPlane)
			{
				val.transform.rotation = HelperFunctions.GetRandomRotationWithUp(normal);
			}
			else
			{
				val.transform.eulerAngles = new Vector3(val.transform.eulerAngles.x, (float)Random.Range(0, 360), val.transform.eulerAngles.z);
			}
		}
		if (heightVariation != Vector2.zero)
		{
			spot += Vector3.up * Random.Range(heightVariation.x, heightVariation.y);
		}
		if (scaleVariation != Vector2.zero)
		{
			float num = Random.Range(scaleVariation.x, scaleVariation.y);
			Transform transform = val.transform;
			transform.localScale += new Vector3(num, num, num);
		}
		val.transform.position = spot;
		val.transform.SetParent(((Component)this).transform, true);
		LazyGizmo lazyGizmo = val.AddComponent<LazyGizmo>();
		lazyGizmo.onSelected = false;
		lazyGizmo.color = testGizmoColor;
		lazyGizmo.radius = testGizmoSize;
		spawnedObjects.Add(val);
	}

	private void TrySpawnObject(GenerationNode node)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = new Vector3(node.position.x, ((Component)this).transform.position.y, node.position.y);
		Vector3 val2 = Vector3.up;
		if ((raycastDownward || allowedTags.Count > 0) && Physics.Raycast(val + Vector3.up * 50f, Vector3.down, ref hit, 100f))
		{
			if (useMinimumHeightLimit && hit.point.y < ((Component)this).transform.position.y + minimumHeightLimit)
			{
				node.valid = false;
				return;
			}
			if (useMaximumHeightLimit && hit.point.y > ((Component)this).transform.position.y + maximumHeightLimit)
			{
				node.valid = false;
				return;
			}
			if (allowedTags.Count > 0 && !allowedTags.Contains(((Component)hit.collider).gameObject.tag))
			{
				node.valid = false;
				return;
			}
			if (raycastDownward)
			{
				val = hit.point;
				val2 = hit.normal;
				Debug.DrawLine(val, val + val2 * 10f, Color.red, 10f);
			}
		}
		if (node.valid && Random.Range(0f, 1f) < node.probability)
		{
			SpawnObject(val, val2);
		}
	}

	private void RunProximityPasses()
	{
		RunActionOnAllNodes(RunProximityPassesOnNode);
	}

	private void RunProximityPassesOnNode(GenerationNode node)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		RunPositionGradientPass(node);
		for (int i = 0; i < proximityPassData.Count; i++)
		{
			GenerationProximityPassData generationProximityPassData = proximityPassData[i];
			List<GameObject> list = generationProximityPassData.previousStage.spawnedObjects;
			for (int j = 0; j < list.Count; j++)
			{
				float num = Vector3.Distance(Vector2.op_Implicit(node.position), Vector2.op_Implicit(Util.FlattenVector3(list[j].transform.position)));
				if (num < generationProximityPassData.hardAvoidanceRadius * list[j].transform.localScale.x)
				{
					node.valid = false;
				}
				else if (!(num > generationProximityPassData.minMaxProximity.y))
				{
					float num2 = Util.RangeLerp(generationProximityPassData.correlation, 0f, generationProximityPassData.minMaxProximity.x, generationProximityPassData.minMaxProximity.y, num);
					node.probability = Mathf.Clamp(node.probability + num2, minMaxDensity.x, minMaxDensity.y);
				}
			}
		}
	}

	private void RunPositionGradientPass(GenerationNode node)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		float x = node.position.x;
		Bounds bounds = ((Collider)spawnRange).bounds;
		float num = x - bounds.min.x;
		bounds = ((Collider)spawnRange).bounds;
		float x2 = bounds.max.x;
		bounds = ((Collider)spawnRange).bounds;
		float num2 = num / (x2 - bounds.min.x);
		float y = node.position.y;
		bounds = ((Collider)spawnRange).bounds;
		float num3 = y - bounds.min.z;
		bounds = ((Collider)spawnRange).bounds;
		float z = bounds.max.z;
		bounds = ((Collider)spawnRange).bounds;
		float num4 = num3 / (z - bounds.min.z);
		float num5 = 0f;
		float num6 = 0f;
		if (useCurveX)
		{
			num5 = curveX.Evaluate(num2);
		}
		if (useCurveZ)
		{
			num6 = curveZ.Evaluate(num4);
		}
		node.probability = Mathf.Clamp(node.probability + num5 + num6, minMaxDensity.x, minMaxDensity.y);
	}

	private void RunActionOnAllNodes(Action<GenerationNode> Action)
	{
		for (int i = 0; i < nodeMap.Count; i++)
		{
			List<GenerationNode> list = nodeMap[i];
			for (int j = 0; j < list.Count; j++)
			{
				GenerationNode obj = list[j];
				Action(obj);
			}
		}
	}

	public MapGenerationStage()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
	}
}
