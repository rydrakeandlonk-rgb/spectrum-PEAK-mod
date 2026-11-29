using System;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zorro.Core;

public class LoadingScreenHandler : RetrievableResourceSingleton<LoadingScreenHandler>
{
	private LoadingScreen _lastActiveLoadingScreen;

	public static Action<string> OnLoadingDone;

	public static Action<string> OnLoadingStart;

	public LoadingScreen loadingScreenPrefabBasic;

	public LoadingScreen loadingScreenPrefabPlane;

	public LoadingScreen loadingScreenPrefabWhite;

	public LoadingScreen loadingScreenPrefabWhiteInstant;

	private static bool _loading;

	private Dictionary<LoadingScreen.LoadingScreenType, LoadingScreen> loadingScreens;

	public static bool loading
	{
		get
		{
			return _loading;
		}
		private set
		{
			if (!value && (Object)(object)RetrievableResourceSingleton<LoadingScreenHandler>.Instance._lastActiveLoadingScreen != (Object)null)
			{
				Debug.Log((object)"Stopped loading without first destroying loading screen");
			}
			_loading = value;
		}
	}

	public static void KillCurrentLoadingScreen()
	{
		if (Object.op_Implicit((Object)(object)RetrievableResourceSingleton<LoadingScreenHandler>.Instance._lastActiveLoadingScreen))
		{
			Object.Destroy((Object)(object)((Component)RetrievableResourceSingleton<LoadingScreenHandler>.Instance._lastActiveLoadingScreen).gameObject);
		}
	}

	private void Awake()
	{
		loadingScreens = new Dictionary<LoadingScreen.LoadingScreenType, LoadingScreen>
		{
			{
				LoadingScreen.LoadingScreenType.Basic,
				loadingScreenPrefabBasic
			},
			{
				LoadingScreen.LoadingScreenType.Plane,
				loadingScreenPrefabPlane
			},
			{
				LoadingScreen.LoadingScreenType.White,
				loadingScreenPrefabWhite
			},
			{
				LoadingScreen.LoadingScreenType.WhiteInstant,
				loadingScreenPrefabWhiteInstant
			},
			{
				LoadingScreen.LoadingScreenType.PhotonDriven,
				loadingScreenPrefabBasic
			}
		};
		Object.DontDestroyOnLoad((Object)(object)this);
	}

	public LoadingScreen GetLoadingScreenPrefab(LoadingScreen.LoadingScreenType type)
	{
		return loadingScreens[type];
	}

	public void Load(LoadingScreen.LoadingScreenType type, Action runAfter, params IEnumerator[] processes)
	{
		GameHandler.ClearStatus<EndScreenStatus>();
		if (!loading)
		{
			((MonoBehaviour)this).StartCoroutine(LoadingRoutine(type, runAfter, type != LoadingScreen.LoadingScreenType.PhotonDriven, processes));
		}
		else
		{
			Debug.LogError((object)"Tried to load while already loading! If this happens a lot it's likely an issue!");
		}
	}

	public void LoadWithoutDisablingQueue(LoadingScreen.LoadingScreenType type, Action runAfter, params IEnumerator[] processes)
	{
		GameHandler.ClearStatus<EndScreenStatus>();
		if (!loading)
		{
			((MonoBehaviour)this).StartCoroutine(LoadingRoutine(type, runAfter, disableMessageQueue: false, processes));
		}
		else
		{
			Debug.LogError((object)"Tried to load while already loading! If this happens a lot it's likely an issue!");
		}
	}

	private IEnumerator LoadingRoutine(LoadingScreen.LoadingScreenType type, Action runAfter, bool disableMessageQueue, params IEnumerator[] processes)
	{
		if (disableMessageQueue)
		{
			PhotonNetwork.IsMessageQueueRunning = false;
		}
		Action<string> onLoadingStart = OnLoadingStart;
		Scene activeScene;
		if (onLoadingStart != null)
		{
			activeScene = SceneManager.GetActiveScene();
			onLoadingStart(activeScene.name);
		}
		loading = true;
		LoadingScreen loadingScreenPrefab = GetLoadingScreenPrefab(type);
		_lastActiveLoadingScreen = Object.Instantiate<LoadingScreen>(loadingScreenPrefab, Vector3.zero, Quaternion.identity);
		yield return ((MonoBehaviour)this).StartCoroutine(_lastActiveLoadingScreen.LoadingRoutine(runAfter, processes));
		loading = false;
		if (disableMessageQueue)
		{
			PhotonNetwork.IsMessageQueueRunning = true;
		}
		Action<string> onLoadingDone = OnLoadingDone;
		if (onLoadingDone != null)
		{
			activeScene = SceneManager.GetActiveScene();
			onLoadingDone(activeScene.name);
		}
	}

	public IEnumerator LoadSceneProcess(string sceneName, bool networked, bool yieldForCharacterSpawn = false, float extraYieldTimeOnEnd = 3f)
	{
		if (networked && PhotonNetwork.IsMasterClient)
		{
			yield return LoadSceneProcessNetworked(sceneName, yieldForCharacterSpawn, extraYieldTimeOnEnd);
		}
		else
		{
			yield return LoadSceneProcessOffline(sceneName, yieldForCharacterSpawn, extraYieldTimeOnEnd);
		}
	}

