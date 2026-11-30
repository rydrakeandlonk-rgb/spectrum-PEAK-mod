using System;
using System.Collections;
using System.Linq;
using System.Text;
using Peak.Network;
using Photon.Pun;
using Photon.Realtime;
using Portningsbolaget;
using Portningsbolaget.EOSCommon;
using Portningsbolaget.Photon;
using Portningsbolaget.Platforms;
using Portningsbolaget.Utilities;
using Unity.Multiplayer.PlayMode;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zorro.Core;
using Zorro.Core.CLI;
using Zorro.Settings;
using Zorro.UI.Modal;

public class NetworkConnector : MonoBehaviourPunCallbacks
{
	private Coroutine keepSettingLobbyDataCoroutine;

	private static NetworkConnector Instance;

	private static string rejoinScene = "Title";

	private const string k_SteamLobbyIdKey = "csid";

	private static bool UsingEditorBootstrapping
	{
		get
		{
			if (!CurrentPlayer.Tags.Contains("Client") && (!CurrentPlayer.Tags.Contains("Player1") || PhotonNetwork.IsConnected))
			{
				return CurrentConnectionState is DefaultConnectionState;
			}
			return true;
		}
	}

	public static ConnectionState CurrentConnectionState => ((StateMachine<ConnectionState>)GameHandler.GetService<ConnectionService>().StateMachine).CurrentState;

	public static bool IsInitialized { get; private set; }

