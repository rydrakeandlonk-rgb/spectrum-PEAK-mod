using System;

namespace Peak.ProcGen;

[Serializable]
public class BiomeSelectionOption
{
	public Biome.BiomeType biome;

	public float weight = 1f;

	public int preventMoreThanXInARow = 2;
}
