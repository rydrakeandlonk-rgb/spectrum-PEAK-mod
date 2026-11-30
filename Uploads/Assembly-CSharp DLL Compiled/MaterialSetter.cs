using UnityEngine;

public class MaterialSetter : MonoBehaviour
{
	public Material material;

	public void setMaterial()
	{
		Renderer[] componentsInChildren = ((Component)this).GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].sharedMaterial = material;
		}
	}
}
