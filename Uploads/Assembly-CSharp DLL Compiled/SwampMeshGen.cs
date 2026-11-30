using System.Collections;
using UnityEngine;

[RequireComponent(typeof(HeightmapMesh), typeof(MeshFilter), typeof(MeshRenderer))]
public class SwampMeshGen : LevelGenStep
{
	[Header("Grid")]
	[Min(2f)]
	public int resolution = 64;

	public float cellSize = 1f;

	public bool center = true;

	[Header("Raycast")]
	public float maxRaycastLength = 10f;

	public LayerMask layerMask = LayerMask.op_Implicit(-1);

	public QueryTriggerInteraction triggerInteraction = (QueryTriggerInteraction)1;

	[Header("Clamp (optional)")]
	public bool clampHeights;

	public float minHeight = -5f;

	public float maxHeight = 5f;

	[Header("Perlin")]
	public float perlinScale = 0.5f;

	public float perlinAmount = 0.5f;

	[Header("Smoothing")]
	[Tooltip("Number of box-blur passes to apply after clamping.")]
	[Min(0f)]
	public int blurIterations = 1;

	[Tooltip("Radius in cells for box blur. 0 disables blur.")]
	[Min(0f)]
	public int blurRadius = 1;

	[Header("Height")]
	public float heightOffset;

	[Header("Height")]
	public float heightScale = 1f;

	[Header("Post Perlin")]
	public float postPerlinScale = 0.5f;

	public float postPerlinAmount = 0.5f;

	[Header("Debug")]
	public bool drawRayGizmos;

	public bool drawSamplePoints;

	private HeightmapMesh _hm;

	private void Awake()
	{
		_hm = ((Component)this).GetComponent<HeightmapMesh>();
	}

	public override void ExecuteImmediately()
	{
		Generate();
	}

	public override IEnumerator Execute()
	{
		Generate();
		yield break;
	}

	public override void Clear()
	{
		if ((Object)(object)_hm == (Object)null)
		{
			_hm = ((Component)this).GetComponent<HeightmapMesh>();
		}
		_hm.GenerateTest();
	}

