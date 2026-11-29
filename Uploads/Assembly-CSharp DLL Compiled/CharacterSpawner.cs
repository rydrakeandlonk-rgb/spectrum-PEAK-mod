using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Peak;
using Peak.Dev;
using Peak.Network;
using Photon.Pun;
using Photon.Realtime;
using Portningsbolaget.Utilities;
using Unity.Multiplayer.PlayMode;
using UnityEngine;
using Zorro.Core;
using Zorro.Core.Serizalization;

public class CharacterSpawner : MonoBehaviourPunCallbacks
{
	public enum SpawnFlavor
	{
		Instant,
		PassedOut,
		Poof,
		Lobby
	}

	private CachedPlayerList _playerList;

	private const float SpawnAttemptCooldown = 2f;

	public Item[] itemsToSpawnWith;

	private float _timeLastLocalSpawnStarted;

	private bool hasSpawnedPlayer;

	private bool isSpawningPlayer;

	private bool waitingForIslandInit;

	private Dictionary<int, float> attemptedSpawns = new Dictionary<int, float>();

	private int _frameMapHandlerStarted = -1;

	public static bool BlockPassOutSpawns { get; set; }

	private bool CanSpawnCharacters
	{
		get
		{
			if (!CurrentPlayer.Tags.Contains("NoCharacter"))
			{
				return !hasSpawnedPlayer;
			}
			return false;
		}
	}

