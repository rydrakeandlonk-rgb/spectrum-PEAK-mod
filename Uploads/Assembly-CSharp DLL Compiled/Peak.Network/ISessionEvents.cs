using System;

namespace Peak.Network;

public interface ISessionEvents
{
	event Action ConnectedAndReady;

	event Action<INetworkEventData> NetworkEventReceived;
}
