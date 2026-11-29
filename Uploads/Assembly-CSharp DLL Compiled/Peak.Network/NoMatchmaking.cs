using System;
using Unity.Multiplayer.PlayMode;
using UnityEngine;

namespace Peak.Network;

public class NoMatchmaking : IMatchmakingAPI, IMatchmakingEvents
{
	public string LobbyId => "Disabled";

	public string InvitedLobbyId => LobbyId;

	public bool InLobby => false;

	public bool HasPendingInvite => false;

	public event Action InviteReceived;

	public event Action<short, string> JoinLobbyFailed;

	public event Action JoinedLobby;

	public event Action LeftLobby;

	public NoMatchmaking()
	{
		Debug.LogWarning((object)"Initializing without a matchmaking API. Will be unable to receive game invites.");
	}

	public void CreateLobby(LobbyTypeSetting.LobbyType lobbyType)
	{
		Debug.LogWarning((object)"Not actually creating a lobby.");
	}

	public void LeaveLobby()
	{
	}

	public bool PlayerIsInLobby(string playerId)
	{
		Debug.Log((object)"There is no lobby");
		return CurrentPlayer.Tags.Count != 0;
	}

	public bool TrySetLobbyData(string key, string value)
	{
		return false;
	}

	public bool TryGetLobbyData(string id, string key, out string value)
	{
		value = null;
		return false;
	}

	public void ConsumePendingJoin(bool _)
	{
		Debug.LogError((object)"Can't consume pending join! We don't have any matchmaking initialized.");
	}
}
