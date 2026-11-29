using System;

namespace Peak.Network;

public interface IMatchmakingEvents
{
	event Action InviteReceived;

	event Action JoinedLobby;

	event Action LeftLobby;
}
