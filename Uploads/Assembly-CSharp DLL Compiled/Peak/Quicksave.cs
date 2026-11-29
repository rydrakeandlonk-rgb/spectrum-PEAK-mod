using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Peak.Network;
using Photon.Pun;
using Portningsbolaget.Platforms;
using Portningsbolaget.Utilities;
using Sirenix.Utilities;
using Unity.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using WebSocketSharp;
using Zorro.Core;
using Zorro.Core.Serizalization;

namespace Peak;

public static class Quicksave
{
	public enum LobbyMode
	{
		Unknown,
		Offline,
		Online
	}

	[Serializable]
	public struct RunProgress
	{
		[Serializable]
		internal struct SpawnHistory
		{
			[SerializeField]
			internal Hash128 spawnerId;

			[SerializeField]
			internal SpawnedItemTracker.SpawnRecord[] spawnedItems;
		}

		[SerializeField]
		public string runId;

		[SerializeField]
		internal float runTimer;

		[SerializeField]
		internal int day;

		[SerializeField]
		internal float timeOfDay;

		[SerializeField]
		internal string levelName;

		[SerializeField]
		internal Segment biomeReached;

		[SerializeField]
		internal int ascent;

		[SerializeField]
		internal List<SpawnHistory> spawnHistory;

		[SerializeField]
		internal List<int> openLuggageViewIds;

		[SerializeField]
		internal List<SpawnedItemTracker.SpawnRecord> looseItems;

		private Dictionary<Hash128, List<SpawnedItemTracker.SpawnRecord>> _spawnHistoryLookup;

		[field: SerializeField]
		public LobbyMode LobbyType { get; private set; }

		public Dictionary<Hash128, List<SpawnedItemTracker.SpawnRecord>> SpawnHistoryLookup
		{
			get
			{
				EnsureLookupExists();
				return _spawnHistoryLookup;
			}
		}

		private RunProgress(Guid id, string scene, Segment biome, bool scoutStatueUsed)
		{
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Expected Obj, but got Unknown
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			runId = id.ToString();
			LobbyType = (NetCode.Session.IsOffline ? LobbyMode.Offline : LobbyMode.Online);
			runTimer = RunManager.Instance.TimeSinceRunStarted;
			day = DayNightManager.instance.dayCount;
			timeOfDay = DayNightManager.instance.timeOfDay;
			levelName = scene;
			biomeReached = biome;
			ascent = Ascents.currentAscent;
			spawnHistory = new List<SpawnHistory>();
			openLuggageViewIds = new List<int>();
			Luggage[] baseCampLuggage = MapHandler.GetBaseCampLuggage(biome);
			PhotonView val = default;
			foreach (Luggage luggage in baseCampLuggage)
			{
				if (luggage.IsOpen && ((Component)luggage).TryGetComponent<PhotonView>(ref val))
				{
					openLuggageViewIds.Add(val.ViewID);
				}
			}
			SpawnedItemTracker[] array = Object.FindObjectsByType<SpawnedItemTracker>((FindObjectsInactive)1, (FindObjectsSortMode)0);
			Debug.Log((object)$"Serializing spawn history from {array.Length} spawn trackers");
			int num = 0;
			BinarySerializer instanceDataSerializer = new BinarySerializer(1024, (Allocator)2);
			HashSet<Item> allSpawnedItems = new HashSet<Item>();
			SpawnedItemTracker[] array2 = array;
			foreach (SpawnedItemTracker spawnedItemTracker in array2)
			{
				if (spawnedItemTracker.HasSpawnHistory)
				{
					num++;
					List<Item> list = spawnedItemTracker.SpawnedItems.ToList();
					LinqExtensions.AddRange<Item>(allSpawnedItems, (IEnumerable<Item>)list);
					spawnHistory.Add(new SpawnHistory
					{
						spawnerId = spawnedItemTracker.SpawnerId,
						spawnedItems = list.Select((Item spawnedItem) => new SpawnedItemTracker.SpawnRecord(spawnedItem, instanceDataSerializer)).ToArray()
					});
				}
			}
			looseItems = new List<SpawnedItemTracker.SpawnRecord>();
			foreach (Item item in MapHandler.ItemsAroundCampfire.Where((Item item) => !allSpawnedItems.Contains(item)))
			{
				if (!item.rig.isKinematic || NetCode.Session.IsHost)
				{
					looseItems.Add(new SpawnedItemTracker.SpawnRecord(item, instanceDataSerializer));
				}
			}
			instanceDataSerializer.Dispose();
			Debug.Log((object)$"Added {num} tracked spawns to save and {looseItems.Count} loose items on the ground:\n");
			_spawnHistoryLookup = null;
		}

