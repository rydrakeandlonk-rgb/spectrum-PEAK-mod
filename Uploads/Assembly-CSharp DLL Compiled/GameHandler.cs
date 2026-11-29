using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Peak;
using Peak.Network;
using Photon.Pun;
using Portningsbolaget.Photon;
using Portningsbolaget.Platforms;
using Portningsbolaget.Utilities;
using Unity.Multiplayer.PlayMode;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zorro.ControllerSupport;
using Zorro.Core;
using Zorro.Core.CLI;
using Zorro.Settings;
using Zorro.UI.Modal;

[DefaultExecutionOrder(-100)]
public class GameHandler : MonoBehaviour
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitForInitialization_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AwaitableAsyncMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				if (num != 0)
				{
					goto IL_006c;
				}
				Awaiter val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_0065;
				IL_0065:
				val.GetResult();
				goto IL_006c;
				IL_006c:
				if (!Instance.m_initialized)
				{
					val = Awaitable.NextFrameAsync(default(CancellationToken)).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitOnCompleted<Awaiter, _003CWaitForInitialization_003Ed__35>(ref val, ref this);
						return;
					}
					goto IL_0065;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private static GameHandler _instance;

	private Dictionary<Type, GameService> m_gameServices;

	private bool m_initialized;

	private Dictionary<Type, GameStatus> m_gameStatus;

	public static GameHandler Instance => _instance;

	public SettingsHandler SettingsHandler { get; private set; }

	public static bool PlayersHaveLeftShore
	{
		get
		{
			if (IsOnIsland)
			{
				if (Singleton<MapHandler>.Instance.GetCurrentSegment() == Segment.Beach)
				{
					return OrbFogHandler.IsFoggingCurrentSegment;
				}
				return true;
			}
			return false;
		}
	}

	public static bool IsOnIsland
	{
		get
		{
			if ((Object)(object)Instance != (Object)null)
			{
				return MapHandler.Exists;
			}
			return false;
		}
	}

	public static bool IsOnDeveloperIsland
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			if (!Application.isEditor)
			{
				return false;
			}
			Scene activeScene = SceneManager.GetActiveScene();
			string name = activeScene.name;
			if (!name.Contains("Wil"))
			{
				return name.Contains("Island");
			}
			return false;
		}
	}

	public static bool IsOnIslandAndInitialized
	{
		get
		{
			if ((Object)(object)Instance != (Object)null)
			{
				return MapHandler.ExistsAndInitialized;
			}
			return false;
		}
	}

	public static bool Initialized
	{
		get
		{
			if ((Object)(object)Instance != (Object)null)
			{
				return Instance.m_initialized;
			}
			return false;
		}
	}

	public static bool IsInMultiplayerScene
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			return Instance.IsMultiplayerScene(SceneManager.GetActiveScene());
		}
	}

	public static bool IsInGameplayScene
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return IsGameplayScene(SceneManager.GetActiveScene());
		}
	}

	public void Initialize()
	{
		_instance = this;
		Object.DontDestroyOnLoad((Object)(object)((Component)this).gameObject);
		UserManager.Initialize();
		IPlatform platform = PlatformManager.Platform;
		platform.OnJoinedSession = (Action<string, string>)Delegate.Combine(platform.OnJoinedSession, new Action<string, string>(OnJoinedSession));
		IPlatform platform2 = PlatformManager.Platform;
		platform2.OnSignedInStateChanged = (Action<bool>)Delegate.Combine(platform2.OnSignedInStateChanged, new Action<bool>(OnSignedInStateChanged));
	}

	private void OnDestroy()
	{
		foreach (GameService value in m_gameServices.Values)
		{
			value.OnDestroy();
		}
		SceneManager.sceneLoaded -= OnSceneLoaded;
		IPlatform platform = PlatformManager.Platform;
		platform.OnJoinedSession = (Action<string, string>)Delegate.Remove(platform.OnJoinedSession, new Action<string, string>(OnJoinedSession));
		IPlatform platform2 = PlatformManager.Platform;
		platform2.OnSignedInStateChanged = (Action<bool>)Delegate.Remove(platform2.OnSignedInStateChanged, new Action<bool>(OnSignedInStateChanged));
		UserManager.Teardown();
	}

	private bool IsMultiplayerScene(Scene scene)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if (!IsGameplayScene(scene))
		{
			return scene.name.Contains("Airport");
		}
		return true;
	}

	private static bool IsGameplayScene(Scene scene)
	{
		if (!scene.name.Contains("Island"))
		{
			return scene.name.Contains("Level_");
		}
		return true;
	}

	private async void Awake()
	{
		Debug.Log((object)"Initializing GameHandler");
		m_gameStatus = new Dictionary<Type, GameStatus>();
		m_gameServices = new Dictionary<Type, GameService>();
		RetrievableResourceSingleton<InputHandler>.Instance.Initialize((Func<bool>)(() => false), (Func<bool>)(() => !DebugUIHandler.IsOpen));
		NetworkStats networkStats = ((Component)this).gameObject.AddComponent<NetworkStats>();
		RegisterService(new MapBundleService());
		RegisterService(new PlayerHandler());
		RegisterService(new ConnectionService());
		RegisterService(new PersistentPlayerDataService());
		RegisterService(new NextLevelService());
		RegisterService(new RichPresenceService());
		NetCode.Matchmaking.JoinedLobby += OnNewSession;
		NetCode.Matchmaking.LeftLobby += OnNewSession;
		Singleton<DebugUIHandler>.Instance.RegisterPage("Network Stats", (Func<DebugPage>)(() => (DebugPage)(object)new NetworkStatsPage(networkStats)));
		Singleton<DebugUIHandler>.Instance.RegisterPage("Item Instance Datas", (Func<DebugPage>)(() => (DebugPage)(object)new ItemInstanceDataDebugPage()));
		Singleton<DebugUIHandler>.Instance.RegisterPage("Reconnect Data", (Func<DebugPage>)(() => (DebugPage)(object)new ReconnectDataDebugPage()));
		if (!CurrentPlayer.Tags.Contains("NoSteam"))
		{
			RegisterService(new SteamLobbyHandler());
			RegisterService(new SteamAuthTicketService());
			((Component)this).gameObject.AddComponent<SteamManager>();
		}
		SettingsHandler = new SettingsHandler();
		RunSettings.Init();
		SceneManager.sceneLoaded += OnSceneLoaded;
		m_initialized = true;
		Debug.Log((object)"GameHandler initialized successfully!");
	}

	private void SetupMicrophone()
	{
		MicrophoneSetting setting = SettingsHandler.GetSetting<MicrophoneSetting>();
		List<MicrophoneSetting.MicrophoneInfo> choices = setting.GetChoices();
		if (choices == null || choices.Count == 0)
		{
			Debug.Log((object)"[GameHandler] No microphones found during console microphone setup!");
		}
		else
		{
			setting.SetValue(0, (ISettingHandler)(object)SettingsHandler, fromUI: false);
		}
	}

	public void OnNewSession()
	{
		foreach (GameService value in m_gameServices.Values)
		{
			value.ClearSessionData();
		}
	}

	public static void ClearGameplayData()
	{
		if (Object.op_Implicit((Object)(object)Singleton<ReconnectHandler>.Instance))
		{
			Singleton<ReconnectHandler>.Instance.Clear();
		}
		GlobalEvents.ResetAllRunEvents();
		Item.ALL_ITEMS.Clear();
		Item.ALL_ACTIVE_ITEMS.Clear();
		ItemOptimizationManager.ClearSceneData();
	}

	private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		Debug.Log((object)"Clearing stale Scene data!");
		if (!IsInGameplayScene)
		{
			ClearGameplayData();
		}
		foreach (GameService value in m_gameServices.Values)
		{
			value.ClearSceneData();
		}
		if (scene.name == "Title")
		{
			OnNewSession();
		}
	}

	private void RegisterService<T>(T service) where T : GameService
	{
		Type type = service.GetType();
		m_gameServices[type] = service;
	}

	public static T GetService<T>() where T : GameService
	{
		return Instance?.m_gameServices[typeof(T)] as T;
	}

	[AsyncStateMachine(typeof(_003CWaitForInitialization_003Ed__35))]
	public static Awaitable WaitForInitialization()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForInitialization_003Ed__35 obj = default;
		obj._003C_003Et__builder = AwaitableAsyncMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForInitialization_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static T RestartService<T>(T service) where T : GameService, IDisposable
	{
		Type type = service.GetType();
		if (Instance.m_gameServices.ContainsKey(type))
		{
			((T)Instance.m_gameServices[type]).Dispose();
		}
		Instance.m_gameServices[type] = service;
		return service;
	}

	public static void AddStatus<T>(GameStatus status) where T : GameStatus
	{
		Type type = status.GetType();
		Instance.m_gameStatus[type] = status;
		_ = status is SceneSwitchingStatus;
	}

	public static bool TryGetStatus<T>(out T status) where T : GameStatus
	{
		Type typeFromHandle = typeof(T);
		bool flag = Instance.m_gameStatus.TryGetValue(typeFromHandle, out var value);
		status = null;
		if (flag)
		{
			status = value as T;
		}
		return flag;
	}

	public static void ClearStatus<T>() where T : GameStatus
	{
		Type typeFromHandle = typeof(T);
		if (Instance.m_gameStatus.ContainsKey(typeFromHandle))
		{
			Instance.m_gameStatus.Remove(typeFromHandle);
		}
	}

	public static void ClearAllStatuses()
	{
		Instance.m_gameStatus.Clear();
	}

	private void Update()
	{
		SettingsHandler?.Update();
		foreach (GameService value in m_gameServices.Values)
		{
			value.Update();
		}
		PhotonAuthManager.Update();
		PlatformManager.Update();
		if (PhotonNetwork.IsConnected && !PhotonNetwork.OfflineMode)
		{
			UserManager.Tick();
		}
		Debug.ClearDeveloperConsole();
	}

	public void OnJoinedSession(string region, string room)
	{
		((MonoBehaviour)this).StartCoroutine(JoinRoomViaInvite(region, room));
	}

	private IEnumerator JoinRoomViaInvite(string region, string room)
	{
		while (true)
		{
			Scene activeScene = SceneManager.GetActiveScene();
			if (activeScene.name != "Pretitle")
			{
				break;
			}
			yield return (object)new WaitForSeconds(1f);
		}
		bool shouldShowRestrictedMessageAfterCheck = true;
		PlatformManager.CanPlayMultiplayer((Action<RestrictedReason>)((RestrictedReason allowed) =>
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Invalid comparison between Unknown and I4
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Invalid comparison between Unknown and I4
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Invalid comparison between Unknown and I4
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Invalid comparison between Unknown and I4
			if ((int)allowed != 0)
			{
				string text = (((int)allowed == 2) ? "PLAYOFFLINE" : (((int)allowed != 3) ? "MODAL_CANTFINDLOBBY_TITLE" : "PLAYOFFLINE"));
				string id = text;
				text = (((int)allowed == 2) ? "PARENTAL_CONTROL_INFO" : (((int)allowed != 3) ? "MODAL_CANTFINDLOBBY_BODY" : "PARENTAL_CONTROL_INFO"));
				string id2 = text;
				string text2 = LocalizedText.GetText(id);
				string text3 = LocalizedText.GetText(id2);
				if (!Modal.IsOpen & shouldShowRestrictedMessageAfterCheck)
				{
					OpenModal(text2, text3, region, room, continuable: false);
				}
			}
			else
			{
				var (val, usesMods) = Utilities.CodeToPlatformModState(room[1]);
				PlatformManager.CanCrossPlay(val, (Action<bool>)((bool flag) =>
				{
					if (!flag)
					{
						string text4 = LocalizedText.GetText("CROSSPLAY");
						string text5 = LocalizedText.GetText("CANTCROSSPLAY");
						OpenModal(text4, text5, region, room, continuable: false);
					}
					else if (usesMods)
					{
						string text6 = LocalizedText.GetText("MODDEDGAME");
						string text7 = LocalizedText.GetText("MODWARNING");
						OpenModal(text6, text7, region, room, continuable: true);
					}
					else
					{
						JoinRoom(region, room);
					}
				}));
			}
		}));
	}

	private void JoinRoom(string region, string room)
	{
		ConnectionService service = GetService<ConnectionService>();
		if (PhotonNetwork.InRoom)
		{
			ChangeRoomState changeRoomState = ((StateMachine<ConnectionState>)service.StateMachine).SwitchState<ChangeRoomState>(false);
			changeRoomState.RoomName = room.ToUpper();
			changeRoomState.RegionToJoin = region;
			NetworkConnector.LeaveRoom();
		}
		else
		{
			JoinSpecificRoomState joinSpecificRoomState = ((StateMachine<ConnectionState>)service.StateMachine).SwitchState<JoinSpecificRoomState>(false);
			joinSpecificRoomState.RoomName = room.ToUpper();
			joinSpecificRoomState.RegionToJoin = region;
			RetrievableResourceSingleton<LoadingScreenHandler>.Instance.Load(LoadingScreen.LoadingScreenType.Basic, null, RetrievableResourceSingleton<LoadingScreenHandler>.Instance.LoadSceneProcess("Airport", networked: false, yieldForCharacterSpawn: true));
		}
	}

	private void OpenModal(string title, string message, string region, string room, bool continuable)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		ModalButtonsOption val = new ModalButtonsOption(new Option[1] { continuable ? new Option(LocalizedText.GetText("CONTINUE"), (Action)(() =>
		{
			JoinRoom(region, room);
		})) : new Option(LocalizedText.GetText("OK"), (Action)null) });
		Modal.OpenModal((HeaderModalOption)new DefaultHeaderModalOption(title, message), (ModalContentOption)(object)val, (Action)null);
	}

	private void OnSignedInStateChanged(bool isSignedIn)
	{
		if (!isSignedIn && !PhotonNetwork.OfflineMode)
		{
			PhotonNetwork.Disconnect();
		}
	}
}
