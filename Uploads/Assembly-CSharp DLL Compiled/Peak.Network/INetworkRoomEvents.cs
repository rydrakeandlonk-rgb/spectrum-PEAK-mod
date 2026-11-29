using System;

namespace Peak.Network;

public interface INetworkRoomEvents
{
	event Action PlayerEntered;

	event Action PlayerLeft;

	event Action RoomOwnerChanged;
}
