using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Peak;
using Peak.Network;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using Zorro.Core;
using Zorro.Core.CLI;
using Zorro.PhotonUtility;

public class MapHandler : Singleton<MapHandler>
{
	[Serializable]
	public class MapSegment
	{
		[SerializeField]
		private Biome.BiomeType _biome;

		[SerializeField]
		private GameObject _segmentParent;

		[SerializeField]
		private GameObject _segmentCampfire;

		public GameObject wallNext;

		public GameObject wallPrevious;

		public Transform reconnectSpawnPos;

		[SerializeField]
		private DayNightProfile _dayNightProfile;

		public bool hasVariant;

		public int variantBiomeIndex;

		public bool isVariant;

		public Biome.BiomeType biome
		{
			get
			{
				if (hasVariant && Singleton<MapHandler>.Instance.BiomeIsPresent(Singleton<MapHandler>.Instance.GetVariantSegmentFromBiome(variantBiomeIndex).biome))
				{
					return Singleton<MapHandler>.Instance.GetVariantSegmentFromBiome(variantBiomeIndex).biome;
				}
				return _biome;
			}
		}

		public GameObject segmentParent
		{
			get
			{
				if (hasVariant && Singleton<MapHandler>.Instance.BiomeIsPresent(Singleton<MapHandler>.Instance.GetVariantSegmentFromBiome(variantBiomeIndex).biome))
				{
					return Singleton<MapHandler>.Instance.GetVariantSegmentFromBiome(variantBiomeIndex).segmentParent;
				}
				return _segmentParent;
			}
		}

		public GameObject segmentCampfire
		{
			get
			{
				if (hasVariant && Singleton<MapHandler>.Instance.BiomeIsPresent(Singleton<MapHandler>.Instance.GetVariantSegmentFromBiome(variantBiomeIndex).biome))
				{
					return Singleton<MapHandler>.Instance.GetVariantSegmentFromBiome(variantBiomeIndex).segmentCampfire;
				}
				return _segmentCampfire;
			}
		}

		public DayNightProfile dayNightProfile
		{
			get
			{
				if (hasVariant && Singleton<MapHandler>.Instance.BiomeIsPresent(Singleton<MapHandler>.Instance.GetVariantSegmentFromBiome(variantBiomeIndex).biome))
				{
					return Singleton<MapHandler>.Instance.GetVariantSegmentFromBiome(variantBiomeIndex).dayNightProfile;
				}
				return _dayNightProfile;
			}
		}
	}

	public Transform globalParent;

	private int _lastRevivedSegment = int.MinValue;

	public MapSegment[] segments;

	public MapSegment[] variantSegments;

	public Transform respawnThePeak;

	public LavaRising lavaRising;

	private int currentSegment;

	private bool hasSpawnedInitialSpawners;

	private bool hasFinishedStartRoutine;

	private ListenerHandle debugCommandHandle;

	private bool hasEnded;

	private bool hasCutsceneEnded;

	private List<PhotonView> viewsToDestoryIfNotAlreadyWhenSwitchingSegments = new List<PhotonView>();

	public List<Biome.BiomeType> biomes = new List<Biome.BiomeType>();

	private List<SpawnedItemTracker> _spawnTrackers;

	private static readonly Vector3 s_LooseItemOffset = new Vector3(0f, 0.1f, 0f);

	private bool voidInitialized;

	public int LastRevivedSegment
	{
		get
		{
			if (!VoidBiome.VoidBiomeActive)
			{
				return _lastRevivedSegment;
			}
			return 6;
		}
		private set
		{
			_lastRevivedSegment = value;
		}
	}

	public static bool Exists => (Object)(object)Singleton<MapHandler>.Instance != (Object)null;

	public static bool ExistsAndInitialized
	{
		get
		{
			if (Exists)
			{
				return Singleton<MapHandler>.Instance.hasFinishedStartRoutine;
			}
			return false;
		}
	}

	public static MapSegment CurrentMapSegment => Singleton<MapHandler>.Instance.segments[Singleton<MapHandler>.Instance.currentSegment];

	public static bool LastSeenCampfireIsSafe
	{
		get
		{
			if (VoidBiome.VoidBiomeActive)
			{
				return VoidBiome.SoulFreedStatus != 1;
			}
			if (Singleton<MapHandler>.Instance.currentSegment < 4)
			{
				if (OrbFogHandler.IsFoggingCurrentSegment)
				{
					return CurrentCampfire.EveryoneInRange();
				}
				return true;
			}
			return !LavaRising.LavaActive(Segment.TheKiln);
		}
	}

	private static bool PreviousSegmentIsStillBaseCamp
	{
		get
		{
			if (VoidBiome.VoidBiomeActive)
			{
				return false;
			}
			if (Singleton<MapHandler>.Instance.currentSegment != 0)
			{
				if (Singleton<MapHandler>.Instance.currentSegment != 4)
				{
					return !CurrentCampfire.EveryoneInRange();
				}
				return true;
			}
			return false;
		}
	}

	public static RespawnChest BaseCampScoutStatue
	{
		get
		{
			if (!PreviousSegmentIsStillBaseCamp)
			{
				return CurrentScoutStatue;
			}
			return PreviousScoutStatue;
		}
	}

