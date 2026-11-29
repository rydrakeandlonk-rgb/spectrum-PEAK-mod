using System.Linq;
using Unity.Multiplayer.PlayMode;

namespace Peak.Network;

public static class NetCode
{
	private static bool SteamIsEnabled => !CurrentPlayer.Tags.Contains("NoSteam");

	public static ISessionAPI Session { get; } = new PhotonShim();

	public static IMatchmakingAPI Matchmaking { get; }

	public static ISessionEvents ConnectionEvents => Session;

	public static INetworkRoomEvents RoomEvents { get; }

	static NetCode()
	{
		IMatchmakingAPI matchmakingAPI2;
		if (!SteamIsEnabled)
		{
			IMatchmakingAPI matchmakingAPI = new NoMatchmaking();
			matchmakingAPI2 = matchmakingAPI;
		}
		else
		{
			IMatchmakingAPI matchmakingAPI = new SteamLobbyAPI();
			matchmakingAPI2 = matchmakingAPI;
		}
		Matchmaking = matchmakingAPI2;
		RoomEvents = new PhotonRoomEvents();
	}
}
