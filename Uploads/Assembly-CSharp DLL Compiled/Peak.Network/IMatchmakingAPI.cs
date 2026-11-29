using System;

namespace Peak.Network;

public interface IMatchmakingAPI : IMatchmakingEvents
{
	bool InLobby { get; }

	bool HasPendingInvite { get; }

	string LobbyId { get; }

	string InvitedLobbyId { get; }

	event Action<short, string> JoinLobbyFailed;

	void CreateLobby(LobbyTypeSetting.LobbyType lobbyType);

	void LeaveLobby();

	bool PlayerIsInLobby(string playerId);

	bool TrySetLobbyData(string key, string value);

	bool TryGetLobbyData(string lobbyId, string key, out string value);

	void ConsumePendingJoin(bool andJoin);
}
