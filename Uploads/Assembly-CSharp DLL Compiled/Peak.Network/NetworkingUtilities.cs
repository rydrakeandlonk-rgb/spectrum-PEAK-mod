using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using Portningsbolaget.Photon;
using Portningsbolaget.Platforms;
using Steamworks;
using Unity.Multiplayer.PlayMode;
using UnityEngine;
using Zorro.Core;
using Zorro.Core.CLI;

namespace Peak.Network;

public static class NetworkingUtilities
{
	private static readonly Regex _richText = new Regex("<[^>]*>");

	public static bool EnteringRoom;

	private const string k_UserIDKey = "UserID";

	public static int MAX_PLAYERS { get; set; } = 4;

	public static bool FailedToAuth { get; private set; }

	public static bool ConnectingToNetwork { get; private set; }

	public static bool IsConnectedToNetwork => PhotonNetwork.IsConnected;

	public static string Sanitize(string text)
	{
		return _richText.Replace(text, string.Empty);
	}

	public static string GetUsername()
	{
		return Sanitize(SteamFriends.GetPersonaName());
	}

	[ConsoleCommand]
	public static void SetMaxPlayers(int value)
	{
		MAX_PLAYERS = System.Math.Clamp(value, 1, 256);
	}

	private static string GetBestUserID()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		string text;
		uint result;
		if (!CurrentPlayer.Tags.Contains("NoSteam") && SteamAPI.IsSteamRunning() && SteamUser.BLoggedOn())
		{
			text = SteamUser.GetSteamID().m_SteamID.ToString();
		}
		else if (PlayerPrefs.HasKey("UserID") && uint.TryParse(PlayerPrefs.GetString("UserID"), out result))
		{
			text = PlayerPrefs.GetString("UserID");
		}
		else
		{
			text = ((uint)Random.Range(int.MinValue, int.MaxValue)).ToString();
			PlayerPrefs.SetString("UserID", text);
		}
		AssignUserID(text);
		return text;
	}

	public static AuthenticationValues LoadUserID()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		return new AuthenticationValues
		{
			AuthType = (CustomAuthenticationType)255,
			UserId = GetBestUserID()
		};
	}

	public static RoomOptions HostRoomOptions()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		return new RoomOptions
		{
			IsVisible = false,
			MaxPlayers = MAX_PLAYERS,
			PublishUserId = true
		};
	}

	public static void JoinDummyRoom()
	{
		if (!PhotonNetwork.OfflineMode)
		{
			Debug.LogWarning((object)"Oy! Attempting to start a dummy room when not in offline mode. That's inappropriate");
		}
		PhotonNetwork.NickName = GetUsername();
		PhotonNetwork.AuthValues = LoadUserID();
		RoomOptions val = HostRoomOptions();
		PhotonNetwork.CreateRoom(Guid.NewGuid().ToString(), val, (TypedLobby)null, (string[])null);
	}

	public static bool HasAuthority(this MonoBehaviourPunCallbacks self)
	{
		if (!((MonoBehaviourPun)self).photonView.IsMine)
		{
			return PhotonNetwork.IsMasterClient;
		}
		return true;
	}

	public static bool ConnectToNetwork(Action<bool> callback = null, bool explicitRetry = false)
	{
		if (PhotonNetwork.IsConnected)
		{
			Debug.LogWarning((object)"Attempted to connect to Photon even though we're already connected? Doing nothing.");
			return false;
		}
		ConnectingToNetwork = true;
		PlatformManager.Platform.HasInternetConnection((Action<bool>)((bool hasInternet) =>
		{
			if (!hasInternet)
			{
				Debug.LogError((object)"No internet connection");
				FailedToAuth = true;
				ConnectingToNetwork = false;
				callback?.Invoke(obj: false);
			}
			else
			{
				PhotonUtility.Authenticate((Action<bool>)((bool success) =>
				{
					FailedToAuth = !success;
					if (success)
					{
						if (ConnectToPhotonNetwork())
						{
							UserManager.RenewAuthAsync();
						}
					}
					else
					{
						Debug.LogError((object)"Can't connect to network");
						ConnectingToNetwork = false;
					}
					callback?.Invoke(success);
				}));
			}
		}), explicitRetry);
		return true;
	}

	private static bool ConnectToPhotonNetwork()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		PhotonNetwork.SerializationRate = 30;
		PhotonNetwork.SendRate = 30;
		BuildVersion val = new BuildVersion(Application.version, "???");
		PhotonNetwork.AutomaticallySyncScene = true;
		PhotonNetwork.GameVersion = ((object)val/*cast due to constrained. prefix*/).ToString();
		PhotonNetwork.PhotonServerSettings.AppSettings.AppVersion = val.ToMatchmaking();
		PhotonNetwork.NickName = GetUsername();
		if (CurrentPlayer.Tags.Contains("OnPrem"))
		{
			PhotonNetwork.AuthValues = LoadUserID();
		}
		Debug.Log((object)("Photon Start" + ((object)PhotonNetwork.NetworkClientState/*cast due to constrained. prefix*/).ToString() + " using app version: " + val.ToMatchmaking()));
		bool result = PhotonNetwork.ConnectUsingSettings();
		ConnectingToNetwork = false;
		return result;
	}

	private static void AssignUserID(string userID)
	{
		Debug.Log((object)("Assigning UserID: " + userID));
		Hashtable customProperties = PhotonNetwork.LocalPlayer.CustomProperties;
		if (((Dictionary<object, object>)(object)customProperties).TryGetValue((object)"UserID", out object value) && (string)value != userID)
		{
			Debug.LogWarning((object)("We have an existing userID of " + (string)value + " in our property table, so the new ID (" + userID + ") will be discarded."));
		}
		if (((Dictionary<object, object>)(object)customProperties).TryAdd((object)"UserID", (object)userID))
		{
			customProperties[(object)"UserID"] = userID;
			if (userID == "" || userID == "0")
			{
				Debug.LogError((object)"UH OHHH!! We just assigned ourselves an invalid userID! This will break all of our reconnect data and save data!");
			}
		}
		PhotonNetwork.LocalPlayer.SetCustomProperties(customProperties, (Hashtable)null, (WebFlags)null);
	}

	public static string GetUserIdPhoton(Player player)
	{
		Hashtable customProperties = player.CustomProperties;
		if (((Dictionary<object, object>)(object)customProperties).ContainsKey((object)"UserID"))
		{
			return (string)customProperties[(object)"UserID"];
		}
		return string.Empty;
	}

	public static bool HasValidUserId(this Player self)
	{
		string userId = self.GetUserId();
		if (!(userId == ""))
		{
			return !(userId == "0");
		}
		return false;
	}

	public static string GetUserId(this Player self)
	{
		if (!Object.op_Implicit((Object)(object)self.character) || !Object.op_Implicit((Object)(object)self.character.data))
		{
			return GetIDFromPhotonProperties();
		}
		string userID = self.character.data.userID;
		if (userID == "" || userID == "0")
		{
			self.character.data.userID = GetIDFromPhotonProperties();
		}
		return self.character.data.userID;
		string GetIDFromPhotonProperties()
		{
			Hashtable customProperties = ((MonoBehaviourPun)self).photonView.Owner.CustomProperties;
			if (((Dictionary<object, object>)(object)customProperties).ContainsKey((object)"UserID"))
			{
				return (string)customProperties[(object)"UserID"];
			}
			Debug.LogError((object)"Could not find UserID in player CustomProperties!");
			return string.Empty;
		}
	}

	public static int GetActorNumber(this Player self)
	{
		return ((MonoBehaviourPun)self).photonView.OwnerActorNr;
	}
}
