using UnityEngine;

public class SimpleDrawMesh : MonoBehaviour
{
	public DrawPool[] drawPools;

	private bool poolsGathered;

	private Matrix4x4[] matrices;

	public float cullDistance = 10f;

	public Transform distanceCheckObject;

	private void Start()
	{
		GatherPools();
	}

	private void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireSphere(distanceCheckObject.position, cullDistance);
	}

	private void Update()
	{
		drawMeshes();
	}

	public void drawMeshes()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (poolsGathered && (!Object.op_Implicit((Object)(object)Character.observedCharacter) || !Object.op_Implicit((Object)(object)distanceCheckObject) || !(Vector3.Distance(Character.observedCharacter.Center, distanceCheckObject.position) > cullDistance)))
		{
			for (int i = 0; i < drawPools.Length; i++)
			{
				Graphics.DrawMeshInstanced(drawPools[i].mesh, 0, drawPools[i].material, drawPools[i].matricies, drawPools[i].matricies.Length);
			}
		}
	}

	public void GatherPools()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < drawPools.Length; i++)
		{
			Transform[] componentsInChildren = drawPools[i].transformsParent.GetComponentsInChildren<Transform>();
			drawPools[i].matricies = new Matrix4x4[componentsInChildren.Length];
			for (int j = 1; j < componentsInChildren.Length; j++)
			{
				drawPools[i].matricies[j] = Matrix4x4.TRS(componentsInChildren[j].position, componentsInChildren[j].rotation, componentsInChildren[j].localScale);
			}
		}
		poolsGathered = true;
	}
}
