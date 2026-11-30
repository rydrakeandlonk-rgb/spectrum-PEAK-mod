using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RockMaterialSwapper : MonoBehaviour
{
	public Transform[] parents;

	public Material mat;

	private void Start()
	{
		Transform[] array = parents;
		foreach (Transform val in array)
		{
			if (Object.op_Implicit((Object)(object)val))
			{
				MeshRenderer[] componentsInChildren = ((Component)val).GetComponentsInChildren<MeshRenderer>(true);
				for (int j = 0; j < componentsInChildren.Length; j++)
				{
					((Renderer)componentsInChildren[j]).sharedMaterial = mat;
				}
			}
		}
	}

	public void AddParent(Transform newParent)
	{
		List<Transform> list = parents.ToList();
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (!Object.op_Implicit((Object)(object)list[num]))
			{
				list.RemoveAt(num);
			}
		}
		list.Add(newParent);
		parents = list.ToArray();
	}
}
