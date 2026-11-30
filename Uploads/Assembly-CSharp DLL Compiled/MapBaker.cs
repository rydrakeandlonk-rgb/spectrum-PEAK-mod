using System;
using System.Collections.Generic;
using UnityEngine;
using Zorro.Core;
using Zorro.Core.Editor;

[CreateAssetMenu(menuName = "Peak/MapBaker")]
public class MapBaker : SingletonAsset<MapBaker>
{
	[Serializable]
	public struct MapBakeReport
	{
		public const string PrefsKey = "MAP_BAKE_REPORT";

		public List<string> BiomeIDs;

		public List<BiomeResult> BiomeResults;
	}

	[Serializable]
	public class BiomeResult
	{
		public List<Biome.BiomeType> biomeTypes;

		public List<string> variantNames;

		public BiomeResult(List<Biome.BiomeType> biomeTypes)
		{
			this.biomeTypes = new List<Biome.BiomeType>(biomeTypes);
			variantNames = new List<string>();
		}

		public bool IsIdenticalTo(BiomeResult other)
		{
			for (int i = 0; i < biomeTypes.Count && i < other.biomeTypes.Count; i++)
			{
				if (other.biomeTypes[i] != biomeTypes[i])
				{
					return false;
				}
			}
			return true;
		}

		public bool IsIdenticalTo(BiomeResult other, int biomeIndex)
		{
			if (biomeIndex >= other.biomeTypes.Count || biomeIndex >= biomeTypes.Count)
			{
				return false;
			}
			if (other.biomeTypes[biomeIndex] != biomeTypes[biomeIndex])
			{
				return false;
			}
			return true;
		}

		public override string ToString()
		{
			string text = "";
			foreach (Biome.BiomeType biomeType in biomeTypes)
			{
				text += biomeType.ToString().ToUpper()[0];
			}
			return text;
		}
	}

	public string[] ScenePaths;

	public List<string> BiomeIDs = new List<string>();

	public List<BiomeResult> selectedBiomes = new List<BiomeResult>();

	public const string GeneratedLevelPrefix = "Level_";

	public const string mapBundlesDir = "maps";

	public const string mapBundleName = "allLevels.assetBundle";

	[Obsolete("Renamed to ScenePaths.")]
	public string[] AllLevels => ScenePaths;

	private static bool IsMidBuild => false;

	public static string mapBundleDir => Application.streamingAssetsPath + "/maps";

	public static string mapBundlePath => mapBundleDir + "/allLevels.assetBundle";

	public string GetBiomeID(int levelIndex)
	{
		if (BiomeIDs.Count == 0)
		{
			return "";
		}
		levelIndex %= BiomeIDs.Count;
		return BiomeIDs[levelIndex];
	}

	public int GetLevelIndex(int index)
	{
		if (ScenePaths.Length == 0)
		{
			Debug.LogError((object)"No levels found, using WilIsland...");
			return -1;
		}
		index %= ScenePaths.Length;
		return index;
	}

	public string GetLevel(int levelIndex)
	{
		if (ScenePaths.Length == 0)
		{
			Debug.LogError((object)"No levels found, using WilIsland...");
			return "";
		}
		levelIndex %= ScenePaths.Length;
		string result = PathUtil.WithoutExtensions(PathUtil.GetFileName(ScenePaths[levelIndex]));
		_ = Application.isEditor;
		return result;
	}
}