	public static bool ReadyToHostOrJoinRoom
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Invalid comparison between Unknown and I4
			if (IsInitialized && (int)PhotonNetwork.NetworkClientState == 15)
			{
				return !(CurrentConnectionState is DefaultConnectionState);
			}
			return false;
		}
	}

	public static void ChangeConnectionState<T>() where T : ConnectionState
	{
		((StateMachine<ConnectionState>)GameHandler.GetService<ConnectionService>().StateMachine).SwitchState<T>(false);
	}

	private void Awake()
	{
		if ((Object)(object)Instance != (Object)null)
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
		else
		{
			Instance = this;
		}
	}

	private void Start()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		ConnectionState currentState = ((StateMachine<ConnectionState>)GameHandler.GetService<ConnectionService>().StateMachine).CurrentState;
		Scene activeScene = SceneManager.GetActiveScene();
		Debug.Log((object)("Network Connector is starting in scene: " + activeScene.name + ". \n" + $"State is currently {((object)currentState).GetType()}."));
		UserManager.OnSanctionsChanged = (Action)Delegate.Combine(UserManager.OnSanctionsChanged, new Action(OnSanctionsChanged));
		OnSanctionsChanged();
		if (currentState is InRoomState)
		{
			foreach (Player allPlayer in PlayerHandler.GetAllPlayers())
			{
				allPlayer.hasClosedEndScreen = false;
			}
			if (PhotonNetwork.IsMasterClient)
			{
				GameHandler.GetService<SteamLobbyHandler>().SetLobbyData();
			}
			if (keepSettingLobbyDataCoroutine == null)
			{
				keepSettingLobbyDataCoroutine = ((MonoBehaviour)this).StartCoroutine(KeepSettingLobbyData());
			}
			IsInitialized = true;
			return;
		}
		IsInitialized = true;
		if (ReadyToHostOrJoinRoom)
		{
			HandleConnectionState(CurrentConnectionState);
		}
		else if (PhotonNetwork.OfflineMode)
		{
			NetworkingUtilities.JoinDummyRoom();
		}
		else if (currentState is ChangeRoomState)
		{
			LeaveRoom();
		}
		else if (!UsingEditorBootstrapping)
		{
			Debug.LogError((object)"NetworkConnector is initialized, but it can't connect to a room! Something is wrong. Dumping Networking state.", (Object)(object)this);
			PrintNetworkStates();
		}
	}

	private void OnDestroy()
	{
		IsInitialized = false;
		UserManager.OnSanctionsChanged = (Action)Delegate.Remove(UserManager.OnSanctionsChanged, new Action(OnSanctionsChanged));
	}

	private void OnSanctionsChanged()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected I4, but got Unknown
		Sanction mostSevereSanction = UserManager.GetMostSevereSanction();
		SanctionAction action = mostSevereSanction.Action;
		switch ((int)action)
		{
		case 2:
			Debug.Log((object)"User have GameAccessBan sanction and are not allowed to game. Disconnecting.");
			LoadingScreenHandler.KillCurrentLoadingScreen();
			Disconnect();
			break;
		case 1:
			if (!PhotonNetwork.OfflineMode)
			{
				Debug.Log((object)"User have MatchmakingBan sanction and are not allowed to play online. Disconnecting.");
				LoadingScreenHandler.KillCurrentLoadingScreen();
				Disconnect();
			}
			break;
		case 0:
			break;
		}
	}

	private static void HandleConnectionState(ConnectionState state)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (state is HostState hostState)
		{
			RoomOptions val = NetworkingUtilities.HostRoomOptions();
			if (!CurrentPlayer.Tags.Contains("Player1"))
			{
				hostState.RoomName = Utilities.CreateRandomName(PhotonNetwork.CloudRegion, PlatformUtility.CurrentPlatform, ModUtility.UsingMods, true);
			}
			Debug.Log((object)("Attempting to create room with name " + hostState.RoomName + " in region " + PhotonNetwork.CloudRegion));
			PhotonNetwork.CreateRoom(hostState.RoomName, val, (TypedLobby)null, (string[])null);
		}
		else if (state is JoinSpecificRoomState joinSpecificRoomState)
		{
			Debug.Log((object)("$Connecting to specific region: " + joinSpecificRoomState.RegionToJoin + " with app ID " + PhotonNetwork.PhotonServerSettings.AppSettings.AppIdRealtime + ". Is currently connected to: " + PhotonNetwork.CloudRegion));
			if (PhotonNetwork.CloudRegion != joinSpecificRoomState.RegionToJoin && !string.IsNullOrEmpty(joinSpecificRoomState.RegionToJoin))
			{
				Debug.Log((object)("Changing regions from " + PhotonNetwork.CloudRegion + " and reconnecting to " + joinSpecificRoomState.RegionToJoin));
				PhotonNetwork.Disconnect();
				PhotonNetwork.ConnectToRegion(joinSpecificRoomState.RegionToJoin);
			}
			else
			{
				Debug.Log((object)("Joining specific room: " + joinSpecificRoomState.RoomName));
				PhotonNetwork.JoinRoom(joinSpecificRoomState.RoomName, (string[])null);
			}
		}
		else if (state is DisconnectingState || state is ChangeRoomState)
		{
			if (NetCode.Matchmaking.InLobby)
			{
				NetCode.Matchmaking.LeaveLobby();
			}
			PhotonNetwork.Disconnect();
		}
		else
		{
			Debug.LogWarning((object)$"No logic for handling state {((object)CurrentConnectionState).GetType()}");
		}
	}

	private IEnumerator KeepSettingLobbyData()
	{
		while (PhotonNetwork.InRoom)
		{
			if (GameHandler.GetService<SteamLobbyHandler>().InSteamLobby() && PhotonNetwork.IsMasterClient)
			{
				GameHandler.GetService<SteamLobbyHandler>().SetLobbyData();
			}
			yield return (object)new WaitForSecondsRealtime(100f);
		}
	}

	public override void OnConnectedToMaster()
	{
		if (!UsingEditorBootstrapping)
		{
			PrintNetworkStates();
		}
		HandleConnectionState(CurrentConnectionState);
	}

	[ConsoleCommand(true)]
	public static void PrintNetworkStates()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<color=#" + ColorUtility.ToHtmlStringRGBA(Color.magenta) + ">[[[ DUMPING NETWORK STATES ]]]</color>");
		stringBuilder.AppendLine($"Services || Connection: {((object)CurrentConnectionState).GetType()} " + "| SteamLobby.LobbyID: " + GameHandler.GetService<SteamLobbyHandler>()?.CurrentLobbyID);
		stringBuilder.AppendLine($"NetworkConnector || Initialized: {IsInitialized} | Ready: {ReadyToHostOrJoinRoom}");
		stringBuilder.Append($"PhotonNetwork || Connected: {PhotonNetwork.IsConnected} | Ready: {PhotonNetwork.IsConnectedAndReady} " + "| ClientState: " + Enum.GetName(typeof(ClientState), PhotonNetwork.NetworkClientState));
		Debug.Log((object)stringBuilder.ToString());
	}

	public override void OnLeftRoom()
	{
		((MonoBehaviourPunCallbacks)this).OnLeftRoom();
		SceneManager.LoadScene(rejoinScene);
		rejoinScene = "Title";
	}

	public override void OnCreatedRoom()
	{
		((MonoBehaviourPunCallbacks)this).OnCreatedRoom();
		((StateMachine<ConnectionState>)GameHandler.GetService<ConnectionService>().StateMachine).SwitchState<InRoomState>(false);
		if (NetCode.Matchmaking.InLobby)
		{
			SteamLobbyHandler service = GameHandler.GetService<SteamLobbyHandler>();
			if (PhotonNetwork.IsMasterClient)
			{
				service.SetLobbyData();
				NetCode.Session.SetCustomProperty("csid", service.CurrentLobbyID);
			}
			if (keepSettingLobbyDataCoroutine == null)
			{
				keepSettingLobbyDataCoroutine = ((MonoBehaviour)this).StartCoroutine(KeepSettingLobbyData());
			}
		}
	}

	public override void OnCreateRoomFailed(short returnCode, string message)
	{
		((MonoBehaviourPunCallbacks)this).OnCreateRoomFailed(returnCode, message);
		Debug.LogError((object)$"Failed to create Photon Room, code: {returnCode}, message: {message}");
	}

	public override void OnDisconnected(DisconnectCause cause)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected Obj, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		//IL_00b1: Expected Obj, but got Unknown
		((MonoBehaviourPunCallbacks)this).OnDisconnected(cause);
		if (!PhotonNetwork.OfflineMode && (int)cause != 17 && !(CurrentConnectionState is DisconnectingState))
		{
			Debug.LogError((object)$"Disconnected from Photon Server: {cause}");
			ChangeConnectionState<DefaultConnectionState>();
			Modal.OpenModal((HeaderModalOption)new DefaultHeaderModalOption(LocalizedText.GetText("MODAL_DISCONNECTEDPHOTON_TITLE"), LocalizedText.GetText("MODAL_DISCONNECTEDPHOTON_BODY").Replace("#", ((object)cause/*cast due to constrained. prefix*/).ToString())), (ModalContentOption)new ModalButtonsOption(new Option[1]
			{
				new Option(LocalizedText.GetText("OK"), (Action)(() =>
				{
					SceneManager.LoadScene("Title");
				}))
			}), (Action)null);
		}
	}

	public override void OnJoinRoomFailed(short returnCode, string message)
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected Obj, but got Unknown
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected Obj, but got Unknown
		//IL_0112: Expected Obj, but got Unknown
		if (CurrentPlayer.Tags.Contains("Client") && message != "KICKED" && CurrentConnectionState is JoinSpecificRoomState joinSpecificRoomState)
		{
			Debug.Log((object)("Failed to join " + joinSpecificRoomState.RoomName + " (" + message + "). Attempting again"));
			HandleConnectionState(CurrentConnectionState);
			return;
		}
		((MonoBehaviourPunCallbacks)this).OnJoinRoomFailed(returnCode, message);
		if (message == "KICKED")
		{
			ChangeConnectionState<KickedState>();
			return;
		}
		Debug.LogError((object)$"Failed to join Photon Room, code: {returnCode}, message: {message}");
		((StateMachine<ConnectionState>)GameHandler.GetService<ConnectionService>().StateMachine).SwitchState<DefaultConnectionState>(false);
		Modal.OpenModal((HeaderModalOption)new DefaultHeaderModalOption(LocalizedText.GetText("MODAL_FAILEDPHOTON_TITLE"), $"[{returnCode}] {message}"), (ModalContentOption)new ModalButtonsOption(new Option[1]
		{
			new Option(LocalizedText.GetText("OK"), (Action)(() =>
			{
				SceneManager.LoadScene("Title");
			}))
		}), (Action)null);
	}

	public override void OnJoinRandomFailed(short returnCode, string message)
	{
		((MonoBehaviourPunCallbacks)this).OnJoinRandomFailed(returnCode, message);
		Debug.LogError((object)$"Failed to join Random Photon Room, code: {returnCode}, message: {message}");
	}

	public override void OnJoinedRoom()
	{
		if ((Object)(object)Character.localCharacter != (Object)null)
		{
			Debug.Log((object)$"On Joined Photon Room. UserId:{((MonoBehaviourPun)Character.localCharacter).photonView.Owner.UserId}, rejoined: {((MonoBehaviourPun)Character.localCharacter).photonView.Owner.HasRejoined}");
		}
		else
		{
			Debug.Log((object)("Just joined Photon Room: " + PhotonNetwork.CurrentRoom.Name + ". No Character"));
		}
		if (!NetCode.Session.IsHost && !NetCode.Matchmaking.InLobby && NetCode.Session.TryGetCustomProperty("csid", out var value) && !GameHandler.GetService<SteamLobbyHandler>().TryJoinLobbyDuringSession(value))
		{
			Debug.LogError((object)("Failed to fetch a valid Steam lobby code for current room: " + NetCode.Session.RoomName + "! Steam invites will be broken!"));
		}
		((StateMachine<ConnectionState>)GameHandler.GetService<ConnectionService>().StateMachine).SwitchState<InRoomState>(false);
	}

	private void SwapRegionAuthentication(string regionToAuthenticateIn)
	{
		((MonoBehaviour)this).StartCoroutine(PhotonAuthManager.PhotonAuth.Authenticate((Action<bool>)((bool authenticated) =>
		{
			if (authenticated)
			{
				PhotonNetwork.ConnectToRegion(regionToAuthenticateIn);
			}
		})));
	}

	public override void OnPlayerEnteredRoom(Player player)
	{
		Debug.Log((object)(player.NickName + " entered the room"));
		CheckCrossPlay(player);
	}

	private void HandlePlatformActivity()
	{
	}

	private void CheckCrossPlay(Player player)
	{
		PhotonUtility.CheckCrossPlay((Action<bool>)((bool crossplay) =>
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			if (crossplay)
			{
				PlatformFamily item = Utilities.CodeToPlatformModState(PhotonNetwork.CurrentRoom.Name[1]).Item1;
				PlatformManager.Platform.CanCrossPlay(item, (Action<bool>)((bool allowed) =>
				{
					//IL_0025: Unknown result type (might be due to invalid IL or missing references)
					//IL_002b: Invalid comparison between Unknown and I4
					if (allowed && GameHandler.Instance?.SettingsHandler != null)
					{
						allowed = (int)((EnumSetting<OffOnMode>)(object)GameHandler.Instance.SettingsHandler.GetSetting<CrossPlatformSetting>()).Value == 1;
					}
					if (!allowed)
					{
						((MonoBehaviour)this).StartCoroutine(PrepareForCrossplayModal(player));
					}
				}));
			}
		}));
		static IEnumerator PrepareForCrossplayModal(Player target)
		{
			WaitForSeconds delay = new WaitForSeconds(0.5f);
			Character character;
			while (!PlayerHandler.TryGetCharacter(target.ActorNumber, out character))
			{
				yield return delay;
			}
			ShowCrossplayModal();
		}
	}

	private static void ShowCrossplayModal()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected Obj, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected Obj, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected Obj, but got Unknown
		bool host = PhotonNetwork.IsMasterClient;
		string text = LocalizedText.GetText("CROSSPLAY");
		string text2 = (host ? LocalizedText.GetText("CROSSPLAYKICK") : LocalizedText.GetText("CROSSPLAYLEAVE"));
		text2 = LocalizedText.GetText("CANTCROSSPLAY") + "\n" + text2;
		ModalButtonsOption val = new ModalButtonsOption(new Option[1]
		{
			new Option(LocalizedText.GetText("OK"), (Action)null)
		});
		Modal.OpenModal((HeaderModalOption)new DefaultHeaderModalOption(text, text2), (ModalContentOption)(object)val, (Action)(() =>
		{
			if (host)
			{
				PhotonUtility.GetAllCrossPlatformPlayers((Action<Player[]>)((Player[] players) =>
				{
					for (int i = 0; i < players.Length; i++)
					{
						PlayerHandler.Kick(players[i].ActorNumber);
					}
				}));
			}
			else
			{
				Disconnect();
			}
		}));
	}

	private static void Disconnect()
	{
		Player.LeaveCurrentGame();
		((StateMachine<ConnectionState>)GameHandler.GetService<ConnectionService>().StateMachine).SwitchState<DisconnectingState>(false);
		Debug.Log((object)"Leaving Photon room and returning to main menu");
		LeaveRoom();
	}

	public static void LeaveRoom()
	{
		HandleConnectionState(CurrentConnectionState);
	}
}