	public static bool BaseCampHasRevived
	{
		get
		{
			if (!VoidBiome.VoidBiomeActive)
			{
				if (Singleton<MapHandler>.Instance.currentSegment != Singleton<MapHandler>.Instance.LastRevivedSegment)
				{
					if (PreviousSegmentIsStillBaseCamp)
					{
						return Singleton<MapHandler>.Instance.LastRevivedSegment == Singleton<MapHandler>.Instance.currentSegment - 1;
					}
					return false;
				}
				return true;
			}
			return true;
		}
	}

	public static Transform CurrentBaseCampSpawnPoint
	{
		get
		{
			if (!VoidBiome.VoidBiomeActive)
			{
				if (!PreviousSegmentIsStillBaseCamp)
				{
					if (Singleton<MapHandler>.Instance.GetCurrentSegment() != Segment.Beach)
					{
						return ((Component)CurrentCampfire).transform;
					}
					return ((Component)SpawnPoint.LocalSpawnPoint).transform;
				}
				return ((Component)PreviousCampfire).transform;
			}
			return VoidBiome.instance.GetSpawnPoint(NetCode.Session.SeatNumber);
		}
	}

	public static Campfire PreviousCampfire
	{
		get
		{
			if (Singleton<MapHandler>.Instance.currentSegment != 0 && !VoidBiome.VoidBiomeActive)
			{
				return GetCampfireRoot(Singleton<MapHandler>.Instance.currentSegment - 1).GetComponentInChildren<Campfire>(true);
			}
			return null;
		}
	}

	public static RespawnChest PreviousScoutStatue
	{
		get
		{
			if (Singleton<MapHandler>.Instance.currentSegment != 0 && !VoidBiome.VoidBiomeActive)
			{
				if (Singleton<MapHandler>.Instance.GetCurrentSegment() != Segment.TheKiln)
				{
					return GetCampfireRoot(Singleton<MapHandler>.Instance.currentSegment - 1).GetComponentInChildren<RespawnChest>();
				}
				return ((Component)Singleton<MapHandler>.Instance.segments[Singleton<MapHandler>.Instance.currentSegment - 1].segmentParent.GetComponentInParent<Biome>(true)).GetComponentInChildren<RespawnChest>(true);
			}
			return null;
		}
	}

	public static Campfire CurrentCampfire => GetCampfireRoot(Singleton<MapHandler>.Instance.currentSegment).GetComponentInChildren<Campfire>();

	public static RespawnChest CurrentScoutStatue
	{
		get
		{
			if ((int)Singleton<MapHandler>.Instance.GetCurrentSegment() <= 3)
			{
				if (Singleton<MapHandler>.Instance.GetCurrentSegment() != Segment.Caldera)
				{
					return GetCampfireRoot(Singleton<MapHandler>.Instance.currentSegment).GetComponentInChildren<RespawnChest>();
				}
				return ((Component)Singleton<MapHandler>.Instance.segments[Singleton<MapHandler>.Instance.currentSegment].segmentParent.transform.parent).gameObject.GetComponentInChildren<RespawnChest>();
			}
			return null;
		}
	}

	private static List<SpawnedItemTracker> SpawnTrackers
	{
		get
		{
			EnsureSpawnTrackersAttached();
			return Singleton<MapHandler>.Instance._spawnTrackers;
		}
	}

	public static IEnumerable<Item> ItemsAroundCampfire
	{
		get
		{
			Segment segment = Singleton<MapHandler>.Instance.GetCurrentSegment();
			if ((int)segment < 1 || (int)segment > 4)
			{
				yield break;
			}
			Vector3 rootPos = GetCampfireRoot((int)(segment - 1)).transform.position;
			int numNullItems = 0;
			foreach (Item aLL_ITEM in Item.ALL_ITEMS)
			{
				if (!Object.op_Implicit((Object)(object)aLL_ITEM))
				{
					numNullItems++;
				}
				else if (aLL_ITEM.itemState == ItemState.Ground && !(Vector3.Distance(rootPos, aLL_ITEM.transform.position) > 40f))
				{
					yield return aLL_ITEM;
				}
			}
			_ = numNullItems;
		}
	}

	public bool inNadir => GetCurrentBiome() == Biome.BiomeType.Void;

	public static Segment CurrentSegmentNumber => Singleton<MapHandler>.Instance.GetCurrentSegment();

	public static GameObject GetCampfireRoot(int segmentIndex)
	{
		if (segmentIndex >= 0)
		{
			return Singleton<MapHandler>.Instance.segments[segmentIndex].segmentCampfire;
		}
		return null;
	}

