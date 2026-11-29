using System;
using System.Collections.Generic;
using UnityEngine;
using Zorro.Core;

public class BiomeSelector : MonoBehaviour
{
	[Serializable]
	public class BiomeOption
	{
		public Biome biomeParent;

		public float Weight;
	}

	public List<BiomeOption> Biomes;

	public void Select(Biome.BiomeType biome)
	{
		bool flag = false;
		foreach (BiomeOption biome2 in Biomes)
		{
			bool flag2 = Object.op_Implicit((Object)(object)biome2.biomeParent) && biome2.biomeParent.biomeType == biome;
			((Component)biome2.biomeParent).gameObject.SetActive(flag2);
			if (flag2)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			Select();
		}
	}

	public void Select()
	{
		BiomeOption biomeOption = ListExtensions.SelectRandomWeighted<BiomeOption>(Biomes, (Func<BiomeOption, float>)((BiomeOption biome) => biome.Weight));
		foreach (BiomeOption biome in Biomes)
		{
			((Component)biome.biomeParent).gameObject.SetActive(false);
		}
		((Component)biomeOption.biomeParent).gameObject.SetActive(true);
	}
}
