using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Peak;
using Photon.Pun;
using Steamworks;
using Unity.Collections;
using Unity.Multiplayer.PlayMode;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zorro.Core;
using Zorro.Core.Serizalization;
using Zorro.UI.Modal;

public class SteamLobbyHandler : GameService
{
	public enum MessageType : byte
	{
		INVALID,
		RequestRoomID,
		RoomID
	}

	private const string PHOTON_REGION_KEY = "PhotonRegion";

	private const string GAME_VERSION_KEY = "PeakVersion";

	private const string CURRENT_SCENE_KEY = "CurrentScene";

	private const string RUN_ID_KEY = "RunId";

	private bool m_isHosting;

	private bool _joiningFromSession;

	private Optionable<CSteamID> m_currentlyFetchingGameVersion;

	private Optionable<CSteamID> m_currentlyRequestingRoomID;

	private Optionable<(CSteamID, string, string)> m_currentlyWaitingForRoomID;

	private Optionable<int> tryingToFetchLobbyDataAttempts = Optionable<int>.None;

	public CSteamID LobbySteamId
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	private static bool HasCheckedSteamLaunchCommand { get; set; }

	public string CurrentLobbyID
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ((object)LobbySteamId/*cast due to constrained. prefix*/).ToString();
		}
	}

	public SteamLobbyHandler()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		Debug.Log((object)"Steam Lobby Handler initialized");
		Callback<LobbyCreated_t>.Create((DispatchDelegate<LobbyCreated_t>)OnLobbyCreated);
		Callback<LobbyEnter_t>.Create((DispatchDelegate<LobbyEnter_t>)OnLobbyEnter);
		Callback<LobbyDataUpdate_t>.Create((DispatchDelegate<LobbyDataUpdate_t>)OnLobbyDataUpdate);
		Callback<LobbyChatMsg_t>.Create((DispatchDelegate<LobbyChatMsg_t>)OnLobbyChat);
		LobbySteamId = CSteamID.Nil;
	}

	public bool TryConsumeLaunchCommandInvite(out CSteamID invite)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		invite = default;
		if (HasCheckedSteamLaunchCommand)
		{
			return false;
		}
		HasCheckedSteamLaunchCommand = true;
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		if (commandLineArgs.Length < 2)
		{
			return false;
		}
		for (int i = 0; i < commandLineArgs.Length - 1; i++)
		{
			if (!(commandLineArgs[i].ToLower() != "+connect_lobby") && ulong.TryParse(commandLineArgs[i + 1], out var result) && result != 0)
			{
				invite = new CSteamID(result);
				return true;
			}
		}
		return false;
	}

	public void CheckForSteamInviteAndConnect()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (HasCheckedSteamLaunchCommand)
		{
			return;
		}
		HasCheckedSteamLaunchCommand = true;
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		if (commandLineArgs.Length < 2)
		{
			return;
		}
		for (int i = 0; i < commandLineArgs.Length - 1; i++)
		{
			if (!(commandLineArgs[i].ToLower() != "+connect_lobby") && ulong.TryParse(commandLineArgs[i + 1], out var result) && result != 0)
			{
				Debug.Log((object)$"Steam invite detected! Attempting to connect to lobby {result}");
				RequestLobbyData(new CSteamID(result));
				break;
			}
		}
	}

	private void OnLobbyEnter(LobbyEnter_t param)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Expected Obj, but got Unknown
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected Obj, but got Unknown
		//IL_0167: Expected Obj, but got Unknown
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		if (m_isHosting)
		{
			m_isHosting = false;
			return;
		}
		if (param.m_EChatRoomEnterResponse != 1)
		{
			_joiningFromSession = false;
			LobbySteamId = CSteamID.Nil;
			return;
		}
		LobbySteamId = new CSteamID(param.m_ulSteamIDLobby);
		Debug.Log((object)("Entered Steam Lobby: " + ((object)LobbySteamId/*cast due to constrained. prefix*/).ToString()));
		if (_joiningFromSession)
		{
			_joiningFromSession = false;
			return;
		}
		string lobbyData = SteamMatchmaking.GetLobbyData(LobbySteamId, "PhotonRegion");
		string lobbyData2 = SteamMatchmaking.GetLobbyData(LobbySteamId, "CurrentScene");
		if (string.IsNullOrEmpty(lobbyData))
		{
			if (tryingToFetchLobbyDataAttempts.IsNone)
			{
				tryingToFetchLobbyDataAttempts = Optionable<int>.Some(1);
			}
			else
			{
				tryingToFetchLobbyDataAttempts = Optionable<int>.Some(tryingToFetchLobbyDataAttempts.Value + 1);
			}
			Debug.LogError((object)$"Failed to get lobby region, attempts: {tryingToFetchLobbyDataAttempts.Value}");
			if (tryingToFetchLobbyDataAttempts.Value < 5)
			{
				LeaveLobby();
				TryJoinLobby(new CSteamID(param.m_ulSteamIDLobby));
				return;
			}
			Debug.LogError((object)"Failed to fetch steam lobby");
			LeaveLobby();
			Modal.OpenModal((HeaderModalOption)new DefaultHeaderModalOption(LocalizedText.GetText("MODAL_CANTJOINLOBBY_TITLE"), LocalizedText.GetText("MODAL_INVALIDLOBBY_BODY")), (ModalContentOption)new ModalButtonsOption(new Option[1]
			{
				new Option(LocalizedText.GetText("OK"), (Action)null)
			}), (Action)null);
		}
		else
		{
			tryingToFetchLobbyDataAttempts = Optionable<int>.None;
			m_currentlyWaitingForRoomID = Optionable<(CSteamID, string, string)>.Some((LobbySteamId, lobbyData2, lobbyData));
		}
	}

	public override void Update()
	{
		base.Update();
		if (m_currentlyWaitingForRoomID.IsSome && m_currentlyRequestingRoomID.IsNone)
		{
			RequestPhotonRoomID();
		}
	}

	private void RequestPhotonRoomID()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (LobbySteamId == CSteamID.Nil)
		{
			Debug.LogError((object)"Not in a lobby");
			return;
		}
		m_currentlyRequestingRoomID = Optionable<CSteamID>.Some(LobbySteamId);
		BinarySerializer val = new BinarySerializer(256, (Allocator)2);
		val.WriteByte((byte)1);
		byte[] array = NativeArrayExtensions.ToByteArray(val.buffer);
		val.Dispose();
		if (!SteamMatchmaking.SendLobbyChatMsg(LobbySteamId, array, array.Length))
		{
			m_currentlyRequestingRoomID = Optionable<CSteamID>.None;
			Debug.LogError((object)"Failed to request Room ID");
		}
		else
		{
			Debug.Log((object)"Requested Room ID");
		}
	}

	private void SendRoomID()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (LobbySteamId == CSteamID.Nil)
		{
			Debug.LogError((object)"Not in a lobby");
			return;
		}
		BinarySerializer val = new BinarySerializer(256, (Allocator)2);
		val.WriteByte((byte)2);
		val.WriteString(PhotonNetwork.CurrentRoom.Name, Encoding.ASCII);
		byte[] array = NativeArrayExtensions.ToByteArray(val.buffer);
		val.Dispose();
		if (!SteamMatchmaking.SendLobbyChatMsg(LobbySteamId, array, array.Length))
		{
			m_currentlyRequestingRoomID = Optionable<CSteamID>.None;
			Debug.LogError((object)"Failed to send Room ID...");
		}
		else
		{
			Debug.Log((object)("Lobby has been requested. Sending " + PhotonNetwork.CurrentRoom.Name));
		}
	}

	private void OnLobbyChat(LobbyChatMsg_t param)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		if (param.m_ulSteamIDLobby != LobbySteamId.m_SteamID)
		{
			Debug.LogError((object)$"Received Chat Message from another lobby: {param.m_ulSteamIDLobby}");
			return;
		}
		if (param.m_ulSteamIDUser == SteamUser.GetSteamID().m_SteamID)
		{
			Debug.Log((object)"Ignoring local chat message");
			return;
		}
		byte[] array = new byte[1024];
		CSteamID val = default;
		EChatEntryType val2 = default;
		if (SteamMatchmaking.GetLobbyChatEntry(LobbySteamId, (int)param.m_iChatID, ref val, array, array.Length, ref val2) <= 0)
		{
			Debug.LogError((object)"Failed to get chat message, no bytes written");
			return;
		}
		BinaryDeserializer val3 = new BinaryDeserializer(ArrayExtensions.ToNativeArray<byte>(array, (Allocator)2));
		MessageType messageType = (MessageType)val3.ReadByte();
		if (messageType == MessageType.INVALID)
		{
			Debug.LogError((object)"Invalid message type");
		}
		else
		{
			HandleMessage(messageType, val3, new CSteamID(param.m_ulSteamIDLobby));
		}
		val3.Dispose();
	}

	private void HandleMessage(MessageType messageType, BinaryDeserializer deserializer, CSteamID lobbyID)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		switch (messageType)
		{
		case MessageType.RequestRoomID:
			if (PhotonNetwork.IsMasterClient && PhotonNetwork.InRoom)
			{
				SendRoomID();
			}
			break;
		case MessageType.RoomID:
		{
			if (m_currentlyRequestingRoomID.IsNone)
			{
				Debug.LogError((object)"Not requesting room id, ignoring...");
				break;
			}
			if (m_currentlyRequestingRoomID.IsSome && m_currentlyRequestingRoomID.Value != lobbyID)
			{
				Debug.LogError((object)"Got room id for wrong lobby");
				break;
			}
			string roomName = deserializer.ReadString(Encoding.ASCII);
			(CSteamID, string, string) value = m_currentlyWaitingForRoomID.Value;
			string text = value.Item2;
			string item = value.Item3;
			m_currentlyRequestingRoomID = Optionable<CSteamID>.None;
			m_currentlyWaitingForRoomID = Optionable<(CSteamID, string, string)>.None;
			if (string.IsNullOrEmpty(text))
			{
				text = "Airport";
				Debug.LogError((object)"Failed to get scene to load, defaulting to airport");
			}
			JoinSpecificRoomState joinSpecificRoomState = ((StateMachine<ConnectionState>)GameHandler.GetService<ConnectionService>().StateMachine).SwitchState<JoinSpecificRoomState>(false);
			joinSpecificRoomState.RoomName = roomName;
			joinSpecificRoomState.RegionToJoin = item;
			if (Modal.IsOpen)
			{
				Debug.LogWarning((object)"Modal was open! Closing it before we start loading.");
				Modal.CloseModal();
			}
			RetrievableResourceSingleton<LoadingScreenHandler>.Instance.Load(LoadingScreen.LoadingScreenType.Basic, null, RetrievableResourceSingleton<LoadingScreenHandler>.Instance.LoadSceneProcess(text, networked: false, yieldForCharacterSpawn: true));
			break;
		}
		}
	}

	internal void RequestLobbyData(CSteamID lobbyId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		//IL_0055: Expected Obj, but got Unknown
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (SteamMatchmaking.RequestLobbyData(lobbyId))
		{
			m_currentlyFetchingGameVersion = Optionable<CSteamID>.Some(lobbyId);
			return;
		}
		Modal.OpenModal((HeaderModalOption)new DefaultHeaderModalOption(LocalizedText.GetText("MODAL_CANTFINDLOBBY_TITLE"), LocalizedText.GetText("MODAL_FAILEDTOFETCH_BODY")), (ModalContentOption)new ModalButtonsOption(new Option[1]
		{
			new Option(LocalizedText.GetText("OK"), (Action)null)
		}), (Action)null);
	}

	private void OnLobbyDataUpdate(LobbyDataUpdate_t param)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected Obj, but got Unknown
		//IL_005b: Expected Obj, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Expected Obj, but got Unknown
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected Obj, but got Unknown
		//IL_0191: Expected Obj, but got Unknown
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		if (param.m_bSuccess != 1)
		{
			Debug.LogError((object)"Failed to fetch lobby data");
			if (!_joiningFromSession)
			{
				Modal.OpenModal((HeaderModalOption)new DefaultHeaderModalOption(LocalizedText.GetText("MODAL_CANTFINDLOBBY_TITLE"), LocalizedText.GetText("MODAL_CANTFINDLOBBY_BODY")), (ModalContentOption)new ModalButtonsOption(new Option[1]
				{
					new Option(LocalizedText.GetText("OK"), (Action)null)
				}), (Action)null);
			}
			m_currentlyFetchingGameVersion = Optionable<CSteamID>.None;
			_joiningFromSession = false;
			return;
		}
		if (_joiningFromSession)
		{
			JoinLobby(new CSteamID(param.m_ulSteamIDLobby));
			return;
		}
		if (!m_currentlyFetchingGameVersion.IsSome || m_currentlyFetchingGameVersion.Value.m_SteamID != param.m_ulSteamIDLobby)
		{
			m_currentlyFetchingGameVersion = Optionable<CSteamID>.None;
			return;
		}
		string lobbyData = SteamMatchmaking.GetLobbyData(m_currentlyFetchingGameVersion.Value, "PeakVersion");
		BuildVersion val = new BuildVersion(Application.version, "???");
		if (lobbyData == val.ToMatchmaking())
		{
			if (PhotonNetwork.InRoom)
			{
				Debug.LogError((object)"Not joining invite because you're already in a room...");
				return;
			}
			JoinLobby(m_currentlyFetchingGameVersion.Value);
		}
		else
		{
			Debug.LogError((object)("Game version mismatch: " + lobbyData));
			string text = LocalizedText.GetText("MODAL_MISMATCH_BODY").Replace("#", lobbyData);
			val = new BuildVersion(Application.version, "???");
			string text2 = text.Replace("&", val.ToMatchmaking());
			Modal.OpenModal((HeaderModalOption)new DefaultHeaderModalOption(LocalizedText.GetText("MODAL_MISMATCH_TITLE"), text2), (ModalContentOption)new ModalButtonsOption(new Option[1]
			{
				new Option(LocalizedText.GetText("OK"), (Action)null)
			}), (Action)null);
		}
		if (m_currentlyFetchingGameVersion.IsSome)
		{
			m_currentlyFetchingGameVersion = Optionable<CSteamID>.None;
		}
	}

	private void JoinLobby(CSteamID lobbyID)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		LeaveLobby();
		Debug.Log((object)$"Joining lobby: {lobbyID}");
		SteamMatchmaking.JoinLobby(lobbyID);
	}

	public bool TryJoinLobbyDuringSession(string idString)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (!ulong.TryParse(idString, out var result))
		{
			return false;
		}
		_joiningFromSession = SteamMatchmaking.RequestLobbyData(new CSteamID(result));
		return _joiningFromSession;
	}

	public void TryJoinLobby(CSteamID lobbyID)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		//IL_0055: Expected Obj, but got Unknown
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (SteamMatchmaking.RequestLobbyData(lobbyID))
		{
			m_currentlyFetchingGameVersion = Optionable<CSteamID>.Some(lobbyID);
			return;
		}
		Modal.OpenModal((HeaderModalOption)new DefaultHeaderModalOption(LocalizedText.GetText("MODAL_CANTJOINLOBBY_TITLE"), LocalizedText.GetText("MODAL_FAILEDTOFETCH_BODY")), (ModalContentOption)new ModalButtonsOption(new Option[1]
		{
			new Option(LocalizedText.GetText("OK"), (Action)null)
		}), (Action)null);
	}

	private string GenerateRoomName()
	{
		if (!CurrentPlayer.Tags.Contains("Player1"))
		{
			return Guid.NewGuid().ToString();
		}
		return Environment.MachineName;
	}

	private void OnLobbyCreated(LobbyCreated_t param)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		//IL_005a: Expected Obj, but got Unknown
		m_isHosting = true;
		if ((int)param.m_eResult != 1)
		{
			Modal.OpenModal((HeaderModalOption)new DefaultHeaderModalOption(LocalizedText.GetText("MODAL_CANTCREATELOBBY_TITLE"), $"{param.m_eResult}"), (ModalContentOption)new ModalButtonsOption(new Option[1]
			{
				new Option(LocalizedText.GetText("OK"), (Action)null)
			}), (Action)null);
			return;
		}
		Debug.Log((object)$"Lobby Created: {param.m_ulSteamIDLobby}");
		LobbySteamId = new CSteamID(param.m_ulSteamIDLobby);
		CSteamID lobbySteamId = LobbySteamId;
		BuildVersion val = new BuildVersion(Application.version, "???");
		if (!SteamMatchmaking.SetLobbyData(lobbySteamId, "PeakVersion", val.ToMatchmaking()))
		{
			Debug.LogError((object)"Failed to assign game version to lobby");
		}
		((StateMachine<ConnectionState>)GameHandler.GetService<ConnectionService>().StateMachine).SwitchState<HostState>(false).RoomName = GenerateRoomName();
		if (Quicksave.ShouldUseSaveData)
		{
			Quicksave.LoadSavedGameScene();
			return;
		}
		RetrievableResourceSingleton<LoadingScreenHandler>.Instance.Load(LoadingScreen.LoadingScreenType.Basic, null, RetrievableResourceSingleton<LoadingScreenHandler>.Instance.LoadSceneProcess("Airport", networked: false, yieldForCharacterSpawn: true));
	}

	public void SetLobbyData()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (PhotonNetwork.OfflineMode)
		{
			return;
		}
		if (LobbySteamId == CSteamID.Nil)
		{
			Debug.LogError((object)"Failed to set lobby data, no lobby joined...");
			return;
		}
		if (!PhotonNetwork.InRoom)
		{
			Debug.LogError((object)"Failed to set Lobby data. not in a photon room");
			return;
		}
		if (!SteamMatchmaking.SetLobbyData(LobbySteamId, "PhotonRegion", PhotonNetwork.CloudRegion))
		{
			Debug.LogError((object)"Failed to set lobby data, returned not okay...");
		}
		Scene activeScene = SceneManager.GetActiveScene();
		string name = activeScene.name;
		if (!SteamMatchmaking.SetLobbyData(LobbySteamId, "CurrentScene", name))
		{
			Debug.LogError((object)"Failed to set lobby data, returned not okay...");
		}
	}

	public void LeaveLobby()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		m_currentlyWaitingForRoomID = Optionable<(CSteamID, string, string)>.None;
		m_currentlyRequestingRoomID = Optionable<CSteamID>.None;
		if (LobbySteamId != CSteamID.Nil)
		{
			Debug.Log((object)("Leaving current lobby: " + ((object)LobbySteamId/*cast due to constrained. prefix*/).ToString()));
			SteamMatchmaking.LeaveLobby(LobbySteamId);
			LobbySteamId = CSteamID.Nil;
		}
		else
		{
			Debug.Log((object)"Can't leave current lobby because not in a lobby");
		}
	}

	public bool InSteamLobby()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return LobbySteamId != CSteamID.Nil;
	}

	public bool InSteamLobby(out CSteamID lobbyID)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		lobbyID = LobbySteamId;
		return LobbySteamId != CSteamID.Nil;
	}
}
