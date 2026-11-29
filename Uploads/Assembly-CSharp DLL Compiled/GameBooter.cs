using Peak;
using Peak.Network;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class GameBooter
{
	private const string DESTROY_QUICKSAVE_KEY = "SAVE_DESTROY_ON_JOIN";

	[RuntimeInitializeOnLoadMethod(/*Could not decode attribute arguments.*/)]
	public static void Initialize()
	{
		Application.quitting += CleanUp;
		SceneManager.sceneLoaded += OnSceneLoaded;
		SceneManager.sceneLoaded += AutoBoot;
		IntegratedGraphicsHelper.DisableGPUCullingIfNecessary();
		NetCode.Matchmaking.InviteReceived += CheckForInviteAndJoinWhenReady;
	}

	private static void CleanUp()
	{
		Application.quitting -= CleanUp;
		SceneManager.sceneLoaded -= OnSceneLoaded;
	}

	private static void OnSceneLoaded(Scene sceneLoaded, LoadSceneMode _)
	{
		if (sceneLoaded.name == "Title")
		{
			CheckForInviteAndJoinWhenReady();
		}
	}

	private static void JoinLobbyAfterRelayReady()
	{
		NetCode.Session.ConnectedAndReady -= JoinLobbyAfterRelayReady;
		CheckForInviteAndJoinWhenReady();
	}

	private static void CheckForInviteAndJoinWhenReady()
	{
		if (!NetCode.Session.IsConnectedAndReady)
		{
			NetCode.ConnectionEvents.ConnectedAndReady += JoinLobbyAfterRelayReady;
		}
		else if (NetCode.Matchmaking.HasPendingInvite)
		{
			NetCode.Matchmaking.ConsumePendingJoin(andJoin: true);
		}
	}

	private static void OnJoinConfirm()
	{
		NetCode.Matchmaking.ConsumePendingJoin(andJoin: true);
	}

	private static void OnJoinCancel()
	{
		NetCode.Matchmaking.ConsumePendingJoin(andJoin: false);
	}

	private static void AutoBoot(Scene _, LoadSceneMode __)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		SceneManager.sceneLoaded -= AutoBoot;
		GameObject val = new GameObject("Game");
		val.AddComponent<GameHandler>().Initialize();
		val.AddComponent<UIInputHandler>().Initialize();
	}
}
