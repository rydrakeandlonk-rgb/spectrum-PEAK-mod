using UnityEngine;

public class TerrainSplatMesh : MonoBehaviour
{
	public bool vertexColorMask;

	private Mesh mesh;

	private Vector3[] verts;

	private Color[] colors;

	private Mesh GetMesh()
	{
		if ((Object)(object)mesh == (Object)null)
		{
			mesh = ((Component)this).GetComponent<MeshFilter>().sharedMesh;
			verts = mesh.vertices;
			colors = mesh.colors;
		}
		return mesh;
	}

	internal bool PointIsValid(Vector3 point)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (vertexColorMask)
		{
			GetMesh();
			if (HelperFunctions.GetValue(HelperFunctions.GetVertexColorAtPoint(verts, colors, ((Component)this).transform, point)) < 0.9f)
			{
				return false;
			}
		}
		return true;
	}
}
