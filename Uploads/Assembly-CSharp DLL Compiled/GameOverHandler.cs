using System;
using Photon.Pun;
using UnityEngine;
using Zorro.Core;

public class GameOverHandler : Singleton<GameOverHandler>
{
	private PhotonView view;

	protected override void Awake()
	{
		base.Awake();
		view = ((Component)this).GetComponent<PhotonView>();
	}

	public void LocalPlayerHasClosedEndScreen()
	{
		view.RPC("PlayerHasClosedEndScreen", (RpcTarget)0, Array.Empty<object>());
	}

	[PunRPC]
	public void PlayerHasClosedEndScreen(PhotonMessageInfo messageInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if (PlayerHandler.TryGetPlayer(messageInfo.Sender.ActorNumber, out var player))
		{
			player.hasClosedEndScreen = true;
		}
	}

	public void LoadAirport()
	{
		view.RPC("LoadAirportMaster", (RpcTarget)2, Array.Empty<object>());
	}

	[PunRPC]
	public void LoadAirportMaster()
	{
		if (!GameHandler.TryGetStatus<SceneSwitchingStatus>(out var _))
		{
			PhotonNetwork.OpRemoveCompleteCache();
			view.RPC("BeginAirportLoadRPC", (RpcTarget)2, Array.Empty<object>());
		}
	}

	[PunRPC]
	public void BeginAirportLoadRPC()
	{
		if (!GameHandler.TryGetStatus<SceneSwitchingStatus>(out var _))
		{
			GameHandler.AddStatus<SceneSwitchingStatus>(new SceneSwitchingStatus());
			RetrievableResourceSingleton<LoadingScreenHandler>.Instance.Load(LoadingScreen.LoadingScreenType.Basic, null, RetrievableResourceSingleton<LoadingScreenHandler>.Instance.LoadSceneProcess("Airport", networked: true, yieldForCharacterSpawn: true, 0f));
		}
	}

	public void ForceEveryPlayerDoneWithEndScreen()
	{
		view.RPC("ForceEveryPlayerDoneWithEndScreenRPC", (RpcTarget)0, Array.Empty<object>());
	}

	[PunRPC]
	public void ForceEveryPlayerDoneWithEndScreenRPC()
	{
		foreach (Player allPlayer in PlayerHandler.GetAllPlayers())
		{
			allPlayer.hasClosedEndScreen = true;
		}
	}
}
