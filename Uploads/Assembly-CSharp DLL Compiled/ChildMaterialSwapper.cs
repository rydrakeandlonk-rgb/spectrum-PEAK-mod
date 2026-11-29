using System.Collections.Generic;
using UnityEngine;

public class ChildMaterialSwapper : MonoBehaviour, IGenConfigStep
{
	public List<ThemeWithRarity> themes = new List<ThemeWithRarity>();

	private Dictionary<Material, int> _materialToSlot;

	public bool forceDisable;

	public ThemeWithRarity chosenTheme;

	public void RunStep()
	{
		chosenTheme = GetRandomTheme();
	}

	private void Start()
	{
		if (!forceDisable && chosenTheme != null)
		{
			ApplyRandomTheme();
		}
	}

	public void ApplyRandomTheme()
	{
		if (themes != null && themes.Count != 0 && chosenTheme != null)
		{
			BuildMaterialSlotLookup();
			MeshRenderer[] componentsInChildren = ((Component)this).GetComponentsInChildren<MeshRenderer>(true);
			foreach (MeshRenderer rend in componentsInChildren)
			{
				ReplaceMaterialsForRenderer(rend, chosenTheme);
			}
		}
	}

	private void ReplaceMaterialsForRenderer(MeshRenderer rend, ThemeWithRarity chosenTheme)
	{
		if ((Object)(object)rend == (Object)null || chosenTheme == null || chosenTheme.mats == null)
		{
			return;
		}
		Material[] sharedMaterials = ((Renderer)rend).sharedMaterials;
		bool flag = false;
		for (int i = 0; i < sharedMaterials.Length; i++)
		{
			Material val = sharedMaterials[i];
			if ((Object)(object)val == (Object)null || _materialToSlot == null || !_materialToSlot.TryGetValue(val, out var value))
			{
				continue;
			}
			if (value >= 0 && value < chosenTheme.mats.Length && (Object)(object)chosenTheme.mats[value] != (Object)null)
			{
				if ((Object)(object)sharedMaterials[i] != (Object)(object)chosenTheme.mats[value])
				{
					sharedMaterials[i] = chosenTheme.mats[value];
					flag = true;
				}
			}
			else
			{
				Debug.LogWarning((object)$"Chosen theme \"{chosenTheme.name}\" doesn't have a material at slot {value}.");
			}
		}
		if (flag)
		{
			((Renderer)rend).sharedMaterials = sharedMaterials;
		}
	}

	private void BuildMaterialSlotLookup()
	{
		_materialToSlot = new Dictionary<Material, int>();
		for (int i = 0; i < themes.Count; i++)
		{
			ThemeWithRarity themeWithRarity = themes[i];
			if (themeWithRarity == null || themeWithRarity.mats == null)
			{
				continue;
			}
			for (int j = 0; j < themeWithRarity.mats.Length; j++)
			{
				Material val = themeWithRarity.mats[j];
				if (!((Object)(object)val == (Object)null) && !_materialToSlot.ContainsKey(val))
				{
					_materialToSlot.Add(val, j);
				}
			}
		}
	}

	private ThemeWithRarity GetRandomTheme()
	{
		float num = 0f;
		foreach (ThemeWithRarity theme in themes)
		{
			if (theme != null)
			{
				num += Mathf.Max(0f, theme.rarity);
			}
		}
		if (num <= 0f)
		{
			return null;
		}
		float num2 = Random.Range(0f, num);
		float num3 = 0f;
		foreach (ThemeWithRarity theme2 in themes)
		{
			if (theme2 != null)
			{
				float num4 = Mathf.Max(0f, theme2.rarity);
				num3 += num4;
				if (num2 <= num3)
				{
					return theme2;
				}
			}
		}
		return null;
	}
}
