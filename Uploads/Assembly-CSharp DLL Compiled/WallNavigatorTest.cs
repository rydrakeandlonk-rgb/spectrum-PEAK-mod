using System.Linq;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

public class WallNavigatorTest : MonoBehaviour, ISerializationCallbackReceiver
{
	public float fDistance = 3f;

	public NavMeshSurface surface;

	private NavMeshTriangulation triangulation;

	public float sphereSize;

	private Color color;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void TryFindValidPath()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		color = Color.red;
		if (triangulation.vertices.Where((Vector3 vert) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return Vector3.Distance(((Component)this).transform.position, vert) < sphereSize;
		}).ToList().Count > 0)
		{
			color = Color.green;
		}
	}

	private void Print()
	{
		Debug.Log((object)$"Verts{triangulation.vertices.Length}, Indices{triangulation.indices.Length}, Areas{triangulation.areas.Length}");
	}

	private void OnDrawGizmosSelected()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		TryFindValidPath();
		Gizmos.color = color;
		Gizmos.DrawWireSphere(((Component)this).transform.position, sphereSize);
	}

	public void OnBeforeSerialize()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		triangulation = NavMesh.CalculateTriangulation();
	}

	public void OnAfterDeserialize()
	{
	}
}
