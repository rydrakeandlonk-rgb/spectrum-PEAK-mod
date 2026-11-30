using System.Collections.Generic;
using UnityEngine;

public class ShaderEffect : MonoBehaviour
{
	public Renderer[] renderers;

	private List<Material> currentEffects = new List<Material>();

	private MaterialPropertyBlock prop;

	private void Start()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		prop = new MaterialPropertyBlock();
	}

	private void Update()
	{
		Renderer[] array = renderers;
		foreach (Renderer item in array)
		{
			PerRendere(item);
		}
	}

	private void PerRendere(Renderer item)
	{
	}

	internal void SetEffect(Material mat, string key, float value)
	{
		if (!currentEffects.Contains(mat))
		{
			AddEffect(mat);
		}
		Renderer[] array = renderers;
		foreach (Renderer obj in array)
		{
			prop.SetFloat(key, value);
			obj.SetPropertyBlock(prop);
		}
	}

	private void AddEffect(Material mat)
	{
		Renderer[] array = renderers;
		foreach (Renderer val in array)
		{
			List<Material> list = new List<Material>();
			list.AddRange(val.sharedMaterials);
			list.Add(mat);
			val.sharedMaterials = list.ToArray();
		}
		currentEffects.Add(mat);
	}

	internal void ClearEffect(Material mat)
	{
		if (currentEffects.Count != 0 && currentEffects.Contains(mat))
		{
			RemoveEffect(mat);
		}
	}

	private void RemoveEffect(Material mat)
	{
		Renderer[] array = renderers;
		foreach (Renderer val in array)
		{
			List<Material> list = new List<Material>();
			list.AddRange(val.sharedMaterials);
			list.Remove(mat);
			val.sharedMaterials = list.ToArray();
		}
		currentEffects.Remove(mat);
	}
}