	private static Vector3 CurrentRevivePoint
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			return MapHandler.CurrentBaseCampSpawnPoint.position;
		}
	}

	public static Vector3 RandomBaseCampOffset
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			float num = Random.Range(1.75f, 2.5f);
			Vector2 insideUnitCircle = Random.insideUnitCircle;
			Vector2 val = num * insideUnitCircle.normalized;
			return new Vector3(val.x, Random.Range(6f, 7f), val.y);
		}
	}

	private static bool ScoutsWereRevivedAtCurrentBaseCamp
	{
		get
		{
			switch (Singleton<MapHandler>.Instance.GetCurrentSegment())
			{
			case Segment.Void:
				return true;
			case Segment.Peak:
				return false;
			case Segment.TheKiln:
				if (!LavaRising.LavaActive(Segment.TheKiln))
				{
					return MapHandler.BaseCampHasRevived;
				}
				return false;
			case Segment.Beach:
			case Segment.Tropics:
			case Segment.Alpine:
			case Segment.Caldera:
				return MapHandler.BaseCampHasRevived;
			default:
				return false;
			}
		}
	}

	private SpawnPoint GetSpawnPoint(int actorNumber)
	{
		return SpawnPoint.GetSpawnPoint(actorNumber);
	}

	private void Update()
	{
		if (NetCode.Session.InRoom)
		{
			if (NetCode.Session.IsHost)
			{
				HostUpdate();
			}
			else
			{
				ClientUpdate();
			}
		}
		static void ClientUpdate()
		{
		}
		void HostUpdate()
		{
			if (!PlayerHandler.TryGetCharacter(NetCode.Session.SeatNumber, out var character))
			{
				SpawnHostCharacter();
			}
			else
			{
				Player[] array = _playerList.Get();
				foreach (Player val in array)
				{
					if (!PlayerHandler.TryGetCharacter(val.ActorNumber, out character) && (!attemptedSpawns.ContainsKey(val.ActorNumber) || !(Time.realtimeSinceStartup - attemptedSpawns[val.ActorNumber] < 2f)))
					{
						attemptedSpawns[val.ActorNumber] = Time.realtimeSinceStartup;
						if (!val.IsLocal)
						{
							string customPropertyUserIDIfExists = ReconnectHandler.GetCustomPropertyUserIDIfExists(val);
							if (ReconnectHandler.TryGetReconnectData(customPropertyUserIDIfExists, out var data, out var achievementData) && GameHandler.IsOnIsland)
							{
								Segment segment = (VoidBiome.VoidBiomeActive ? Segment.Void : MapHandler.BaseCampScoutStatue.SegmentNumber);
								bool scoutsWereRevivedAtCurrentBaseCamp = ScoutsWereRevivedAtCurrentBaseCamp;
								bool flag = segment != Segment.Beach && data.lastRevivedSegment == segment;
								bool flag2 = (!RunSettings.isMiniRun & scoutsWereRevivedAtCurrentBaseCamp) && !flag;
								if (VoidBiome.VoidBiomeActive && VoidBiome.SoulFreedStatus == 1)
								{
									flag2 = false;
									data.dead = true;
								}
								Debug.Log((object)($"Reconnect data found for {customPropertyUserIDIfExists}/{Utilities.GetSha256Hash(customPropertyUserIDIfExists)} ({val.ActorNumber})! " + "Sending: " + Pretty.Print(data) + $"\nCurrent base camp: {segment} | Revive used: {scoutsWereRevivedAtCurrentBaseCamp}"));
								OrbFogHandler.InitFogIfExists(val);
								((MonoBehaviourPun)this).photonView.RPC("RPC_ReconnectingPlayerSpawn", val, new object[5]
								{
									MapHandler.CurrentSegmentNumber,
									data,
									achievementData,
									flag2,
									Singleton<MapHandler>.Instance.LastRevivedSegment
								});
							}
							else if (RunSettings.isMiniRun && GameHandler.IsOnIsland)
							{
								Segment segment2 = (Segment)RunSettings.GetValue(RunSettings.SETTINGTYPE.MiniRunBiome);
								if (Singleton<MapHandler>.Instance.GetCurrentSegment() != segment2)
								{
									Debug.LogWarning((object)"Would like to spawn player into mini run, but the map segment isn't set yet! Waiting a little longer...");
									break;
								}
								Debug.Log((object)"Fresh player connected for mini run. Having them spawn at beginning of run.");
								OrbFogHandler.InitFogIfExists(val);
								((MonoBehaviourPun)this).photonView.RPC("RPC_MiniRunPlayerSpawn", val, new object[1] { segment2 });
							}
							else
							{
								Debug.Log((object)$"No reconnect data found for {customPropertyUserIDIfExists}/{Utilities.GetSha256Hash(customPropertyUserIDIfExists)} ({val.ActorNumber}). Requesting fresh spawn.");
								bool flag3 = GameHandler.IsOnIsland && MapHandler.BaseCampHasRevived && MapHandler.LastSeenCampfireIsSafe;
								OrbFogHandler.InitFogIfExists(val);
								((MonoBehaviourPun)this).photonView.RPC("RPC_NewPlayerSpawn", val, new object[3]
								{
									GameHandler.IsOnIsland ? MapHandler.CurrentSegmentNumber : Segment.Beach,
									flag3,
									GameHandler.IsOnIsland ? Singleton<MapHandler>.Instance.LastRevivedSegment : int.MinValue
								});
							}
						}
					}
				}
			}
		}
	}

	private void SpawnHostCharacter()
	{
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		SpawnPoint spawnPoint = GetSpawnPoint(NetCode.Session.SeatNumber);
		Debug.Log((object)("Attempting to spawn host's local character -- " + NetCode.Session.NickName + " " + $"[Actor #{NetCode.Session.SeatNumber}] (that's me)"));
		if (GameHandler.IsInGameplayScene && (Quicksave.ShouldUseSaveData || RunSettings.isMiniRun))
		{
			if (!MapHandler.ExistsAndInitialized)
			{
				Debug.Log((object)"Waiting for maphandler to initialize before we attempt spawn");
				return;
			}
			if (_frameMapHandlerStarted < 0)
			{
				Debug.Log((object)"MapHandler has awoken! Waiting a few more frames before attempting to spawn host.");
				_frameMapHandlerStarted = Time.frameCount;
				return;
			}
			if (Time.frameCount - _frameMapHandlerStarted < 3)
			{
				return;
			}
		}
		if (Quicksave.ShouldUseSaveData)
		{
			Quicksave.PopulateMapAndPlayerStates();
			Campfire previousCampfire = MapHandler.PreviousCampfire;
			Debug.Log((object)("Picked " + ((Object)previousCampfire).name + " as spawn point."), (Object)(object)previousCampfire);
			ReconnectData savedHostState = Quicksave.SavedHostState;
			savedHostState.dead = false;
			savedHostState.deathTimer = 0f;
			Character character = SpawnMyPlayerCharacter(SpawnFlavor.Poof, ((Component)previousCampfire).transform, RandomBaseCampOffset);
			MountainProgressHandler.DisplaySegmentTitleAfterDelay((int)savedHostState.mapSegment, 2f);
			if (savedHostState.isSkeleton)
			{
				character.data.SetSkeleton(active: true);
			}
			ApplyAndPushReconnectData(character, savedHostState);
		}
		else if (GameHandler.IsOnIsland)
		{
			if (!spawnPoint.startPassedOut)
			{
				Debug.LogWarning((object)("Spawn point " + ((Object)spawnPoint).name + " does NOT say to spawn passed out. Is it broken?"), (Object)(object)spawnPoint);
			}
			SpawnMyPlayerCharacter(spawnPoint.startPassedOut ? SpawnFlavor.PassedOut : SpawnFlavor.Instant, null, default, initializeNewScout: true);
		}
		else
		{
			SpawnSelfInAirport();
		}
	}

	private Character SpawnMyPlayerCharacter(SpawnFlavor spawnFlavor = SpawnFlavor.Instant, Transform spawnOverride = null, Vector3 spawnOffset = default(Vector3), bool initializeNewScout = false)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		Debug.Log((object)$"Spawning: {spawnFlavor} {initializeNewScout}");
		if (initializeNewScout || GameHandler.IsOnDeveloperIsland)
		{
			Singleton<AchievementManager>.Instance.InitRunBasedValues();
		}
		if (GameHandler.TryGetStatus<SceneSwitchingStatus>(out var _))
		{
			GameHandler.ClearStatus<SceneSwitchingStatus>();
		}
		Character character = Character.localCharacter;
		if (CanSpawnCharacters)
		{
			hasSpawnedPlayer = true;
			Transform val = spawnOverride ?? ((Component)GetSpawnPoint(NetCode.Session.SeatNumber)).transform;
			Vector3 val2 = val.position + spawnOffset;
			Debug.Log((object)string.Format("Spawning myself ({0} [{1}]) at {2}! (Flavor: {3})", new object[4]
			{
				NetCode.Session.NickName,
				NetCode.Session.SeatNumber,
				val2,
				spawnFlavor
			}));
			character = PhotonNetwork.Instantiate("Character", val2, val.rotation, (byte)0, (object[])null).GetComponent<Character>();
			character.data.spawnPoint = val;
			if (spawnFlavor == SpawnFlavor.PassedOut && !BlockPassOutSpawns)
			{
				character.StartPassedOutOnTheBeach();
			}
			else if (spawnFlavor == SpawnFlavor.Poof)
			{
				character.PlayPoofVFX(val2);
			}
			if (spawnFlavor != SpawnFlavor.Lobby)
			{
				Singleton<MountainProgressHandler>.Instance.CheckProgress(playAnimation: false);
			}
			if (initializeNewScout)
			{
				((MonoBehaviourPun)character).photonView.RPC("RPCA_InitializeScoutReport", (RpcTarget)0, Array.Empty<object>());
			}
		}
		else if (!hasSpawnedPlayer)
		{
			Debug.Log((object)"Skipping character spawn because of MPPM tags");
		}
		if ((Object)(object)Player.localPlayer == (Object)null)
		{
			Debug.Log((object)"Spawning local player object.");
			PhotonNetwork.Instantiate("Player", Vector3.zero, Quaternion.identity, (byte)0, (object[])null);
		}
		if (Application.isEditor && PhotonNetwork.IsMasterClient && !GameUtils.instance.m_inAirport)
		{
			TryDebugSpawnWarp();
		}
		return character;
	}

	private void TryDebugSpawnWarp()
	{
		if (CurrentPlayer.Tags.Contains("StartAtBiome2"))
		{
			MapHandler.JumpToSegment(Segment.Tropics);
		}
		else if (CurrentPlayer.Tags.Contains("StartAtBiome3"))
		{
			MapHandler.JumpToSegment(Segment.Alpine);
		}
		else if (CurrentPlayer.Tags.Contains("StartAtBiome4"))
		{
			MapHandler.JumpToSegment(Segment.Caldera);
		}
	}

	private static void KillImmediately(Character self)
	{
		Debug.Log((object)("Killing " + ((Object)self).name + " now that they're spawned."));
		((MonoBehaviourPun)self).photonView.RPC("RPCA_Die", (RpcTarget)0, Array.Empty<object>());
		Character.localCharacter.data.deathTimer = 5f;
	}

	private static void DeathOnArrival()
	{
		if ((Object)(object)Character.localCharacter == (Object)null)
		{
			PlayerHandler.CharacterRegistered = (Action<Character>)Delegate.Combine(PlayerHandler.CharacterRegistered, new Action<Character>(WaitThenDie));
		}
		else
		{
			KillImmediately(Character.localCharacter);
		}
		static void WaitThenDie(Character registeredCharacter)
		{
			if (((MonoBehaviourPun)registeredCharacter).photonView.IsMine)
			{
				PlayerHandler.CharacterRegistered = (Action<Character>)Delegate.Remove(PlayerHandler.CharacterRegistered, new Action<Character>(WaitThenDie));
				KillImmediately(registeredCharacter);
			}
		}
	}

	private IEnumerator ReviveBeforeSpawn(ReconnectData reconnectData)
	{
		reconnectData.dead = false;
		reconnectData.deathTimer = 0f;
		reconnectData.fullyPassedOut = false;
		int num = Enum.GetNames(typeof(CharacterAfflictions.STATUSTYPE)).Length;
		for (int i = 0; i < num; i++)
		{
			CharacterAfflictions.STATUSTYPE sTATUSTYPE = (CharacterAfflictions.STATUSTYPE)i;
			if (sTATUSTYPE != CharacterAfflictions.STATUSTYPE.Weight && sTATUSTYPE != CharacterAfflictions.STATUSTYPE.Crab && sTATUSTYPE != CharacterAfflictions.STATUSTYPE.Curse)
			{
				reconnectData.currentStatuses[i] = 0f;
			}
		}
		Character self = SpawnSelfAtSpecificPosition(SpawnFlavor.Poof, CurrentRevivePoint + RandomBaseCampOffset);
		MountainProgressHandler.DisplaySegmentTitleAfterDelay((int)reconnectData.mapSegment, 2f);
		yield return null;
		ApplyAndPushReconnectData(self, reconnectData, wasRevivedBeforeSpawn: true);
		Character.ApplyPostReviveStatus(self.refs.afflictions);
	}

	private void SpawnSelfInAirport()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Debug.Log((object)"Spawning local character in airport.");
		SpawnMyPlayerCharacter(SpawnFlavor.Lobby);
	}

	private void SpawnSelfOnShore()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Debug.Log((object)"Spawning fresh on the shore. Game hasn't started");
		SpawnMyPlayerCharacter(SpawnFlavor.PassedOut, null, default, initializeNewScout: true);
	}

	private void SpawnDeadAtBaseCamp(bool andRevive)
	{
		Singleton<AchievementManager>.Instance.InitRunBasedValues();
		((MonoBehaviour)this).StartCoroutine(LateConnectRoutine());
		IEnumerator LateConnectRoutine()
		{
			if (VoidBiome.VoidBiomeActive)
			{
				Vector3 spawnPosition = VoidBiome.instance.GetSpawnPosition(NetCode.Session.SeatNumber);
				SpawnSelfAtSpecificPosition(SpawnFlavor.Poof, spawnPosition, initializeScout: true);
				if (!andRevive)
				{
					DeathOnArrival();
				}
				MountainProgressHandler.JumpToSegment(6);
				MountainProgressHandler.DisplaySegmentTitleAfterDelay(6, 2f);
			}
			else
			{
				Transform currentBaseCampSpawnPoint = MapHandler.CurrentBaseCampSpawnPoint;
				Vector3 baseCampSpawn = currentBaseCampSpawnPoint.position + RandomBaseCampOffset;
				Transform transform = ((Component)SpawnPoint.LocalSpawnPoint).transform;
				Character self = SpawnMyPlayerCharacter(SpawnFlavor.Instant, transform, default, initializeNewScout: true);
				DeathOnArrival();
				int currentSegment = (int)Singleton<MapHandler>.Instance.GetCurrentSegment();
				MountainProgressHandler.JumpToSegment(andRevive ? (currentSegment - 1) : currentSegment);
				MountainProgressHandler.DisplaySegmentTitleAfterDelay(currentSegment, 2f);
				if (andRevive)
				{
					yield return null;
					Debug.Log((object)("Reviving freshly spawned " + ((Object)self).name + "!"));
					Segment segmentNumber = MapHandler.BaseCampScoutStatue.SegmentNumber;
					((MonoBehaviourPun)self).photonView.RPC("RPCA_ReviveAtPosition", (RpcTarget)0, new object[3]
					{
						baseCampSpawn,
						true,
						(int)segmentNumber
					});
					yield return null;
					while (self.warping)
					{
						yield return null;
					}
					self.StartPassedOutOnTheBeach();
				}
			}
		}
	}

	private Character SpawnSelfAtSpecificPosition(SpawnFlavor spawnFlavor, Vector3 position, bool initializeScout = false)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Vector3 spawnOffset = position - ((Component)SpawnPoint.LocalSpawnPoint).transform.position;
		return SpawnMyPlayerCharacter(spawnFlavor, ((Component)SpawnPoint.LocalSpawnPoint).transform, spawnOffset, initializeScout);
	}

	private static void ApplyAndPushReconnectData(Character self, ReconnectData data, bool wasRevivedBeforeSpawn = false)
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		((MonoBehaviourPun)self).photonView.RPC("RPCA_SyncScoutReport", (RpcTarget)0, new object[2] { data.scoutReport, wasRevivedBeforeSpawn });
		Debug.Log((object)("Restoring state from ReconnectData: " + Pretty.Print(data)));
		self.refs.afflictions.ApplyReconnectData(data);
		self.data.extraStamina = data.extraStamina;
		self.data.SetPetrify(data.petrify);
		((MonoBehaviourPun)self.player).photonView.RPC("SyncInventoryRPC", (RpcTarget)0, new object[2]
		{
			IBinarySerializable.ToManagedArray<InventorySyncData>(data.inventorySyncData),
			true
		});
		if (data.inventorySyncData.tempSlot.ItemID != ushort.MaxValue)
		{
			self.refs.items.EquipSlot(Optionable<byte>.Some((byte)250));
		}
		else if (data.equippedSlot != byte.MaxValue)
		{
			self.refs.items.EquipSlot(Optionable<byte>.Some(data.equippedSlot));
		}
		if (data.dead)
		{
			if (data.position == Vector3.zero)
			{
				Debug.LogWarning((object)(((Object)self).name + " was spawned in with bad position data! Giving them an arbitrary spawn pos for their initial position."));
				data.position = ((Component)SpawnPoint.LocalSpawnPoint).transform.position;
			}
			self.SetDeadAfterReconnect(data.position);
		}
	}

	[PunRPC]
	public void RPC_ReconnectingPlayerSpawn(Segment currentMapStage, ReconnectData reconnectData, SerializableRunBasedValues achievementData, bool canRevive, int lastReviveSegment, PhotonMessageInfo info)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if (info.Sender.ActorNumber == NetCode.Session.HostId)
		{
			if (isSpawningPlayer)
			{
				Debug.Log((object)"Ignoring additional spawn requests because we're already doing it.");
				return;
			}
			Debug.Log((object)("Initializing reconnect routine for " + NetCode.Session.NickName + " \n" + $"Segment: {currentMapStage} | "));
			isSpawningPlayer = true;
			ReconnectingPlayerSpawn(currentMapStage, reconnectData, achievementData, canRevive, lastReviveSegment);
		}
	}

	private void ReconnectingPlayerSpawn(Segment currentMapStage, ReconnectData reconnectData, SerializableRunBasedValues achievementData, bool canRevive, int lastReviveSegment)
	{
		if (GameHandler.IsOnIsland)
		{
			_ = reconnectData.isValid;
		}
		if (hasSpawnedPlayer)
		{
			Debug.LogWarning((object)"Ignoring spawn request because we already spawned this player.");
			return;
		}
		Singleton<AchievementManager>.Instance.InitRunBasedValues(achievementData);
		((MonoBehaviour)this).StartCoroutine(ReconnectRoutine());
		IEnumerator ReconnectRoutine()
		{
			yield return (object)new WaitForEndOfFrame();
			MapHandler.SetSegmentOnSpawn(currentMapStage, lastReviveSegment);
			Vector3 baseCampPosition = MapHandler.CurrentBaseCampSpawnPoint.position;
			bool flag = !reconnectData.dead && (currentMapStage == reconnectData.mapSegment || Vector3.Distance(reconnectData.position, baseCampPosition) < 12f);
			if (canRevive)
			{
				Debug.Log((object)"Scout should be able to spawn in alive even if they would normally be dead");
			}
			Character self;
			if (reconnectData.dead)
			{
				if (canRevive)
				{
					yield return ReviveBeforeSpawn(reconnectData);
					yield break;
				}
				Debug.Log((object)"Reconnecting player is dead! Putting them in the death zone");
				self = SpawnSelfAtSpecificPosition(SpawnFlavor.Poof, Character.DeathPos());
				ApplyAndPushReconnectData(self, reconnectData);
			}
			else
			{
				Debug.Log((object)"Reconnecting player is on the map!");
				self = SpawnSelfAtSpecificPosition(SpawnFlavor.Poof, reconnectData.position);
				if (reconnectData.isSkeleton)
				{
					self.data.SetSkeleton(active: true);
				}
				ApplyAndPushReconnectData(self, reconnectData);
				if (flag)
				{
					if (Singleton<MapHandler>.Instance.GetCurrentSegment() != Segment.Void)
					{
						MountainProgressHandler.DisplaySegmentTitleAfterDelay((int)reconnectData.mapSegment, 2f);
					}
				}
				else
				{
					DeathOnArrival();
				}
			}
			bool willRevive = !flag & canRevive;
			yield return WaitUntilCharacterInitialized();
			Debug.Log((object)"Local character spawned and registered!");
			Singleton<MountainProgressHandler>.Instance.CheckProgress(playAnimation: false);
			if (willRevive)
			{
				yield return null;
				Debug.Log((object)("Reviving reconnecting player " + ((Object)self).name + "!"));
				((MonoBehaviourPun)self).photonView.RPC("RPCA_ReviveAtPosition", (RpcTarget)0, new object[3]
				{
					baseCampPosition + RandomBaseCampOffset,
					true,
					(int)MapHandler.CurrentSegmentNumber
				});
			}
		}
	}

	private static IEnumerator WaitUntilCharacterInitialized()
	{
		while ((Object)(object)Character.localCharacter == (Object)null)
		{
			yield return null;
		}
	}

	[PunRPC]
	public void RPC_MiniRunPlayerSpawn(Segment miniRunSegment, PhotonMessageInfo info)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (info.Sender.IsMasterClient)
		{
			_ = NetCode.Session.IsHost;
			if (!hasSpawnedPlayer && !waitingForIslandInit)
			{
				((MonoBehaviour)this).StartCoroutine(MiniRunRoutine());
			}
		}
		IEnumerator MiniRunRoutine()
		{
			waitingForIslandInit = true;
			while (!GameHandler.IsOnIslandAndInitialized)
			{
				yield return null;
			}
			yield return null;
			waitingForIslandInit = false;
			MapHandler.SetSegmentOnSpawn(miniRunSegment, 0);
			SpawnMyPlayerCharacter(SpawnFlavor.PassedOut, MapHandler.CurrentBaseCampSpawnPoint, RandomBaseCampOffset, initializeNewScout: true);
			MountainProgressHandler.DisplaySegmentTitleAfterDelay((int)miniRunSegment, 5f);
		}
	}

	[PunRPC]
	public void RPC_NewPlayerSpawn(Segment currentMapStage, bool canRevive, int lastReviveSegment, PhotonMessageInfo info)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (info.Sender.IsMasterClient)
		{
			_ = NetCode.Session.IsHost;
			if (hasSpawnedPlayer || isSpawningPlayer)
			{
				Debug.Log((object)"Ignoring spawn request because we're already doing it.");
				return;
			}
			isSpawningPlayer = true;
			((MonoBehaviour)this).StartCoroutine(NewPlayerRoutine());
		}
		IEnumerator NewPlayerRoutine()
		{
			yield return (object)new WaitForEndOfFrame();
			if (GameHandler.IsOnIsland)
			{
				MapHandler.SetSegmentOnSpawn(currentMapStage, lastReviveSegment);
				if (!GameHandler.PlayersHaveLeftShore)
				{
					SpawnSelfOnShore();
				}
				else
				{
					SpawnDeadAtBaseCamp(canRevive);
				}
			}
			else
			{
				SpawnSelfInAirport();
			}
		}
	}
}
