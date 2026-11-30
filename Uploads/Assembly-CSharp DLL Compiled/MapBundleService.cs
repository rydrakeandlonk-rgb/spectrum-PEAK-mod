using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

public class MapBundleService : GameService
{
	public class MapBundleData
	{
		private int m_minLevelIndex;

		private int m_maxLevelIndex;

		private string m_bundlePath;

		private bool m_loaded;

		private bool m_loading;

		private bool m_unloading;

		private AssetBundle m_assetBundle;

		public bool IsQuickSave;

		public bool Loading => m_loading;

		public MapBundleData(string path, int min, int max)
		{
			m_bundlePath = path;
			m_minLevelIndex = min;
			m_maxLevelIndex = max;
			m_loaded = false;
			IsQuickSave = false;
			Debug.Log((object)$"[MapBundleService] Creating bundle metadata: {path} has levels between {min} and {max}");
		}

		public bool InsideRange(int levelIndex)
		{
			if (levelIndex >= m_minLevelIndex)
			{
				return levelIndex <= m_maxLevelIndex;
			}
			return false;
		}

		public async Task<bool> Load()
		{
			if (m_loading)
			{
				return true;
			}
			if (m_loaded)
			{
				Debug.Log((object)("[MapBundleService] Already loaded " + m_bundlePath));
				return true;
			}
			m_loading = true;
			try
			{
				AssetBundleCreateRequest bundleLoadRequest = AssetBundle.LoadFromFileAsync(m_bundlePath);
				Awaiter val = AsyncOperationAwaitableExtensions.GetAwaiter((AsyncOperation)(object)bundleLoadRequest);
				if (!val.IsCompleted)
				{
					await val;
					Awaiter val2 = default;
					val = val2;
				}
				val.GetResult();
				m_assetBundle = bundleLoadRequest.assetBundle;
				if ((Object)(object)m_assetBundle == (Object)null)
				{
					Debug.Log((object)"[MapBundleService] Failed to load AssetBundle!");
					m_loaded = false;
					m_loading = false;
					return false;
				}
			}
			catch (Exception ex)
			{
				Debug.LogError((object)("[MapBundleService] Failed to load AssetBundle at " + m_bundlePath + ": " + ex));
				m_loaded = false;
				m_loading = false;
				return false;
			}
			Debug.Log((object)("[MapBundleService] " + m_bundlePath + " Loaded!"));
			m_loaded = true;
			m_loading = false;
			return true;
		}

		public async Task<bool> UnLoad()
		{
			if (m_unloading)
			{
				return false;
			}
			if (IsQuickSave)
			{
				Debug.Log((object)"[MapBundleService] Is marked as quicksave, and will not unload, unmark it first");
			}
			m_unloading = true;
			if ((Object)(object)m_assetBundle == (Object)null)
			{
				Debug.Log((object)("[MapBundleService] Nothing to unload " + m_bundlePath));
			}
			Awaiter val = AsyncOperationAwaitableExtensions.GetAwaiter((AsyncOperation)(object)m_assetBundle.UnloadAsync(false));
			if (!val.IsCompleted)
			{
				await val;
				Awaiter val2 = default;
				val = val2;
			}
			val.GetResult();
			Debug.Log((object)("[MapBundleService] " + m_bundlePath + " UnLoaded!"));
			m_loaded = false;
			m_unloading = false;
			return true;
		}
	}

	private string m_bundlePath;

	private List<MapBundleData> m_bundles;

	public MapBundleService(string path = "")
	{
		m_bundles = new List<MapBundleData>();
		string[] array = new string[0];
		try
		{
			m_bundlePath = (string.IsNullOrEmpty(path) ? (Application.streamingAssetsPath + "/maps") : path);
			array = Directory.GetFiles(m_bundlePath, "*Levels*.assetBundle");
			if (array.Length != 0)
			{
				Debug.Log((object)$"[MapBundleService] Found {array.Length} level bundles.");
			}
		}
		catch (Exception ex)
		{
			Debug.LogError((object)("[MapBundleService] Unable to find level bundles: " + ex));
			return;
		}
		string[] array2 = array;
		foreach (string text in array2)
		{
			try
			{
				int num = text.IndexOf("levels", StringComparison.OrdinalIgnoreCase) + "levels".Length;
				int num2 = text.LastIndexOf(".", StringComparison.OrdinalIgnoreCase);
				string[] array3 = text.Substring(num, num2 - num).Split('-');
				m_bundles.Add(new MapBundleData(text, int.Parse(array3[0]), int.Parse(array3[1])));
			}
			catch (Exception ex2)
			{
				Debug.LogError((object)("[MapBundleService] Unable to parse bundle range: " + text + "\n" + ex2));
			}
		}
	}

	public void MarkQuickSaved(int index, bool isQuickSave)
	{
		foreach (MapBundleData bundle in m_bundles)
		{
			if (bundle.InsideRange(index))
			{
				bundle.IsQuickSave = isQuickSave;
			}
		}
	}

	public bool IsLoading(int index)
	{
		foreach (MapBundleData bundle in m_bundles)
		{
			if (bundle.InsideRange(index))
			{
				return bundle.Loading;
			}
		}
		return false;
	}

	public MapBundleData LoadBundlesNearestIndex(int index, bool isQuickSave = false)
	{
		foreach (MapBundleData bundle in m_bundles)
		{
			if (bundle.InsideRange(index))
			{
				bundle.Load();
				return bundle;
			}
		}
		return null;
	}
}