	private IEnumerator LoadSceneProcessNetworked(string sceneName, bool yieldForCharacterSpawn, float extraYieldTimeOnEnd)
	{
		GlobalEvents.TriggerOnBeforeSceneLoad(sceneName);
		GlobalEvents.OnBeforeSceneLoad = null;
		yield return EnsureBundleLoaded(sceneName);
		yield return null;
		PhotonNetwork.LoadLevel(sceneName);
		float timeout = 5f;
		while ((timeout > 0f && PhotonNetwork.LevelLoadingProgress == 0f) || PhotonNetwork.LevelLoadingProgress >= 1f)
		{
			timeout -= Time.unscaledDeltaTime;
			yield return null;
		}
		Debug.Log((object)$"Waited {5f - timeout} for level to start loading. Progress: {PhotonNetwork.LevelLoadingProgress}");
		if ((Object)(object)DayNightManager.instance != (Object)null)
		{
			DayNightManager.instance.specialDaySunBlend = 0f;
			DayNightManager.instance.specialDaySkyBlend = 0f;
		}
		float tic = Time.realtimeSinceStartup;
		while (PhotonNetwork.LevelLoadingProgress < 1f)
		{
			yield return null;
		}
		Debug.Log((object)$"Level took {Time.realtimeSinceStartup - tic} seconds to start loading.");
		PhotonNetwork.IsMessageQueueRunning = true;
		tic = Time.realtimeSinceStartup;
		while ((int)PhotonNetwork.NetworkClientState == 6)
		{
			yield return null;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (Mathf.Approximately(0f, realtimeSinceStartup - tic))
		{
			Debug.Log((object)"We were connected to game server before level finished loading.");
		}
		Debug.Log((object)$"Needed to wait {realtimeSinceStartup - tic} additional seconds for Photon to connect to game server.");
		if (yieldForCharacterSpawn)
		{
			yield return WaitForCharacterSpawn();
		}
		yield return (object)new WaitForSecondsRealtime(extraYieldTimeOnEnd);
	}

	private IEnumerator EnsureBundleLoaded(string sceneName)
	{
		Debug.Log((object)("Ensuring " + sceneName + " has related asset bundle loaded."));
		int num = -1;
		try
		{
			num = int.Parse(sceneName.Split('_')[1]);
		}
		catch (Exception)
		{
			Debug.Log((object)("Scene name [" + sceneName + "] is not of the format 'Map_X' where X is the map index. Skipping."));
		}
		if (num == -1)
		{
			yield return null;
			yield break;
		}
		MapBundleService service = GameHandler.GetService<MapBundleService>();
		MapBundleService.MapBundleData bundle = service.LoadBundlesNearestIndex(num);
		if (bundle == null)
		{
			yield return null;
			yield break;
		}
		yield return (object)new WaitUntil((Func<bool>)(() => !bundle.Loading));
	}

	private IEnumerator LoadSceneProcessOffline(string sceneName, bool yieldForCharacterSpawn, float extraYieldTimeOnEnd)
	{
		yield return EnsureBundleLoaded(sceneName);
		AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
		if (!operation.isDone)
		{
			Debug.Log((object)"Waiting for scene loading...");
		}
		while (!operation.isDone)
		{
			yield return null;
		}
		if ((int)PhotonNetwork.NetworkClientState == 6)
		{
			Debug.Log((object)"Waiting while connecting...");
		}
		else
		{
			Debug.Log((object)"Scene load complete and no need to wait for Photon connect.");
		}
		while ((int)PhotonNetwork.NetworkClientState == 6)
		{
			yield return null;
		}
		if (yieldForCharacterSpawn)
		{
			yield return WaitForCharacterSpawn();
		}
		yield return (object)new WaitForSecondsRealtime(extraYieldTimeOnEnd);
	}

	public static IEnumerator WaitForCharacterSpawn(float timeout = 200f)
	{
		if (!PhotonNetwork.IsMessageQueueRunning)
		{
			Debug.LogWarning((object)"OOPS! Message queue was disabled. We'll need that to receive our spawn request");
			PhotonNetwork.IsMessageQueueRunning = true;
		}
		Debug.Log((object)"Level loaded and Photon connected! Just waiting for Character to spawn...");
		float tic = Time.realtimeSinceStartup;
		while (!Object.op_Implicit((Object)(object)Character.localCharacter) || !PhotonNetwork.InRoom)
		{
			if (Time.realtimeSinceStartup - tic > timeout)
			{
				Debug.LogError((object)$"Waited to spawn for {timeout} seconds and it didn't happen. Giving up");
				yield break;
			}
			yield return null;
		}
		yield return null;
		if (Character.localCharacter.data.dead)
		{
			yield return (object)new WaitForSeconds(4f);
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		Debug.Log((object)$"It took {realtimeSinceStartup - tic} seconds for player's local character to spawn.");
	}
}