	public void Generate()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		if (resolution < 2)
		{
			Debug.LogError((object)"Resolution must be at least 2.");
			return;
		}
		if ((Object)(object)_hm == (Object)null)
		{
			_hm = ((Component)this).GetComponent<HeightmapMesh>();
		}
		_hm.cellSize = cellSize;
		_hm.center = center;
		int num = resolution;
		int num2 = resolution;
		float[,] array = new float[num2, num];
		Vector3 val = Vector3.zero;
		if (center)
		{
			float num3 = (float)(num - 1) * cellSize;
			float num4 = (float)(num2 - 1) * cellSize;
			val = new Vector3((0f - num3) * 0.5f, 0f, (0f - num4) * 0.5f);
		}
		RaycastHit val4 = default;
		for (int i = 0; i < num2; i++)
		{
			for (int j = 0; j < num; j++)
			{
				Vector3 val2 = new Vector3((float)j * cellSize, 0f, (float)i * cellSize);
				Vector3 val3 = ((Component)this).transform.position + val + val2;
				float num5 = ((!Physics.Raycast(new Ray(val3, Vector3.down), ref val4, maxRaycastLength, LayerMask.op_Implicit(layerMask), triggerInteraction)) ? (0f - maxRaycastLength) : (val4.point.y - ((Component)this).transform.position.y));
				array[i, j] = num5;
			}
		}
		if (clampHeights)
		{
			for (int k = 0; k < num2; k++)
			{
				for (int l = 0; l < num; l++)
				{
					array[k, l] = Mathf.Clamp(array[k, l], minHeight, maxHeight);
				}
			}
		}
		for (int m = 0; m < num2; m++)
		{
			for (int n = 0; n < num; n++)
			{
				array[m, n] += Mathf.PerlinNoise((float)n * perlinScale, (float)m * perlinScale) * perlinAmount - perlinAmount / 2f;
			}
		}
		if (blurIterations > 0 && blurRadius > 0)
		{
			BoxBlurInPlace(array, blurRadius, blurIterations);
		}
		for (int num6 = 0; num6 < num2; num6++)
		{
			for (int num7 = 0; num7 < num; num7++)
			{
				array[num6, num7] += Mathf.PerlinNoise((float)num7 * postPerlinScale, (float)num6 * postPerlinScale) * postPerlinAmount - postPerlinAmount / 2f;
				array[num6, num7] += heightOffset;
				array[num6, num7] *= heightScale;
			}
		}
		_hm.Generate(array);
		((Component)_hm).GetComponent<MeshCollider>().sharedMesh = ((Component)_hm).GetComponent<MeshFilter>().sharedMesh;
	}

	private void BoxBlurInPlace(float[,] data, int radius, int iterations)
	{
		int length = data.GetLength(0);
		int length2 = data.GetLength(1);
		float[,] array = new float[length, length2];
		for (int i = 0; i < iterations; i++)
		{
			for (int j = 0; j < length; j++)
			{
				float num = 0f;
				int num2 = radius * 2 + 1;
				for (int k = -radius; k <= radius; k++)
				{
					int num3 = Mathf.Clamp(k, 0, length2 - 1);
					num += data[j, num3];
				}
				for (int l = 0; l < length2; l++)
				{
					array[j, l] = num / (float)num2;
					int num4 = l - radius;
					int num5 = l + radius + 1;
					if (num4 >= 0 && num4 < length2)
					{
						num -= data[j, num4];
					}
					else
					{
						num = ((num4 >= 0) ? (num - data[j, length2 - 1]) : (num - data[j, 0]));
					}
					if (num5 >= 0 && num5 < length2)
					{
						num += data[j, num5];
					}
					else
					{
						num = ((num5 >= 0) ? (num + data[j, length2 - 1]) : (num + data[j, 0]));
					}
				}
			}
			for (int m = 0; m < length2; m++)
			{
				float num6 = 0f;
				int num7 = radius * 2 + 1;
				for (int n = -radius; n <= radius; n++)
				{
					int num8 = Mathf.Clamp(n, 0, length - 1);
					num6 += array[num8, m];
				}
				for (int num9 = 0; num9 < length; num9++)
				{
					data[num9, m] = num6 / (float)num7;
					int num10 = num9 - radius;
					int num11 = num9 + radius + 1;
					if (num10 >= 0 && num10 < length)
					{
						num6 -= array[num10, m];
					}
					else
					{
						num6 = ((num10 >= 0) ? (num6 - array[length - 1, m]) : (num6 - array[0, m]));
					}
					if (num11 >= 0 && num11 < length)
					{
						num6 += array[num11, m];
					}
					else
					{
						num6 = ((num11 >= 0) ? (num6 + array[length - 1, m]) : (num6 + array[0, m]));
					}
				}
			}
		}
	}

	private void OnDrawGizmosSelected()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		if (!drawRayGizmos && !drawSamplePoints)
		{
			return;
		}
		int num = Mathf.Max(2, resolution);
		int num2 = Mathf.Max(2, resolution);
		Vector3 val = Vector3.zero;
		if (center)
		{
			float num3 = (float)(num - 1) * cellSize;
			float num4 = (float)(num2 - 1) * cellSize;
			val = new Vector3((0f - num3) * 0.5f, 0f, (0f - num4) * 0.5f);
		}
		for (int i = 0; i < num2; i++)
		{
			for (int j = 0; j < num; j++)
			{
				Vector3 val2 = new Vector3((float)j * cellSize, 0f, (float)i * cellSize);
				Vector3 val3 = ((Component)this).transform.position + val + val2;
				if (drawSamplePoints)
				{
					Gizmos.DrawSphere(val3, Mathf.Min(0.05f, cellSize * 0.1f));
				}
				if (drawRayGizmos)
				{
					Gizmos.DrawLine(val3, val3 + Vector3.down * maxRaycastLength);
				}
			}
		}
	}

	public SwampMeshGen()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
	}
}
