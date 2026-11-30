using System;
using System.Collections;
using Peak;
using Peak.Network;
using Photon.Pun;
using UnityEngine;
using Zorro.Core;

public class RunManager : MonoBehaviourPunCallbacks
{
	private float timeSinceRunStarted;

	public const string RunIdLobbyDataKey = "RunId";

	private float _timeWhenEndGameCheckNeeded;

	private float _timeEndGameLastChecked = float.NegativeInfinity;

	private const float EndGameCheckDelay = 2f;

	private bool _hasRunId;

	private int _frameLastUpdatedClock;

	private bool runStarted;

	private bool timerActive;

	private float _timeSyncSent;

	public static RunManager Instance;

	public float TimeSinceRunStarted
	{
		get
		{
			if (_frameLastUpdatedClock != Time.frameCount)
			{
				return timeSinceRunStarted + Time.deltaTime;
			}
			return timeSinceRunStarted;
		}
	}

	private bool shouldCheckGameEnd
	{
		get
		{
			if (runStarted && timerActive && _timeWhenEndGameCheckNeeded < Time.realtimeSinceStartup)
			{
				return _timeWhenEndGameCheckNeeded > _timeEndGameLastChecked;
			}
			return false;
		}
	}

	public Guid RunId { get; set; }

	private void Awake()
	{
		Instance = this;
	}

	private IEnumerator Start()
	{
		runStarted = false;
		timeSinceRunStarted = 0f;
		PlayerHandler.CharacterRegistered = (Action<Character>)Delegate.Combine(PlayerHandler.CharacterRegistered, new Action<Character>(OnCharacterRegistered));
		if (Quicksave.ShouldUseSaveData && Quicksave.SpawnHistoryIsValid)
		{
			MapHandler.PopulateSpawnHistories(Quicksave.SavedRun.SpawnHistoryLookup);
		}
		if (MapHandler.Exists)
		{
			MapHandler.InitializeMap();
		}
		while (!NetCode.Session.InRoom || !Object.op_Implicit((Object)(object)Character.localCharacter) || LoadingScreenHandler.loading)
		{
			yield return null;
		}
		if (Character.localCharacter.inAirport)
		{
			yield break;
		}
		StartRun();
		if (!NetCode.Session.IsHost)
		{
			GetRunId();
			yield break;
		}
		yield return (object)new WaitForSecondsRealtime(2f);
		if (Quicksave.ShouldUseSaveData)
		{
			Quicksave.RunProgress savedRun = Quicksave.SavedRun;
			if (Quicksave.SpawnHistoryIsValid)
			{
				MapHandler.RespawnSavedBaseCampItems(savedRun.biomeReached, savedRun.openLuggageViewIds, savedRun.looseItems);
			}
			Quicksave.FinalizeRunSetup();
			yield break;
		}
		SetRunIdForLobby(Guid.NewGuid());
		((MonoBehaviourPun)this).photonView.RPC("RPC_SyncTime", (RpcTarget)0, new object[2] { 0f, true });
		if (RunSettings.isMiniRun)
		{
			((MonoBehaviour)this).StartCoroutine(JumpToMiniRunBiomeWhenReady());
		}
	}

	private IEnumerator JumpToMiniRunBiomeWhenReady()
	{
		while (!Object.op_Implicit((Object)(object)Character.localCharacter) || !Object.op_Implicit((Object)(object)Singleton<MapHandler>.Instance))
		{
			yield return null;
		}
		switch (RunSettings.GetValue(RunSettings.SETTINGTYPE.MiniRunBiome))
		{
		case 1:
			MapHandler.JumpToSegment(Segment.Tropics);
			break;
		case 2:
			MapHandler.JumpToSegment(Segment.Alpine);
			break;
		case 3:
			MapHandler.JumpToSegment(Segment.Caldera);
			break;
		}
	}

	private void Update()
	{
		if (timerActive)
		{
			_frameLastUpdatedClock = Time.frameCount;
			timeSinceRunStarted += Time.deltaTime;
			if (Time.time - _timeSyncSent > 5f)
			{
				SyncTimeMaster();
			}
		}
		if (shouldCheckGameEnd)
		{
			CheckForGameEnd();
		}
	}

