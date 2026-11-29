using System;
using System.Collections.Generic;
using System.Linq;
using Zorro.Core;

namespace Peak.ProcGen;

[Serializable]
public class BiomeSelection
{
	public List<BiomeSelectionOption> biomeOptions = new List<BiomeSelectionOption>();

	public int GetSelectionResult(List<Biome.BiomeType> exclude, out BiomeSelectionOption biomeResult)
	{
		List<BiomeSelectionOption> list = biomeOptions.Where((BiomeSelectionOption option) => exclude.All((Biome.BiomeType ex) => ex != option.biome)).ToList();
		biomeResult = ListExtensions.SelectRandomWeighted<BiomeSelectionOption>(list, (Func<BiomeSelectionOption, float>)((BiomeSelectionOption biome) => biome.weight));
		return list.IndexOf(biomeResult);
	}
}
