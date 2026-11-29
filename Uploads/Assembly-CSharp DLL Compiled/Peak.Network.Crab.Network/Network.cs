using System;
using Crab.Network;

namespace Peak.Network.Crab.Network;

[Obsolete("Moved to Peak.Network.NetCode")]
public static class Network
{
	[Obsolete("Moved to Peak.Network.NetCode.Session")]
	public static IRelayAPI Relay => NetCode.Session as IRelayAPI;

	[Obsolete("Moved to Peak.Network.NetCode")]
	public static IMatchmakingAPI Matchmaking => NetCode.Matchmaking;

	[Obsolete("Moved to Peak.Network.NetCode")]
	public static IRelayEvents ConnectionEvents => Relay;

	[Obsolete("Moved to Peak.Network.NetCode")]
	public static INetworkRoomEvents RoomEvents => NetCode.RoomEvents;
}
