using System;
using System.Linq;
using Peak.Network;
using Unity.Multiplayer.PlayMode;

public class RichPresenceService : GameService, IDisposable
{
	private IRichPresence _presence;

	[Obsolete("Rich presence functionality is encapsulated in the IRichPresence interface now.")]
	public RichPresenceState m_currentState => _presence.State;

	public RichPresenceService()
	{
		IRichPresence presence;
		if (!CurrentPlayer.Tags.Contains("NoSteam"))
		{
			IRichPresence richPresence = new SteamRichPresence();
			presence = richPresence;
		}
		else
		{
			IRichPresence richPresence = new NoRichPresence();
			presence = richPresence;
		}
		_presence = presence;
		NetCode.RoomEvents.PlayerEntered += Dirty;
		NetCode.RoomEvents.PlayerLeft += Dirty;
	}

	public void Dispose()
	{
		NetCode.RoomEvents.PlayerEntered -= Dirty;
		NetCode.RoomEvents.PlayerLeft -= Dirty;
	}

	public void SetState(RichPresenceState state)
	{
		_presence.SetState(state);
	}

	public void Dirty()
	{
		_presence.SetState(_presence.State);
	}
}
