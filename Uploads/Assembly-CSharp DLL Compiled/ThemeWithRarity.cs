using System;
using UnityEngine;

[Serializable]
public class ThemeWithRarity
{
	[Tooltip("Parallel slot array. Index i should correspond to the same logical slot across all themes.")]
	public Material[] mats;

	[Tooltip("Weighted chance to pick this theme.")]
	public float rarity = 1f;

	public string name;
}