	private void OnDestroy()
	{
		PlayerHandler.CharacterRegistered = (Action<Character>)Delegate.Remove(PlayerHandler.CharacterRegistered, new Action<Character>(OnCharacterRegistered));
	}

	public void StartRun()
	{
		((Behaviour)this).enabled = true;
		runStarted = true;
		NetCode.RoomEvents.PlayerLeft += OnPlayersChanged;
		NetCode.RoomEvents.RoomOwnerChanged += OnPlayersChanged;
		_timeEndGameLastChecked = 0f;
		_timeWhenEndGameCheckNeeded = Time.realtimeSinceStartup + 2f;
	}

	private void DebugCurrentTime()
	{
		Debug.Log((object)TimeSinceRunStarted);
	}

	private void ScheduleNextEndGameCheck()
	{
		if (_timeWhenEndGameCheckNeeded < Time.realtimeSinceStartup && !shouldCheckGameEnd)
		{
			_timeWhenEndGameCheckNeeded = Time.realtimeSinceStartup + 2f;
		}
	}

	private void OnPlayersChanged()
	{
		ScheduleNextEndGameCheck();
	}

	private void CheckForGameEnd()
	{
		_timeEndGameLastChecked = Time.realtimeSinceStartup;
		if ((Object)(object)Character.localCharacter != (Object)null)
		{
			Character.localCharacter.CheckEndGame();
		}
	}

	internal void SyncTimeMaster()
	{
		if (NetCode.Session.IsHost)
		{
			_timeSyncSent = Time.time;
			((MonoBehaviourPun)this).photonView.RPC("RPC_SyncTime", (RpcTarget)0, new object[2] { TimeSinceRunStarted, timerActive });
		}
	}

	internal void EndGame()
	{
		NetCode.RoomEvents.PlayerLeft -= OnPlayersChanged;
		NetCode.RoomEvents.RoomOwnerChanged -= OnPlayersChanged;
		if (NetCode.Session.IsHost)
		{
			SetRunIdForLobby(Guid.Empty);
			((MonoBehaviourPun)this).photonView.RPC("RPC_SyncTime", (RpcTarget)0, new object[2] { TimeSinceRunStarted, false });
		}
	}

	private void GetRunId()
	{
		if (!_hasRunId)
		{
			NetCode.Matchmaking.TryGetLobbyData(NetCode.Matchmaking.LobbyId, "RunId", out var value);
			RunId = Guid.Parse(value);
			_hasRunId = true;
		}
	}

	private void SetRunIdForLobby(Guid guid)
	{
		RunId = guid;
		NetCode.Matchmaking.TrySetLobbyData("RunId", RunId.ToString());
		((MonoBehaviourPun)this).photonView.RPC("RPC_ReceiveRunId", (RpcTarget)1, new object[1] { guid.ToString() });
		_hasRunId = true;
	}

	[PunRPC]
	private void RPC_ReceiveRunId(string guid)
	{
		RunId = Guid.Parse(guid);
		_hasRunId = true;
	}

	public void OnCharacterRegistered(Character character)
	{
		if (NetCode.Session.IsHost)
		{
			((MonoBehaviourPun)this).photonView.RPC("RPC_SyncTime", ((MonoBehaviourPun)character).photonView.Owner, new object[2] { TimeSinceRunStarted, timerActive });
		}
	}

	public static void SetUpFromQuicksave(Guid runId, float newTime)
	{
		Instance.SetRunIdForLobby(runId);
		((MonoBehaviourPun)Instance).photonView.RPC("RPC_SyncTime", (RpcTarget)0, new object[2] { newTime, true });
	}

	[PunRPC]
	private void RPC_SyncTime(float time, bool timerActive, PhotonMessageInfo messageInfo)
	{
		double num = PhotonNetwork.Time - messageInfo.SentServerTime;
		timeSinceRunStarted = time + (float)num;
		this.timerActive = timerActive;
	}
}
