using System;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Peak.Network;

public struct CachedPlayerList : IInRoomCallbacks, IDisposable
{
	private bool _isInitialized;

	private int _frameCacheLastDirtied;

	private int _frameCacheLastUpdated;

	private static Player[] s_EmptyList = new Player[0];

	private Player[] _playerList;

	private bool ShouldRefreshCache
	{
		get
		{
			if (_isInitialized)
			{
				if (_frameCacheLastDirtied - _frameCacheLastUpdated <= 1)
				{
					Room currentRoom = PhotonNetwork.CurrentRoom;
					if (currentRoom != null)
					{
						_ = currentRoom.PlayerCount;
						if (true)
						{
							return _playerList.Length != PhotonNetwork.CurrentRoom.PlayerCount;
						}
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	private void Refresh()
	{
		if (!_isInitialized)
		{
			PhotonNetwork.AddCallbackTarget((object)this);
			RefreshCache();
			_isInitialized = true;
		}
		if (ShouldRefreshCache)
		{
			RefreshCache();
		}
	}

	public bool CacheHasChangedSince(int frameNumber)
	{
		if (!ShouldRefreshCache)
		{
			return _frameCacheLastUpdated > frameNumber;
		}
		return true;
	}

	public Player[] Get()
	{
		Refresh();
		if (!PhotonNetwork.InRoom)
		{
			Debug.LogWarning((object)"Attempting to fetch player list when not in a room...");
			return s_EmptyList;
		}
		return _playerList;
	}

	public Player GetNetworkPlayerByActorId(int actorId)
	{
		Refresh();
		Player[] playerList = _playerList;
		foreach (Player val in playerList)
		{
			if (val.ActorNumber == actorId)
			{
				return val;
			}
		}
		return null;
	}

	public bool Contains(int actorId)
	{
		Refresh();
		Player[] playerList = _playerList;
		for (int i = 0; i < playerList.Length; i++)
		{
			if (playerList[i].ActorNumber == actorId)
			{
				return true;
			}
		}
		return false;
	}

	public string GetUserID(int actorId)
	{
		Player networkPlayerByActorId = GetNetworkPlayerByActorId(actorId);
		if (networkPlayerByActorId != null)
		{
			string userId = networkPlayerByActorId.UserId;
			if (!(userId == "") && !(userId == "0"))
			{
				return networkPlayerByActorId.UserId;
			}
		}
		return string.Empty;
	}

	private void RefreshCache()
	{
		_playerList = PhotonNetwork.PlayerList;
		_frameCacheLastUpdated = Time.frameCount;
	}

	private void MarkDirty()
	{
		_frameCacheLastDirtied = Time.frameCount;
	}

	public void OnPlayerEnteredRoom(Player newPlayer)
	{
		MarkDirty();
	}

	public void OnPlayerLeftRoom(Player otherPlayer)
	{
		MarkDirty();
	}

	public void OnRoomPropertiesUpdate(Hashtable propertiesThatChanged)
	{
		MarkDirty();
	}

	public void OnPlayerPropertiesUpdate(Player targetPlayer, Hashtable changedProps)
	{
		MarkDirty();
	}

	public void OnMasterClientSwitched(Player newMasterClient)
	{
		MarkDirty();
	}

	public void Dispose()
	{
		if (_isInitialized)
		{
			PhotonNetwork.RemoveCallbackTarget((object)this);
		}
	}
}
