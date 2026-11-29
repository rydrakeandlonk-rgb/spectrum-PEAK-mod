using System;
using Photon.Realtime;

namespace Peak.Network;

public interface ISessionAPI : ISessionEvents
{
	[Obsolete("Call IsHost instead")]
	bool IsMasterClient => IsHost;

	bool IsHost { get; }

	bool IsOffline { get; }

	int HostId { get; }

	bool IsConnectedAndReady { get; }

	string NickName { get; set; }

	int SeatNumber { get; }

	string RoomName { get; }

	AuthenticationValues AuthValues { get; set; }

	bool InRoom { get; }

	void SetCustomProperty(string key, string value);

	bool TryGetCustomProperty(string key, out string value);

	void InitializeNetcodeBackend();

	void Kick(string id);
}
