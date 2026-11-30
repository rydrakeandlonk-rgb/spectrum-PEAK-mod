using UnityEngine;

public class TerrainBrush : MonoBehaviour
{
	public enum BrushType
	{
		Splat,
		Detail,
		All
	}

	public BrushType brushType;

	public Texture2D texture;

	public TerrainSplat.SplatColor color;

	[Range(0f, 1f)]
	public float strength = 1f;

	public Color detailColor = new Color(1f, 1f, 1f, 1f);

	public Vector2 minMaxSlider = new Vector2(0f, 1f);

	private TerrainSplat splat;

	private void Start()
	{
	}

	public void Generate()
	{
		Object.FindAnyObjectByType<TerrainSplat>().Generate(brushType);
	}

	private Bounds GetBounds()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		Bounds result = new Bounds(((Component)this).transform.position, Vector3.zero);
		result.Encapsulate(((Component)this).transform.position + ((Component)this).transform.right * 0.5f * ((Component)this).transform.localScale.x * 1.4f);
		result.Encapsulate(((Component)this).transform.position + ((Component)this).transform.right * -0.5f * ((Component)this).transform.localScale.x * 1.4f);
		result.Encapsulate(((Component)this).transform.position + ((Component)this).transform.forward * 0.5f * ((Component)this).transform.localScale.z * 1.4f);
		result.Encapsulate(((Component)this).transform.position + ((Component)this).transform.forward * -0.5f * ((Component)this).transform.localScale.z * 1.4f);
		return result;
	}

	private Vector3 GetPos(float pX, float pY)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = ((Component)this).transform.right * ((Component)this).transform.localScale.x * Mathf.Lerp(-0.5f, 0.5f, pX);
		Vector3 val2 = ((Component)this).transform.forward * ((Component)this).transform.localScale.z * Mathf.Lerp(-0.5f, 0.5f, pY);
		return ((Component)this).transform.position + val + val2;
	}

	internal void ApplySplatData(Color[,] colors, Bounds totalBounds)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		foreach (Vector2Int indexesInBound in HelperFunctions.GetIndexesInBounds(colors.GetLength(0), colors.GetLength(1), GetBounds(), totalBounds))
		{
			Vector2Int current = indexesInBound;
			Vector3 pos = HelperFunctions.IDToWorldPos(current.x, current.y, colors.GetLength(0), colors.GetLength(1), totalBounds);
			if (brushType == BrushType.Splat)
			{
				colors[current.x, current.y] = SampleSplatColor(pos, colors[current.x, current.y]);
			}
			else
			{
				colors[current.x, current.y] = SampleDetailColor(pos, colors[current.x, current.y]);
			}
		}
	}

	private Color SampleSplatColor(Vector3 pos, Color beforeColor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		float num = SampleMask(pos);
		Color val = Color.Lerp(beforeColor * 2f, TerrainSplat.GetColor(color) * 2f, num * strength);
		Vector4 val2 = new Vector4(val.r, val.g, val.b, val.a);
		float magnitude = val2.magnitude;
		return val / magnitude;
	}

	private Color SampleDetailColor(Vector3 pos, Color beforeColor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		float num = SampleMask(pos);
		Color val = beforeColor;
		Color val2 = detailColor;
		val2.a *= num;
		if (beforeColor.a <= 0.01f)
		{
			return val2;
		}
		float num2 = val2.a / beforeColor.a;
		Color result = Color.Lerp(beforeColor, val2, num2);
		result.a = Mathf.Lerp(beforeColor.a, val2.a, num2);
		return result;
	}

	private float SampleMask(Vector3 pos)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = ((Component)this).transform.InverseTransformPoint(pos);
		float num = 0.5f;
		float num2 = Mathf.InverseLerp(-0.5f, num, val.x);
		float num3 = 0.5f;
		float num4 = Mathf.InverseLerp(-0.5f, num3, val.z);
		float r = texture.GetPixel(Mathf.RoundToInt(num2 * (float)((Texture)texture).width), Mathf.RoundToInt(num4 * (float)((Texture)texture).height)).r;
		r = Mathf.InverseLerp(minMaxSlider.x, minMaxSlider.y, r);
		return Mathf.Clamp01(r);
	}

	public TerrainBrush()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
	}
}
