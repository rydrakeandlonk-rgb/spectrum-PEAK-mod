using UnityEngine;

public class ChangeMaterialOnChildMesh : MonoBehaviour
{
	public Material material;

	public void Go()
	{
		MeshRenderer[] componentsInChildren = ((Component)this).GetComponentsInChildren<MeshRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			((Renderer)componentsInChildren[i]).material = material;
		}
	}
}
