using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

[ExecuteInEditMode]
public class TerrainSplat : MonoBehaviour
{
	public enum SplatColor
	{
		Black,
		Red,
		Green,
		Blue,
		Alpha,
		HalfRed,
		HalfGreen,
		HalfBlue,
		HalfAlpha
	}

	public float TerrainTriplanarScale = 0.2f;

	public Texture2D TerrainTextureR;

	public Color TerrainColorR;

	public Vector2 TerrainSmoothR = new Vector2(0f, 1f);

	public Texture2D TerrainTextureG;

	public Color TerrainColorG;

	public Vector2 TerrainSmoothG = new Vector2(0f, 1f);

	public Texture2D TerrainTextureB;

	public Color TerrainColorB;

	public Vector2 TerrainSmoothB = new Vector2(0f, 1f);

	public Texture2D TerrainTextureA;

	public Color TerrainColorA;

	public Vector2 TerrainSmoothA = new Vector2(0f, 1f);

	public int splatRess;

	public SplatColor baseColor;

	public bool displayBrushes;

	public Texture2D splatMap;

	public Texture2D heightMap;

	public Texture2D detailMap;

	private Bounds bounds;

	private Color[,] splatColors;

	private Color[,] detailColors;

	private Color[,] heights;

	private void SetTerrainVariables()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		Shader.SetGlobalFloat("TerrainTriplanarScale", TerrainTriplanarScale);
		Shader.SetGlobalTexture("TerrainTextureR", (Texture)(object)TerrainTextureR);
		Shader.SetGlobalColor("TerrainColorR", TerrainColorR.linear);
		Shader.SetGlobalVector("TerrainSmoothR", Vector4.op_Implicit(TerrainSmoothR));
		Shader.SetGlobalTexture("TerrainTextureG", (Texture)(object)TerrainTextureG);
		Shader.SetGlobalColor("TerrainColorG", TerrainColorG.linear);
		Shader.SetGlobalVector("TerrainSmoothG", Vector4.op_Implicit(TerrainSmoothG));
		Shader.SetGlobalTexture("TerrainTextureB", (Texture)(object)TerrainTextureB);
		Shader.SetGlobalColor("TerrainColorB", TerrainColorB.linear);
		Shader.SetGlobalVector("TerrainSmoothB", Vector4.op_Implicit(TerrainSmoothB));
		Shader.SetGlobalTexture("TerrainTextureA", (Texture)(object)TerrainTextureA);
		Shader.SetGlobalColor("TerrainColorA", TerrainColorA.linear);
		Shader.SetGlobalVector("TerrainSmoothA", Vector4.op_Implicit(TerrainSmoothA));
	}

	private void Start()
	{
		Generate(TerrainBrush.BrushType.All);
	}

	private void GenerateAll()
	{
		Generate(TerrainBrush.BrushType.All);
	}

	public void Generate(TerrainBrush.BrushType brushType)
	{
		SetTerrainVariables();
		GetBounds();
		if (brushType == TerrainBrush.BrushType.All)
		{
			SampleHeightMap();
			CreateHeighMap();
		}
		CreateColorData(brushType);
		ApplyBrushes(brushType);
		if (brushType == TerrainBrush.BrushType.All || brushType == TerrainBrush.BrushType.Splat)
		{
			splatMap = CreateTexture(splatMap, splatColors);
		}
		if (brushType == TerrainBrush.BrushType.All || brushType == TerrainBrush.BrushType.Detail)
		{
			detailMap = CreateTexture(detailMap, detailColors);
		}
		SetShaderData(brushType);
	}

	private void SampleHeightMap()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		heights = new Color[splatRess, splatRess];
		for (int i = 0; i < splatRess; i++)
		{
			for (int j = 0; j < splatRess; j++)
			{
				heights[i, j] = SampleHeight(i, j);
			}
		}
	}

	private Color SampleHeight(int x, int y)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		return new Color(HelperFunctions.GetGroundPos(GetPosFromIndex(x, y) + Vector3.up * 1000f, HelperFunctions.LayerType.Terrain).y / 10f, 0f, 0f, 0f);
	}

	private void CreateHeighMap()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		if (Object.op_Implicit((Object)(object)heightMap))
		{
			Object.DestroyImmediate((Object)(object)heightMap);
		}
		heightMap = new Texture2D(splatRess, splatRess, (TextureFormat)18, 0, true);
		((Texture)heightMap).filterMode = (FilterMode)1;
		((Texture)heightMap).wrapMode = (TextureWrapMode)1;
		heightMap.SetPixels(HelperFunctions.GridToFlatArray(heights));
		heightMap.Apply();
	}

	private void SetShaderData(TerrainBrush.BrushType brushType)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (brushType == TerrainBrush.BrushType.All || brushType == TerrainBrush.BrushType.Detail)
		{
			Shader.SetGlobalTexture("TerrainDetail", (Texture)(object)detailMap);
		}
		if (brushType == TerrainBrush.BrushType.All || brushType == TerrainBrush.BrushType.Splat)
		{
			Shader.SetGlobalTexture("TerrainSplat", (Texture)(object)splatMap);
		}
		if (brushType == TerrainBrush.BrushType.All)
		{
			Shader.SetGlobalTexture("TerrainHeight", (Texture)(object)heightMap);
		}
		Shader.SetGlobalVector("TerrainCenter", Vector4.op_Implicit(bounds.center));
		Shader.SetGlobalVector("TerrainSize", Vector4.op_Implicit(bounds.size));
	}

	private void OnDestroy()
	{
		if (Object.op_Implicit((Object)(object)splatMap))
		{
			Object.DestroyImmediate((Object)(object)splatMap);
		}
	}

	private void CreateColorData(TerrainBrush.BrushType brushType)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		if (brushType == TerrainBrush.BrushType.All || brushType == TerrainBrush.BrushType.Splat)
		{
			splatColors = new Color[splatRess, splatRess];
			for (int i = 0; i < splatRess; i++)
			{
				for (int j = 0; j < splatRess; j++)
				{
					splatColors[i, j] = GetColor(baseColor);
				}
			}
		}
		if (brushType != TerrainBrush.BrushType.All && brushType != TerrainBrush.BrushType.Detail)
		{
			return;
		}
		detailColors = new Color[splatRess, splatRess];
		for (int k = 0; k < splatRess; k++)
		{
			for (int l = 0; l < splatRess; l++)
			{
				detailColors[k, l] = new Color(0.5f, 0.5f, 0.5f, 0f);
			}
		}
	}

	private void ApplyBrushes(TerrainBrush.BrushType brushType)
	{
		TerrainBrush[] array = HelperFunctions.SortBySiblingIndex<TerrainBrush>((IEnumerable<TerrainBrush>)Object.FindObjectsByType<TerrainBrush>((FindObjectsSortMode)1)).ToArray();
		foreach (TerrainBrush terrainBrush in array)
		{
			if (brushType == TerrainBrush.BrushType.All || brushType == terrainBrush.brushType)
			{
				ApplySplatBrush(terrainBrush);
			}
		}
	}

	private void ApplySplatBrush(TerrainBrush item)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (item.brushType == TerrainBrush.BrushType.Splat)
		{
			item.ApplySplatData(splatColors, bounds);
		}
		else
		{
			item.ApplySplatData(detailColors, bounds);
		}
	}

	private void GetBounds()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Renderer[] rends = HelperFunctions.GetComponentListFromComponentArray<TerrainSplatMesh, Renderer>((IEnumerable<TerrainSplatMesh>)Object.FindObjectsByType<TerrainSplatMesh>((FindObjectsSortMode)0)).ToArray();
		bounds = HelperFunctions.GetTotalBounds((IEnumerable<Renderer>)rends);
	}

	private Texture2D CreateTexture(Texture2D texture, Color[,] colors)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		if (Object.op_Implicit((Object)(object)texture))
		{
			Object.DestroyImmediate((Object)(object)texture);
		}
		texture = new Texture2D(splatRess, splatRess, (DefaultFormat)0, (TextureCreationFlags)0);
		((Texture)texture).filterMode = (FilterMode)1;
		((Texture)texture).wrapMode = (TextureWrapMode)1;
		texture.SetPixels(HelperFunctions.GridToFlatArray(colors));
		texture.Apply();
		return texture;
	}

	private Vector3 GetPosFromIndex(int x, int y)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		return GetPos((float)x / ((float)splatRess - 1f), (float)y / ((float)splatRess - 1f));
	}

	private Vector3 GetPos(float pX, float pY)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = Vector3.right * bounds.size.x * Mathf.Lerp(-0.5f, 0.5f, pX);
		Vector3 val2 = Vector3.forward * bounds.size.z * Mathf.Lerp(-0.5f, 0.5f, pY);
		return bounds.center + val + val2;
	}

	internal static Color GetColor(SplatColor color)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		return color switch
		{
			SplatColor.Black => new Color(0f, 0f, 0f, 0f), 
			SplatColor.Red => new Color(1f, 0f, 0f, 0f), 
			SplatColor.Green => new Color(0f, 1f, 0f, 0f), 
			SplatColor.Blue => new Color(0f, 0f, 1f, 0f), 
			SplatColor.Alpha => new Color(0f, 0f, 0f, 1f), 
			SplatColor.HalfRed => new Color(0.5f, 0f, 0f, 0f), 
			SplatColor.HalfGreen => new Color(0f, 0.5f, 0f, 0f), 
			SplatColor.HalfBlue => new Color(0f, 0f, 0.5f, 0f), 
			_ => new Color(0f, 0f, 0f, 0.5f), 
		};
	}

	internal Color GetSplatPixelAtWorldPos(Vector3 point)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		float num = Mathf.InverseLerp(bounds.min.x, bounds.max.x, point.x);
		float num2 = Mathf.InverseLerp(bounds.min.z, bounds.max.z, point.z);
		Vector2Int val = new Vector2Int(Mathf.RoundToInt(num * (float)((Texture)splatMap).width), Mathf.RoundToInt(num2 * (float)((Texture)splatMap).height));
		return splatMap.GetPixel(val.x, val.y);
	}

	public TerrainSplat()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
	}
}
