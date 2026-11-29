using System;
using ExitGames.Client.Photon;
using Photon.Realtime;

namespace Peak.Network;

public class PhotonRoomEvents : PhotonCallbackTarget, IInRoomCallbacks, INetworkRoomEvents
{
	public event Action PlayerEntered;

	public event Action PlayerLeft;

	public event Action RoomOwnerChanged;

	public override void Dispose()
	{
		base.Dispose();
		PlayerLeft = null;
		RoomOwnerChanged = null;
	}

	public void OnPlayerEnteredRoom(Player newPlayer)
	{
		PlayerEntered?.Invoke();
	}

	public void OnRoomPropertiesUpdate(Hashtable propertiesThatChanged)
	{
	}

	public void OnPlayerPropertiesUpdate(Player targetPlayer, Hashtable changedProps)
	{
	}

	public void OnMasterClientSwitched(Player newMasterClient)
	{
		RoomOwnerChanged?.Invoke();
	}

	public void OnPlayerLeftRoom(Player otherPlayer)
	{
		PlayerLeft?.Invoke();
	}
}
