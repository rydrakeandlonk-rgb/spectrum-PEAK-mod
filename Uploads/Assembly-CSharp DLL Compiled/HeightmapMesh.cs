using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class HeightmapMesh : MonoBehaviour
{
	[Tooltip("World-space distance between adjacent grid points.")]
	public float cellSize = 1f;

	[Tooltip("If true, the mesh is centered around the GameObject origin.")]
	public bool center;

	private Mesh _mesh;

	public void Generate(float[,] heights)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		if (heights == null)
		{
			return;
		}
		int length = heights.GetLength(0);
		int length2 = heights.GetLength(1);
		if (length2 < 2 || length < 2)
		{
			return;
		}
		if ((Object)(object)_mesh == (Object)null)
		{
			_mesh = new Mesh();
			((Object)_mesh).name = "Heightmap Mesh";
		}
		else
		{
			_mesh.Clear();
		}
		int num = length2 * length;
		if (num > 65535)
		{
			_mesh.indexFormat = (IndexFormat)1;
		}
		else
		{
			_mesh.indexFormat = (IndexFormat)0;
		}
		Vector3[] array = new Vector3[num];
		Vector2[] array2 = new Vector2[num];
		int[] array3 = new int[(length2 - 1) * (length - 1) * 6];
		Vector3 val = Vector3.zero;
		if (center)
		{
			float num2 = (float)(length2 - 1) * cellSize;
			float num3 = (float)(length - 1) * cellSize;
			val = new Vector3((0f - num2) * 0.5f, 0f, (0f - num3) * 0.5f);
		}
		for (int i = 0; i < length; i++)
		{
			for (int j = 0; j < length2; j++)
			{
				int num4 = i * length2 + j;
				float num5 = heights[i, j];
				array[num4] = new Vector3((float)j * cellSize, num5, (float)i * cellSize) + val;
				float num6 = ((length2 == 1) ? 0f : ((float)j / (float)(length2 - 1)));
				float num7 = ((length == 1) ? 0f : ((float)i / (float)(length - 1)));
				array2[num4] = new Vector2(num6, num7);
			}
		}
		int num8 = 0;
		for (int k = 0; k < length - 1; k++)
		{
			for (int l = 0; l < length2 - 1; l++)
			{
				int num9 = k * length2 + l;
				int num10 = num9 + 1;
				int num11 = num9 + length2;
				int num12 = num11 + 1;
				array3[num8++] = num9;
				array3[num8++] = num11;
				array3[num8++] = num10;
				array3[num8++] = num10;
				array3[num8++] = num11;
				array3[num8++] = num12;
			}
		}
		_mesh.SetVertices(array);
		_mesh.SetUVs(0, array2);
		_mesh.SetTriangles(array3, 0, true);
		_mesh.RecalculateNormals();
		_mesh.RecalculateBounds();
		((Component)this).GetComponent<MeshFilter>().sharedMesh = _mesh;
	}

	[ContextMenu("Generate Test Mesh (Perlin)")]
	public void GenerateTest()
	{
		int num = 129;
		int num2 = 129;
		float[,] array = new float[num2, num];
		for (int i = 0; i < num2; i++)
		{
			for (int j = 0; j < num; j++)
			{
				array[i, j] = Mathf.PerlinNoise((float)j * 0.05f, (float)i * 0.05f) * 2f - 70f;
			}
		}
		Generate(array);
	}
}
