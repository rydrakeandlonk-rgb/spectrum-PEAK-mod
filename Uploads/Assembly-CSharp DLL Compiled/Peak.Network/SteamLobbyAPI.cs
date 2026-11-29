using System;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using Steamworks;
using UnityEngine;

namespace Peak.Network;

public class SteamLobbyAPI : IMatchmakingAPI, IMatchmakingEvents, IMatchmakingCallbacks, IDisposable
{
	private static CSteamID _pendingLobbyJoinID;

	private bool _hasPendingJoinRequest;

	public string LobbyId => LobbyHandler?.CurrentLobbyID ?? string.Empty;

	public string InvitedLobbyId
	{
		get
		{
			if (!_hasPendingJoinRequest)
			{
				return string.Empty;
			}
			return ((object)_pendingLobbyJoinID/*cast due to constrained. prefix*/).ToString();
		}
	}

	public bool InLobby => LobbyHandler?.InSteamLobby() ?? false;

	private static SteamLobbyHandler LobbyHandler => GameHandler.GetService<SteamLobbyHandler>();

	public bool HasPendingInvite
	{
		get
		{
			if (_hasPendingJoinRequest)
			{
				return true;
			}
			if (!GameHandler.Initialized)
			{
				return false;
			}
			if (LobbyHandler.TryConsumeLaunchCommandInvite(out _pendingLobbyJoinID))
			{
				_hasPendingJoinRequest = true;
			}
			return _hasPendingJoinRequest;
		}
	}

	public event Action InviteReceived;

	public event Action<short, string> JoinLobbyFailed;

	public event Action JoinedLobby;

	public event Action LeftLobby;

	private CSteamID ToSteamId(string idStr)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new CSteamID(ulong.Parse(idStr));
	}

	public SteamLobbyAPI()
	{
		Callback<GameLobbyJoinRequested_t>.Create((DispatchDelegate<GameLobbyJoinRequested_t>)OnLobbyJoinRequested);
		PhotonNetwork.AddCallbackTarget((object)this);
	}

	public void Dispose()
	{
		PhotonNetwork.RemoveCallbackTarget((object)this);
	}

	public void CreateLobby(LobbyTypeSetting.LobbyType lobbyType)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		SteamMatchmaking.CreateLobby((ELobbyType)(lobbyType == LobbyTypeSetting.LobbyType.Friends), NetworkingUtilities.MAX_PLAYERS);
	}

	public void LeaveLobby()
	{
		LobbyHandler.LeaveLobby();
	}

	public bool PlayerIsInLobby(string playerId)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (!ulong.TryParse(playerId, out var result))
		{
			Debug.LogWarning((object)("Player " + playerId + " is not a valid Steam ID. Something is fishy!"));
			return false;
		}
		CSteamID lobbySteamId = LobbyHandler.LobbySteamId;
		CSteamID val = new CSteamID(result);
		int numLobbyMembers = SteamMatchmaking.GetNumLobbyMembers(lobbySteamId);
		for (int i = 0; i < numLobbyMembers; i++)
		{
			if (val == SteamMatchmaking.GetLobbyMemberByIndex(lobbySteamId, i))
			{
				return true;
			}
		}
		Debug.LogWarning((object)("Didn't find " + playerId + " in this steam lobby. Something is fishy!"));
		return false;
	}

	public void ConsumePendingJoin(bool andJoin)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (!HasPendingInvite)
		{
			Debug.LogWarning((object)"Attempted to consume join request but we have none pending.");
			return;
		}
		_hasPendingJoinRequest = false;
		if (andJoin)
		{
			LobbyHandler.RequestLobbyData(_pendingLobbyJoinID);
		}
	}

	public bool TrySetLobbyData(string key, string value)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return SteamMatchmaking.SetLobbyData(LobbyHandler.LobbySteamId, key, value);
	}

	public bool TryGetLobbyData(string lobbyId, string key, out string value)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		value = SteamMatchmaking.GetLobbyData(ToSteamId(lobbyId), key);
		return value != null;
	}

	private void OnLobbyJoinRequested(GameLobbyJoinRequested_t param)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (_hasPendingJoinRequest)
		{
			Debug.LogWarning((object)($"Received join request from {param.m_steamIDFriend} in lobby {param.m_steamIDLobby} " + "but can't do anything with it because we already have a pending invite"));
			return;
		}
		Debug.Log((object)$"On Lobby Join Requested: {param.m_steamIDLobby} by {param.m_steamIDFriend}");
		_hasPendingJoinRequest = true;
		_pendingLobbyJoinID = param.m_steamIDLobby;
		InviteReceived?.Invoke();
	}

	public void OnJoinRoomFailed(short returnCode, string message)
	{
		JoinLobbyFailed?.Invoke(returnCode, message);
	}

	public void OnFriendListUpdate(List<FriendInfo> friendList)
	{
	}

	public void OnCreatedRoom()
	{
		JoinedLobby?.Invoke();
	}

	public void OnCreateRoomFailed(short returnCode, string message)
	{
	}

	public void OnJoinedRoom()
	{
		JoinedLobby?.Invoke();
	}

	public void OnJoinRandomFailed(short returnCode, string message)
	{
	}

	public void OnLeftRoom()
	{
		LeftLobby?.Invoke();
	}
}