	protected override void Awake()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		hasFinishedStartRoutine = false;
		base.Awake();
		debugCommandHandle = CustomCommands<CustomCommandType>.RegisterListener<SyncMapHandlerDebugCommandPackage>((Action<SyncMapHandlerDebugCommandPackage>)OnPackageHandle);
		if (Application.isEditor)
		{
			DetectBiomes();
		}
	}

	public override void OnDestroy()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		base.OnDestroy();
		CustomCommands<CustomCommandType>.UnregisterListener(debugCommandHandle);
	}

	private static void EnsureSpawnTrackersAttached()
	{
		if (Singleton<MapHandler>.Instance._spawnTrackers != null)
		{
			return;
		}
		Singleton<MapHandler>.Instance._spawnTrackers = new List<SpawnedItemTracker>();
		MapSegment[] array = Singleton<MapHandler>.Instance.segments;
		SpawnedItemTracker spawnedItemTracker2 = default;
		for (int i = 0; i < array.Length; i++)
		{
			if ((Object)(object)array[i].segmentCampfire == (Object)null)
			{
				continue;
			}
			ISpawner[] componentsInChildren = ((Component)((array[i].biome == Biome.BiomeType.Swamp) ? array[i].segmentCampfire.transform.parent : array[i].segmentCampfire.transform)).GetComponentsInChildren<ISpawner>(true);
			int num = 0;
			foreach (Component item in componentsInChildren.Cast<Component>())
			{
				num++;
				SpawnedItemTracker spawnedItemTracker = item.gameObject.AddComponent<SpawnedItemTracker>();
				spawnedItemTracker.Init();
				Singleton<MapHandler>.Instance._spawnTrackers.Add(spawnedItemTracker);
			}
			_ = 0;
			if (i == 3)
			{
				RespawnChest componentInChildren = ((Component)array[i].segmentParent.transform.parent).gameObject.GetComponentInChildren<RespawnChest>();
				if (Object.op_Implicit((Object)(object)componentInChildren) && !((Component)componentInChildren).TryGetComponent<SpawnedItemTracker>(ref spawnedItemTracker2))
				{
					SpawnedItemTracker spawnedItemTracker3 = ((Component)componentInChildren).gameObject.AddComponent<SpawnedItemTracker>();
					spawnedItemTracker3.Init();
					Singleton<MapHandler>.Instance._spawnTrackers.Add(spawnedItemTracker3);
				}
			}
		}
		SingleItemSpawner[] array2 = Object.FindObjectsByType<SingleItemSpawner>((FindObjectsInactive)1, (FindObjectsSortMode)1);
		foreach (SingleItemSpawner singleItemSpawner in array2)
		{
			if (((Object)singleItemSpawner).name.Contains("Backpack"))
			{
				SpawnedItemTracker spawnedItemTracker4 = ((Component)singleItemSpawner).gameObject.AddComponent<SpawnedItemTracker>();
				spawnedItemTracker4.Init();
				Singleton<MapHandler>.Instance._spawnTrackers.Add(spawnedItemTracker4);
			}
		}
	}

	public static void PopulateSpawnHistories(Dictionary<Hash128, List<SpawnedItemTracker.SpawnRecord>> spawnRecords)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		foreach (SpawnedItemTracker spawnTracker in SpawnTrackers)
		{
			if (spawnRecords.ContainsKey(spawnTracker.SpawnerId))
			{
				spawnTracker.PopulateHistory(spawnRecords[spawnTracker.SpawnerId]);
			}
		}
	}

	public static Luggage[] GetBaseCampLuggage(Segment segment)
	{
		if ((int)segment < 1 || (int)segment > 4)
		{
			return new Luggage[0];
		}
		GameObject campfireRoot = GetCampfireRoot((int)(segment - 1));
		if (segment == Segment.TheKiln && Singleton<MapHandler>.Instance.BiomeIsPresent(Biome.BiomeType.Swamp))
		{
			return ((Component)campfireRoot.transform.parent).GetComponentsInChildren<Luggage>();
		}
		return campfireRoot.GetComponentsInChildren<Luggage>();
	}

	public static void RespawnSavedBaseCampItems(Segment segment, List<int> openLuggageIds, List<SpawnedItemTracker.SpawnRecord> looseItems)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Luggage[] baseCampLuggage = GetBaseCampLuggage(segment);
		PhotonView val = default;
		foreach (Luggage luggage in baseCampLuggage)
		{
			if (((Component)luggage).TryGetComponent<PhotonView>(ref val) && openLuggageIds.Contains(val.ViewID))
			{
				luggage.OpenImmediatelyNoNotify();
			}
		}
		foreach (SpawnedItemTracker.SpawnRecord looseItem in looseItems)
		{
			looseItem.Spawn(s_LooseItemOffset);
		}
	}

	public static void InitializeMap()
	{
		EnsureSpawnTrackersAttached();
		CurrentScoutStatue.SegmentNumber = Segment.Beach;
		if (Object.op_Implicit((Object)(object)VoidBiome.instance))
		{
			Singleton<MapHandler>.Instance.SetUpVoidSegment();
		}
		CurrentScoutStatue.ReviveUsed += (RespawnChest statue) =>
		{
			Singleton<MapHandler>.Instance.LastRevivedSegment = (int)statue.SegmentNumber;
		};
		MapSegment[] array = Singleton<MapHandler>.Instance.segments;
		for (int num = 1; num < array.Length; num++)
		{
			array[num].segmentParent.SetActive(false);
			if ((Object)(object)array[num].segmentCampfire != (Object)null)
			{
				array[num].segmentCampfire.SetActive(false);
			}
		}
		array[0].wallNext.SetActive(true);
		Singleton<MapHandler>.Instance.hasFinishedStartRoutine = true;
	}

	internal void DetectBiomes()
	{
		biomes.Clear();
		Biome biome = default;
		for (int i = 0; i < ((Component)this).transform.childCount; i++)
		{
			Transform child = ((Component)this).transform.GetChild(i);
			for (int j = 0; j < child.childCount; j++)
			{
				if (((Component)child.GetChild(j)).gameObject.activeInHierarchy && ((Component)child.GetChild(j)).TryGetComponent<Biome>(ref biome))
				{
					biomes.Add(biome.biomeType);
				}
			}
		}
	}

	[ConsoleCommand]
	public static void TryFixKilnCampfire()
	{
		Singleton<MapHandler>.Instance.TryFixKilnCampfireImpl();
	}

	private void TryFixKilnCampfireImpl()
	{
		bool flag = false;
		GameObject segmentCampfire = segments[3].segmentCampfire;
		Campfire componentInChildren = segmentCampfire.GetComponentInChildren<Campfire>(true);
		if (Object.op_Implicit((Object)(object)componentInChildren))
		{
			if (!((Behaviour)componentInChildren).isActiveAndEnabled)
			{
				Debug.LogWarning((object)(((Object)componentInChildren).name + " is disabled! Attempting to enable it now"));
				((Behaviour)componentInChildren).enabled = true;
				((Component)componentInChildren).gameObject.SetActive(true);
				Transform parent = ((Component)componentInChildren).transform.parent;
				while ((Object)(object)parent != (Object)null)
				{
					((Component)parent).gameObject.SetActive(true);
					parent = ((Component)parent).transform.parent;
				}
				flag = true;
			}
		}
		else
		{
			Debug.LogWarning((object)"Uh oh! Campfire object was fully destroyed?? Spawning a new one for you.");
			segmentCampfire.GetComponentInChildren<PropSpawner>(true).ExecuteImmediately();
			flag = true;
		}
		if (!flag)
		{
			Debug.LogWarning((object)"Didn't find anything wrong with the campfire that we could fix!");
		}
	}

	[ConsoleCommand]
	public static void PrintCampfireStatuses()
	{
		Singleton<MapHandler>.Instance.PrintCampfireStatusesImpl();
	}

	private void PrintCampfireStatusesImpl()
	{
		List<Campfire> list = Object.FindObjectsByType<Campfire>((FindObjectsInactive)1, (FindObjectsSortMode)1).ToList();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<<<<====== CAMPFIRE DATA ======>>>>");
		MapSegment[] array = segments;
		foreach (MapSegment mapSegment in array)
		{
			stringBuilder.AppendLine($"BIOME: {mapSegment.biome}");
			if (Object.op_Implicit((Object)(object)mapSegment.segmentCampfire))
			{
				Campfire componentInChildren = mapSegment.segmentCampfire.GetComponentInChildren<Campfire>(true);
				if (Object.op_Implicit((Object)(object)componentInChildren))
				{
					list.Remove(componentInChildren);
					PhotonView component = ((Component)componentInChildren).GetComponent<PhotonView>();
					string text = (((Object)(object)component != (Object)null) ? $"{component.ViewID}" : "????");
					stringBuilder.Append("[" + text + "] ");
					string text2 = ((Object)componentInChildren).name;
					Transform parent = ((Component)componentInChildren).transform.parent;
					while ((Object)(object)parent != (Object)null && (Object)(object)parent != (Object)(object)mapSegment.segmentCampfire.transform)
					{
						text2 = ((Object)parent).name + "->" + text2;
						parent = parent.parent;
					}
					if ((Object)(object)parent == (Object)(object)mapSegment.segmentCampfire.transform)
					{
						text2 = ((Object)parent).name + "->" + text2;
					}
					stringBuilder.Append(text2);
					if (((Component)componentInChildren).gameObject.activeInHierarchy)
					{
						stringBuilder.Append(" (ACTIVE)");
					}
					else
					{
						stringBuilder.Append(" (DISABLED)");
					}
					stringBuilder.AppendLine();
				}
				else
				{
					stringBuilder.AppendLine("UH OH!!! CAMPFIRE TRANSFORM ASSIGNED BUT NO ACTUAL CAMPFIRE EXISTS");
				}
			}
			else
			{
				stringBuilder.AppendLine("No campfire assigned to this segment.");
			}
			stringBuilder.AppendLine("------==========---------");
		}
		if (list.Any())
		{
			stringBuilder.AppendLine("UNACCOUNTED FOR CAMPFIRES: " + string.Join('|', list.Select((Campfire c) => ((Object)c).name)));
		}
		Debug.Log((object)stringBuilder.ToString());
	}

	private void Update()
	{
		if (PhotonNetwork.InRoom && PhotonNetwork.IsMasterClient && hasFinishedStartRoutine && !hasSpawnedInitialSpawners)
		{
			ISpawner[] componentsInChildren = segments[0].segmentParent.GetComponentsInChildren<ISpawner>();
			ISpawner[] componentsInChildren2 = ((Component)globalParent).GetComponentsInChildren<ISpawner>();
			hasSpawnedInitialSpawners = true;
			ISpawner[] array = componentsInChildren;
			foreach (ISpawner spawner in array)
			{
				viewsToDestoryIfNotAlreadyWhenSwitchingSegments.AddRange(spawner.TrySpawnItems());
			}
			SpawnCampfireItems(segments[0].segmentCampfire);
			array = componentsInChildren2;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].TrySpawnItems();
			}
		}
		else if (PhotonNetwork.InRoom && !PhotonNetwork.IsMasterClient)
		{
			hasSpawnedInitialSpawners = true;
		}
		bool flag = false;
		Player[] array2 = PlayerHandler.GetAllPlayers().ToArray();
		int num = array2.Length;
		if (array2.Length > 4)
		{
			num = array2.Length / 2;
		}
		else if (array2.Length == 4)
		{
			num = 3;
		}
		else if (array2.Length == 3)
		{
			num = 2;
		}
		if (array2.Count((Player player) => player.hasClosedEndScreen) >= num)
		{
			flag = true;
		}
		if (flag && array2.Length != 0 && !GameHandler.TryGetStatus<EndScreenStatus>(out var _) && !hasEnded)
		{
			bool num2 = Character.localCharacter.refs.stats.won || Character.localCharacter.refs.stats.somebodyElseWon;
			hasEnded = true;
			if (num2 && !RunSettings.isMiniRun)
			{
				GameHandler.AddStatus<EndScreenStatus>(new EndScreenStatus());
				Singleton<PeakHandler>.Instance.EndScreenComplete();
			}
			else
			{
				Singleton<GameOverHandler>.Instance.LoadAirport();
			}
		}
		bool flag2 = false;
		Player[] array3 = array2;
		for (int i = 0; i < array3.Length; i++)
		{
			if (array3[i].doneWithCutscene)
			{
				flag2 = true;
				break;
			}
		}
		if (flag2 && array2.Length != 0 && !hasCutsceneEnded)
		{
			hasCutsceneEnded = true;
			GameHandler.AddStatus<SceneSwitchingStatus>(new SceneSwitchingStatus());
			RetrievableResourceSingleton<LoadingScreenHandler>.Instance.Load(LoadingScreen.LoadingScreenType.Basic, null, RetrievableResourceSingleton<LoadingScreenHandler>.Instance.LoadSceneProcess("Airport", networked: true, yieldForCharacterSpawn: true, 1f));
		}
	}

	private static void ActivateWithoutMessageQueue(GameObject heavyGameObject)
	{
		PhotonNetwork.IsMessageQueueRunning = false;
		heavyGameObject.SetActive(true);
		PhotonNetwork.IsMessageQueueRunning = true;
	}

	private void ActivateCurrentSegment()
	{
		ActivateWithoutMessageQueue(segments[currentSegment].segmentParent);
	}

	public void GoToSegment(Segment s)
	{
		if ((int)s > currentSegment)
		{
			((MonoBehaviour)this).StartCoroutine(ShowNextSegmentCoroutine());
		}
		IEnumerator ShowNextSegmentCoroutine()
		{
			try
			{
				Character.localCharacter.data.DestroyCheckpointFlags();
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
			int startSegment = currentSegment;
			currentSegment++;
			if (s == Segment.TheKiln && Object.op_Implicit((Object)(object)segments[currentSegment].wallPrevious))
			{
				segments[currentSegment].wallPrevious.SetActive(true);
			}
			OrbFogHandler orbFogHandler = Singleton<OrbFogHandler>.Instance;
			if (Object.op_Implicit((Object)(object)orbFogHandler))
			{
				yield return orbFogHandler.WaitForFogCatchUp();
			}
			else
			{
				Debug.LogWarning((object)"OrbFogHandler doesn't exist and we're trying to move to the next segment!");
			}
			yield return (object)new WaitForSecondsRealtime(1f);
			segments[startSegment].segmentParent.SetActive(false);
			yield return null;
			ActivateCurrentSegment();
			if ((Object)(object)CurrentScoutStatue != (Object)null)
			{
				CurrentScoutStatue.SegmentNumber = CurrentSegmentNumber;
				CurrentScoutStatue.ReviveUsed += (RespawnChest statue) =>
				{
					LastRevivedSegment = (int)statue.SegmentNumber;
				};
			}
			EnablingSubstep[] array = (from enablingSubstep in segments[currentSegment].segmentParent.GetComponentsInChildren<EnablingSubstep>()
				where ((Component)enablingSubstep).gameObject.activeSelf
				select enablingSubstep).ToArray();
			EnablingSubstep[] array2 = array;
			for (int num = 0; num < array2.Length; num++)
			{
				((Component)array2[num]).gameObject.SetActive(false);
			}
			if (Object.op_Implicit((Object)(object)segments[startSegment].wallNext))
			{
				segments[startSegment].wallNext.SetActive(false);
			}
			if (Object.op_Implicit((Object)(object)segments[startSegment].wallPrevious))
			{
				segments[startSegment].wallPrevious.SetActive(false);
			}
			if (Object.op_Implicit((Object)(object)segments[currentSegment].wallNext))
			{
				segments[currentSegment].wallNext.SetActive(true);
			}
			if (Object.op_Implicit((Object)(object)segments[currentSegment].wallPrevious))
			{
				segments[currentSegment].wallPrevious.SetActive(true);
			}
			ActivateCurrentSegment();
			EnablingSubstep[] array3 = array;
			foreach (EnablingSubstep substep in array3)
			{
				yield return (object)new WaitForSeconds(0.15f);
				Debug.Log((object)$"Enabling substep: {substep}");
				ActivateWithoutMessageQueue(((Component)substep).gameObject);
			}
			if (PhotonNetwork.IsMasterClient)
			{
				foreach (PhotonView viewsToDestoryIfNotAlreadyWhenSwitchingSegment in viewsToDestoryIfNotAlreadyWhenSwitchingSegments)
				{
					if (!((Object)(object)viewsToDestoryIfNotAlreadyWhenSwitchingSegment == (Object)null))
					{
						bool flag = true;
						try
						{
							foreach (Character allPlayerCharacter in PlayerHandler.GetAllPlayerCharacters())
							{
								if (!((Object)(object)allPlayerCharacter == (Object)null) && Vector3.Distance(((Component)viewsToDestoryIfNotAlreadyWhenSwitchingSegment).transform.position, allPlayerCharacter.Center) < 60f)
								{
									flag = false;
								}
							}
							if (((Object)(object)viewsToDestoryIfNotAlreadyWhenSwitchingSegment != (Object)null) & flag)
							{
								if (viewsToDestoryIfNotAlreadyWhenSwitchingSegment.ViewID == 55 && ((Object)viewsToDestoryIfNotAlreadyWhenSwitchingSegment).name.Contains("Kiln"))
								{
									Debug.LogWarning((object)("Ok we just tried to blow up " + ((Object)viewsToDestoryIfNotAlreadyWhenSwitchingSegment).name + " during segment cleanup. BAD MAP HANDLER!!! REFUSING"));
								}
								else
								{
									PhotonNetwork.Destroy(viewsToDestoryIfNotAlreadyWhenSwitchingSegment);
								}
							}
						}
						catch (Exception ex2)
						{
							Debug.LogError((object)("Exception while trying to remove old item: " + ex2.ToString()));
						}
					}
				}
				viewsToDestoryIfNotAlreadyWhenSwitchingSegments.Clear();
			}
			if ((Object)(object)segments[currentSegment].segmentCampfire != (Object)null)
			{
				segments[currentSegment].segmentCampfire.SetActive(true);
			}
			if (ArrayExtensions.WithinRange<MapSegment>(segments, startSegment - 1) && (Object)(object)segments[startSegment - 1].segmentCampfire != (Object)null)
			{
				segments[startSegment - 1].segmentCampfire.SetActive(false);
			}
			if (PhotonNetwork.IsMasterClient)
			{
				List<ISpawner> list = segments[currentSegment].segmentParent.GetComponentsInChildren<ISpawner>().ToList();
				if (s == Segment.TheKiln)
				{
					list.AddRange(((Component)Singleton<PeakHandler>.Instance).gameObject.GetComponentsInChildren<ISpawner>());
				}
				foreach (ISpawner item in list)
				{
					viewsToDestoryIfNotAlreadyWhenSwitchingSegments.AddRange(item.TrySpawnItems());
				}
				if (Object.op_Implicit((Object)(object)segments[currentSegment].segmentCampfire))
				{
					SpawnCampfireItems(segments[currentSegment].segmentCampfire);
				}
			}
			if ((Object)(object)segments[currentSegment].dayNightProfile != (Object)null)
			{
				DayNightManager.instance.BlendProfiles(segments[currentSegment].dayNightProfile);
			}
			yield return (object)new WaitForSeconds(0.5f);
			((MonoBehaviour)this).StartCoroutine(ShowTitleText());
			yield return orbFogHandler.WaitForReveal();
			if (s != Segment.TheKiln)
			{
				orbFogHandler.SetFogOrigin(currentSegment);
			}
			PhotonNetwork.IsMessageQueueRunning = true;
			IEnumerator ShowTitleText()
			{
				yield return (object)new WaitForSeconds(0.5f);
				Singleton<MountainProgressHandler>.Instance.SetSegmentComplete(startSegment + 1);
				PhotonNetwork.IsMessageQueueRunning = true;
			}
		}
	}

	public static void DeleteScoutsHonorFromLocalCharacter()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		if (!Object.op_Implicit((Object)(object)Character.localCharacter))
		{
			return;
		}
		Item currentItem = Character.localCharacter.data.currentItem;
		if ((Object)(object)currentItem != (Object)null && ((Component)currentItem).CompareTag("ScoutsHonor"))
		{
			Player.localPlayer.EmptySlot(Character.localCharacter.refs.items.currentSelectedSlot);
			Character.localCharacter.refs.items.EquipSlot(Character.localCharacter.refs.items.currentSelectedSlot);
		}
		ItemSlot[] itemSlots = Character.localCharacter.player.itemSlots;
		foreach (ItemSlot itemSlot in itemSlots)
		{
			if (!itemSlot.IsEmpty() && Object.op_Implicit((Object)(object)itemSlot.prefab) && ((Component)itemSlot.prefab).CompareTag("ScoutsHonor"))
			{
				Character.localCharacter.player.EmptySlot(Optionable<byte>.Some(itemSlot.itemSlotID));
			}
		}
		Character.localCharacter.refs.afflictions.UpdateWeight();
	}

	public static IEnumerator GoToVoidRoutine()
	{
		float waitTime = 5f;
		DeleteScoutsHonorFromLocalCharacter();
		yield return null;
		Character.localCharacter.refs.afflictions.ClearAllAfflictions();
		Character.localCharacter.refs.afflictions.ClearAllStatus();
		Character.localCharacter.refs.ragdoll.HaltBodyVelocity(resetFallDamage: true);
		if (PhotonNetwork.IsMasterClient)
		{
			if (Character.localCharacter.gameOver)
			{
				yield break;
			}
			JumpToSegment(Segment.Void);
			yield return (object)new WaitForSeconds(1f);
			waitTime -= 3f;
			Character.localCharacter.refs.ragdoll.HaltBodyVelocity(resetFallDamage: true);
			if (Character.localCharacter.data.dead)
			{
				((MonoBehaviourPun)Character.localCharacter).photonView.RPC("RPCA_ReviveAtPosition", (RpcTarget)0, new object[3]
				{
					VoidBiome.instance.GetSpawnPosition(NetCode.Session.SeatNumber) + Vector3.up + 0.5f * Random.onUnitSphere,
					false,
					-1
				});
			}
			yield return null;
			yield return null;
			yield return null;
			foreach (Character allCharacter in Character.AllCharacters)
			{
				if ((allCharacter.data.dead || allCharacter.data.fullyPassedOut) && allCharacter != Character.localCharacter)
				{
					Vector3 spawnPosition = VoidBiome.instance.GetSpawnPosition(allCharacter.player.GetActorNumber());
					((MonoBehaviourPun)allCharacter).photonView.RPC("RPCA_ReviveAtPosition", (RpcTarget)0, new object[3]
					{
						spawnPosition + Vector3.up + 0.5f * Random.onUnitSphere,
						false,
						-1
					});
				}
			}
		}
		Character.localCharacter.data.DestroyCheckpointFlags();
		while (waitTime > 0f)
		{
			waitTime -= Time.deltaTime;
			if (Character.localCharacter.gameOver)
			{
				yield break;
			}
			yield return null;
		}
		Character.localCharacter.refs.ragdoll.HaltBodyVelocity(resetFallDamage: true);
	}

	[ConsoleCommand]
	public static void ForceSpawnGhostBall()
	{
		if (Object.op_Implicit((Object)(object)GhostBallSpawner.Instance))
		{
			GhostBallSpawner.Instance.ForceSpawnGhost();
		}
	}

	public static void JumpToNextSegment()
	{
		JumpToSegment((Segment)(Singleton<MapHandler>.Instance.currentSegment + 1));
	}

	[ConsoleCommand]
	public static void JumpToSegment(Segment segment)
	{
		if (PhotonNetwork.IsMasterClient)
		{
			JumpToSegmentLogic(segment, (from player in PlayerHandler.GetAllPlayers()
				select ((MonoBehaviourPun)player).photonView.Owner.ActorNumber).ToHashSet(), !NetCode.Session.IsOffline, updateFog: true);
			PreviousCampfire?.LightWithoutReveal();
		}
		else
		{
			GameUtils.instance.photonView.RPC("RPC_WarpToSegment", (RpcTarget)2, new object[1] { (int)segment });
		}
	}

	public static void SetSegmentOnSpawn(Segment segment, int lastRevivedSegment)
	{
		Singleton<MapHandler>.Instance.LastRevivedSegment = lastRevivedSegment;
		if ((int)segment < 4 && ((Object)(object)Singleton<OrbFogHandler>.Instance == (Object)null || Singleton<OrbFogHandler>.Instance.currentID != (int)segment))
		{
			Debug.LogError((object)"Uh oh! The fog handler needs to be initialized before we spawn or the spawn will be broken!!!");
		}
		if (segment != Segment.Beach)
		{
			JumpToSegmentLogic(segment, new HashSet<int> { NetCode.Session.SeatNumber }, sendToEveryone: false);
		}
	}

	private static bool IsMallowSpawner(ISpawner spawner)
	{
		if (spawner is BerryBush berryBush)
		{
			return berryBush.spawnPool == SpawnPool.Campfire;
		}
		return false;
	}

	private static void SpawnCampfireItems(GameObject campfireRoot, bool skipMallows = false)
	{
		if (!Object.op_Implicit((Object)(object)campfireRoot))
		{
			return;
		}
		ISpawner[] componentsInChildren = campfireRoot.GetComponentsInChildren<ISpawner>();
		foreach (ISpawner spawner in componentsInChildren)
		{
			if ((!skipMallows || !IsMallowSpawner(spawner)) && !(spawner is Luggage))
			{
				spawner.TrySpawnItems();
			}
		}
	}

	public void ForceEnablePeak()
	{
		Singleton<MapHandler>.Instance.segments[4].segmentParent.SetActive(true);
	}

	private static void JumpToSegmentLogic(Segment newSegment, HashSet<int> playersToTeleport, bool sendToEveryone, bool updateFog = false)
	{
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		MapSegment[] array = Singleton<MapHandler>.Instance.segments;
		foreach (MapSegment mapSegment in array)
		{
			mapSegment.segmentParent.SetActive(false);
			if (Object.op_Implicit((Object)(object)mapSegment.segmentCampfire))
			{
				mapSegment.segmentCampfire.SetActive(false);
			}
			if (Object.op_Implicit((Object)(object)mapSegment.wallNext))
			{
				mapSegment.wallNext.gameObject.SetActive(false);
			}
			if (Object.op_Implicit((Object)(object)mapSegment.wallPrevious))
			{
				mapSegment.wallPrevious.gameObject.SetActive(false);
			}
		}
		if (newSegment == Segment.Void)
		{
			Singleton<MapHandler>.Instance.SetUpVoidSegment();
			VoidBiome.instance.Activate();
			((Component)Singleton<MapHandler>.Instance.segments[3].segmentParent.transform.parent).gameObject.SetActive(false);
		}
		int num = Singleton<MapHandler>.Instance.currentSegment;
		int num2 = (int)newSegment;
		if ((int)newSegment >= 5)
		{
			num2--;
		}
		Singleton<MapHandler>.Instance.currentSegment = num2;
		Debug.Log((object)$"Jumping from {(Segment)num} to {newSegment}. New segment index: {num2}");
		MapSegment mapSegment2 = Singleton<MapHandler>.Instance.segments[num2];
		ActivateWithoutMessageQueue(mapSegment2.segmentParent);
		if (Object.op_Implicit((Object)(object)mapSegment2.segmentCampfire))
		{
			mapSegment2.segmentCampfire.SetActive(true);
		}
		if (Object.op_Implicit((Object)(object)mapSegment2.wallNext))
		{
			mapSegment2.wallNext.gameObject.SetActive(true);
		}
		if (Object.op_Implicit((Object)(object)mapSegment2.wallPrevious))
		{
			mapSegment2.wallPrevious.gameObject.SetActive(true);
		}
		if (num2 > 0 && newSegment != Segment.Void)
		{
			MapSegment mapSegment3 = Singleton<MapHandler>.Instance.segments[num2 - 1];
			if ((Object)(object)mapSegment3.segmentCampfire != (Object)null)
			{
				mapSegment3.segmentCampfire.SetActive(true);
			}
		}
		if (PhotonNetwork.IsMasterClient)
		{
			List<ISpawner> list = mapSegment2.segmentParent.GetComponentsInChildren<ISpawner>().ToList();
			Debug.Log((object)($"Spawning items in {newSegment} from {list.Count} spawners. " + "Parent: " + ((Object)mapSegment2.segmentParent.gameObject).name));
			int num3 = 0;
			if (newSegment == Segment.TheKiln)
			{
				list.AddRange(((Component)Singleton<PeakHandler>.Instance).gameObject.GetComponentsInChildren<ISpawner>());
			}
			foreach (ISpawner item in list)
			{
				item.TrySpawnItems();
				num3++;
			}
			if (Object.op_Implicit((Object)(object)mapSegment2.segmentCampfire))
			{
				SpawnCampfireItems(mapSegment2.segmentCampfire);
			}
			if (num2 > 1 && num != num2 - 1)
			{
				SpawnCampfireItems(Singleton<MapHandler>.Instance.segments[num2 - 1].segmentCampfire, RunSettings.isMiniRun);
			}
			if (RunSettings.isMiniRun && num2 > 1 && num2 < 5)
			{
				PreviousScoutStatue.Break();
			}
		}
		if (updateFog)
		{
			Singleton<OrbFogHandler>.Instance.SetFogOrigin(num2);
		}
		MountainProgressHandler.JumpToSegment(num2);
		if ((Object)(object)mapSegment2.dayNightProfile != (Object)null)
		{
			DayNightManager.instance.BlendProfiles(mapSegment2.dayNightProfile);
		}
		if (PhotonNetwork.IsMasterClient)
		{
			List<Character> allPlayerCharacters = PlayerHandler.GetAllPlayerCharacters();
			Vector3 val = newSegment switch
			{
				Segment.Peak => Singleton<MapHandler>.Instance.respawnThePeak.position, 
				Segment.Void => Vector3.zero, 
				_ => CurrentBaseCampSpawnPoint.position + CharacterSpawner.RandomBaseCampOffset, 
			};
			int num4 = 0;
			foreach (Character item2 in allPlayerCharacters)
			{
				if (!playersToTeleport.Contains(((MonoBehaviourPun)item2).photonView.Owner.ActorNumber))
				{
					continue;
				}
				if (newSegment == Segment.Void)
				{
					val = VoidBiome.instance.GetSpawnPosition(num4);
					if (item2.data.dead || item2.warping)
					{
						Debug.Log((object)("Not warping " + ((Object)item2).name + " to void because they will get revived there (which will also warp them)."), (Object)(object)item2);
						num4++;
						continue;
					}
				}
				((MonoBehaviourPun)item2).photonView.RPC("WarpPlayerRPC", (RpcTarget)0, new object[2] { val, false });
				num4++;
			}
		}
		if (sendToEveryone)
		{
			CustomCommands<CustomCommandType>.SendPackage((CustomCommandPackage<CustomCommandType>)new SyncMapHandlerDebugCommandPackage(newSegment, Array.Empty<int>()), (ReceiverGroup)0);
		}
		if ((Object)(object)CurrentScoutStatue != (Object)null)
		{
			CurrentScoutStatue.SegmentNumber = CurrentSegmentNumber;
			CurrentScoutStatue.ReviveUsed += (RespawnChest statue) =>
			{
				Singleton<MapHandler>.Instance.LastRevivedSegment = (int)statue.SegmentNumber;
			};
		}
	}

	private void SetUpVoidSegment()
	{
		if (!voidInitialized && Object.op_Implicit((Object)(object)VoidBiome.instance))
		{
			MapSegment[] array = new MapSegment[segments.Length + 1];
			for (int i = 0; i < segments.Length; i++)
			{
				array[i] = segments[i];
			}
			array[^1] = VoidBiome.instance.segment;
			segments = array;
			voidInitialized = true;
		}
	}

	private void OnPackageHandle(SyncMapHandlerDebugCommandPackage p)
	{
		JumpToSegmentLogic(p.Segment, p.PlayerToTeleport.ToHashSet(), sendToEveryone: false, updateFog: true);
	}

	public Segment GetCurrentSegment()
	{
		if (!VoidBiome.VoidBiomeActive)
		{
			return (Segment)currentSegment;
		}
		return Segment.Void;
	}

	public static Biome.BiomeType GetBiomeForSegment(int segmentIdx)
	{
		return Singleton<MapHandler>.Instance.segments[segmentIdx].biome;
	}

	public Biome.BiomeType GetCurrentBiome()
	{
		return segments[currentSegment].biome;
	}

	public bool BiomeIsPresent(Biome.BiomeType biomeType)
	{
		return biomes.Contains(biomeType);
	}

	public MapSegment GetVariantSegmentFromBiome(int index)
	{
		if (index < 0 || index >= variantSegments.Length)
		{
			return segments[0];
		}
		return variantSegments[index];
	}

	static MapHandler()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
	}
}
