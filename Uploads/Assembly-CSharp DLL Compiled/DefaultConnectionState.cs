using Peak.Network;
using UnityEngine;
using Zorro.Core;

public class DefaultConnectionState : ConnectionState
{
	private bool InLobby => NetCode.Matchmaking.InLobby;

	public override void Enter()
	{
		((StateMachineState<ConnectionState>)this).Enter();
		if (Time.frameCount > 3 && InLobby)
		{
			GameHandler.GetService<SteamLobbyHandler>().LeaveLobby();
		}
	}
}