		public static RunProgress Create()
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			Guid id = RunManager.Instance.RunId;
			Scene activeScene = SceneManager.GetActiveScene();
			return new RunProgress(id, activeScene.name, Singleton<MapHandler>.Instance.GetCurrentSegment(), MapHandler.PreviousScoutStatue.IsSpent);
		}

		private void EnsureLookupExists()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			if (_spawnHistoryLookup != null && _spawnHistoryLookup.Count != 0)
			{
				return;
			}
			_spawnHistoryLookup = new Dictionary<Hash128, List<SpawnedItemTracker.SpawnRecord>>();
			if (spawnHistory == null)
			{
				return;
			}
			Debug.Log((object)$"Populating tracked spawn lookup with {spawnHistory.Count} entries.");
			foreach (SpawnHistory item in spawnHistory)
			{
				_spawnHistoryLookup[item.spawnerId] = item.spawnedItems.ToList();
			}
		}
	}

	[Serializable]
	private struct PlayerRunData
	{
		[SerializeField]
		private byte[] reconnectData;

		[SerializeField]
		private byte[] achievementData;

		[field: SerializeField]
		public string HashedUserId { get; private set; }

		private PlayerRunData(string id, ReconnectData state, SerializableRunBasedValues achievementProgress)
		{
			if (id.Length != 64)
			{
				id = Utilities.GetSha256Hash(id);
			}
			HashedUserId = id;
			reconnectData = CustomTypeRPCSerialization.SerializeReconnectData(state);
			achievementData = CustomTypeRPCSerialization.SerializeAchievementProgress(achievementProgress);
		}

		public static bool TryCreateFromReconnectData(string playerId, out PlayerRunData runData, bool applyCampfireEffect = true)
		{
			if (playerId.Length != 64)
			{
				playerId = Utilities.GetSha256Hash(playerId);
			}
			if (!ReconnectHandler.TryGetReconnectData(playerId, out var reconnectData, out var achievementProgress))
			{
				runData = default;
				return false;
			}
			if (applyCampfireEffect)
			{
				reconnectData.extraStamina = Mathf.Clamp(reconnectData.extraStamina + 0.25f, 0f, 1f - 0.01f * (float)reconnectData.petrify);
				AdjustAndClamp(0, -0.2f);
				AdjustAndClamp(13, -0.2f);
			}
			runData = new PlayerRunData(playerId, reconnectData, achievementProgress);
			return true;
			void AdjustAndClamp(int i, float amount)
			{
				reconnectData.currentStatuses[i] = Mathf.Clamp01(reconnectData.currentStatuses[i] + amount);
			}
		}

		public ReconnectData GetReconnectData()
		{
			return (ReconnectData)CustomTypeRPCSerialization.DeserializeReconnectData(reconnectData);
		}

		public SerializableRunBasedValues GetAchievementProgress()
		{
			return (SerializableRunBasedValues)CustomTypeRPCSerialization.DeserializeAchievementProgress(achievementData);
		}
	}

	[Serializable]
	private struct SaveData
	{
		public const int k_CurrentVersion = 4;

		[SerializeField]
		internal int version;

		[SerializeField]
		internal string rawAppVersion;

		[SerializeField]
		internal RunProgress run;

		[SerializeField]
		internal byte[] runSettings;

		[SerializeField]
		internal List<PlayerRunData> playerSaves;

		private SaveData(RunProgress progress, List<PlayerRunData> saves)
		{
			version = 4;
			rawAppVersion = Application.version;
			run = progress;
			runSettings = RunSettings.GetSerializedRunSettings();
			playerSaves = saves;
		}

		public static SaveData Create()
		{
			RunProgress progress = RunProgress.Create();
			List<PlayerRunData> list = new List<PlayerRunData>();
			foreach (string playersIdsInRecord in Singleton<ReconnectHandler>.Instance.PlayersIdsInRecords)
			{
				Debug.Log((object)("Saving player info for: " + playersIdsInRecord));
				if (!PlayerRunData.TryCreateFromReconnectData(playersIdsInRecord, out var runData))
				{
					Debug.LogError((object)("Failed to get valid data for " + playersIdsInRecord + " - they will be excluded from the quicksave."));
				}
				else
				{
					list.Add(runData);
				}
			}
			Debug.Log((object)$"Save data created for campfire before {progress.biomeReached} with {list.Count} players' data.");
			return new SaveData(progress, list);
		}
	}

	private static readonly string s_SaveName = "quicksave.peak";

	private static SaveData _loadedData;

	private static bool _hasLoadedData;

	public static bool ShouldUseSaveData;

	public static RunProgress SavedRun => _loadedData.run;

	public static ReconnectData SavedHostState { get; private set; }

	private static string SavePath => Path.Join((ReadOnlySpan<char>)Application.persistentDataPath, (ReadOnlySpan<char>)s_SaveName);

	public static bool Exists => File.Exists(SavePath);

	public static FileInfo SaveFile
	{
		get
		{
			FileInfo fileInfo = new FileInfo(SavePath);
			DirectoryInfo? directory = fileInfo.Directory;
			if (directory != null)
			{
				directory.Create();
				return fileInfo;
			}
			return fileInfo;
		}
	}

	private static SaveData LoadedData
	{
		get
		{
			if (!_hasLoadedData)
			{
				LoadSaveData();
			}
			return _loadedData;
		}
	}

	public static bool SpawnHistoryIsValid
	{
		get
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			if (Ext.IsNullOrEmpty(LoadedData.rawAppVersion))
			{
				return false;
			}
			BuildVersion val = new BuildVersion(LoadedData.rawAppVersion, "???");
			BuildVersion val2 = new BuildVersion(Application.version, "???");
			return val.MinorVersion == val2.MinorVersion;
		}
	}

	public static string SavedRunId => LoadedData.run.runId;

	private static void LoadSaveData(Action<bool> onLoaded = null)
	{
		if (!Exists)
		{
			Debug.Log((object)"Can't load save data because it doesn't exist.");
			onLoaded?.Invoke(obj: false);
			return;
		}
		try
		{
			_loadedData = JsonUtility.FromJson<SaveData>(File.ReadAllText(SaveFile.FullName));
			_hasLoadedData = true;
			onLoaded?.Invoke(obj: true);
		}
		catch (Exception value)
		{
			Console.WriteLine(value);
			onLoaded?.Invoke(obj: false);
		}
	}

	public static void SaveNow()
	{
		Debug.Log((object)("Saving game to app data folder as " + s_SaveName));
		try
		{
			Singleton<ReconnectHandler>.Instance.UpdateForAllCharacters();
			string contents = JsonUtility.ToJson((object)SaveData.Create());
			File.WriteAllText(SaveFile.FullName, contents);
		}
		catch (Exception arg)
		{
			Console.WriteLine($"Failed to create save file: {arg}");
			throw;
		}
	}

	public static void TryLoadSave(Action<bool> onLoaded = null)
	{
		try
		{
			LoadSaveData((bool success) =>
			{
				if (!CheckVersion())
				{
					Debug.LogWarning((object)"Save data was from a previous incompatible version! Have to just destroy it.");
					DestroySaveData();
					onLoaded?.Invoke(obj: false);
				}
				try
				{
					string text = _loadedData.run.levelName.Split('_').Last();
					Debug.Log((object)("Got QuickSave Level Index " + text + ", loading related asset bundle"));
					GameHandler.GetService<MapBundleService>().LoadBundlesNearestIndex(int.Parse(text));
					GameHandler.GetService<MapBundleService>().MarkQuickSaved(int.Parse(text), isQuickSave: true);
				}
				catch (Exception ex2)
				{
					Debug.LogError((object)("Failed load bundles " + ex2.Message));
				}
				onLoaded?.Invoke(success);
			});
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
			onLoaded?.Invoke(obj: false);
		}
		static bool CheckVersion()
		{
			if (_loadedData.version != 4)
			{
				return false;
			}
			return true;
		}
	}

	private static void PopulateHostData(PlayerRunData hostRecord)
	{
		Singleton<AchievementManager>.Instance.InitRunBasedValues(hostRecord.GetAchievementProgress());
		SavedHostState = hostRecord.GetReconnectData();
		if (!SavedHostState.isValid)
		{
			Debug.LogError((object)"Our quicksave didn't have the host player's state in it! That's messed UP");
		}
		MapHandler.JumpToSegment(SavedRun.biomeReached);
	}

	public static void PopulateMapAndPlayerStates()
	{
		if (LoadedData.run.LobbyType == LobbyMode.Offline)
		{
			if (LoadedData.playerSaves.Count != 1)
			{
				Debug.LogError((object)($"We have an offline save but there are {LoadedData.playerSaves.Count} player records in it." + "That's NOT POSSIBLE!!!!"));
			}
			PopulateHostData(LoadedData.playerSaves[0]);
			return;
		}
		foreach (PlayerRunData playerSafe in _loadedData.playerSaves)
		{
			string text = PlatformManager.Platform.UserID.ToString();
			if (text.Length != 64)
			{
				text = Utilities.GetSha256Hash(text);
			}
			if (playerSafe.HashedUserId == text)
			{
				PopulateHostData(playerSafe);
			}
			else
			{
				Singleton<ReconnectHandler>.Instance.PopulateReconnectRecord(playerSafe.HashedUserId, playerSafe.GetReconnectData(), playerSafe.GetAchievementProgress());
			}
		}
	}

	public static void FinalizeRunSetup()
	{
		RunManager.SetUpFromQuicksave(Guid.Parse(SavedRunId), SavedRun.runTimer);
		DayNightManager.instance.dayCount = SavedRun.day;
		DayNightManager.instance.timeOfDay = SavedRun.timeOfDay;
		ShouldUseSaveData = false;
		_loadedData = default;
		_hasLoadedData = false;
	}

	public static void DestroySaveData()
	{
		Debug.Log((object)"Destroying old save!");
		ShouldUseSaveData = false;
		if (File.Exists(SavePath))
		{
			File.Delete(SavePath);
		}
		_loadedData = default;
		_hasLoadedData = false;
	}

	public static void LoadSavedGameScene()
	{
		Ascents.currentAscent = LoadedData.run.ascent;
		GameUtils.ApplySerializedRunSettings(LoadedData.runSettings);
		if (LoadedData.run.LobbyType == LobbyMode.Offline)
		{
			Debug.Log((object)"Attempting to load offline quicksave");
			RetrievableResourceSingleton<LoadingScreenHandler>.Instance.Load(LoadingScreen.LoadingScreenType.Basic, null, OfflineLoadRoutine());
			return;
		}
		Debug.Log((object)"Attempting to recreate lobby from quicksave");
		GameHandler.AddStatus<SceneSwitchingStatus>(new SceneSwitchingStatus());
		string levelName = _loadedData.run.levelName;
		Debug.Log((object)("Begin scene load RPC: " + levelName));
		RetrievableResourceSingleton<LoadingScreenHandler>.Instance.Load(LoadingScreen.LoadingScreenType.Basic, null, RetrievableResourceSingleton<LoadingScreenHandler>.Instance.LoadSceneProcess(levelName, networked: true, yieldForCharacterSpawn: true, 0f));
		static IEnumerator OfflineLoadRoutine()
		{
			yield return MainMenu.DisconnectForOfflineMode();
			yield return RetrievableResourceSingleton<LoadingScreenHandler>.Instance.LoadSceneProcess(LoadedData.run.levelName, networked: false, yieldForCharacterSpawn: true);
		}
	}
}
