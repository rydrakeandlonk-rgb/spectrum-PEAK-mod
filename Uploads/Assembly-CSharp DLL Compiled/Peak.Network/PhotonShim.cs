using System;
using System.Collections.Generic;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using Zorro.Core;

namespace Peak.Network;

public class PhotonShim : PhotonCallbackTarget, ISessionAPI, ISessionEvents, IConnectionCallbacks
{
	public class NetworkEventData : INetworkEventData
	{
		private EventData _eventData;

		public int EventCode => _eventData.Code;

		internal NetworkEventData(EventData eventData)
		{
			_eventData = eventData;
		}
	}

	public bool IsHost => PhotonNetwork.IsMasterClient;

	public bool IsConnectedAndReady => PhotonNetwork.IsConnectedAndReady;

	public int HostId => PhotonNetwork.MasterClient.ActorNumber;

	public bool IsOffline => PhotonNetwork.OfflineMode;

	public int SeatNumber => PhotonNetwork.LocalPlayer.ActorNumber;

	public string NickName
	{
		get
		{
			return PhotonNetwork.NetworkingClient.NickName;
		}
		set
		{
			PhotonNetwork.NetworkingClient.NickName = value;
		}
	}

	public AuthenticationValues AuthValues
	{
		get
		{
			if (PhotonNetwork.NetworkingClient == null)
			{
				return null;
			}
			return PhotonNetwork.NetworkingClient.AuthValues;
		}
		set
		{
			if (PhotonNetwork.NetworkingClient != null)
			{
				PhotonNetwork.NetworkingClient.AuthValues = value;
			}
		}
	}

	public bool InRoom
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			return (int)PhotonNetwork.NetworkClientState == 9;
		}
	}

	public string RoomName
	{
		get
		{
			if (!InRoom)
			{
				return null;
			}
			return PhotonNetwork.CurrentRoom.Name;
		}
	}

	public event Action ConnectedAndReady;

	public event Action<INetworkEventData> NetworkEventReceived;

	public PhotonShim()
	{
		PhotonNetwork.NetworkingClient.EventReceived += RaiseGenericEvent;
	}

	public void InitializeNetcodeBackend()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		BuildVersion val = new BuildVersion(Application.version, "???");
		PhotonNetwork.AutomaticallySyncScene = true;
		PhotonNetwork.GameVersion = ((object)val/*cast due to constrained. prefix*/).ToString();
		PhotonNetwork.PhotonServerSettings.AppSettings.AppVersion = val.ToMatchmaking();
		PhotonNetwork.ConnectUsingSettings();
		Debug.Log((object)("Photon Start" + ((object)PhotonNetwork.NetworkClientState/*cast due to constrained. prefix*/).ToString() + " using app version: " + val.ToMatchmaking()));
	}

	public override void Dispose()
	{
		base.Dispose();
		ConnectedAndReady = null;
		PhotonNetwork.NetworkingClient.EventReceived -= RaiseGenericEvent;
	}

	public void OnConnectedToMaster()
	{
		ConnectedAndReady?.Invoke();
	}

	public void SetCustomProperty(string key, string value)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		Hashtable val = new Hashtable(1) { [(object)key] = value };
		PhotonNetwork.CurrentRoom.SetCustomProperties(val, (Hashtable)null, (WebFlags)null);
	}

	public bool TryGetCustomProperty(string key, out string value)
	{
		bool flag = ((Dictionary<object, object>)(object)((RoomInfo)PhotonNetwork.CurrentRoom).CustomProperties).TryGetValue((object)key, out object value2);
		value = value2 as string;
		if (flag)
		{
			return value != null;
		}
		return false;
	}

	public void OnConnected()
	{
	}

	public void OnDisconnected(DisconnectCause cause)
	{
	}

	public void OnRegionListReceived(RegionHandler regionHandler)
	{
	}

	public void OnCustomAuthenticationResponse(Dictionary<string, object> data)
	{
	}

	public void OnCustomAuthenticationFailed(string debugMessage)
	{
	}

	public void Kick(string userId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (!NetCode.Session.IsHost)
		{
			Debug.LogWarning((object)"Someone who is not MasterClient is clicking the Kick button (why do they have a kick button?)");
		}
		else
		{
			PhotonNetwork.RaiseEvent((byte)18, (object)userId, RaiseEventOptions.Default, SendOptions.SendReliable);
		}
	}

	private void RaiseGenericEvent(EventData eventData)
	{
		NetworkEventReceived?.Invoke(new NetworkEventData(eventData));
	}
}
