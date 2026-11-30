using Photon.Pun;
using Steamworks;

internal class SteamRichPresence : IRichPresence
{
	private RichPresenceState m_currentState;

	public RichPresenceState State => m_currentState;

	public void SetState(RichPresenceState state)
	{
		m_currentState = state;
		int num = 1;
		int num2 = 4;
		if (state == RichPresenceState.Status_MainMenu)
		{
			SteamFriends.ClearRichPresence();
		}
		else if (PhotonNetwork.OfflineMode)
		{
			num = 1;
			num2 = 1;
		}
		else if (PhotonNetwork.InRoom)
		{
			num = PhotonNetwork.PlayerList.Length;
			SteamFriends.SetRichPresence("steam_player_group", PhotonNetwork.CurrentRoom.Name);
			num2 = PhotonNetwork.CurrentRoom.MaxPlayers;
		}
		SteamFriends.SetRichPresence("steam_display", "#" + state);
		SteamFriends.SetRichPresence("players", num.ToString());
		SteamFriends.SetRichPresence("steam_player_group_size", num.ToString());
		SteamFriends.SetRichPresence("max_players", num2.ToString());
	}
}
