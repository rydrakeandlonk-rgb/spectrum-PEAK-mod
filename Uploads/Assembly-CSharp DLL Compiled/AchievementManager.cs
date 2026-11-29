using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Peak;
using Peak.Afflictions;
using Portningsbolaget.Platforms;
using Unity.Multiplayer.PlayMode;
using UnityEngine;
using Zorro.Core;
using Zorro.Core.CLI;

[ConsoleClassCustomizer("Achievements")]
public class AchievementManager : Singleton<AchievementManager>
{
	private class SteamStatBasedAchievementData
	{
		public ACHIEVEMENTTYPE achievementType;

		public STEAMSTATTYPE statType;

		public int requiredValue;

		public SteamStatBasedAchievementData(ACHIEVEMENTTYPE achievementType, STEAMSTATTYPE statType, int requiredValue)
		{
			this.achievementType = achievementType;
			this.statType = statType;
			this.requiredValue = requiredValue;
		}

		public bool IsAchieved()
		{
			int num = default;
			if (PlatformManager.Platform.GetStat(statType.ToString(), ref num))
			{
				return num >= requiredValue;
			}
			return false;
		}
	}

	private class RunBasedAchievementData
	{
		public ACHIEVEMENTTYPE achievementType;

		public RUNBASEDVALUETYPE valueType;

		public int requiredValue;

		public RunBasedAchievementData(ACHIEVEMENTTYPE achievementType, RUNBASEDVALUETYPE valueType, int requiredValue)
		{
			this.achievementType = achievementType;
			this.valueType = valueType;
			this.requiredValue = requiredValue;
		}

		public bool IsAchieved()
		{
			try
			{
				bool result = false;
				if (Singleton<AchievementManager>.Instance.GetRunBasedFloat(valueType) >= (float)requiredValue)
				{
					result = true;
				}
				if ((float)Singleton<AchievementManager>.Instance.GetRunBasedInt(valueType) >= (float)requiredValue)
				{
					result = true;
				}
				return result;
			}
			catch (Exception ex)
			{
				Debug.LogError((object)ex);
			}
			return false;
		}
	}

	public List<AchievementData> allAchievements;

	[SerializeField]
	private ACHIEVEMENTTYPE debugAchievement;

	public const int MAX_GUIDEBOOK_PAGES = 8;

	public const int DISC_THROW_DISTANCE_REQUIREMENT = 100;

	public const float MAX_MESA_HEAT_PERCENTAGE = 0.1f;

	public const float MAX_ALPINE_COLD_PERCENTAGE = 0.2f;

	public const float MAX_ROOTS_SPORES_PERCENTAGE = 0.25f;

	public const float DISTANCE_FOR_RESCUE_HOOK_ACHIEVEMENT = 30f;

	public GuidebookData guidebookData = new GuidebookData();

	private static bool s_gotStats;

	private List<RunBasedAchievementData> runBasedAchievements = new List<RunBasedAchievementData>();

	private List<SteamStatBasedAchievementData> steamStatBasedAchievements = new List<SteamStatBasedAchievementData>();

	public bool useDebugAscent;

	public int debugAscent;

	private bool _isSubscribedToGlobalEvents;

	public bool ignoreOneTimeAscentCheck;

	private const float ONE_HOUR_IN_SECONDS = 3600f;

	private const int FRUITSNEEDEDFORACHIEVEMENT = 5;

	private const int MUSHROOMSNEEDEDFORACHIEVEMENT = 4;

	private const int SHROOMBERRIESNEEDEDFORACHIEVEMENT = 5;

	private ACHIEVEMENTTYPE[] ascentAchievements = new ACHIEVEMENTTYPE[8]
	{
		ACHIEVEMENTTYPE.Ascent1,
		ACHIEVEMENTTYPE.Ascent2,
		ACHIEVEMENTTYPE.Ascent3,
		ACHIEVEMENTTYPE.Ascent4,
		ACHIEVEMENTTYPE.Ascent5,
		ACHIEVEMENTTYPE.Ascent6,
		ACHIEVEMENTTYPE.Ascent7,
		ACHIEVEMENTTYPE.Ascent8
	};

	private float statusBlockedByMilk;

	public static bool Initialized { get; private set; }

	public static bool GotStats
	{
		get
		{
			if (s_gotStats)
			{
				return PlatformManager.Platform.Initialized;
			}
			return false;
		}
		private set
		{
			s_gotStats = value;
		}
	}

	public SerializableRunBasedValues runBasedValueData { get; private set; }

	public void DebugGetAchievement()
	{
		ThrowAchievement(debugAchievement);
	}

	public void DebugGetAllAchievements()
	{
		foreach (ACHIEVEMENTTYPE value in Enum.GetValues(typeof(ACHIEVEMENTTYPE)))
		{
			ThrowAchievement(value);
		}
	}

	[ConsoleCommand]
	public static void PrintBookWormBadgeStatus()
	{
		Singleton<AchievementManager>.Instance.guidebookData.DebugSeenPages();
	}

	protected override void Awake()
	{
		base.Awake();
		InitAchievementRequirementData();
	}

	public void InitAchievementRequirementData()
	{
		((MonoBehaviour)this).StartCoroutine(InitWhenReady());
		IEnumerator InitWhenReady()
		{
			while (!GotStats)
			{
				yield return null;
			}
			runBasedAchievements = new List<RunBasedAchievementData>
			{
				new RunBasedAchievementData(ACHIEVEMENTTYPE.KnotTyingBadge, RUNBASEDVALUETYPE.RopePlaced, 100),
				new RunBasedAchievementData(ACHIEVEMENTTYPE.ClutchBadge, RUNBASEDVALUETYPE.ScoutsResurrected, 3),
				new RunBasedAchievementData(ACHIEVEMENTTYPE.PlundererBadge, RUNBASEDVALUETYPE.LuggageOpened, 15),
				new RunBasedAchievementData(ACHIEVEMENTTYPE.FirstAidBadge, RUNBASEDVALUETYPE.FriendsHealedAmount, 20),
				new RunBasedAchievementData(ACHIEVEMENTTYPE.JesterBadge, RUNBASEDVALUETYPE.ClownLuggageOpened, 2),
				new RunBasedAchievementData(ACHIEVEMENTTYPE.ArcheryBadge, RUNBASEDVALUETYPE.ArrowsRemoved, 10)
			};
			steamStatBasedAchievements = new List<SteamStatBasedAchievementData>
			{
				new SteamStatBasedAchievementData(ACHIEVEMENTTYPE.ForestryBadge, STEAMSTATTYPE.GotBadge_Forestry, 1),
				new SteamStatBasedAchievementData(ACHIEVEMENTTYPE.TreadLightlyBadge, STEAMSTATTYPE.GotBadge_TreadLightly, 1),
				new SteamStatBasedAchievementData(ACHIEVEMENTTYPE.WebSecurityBadge, STEAMSTATTYPE.GotBadge_WebSecurity, 1),
				new SteamStatBasedAchievementData(ACHIEVEMENTTYPE.UndeadEncounterBadge, STEAMSTATTYPE.GotBadge_UndeadEncounter, 1),
				new SteamStatBasedAchievementData(ACHIEVEMENTTYPE.AdvancedMycologyBadge, STEAMSTATTYPE.GotBadge_AdvancedMycology, 1),
				new SteamStatBasedAchievementData(ACHIEVEMENTTYPE.DisasterResponseBadge, STEAMSTATTYPE.GotBadge_DisasterResponse, 1),
				new SteamStatBasedAchievementData(ACHIEVEMENTTYPE.CalciumIntakeBadge, STEAMSTATTYPE.DamageBlockedByMilk, 100),
				new SteamStatBasedAchievementData(ACHIEVEMENTTYPE.CompetitiveEatingBadge, STEAMSTATTYPE.GotBadge_CompetitiveEating, 1),
				new SteamStatBasedAchievementData(ACHIEVEMENTTYPE.AppliedEsotericaBadge, STEAMSTATTYPE.GotBadge_AppliedEsoterica, 1),
				new SteamStatBasedAchievementData(ACHIEVEMENTTYPE.MycoacrobaticsBadge, STEAMSTATTYPE.GotBadge_Mycoacrobatics, 1),
				new SteamStatBasedAchievementData(ACHIEVEMENTTYPE.CryptogastronomyBadge, STEAMSTATTYPE.GotBadge_Cryptogastronomy, 1),
				new SteamStatBasedAchievementData(ACHIEVEMENTTYPE.CookingBadge, STEAMSTATTYPE.MealsCooked, 20),
				new SteamStatBasedAchievementData(ACHIEVEMENTTYPE.HappyCamperBadge, STEAMSTATTYPE.MoraleBoosts, 5),
				new SteamStatBasedAchievementData(ACHIEVEMENTTYPE.BoulderingBadge, STEAMSTATTYPE.PitonsPlaced, 10),
				new SteamStatBasedAchievementData(ACHIEVEMENTTYPE.ToxicologyBadge, STEAMSTATTYPE.PoisonHealed, 200),
				new SteamStatBasedAchievementData(ACHIEVEMENTTYPE.AscenderBadge, STEAMSTATTYPE.HeightClimbed, 5000),
				new SteamStatBasedAchievementData(ACHIEVEMENTTYPE.BookwormBadge, STEAMSTATTYPE.TotalPagesRead, 8),
				new SteamStatBasedAchievementData(ACHIEVEMENTTYPE.WandererBadge, STEAMSTATTYPE.GotBadge_Wanderer, 1),
				new SteamStatBasedAchievementData(ACHIEVEMENTTYPE.BellringerBadge, STEAMSTATTYPE.GotBadge_Bellringer, 1),
				new SteamStatBasedAchievementData(ACHIEVEMENTTYPE.WellRestedBadge, STEAMSTATTYPE.GotBadge_WellRested, 1),
				new SteamStatBasedAchievementData(ACHIEVEMENTTYPE.JesterBadge, STEAMSTATTYPE.GotBadge_Jester, 1),
				new SteamStatBasedAchievementData(ACHIEVEMENTTYPE.HangGlidingBadge, STEAMSTATTYPE.GotBadge_HangGliding, 1),
				new SteamStatBasedAchievementData(ACHIEVEMENTTYPE.MedievalHistoryBadge, STEAMSTATTYPE.GotBadge_MedievalHistory, 1),
				new SteamStatBasedAchievementData(ACHIEVEMENTTYPE.LastResortBadge, STEAMSTATTYPE.GotBadge_LastResort, 1),
				new SteamStatBasedAchievementData(ACHIEVEMENTTYPE.ExorcistBadge, STEAMSTATTYPE.GotBadge_Exorcist, 1),
				new SteamStatBasedAchievementData(ACHIEVEMENTTYPE.ArcheryBadge, STEAMSTATTYPE.GotBadge_Archery, 1),
				new SteamStatBasedAchievementData(ACHIEVEMENTTYPE.RuleZeroBadge, STEAMSTATTYPE.GotBadge_RuleZero, 1)
			};
			if (!Initialized)
			{
				InitStatTargets();
			}
		}
	}

	public void InitRunBasedValues()
	{
		InitRunBasedValues(SerializableRunBasedValues.ConstructNew());
	}

	public void InitRunBasedValues(SerializableRunBasedValues initialValues)
	{
		((MonoBehaviour)this).StartCoroutine(InitWhenReady());
		IEnumerator InitWhenReady()
		{
			while (!GotStats)
			{
				yield return null;
			}
			runBasedValueData = initialValues;
			SubscribeToEvents();
			Initialized = true;
		}
	}

	[ConsoleCommand]
	public static void ClearAchievements()
	{
		Singleton<AchievementManager>.Instance.ResetAllUserStats();
	}

	[ContextMenu("RESET ALL DATA")]
	private void ResetAllUserStats()
	{
		PlatformManager.Platform.ClearAchievementsProgress();
		StoreUserStats();
		InitRunBasedValues();
		InitGuidebookData();
	}

	private void Start()
	{
		if (!CurrentPlayer.Tags.Contains("NoSteam"))
		{
			SubscribeToEvents();
			((MonoBehaviour)this).StartCoroutine(GetUserStatsRoutine());
		}
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		UnsubscribeFromEvents();
	}

	private IEnumerator GetUserStatsRoutine()
	{
		while (!PlatformManager.Platform.Initialized)
		{
			yield return null;
		}
		while (!GotStats)
		{
			PlatformManager.Platform.RequestStats();
			yield return (object)new WaitForSeconds(2f);
		}
	}

	private void InitStatTargets()
	{
	}

	private void StoreUserStats()
	{
		((MonoBehaviour)this).StartCoroutine(StoreUserStatsRoutine());
	}

	private IEnumerator StoreUserStatsRoutine()
	{
		while (!PlatformManager.Platform.Initialized)
		{
			yield return null;
		}
		PlatformManager.Platform.StoreStats();
	}

	public int GetMaxAscent()
	{
		if (useDebugAscent)
		{
			return debugAscent;
		}
		if (Singleton<AchievementManager>.Instance.GetSteamStatInt(STEAMSTATTYPE.MaxAscent, out var value))
		{
			return Mathf.Min(value, 9);
		}
		return 0;
	}

	public bool AllBaseAchievementsUnlocked()
	{
		for (int i = 1; i <= 32; i++)
		{
			if (!Singleton<AchievementManager>.Instance.IsAchievementUnlocked((ACHIEVEMENTTYPE)i))
			{
				return false;
			}
		}
		return true;
	}

	public bool AllSixtyFourAchievementsUnlocked()
	{
		bool result = true;
		for (int i = 1; i <= 72; i++)
		{
			ACHIEVEMENTTYPE aCHIEVEMENTTYPE = (ACHIEVEMENTTYPE)i;
			if (IsRealAchievement(aCHIEVEMENTTYPE) && !Singleton<AchievementManager>.Instance.IsAchievementUnlocked(aCHIEVEMENTTYPE))
			{
				result = false;
			}
		}
		return result;
	}

	public bool IsAchievementUnlocked(ACHIEVEMENTTYPE achievementType)
	{
		if (!PlatformManager.Platform.Initialized || achievementType == ACHIEVEMENTTYPE.NONE)
		{
			return false;
		}
		if (CheckSteamStatLinkedAchievementUnlocked(achievementType, out var isUnlocked))
		{
			return isUnlocked;
		}
		bool result = default;
		PlatformManager.Platform.GetAchievementState(achievementType.ToString(), ref result);
		return result;
	}

	private bool TryGetSteamStatLinkedAchievement(ACHIEVEMENTTYPE achievementType, out SteamStatBasedAchievementData result)
	{
		result = null;
		if (!PlatformManager.Platform.Initialized)
		{
			return false;
		}
		foreach (SteamStatBasedAchievementData steamStatBasedAchievement in steamStatBasedAchievements)
		{
			if (steamStatBasedAchievement.achievementType == achievementType)
			{
				result = steamStatBasedAchievement;
				return true;
			}
		}
		return false;
	}

	public bool CheckSteamStatLinkedAchievementUnlocked(ACHIEVEMENTTYPE achievementType, out bool isUnlocked)
	{
		isUnlocked = false;
		if (TryGetSteamStatLinkedAchievement(achievementType, out var result))
		{
			isUnlocked = result.IsAchieved();
			return true;
		}
		return false;
	}

	public bool TryThrowStatLinkedAchievement(ACHIEVEMENTTYPE achievementType)
	{
		if (TryGetSteamStatLinkedAchievement(achievementType, out var result))
		{
			SetSteamStat(result.statType, result.requiredValue);
			return true;
		}
		return false;
	}

	private void CheckRunBasedAchievement(RUNBASEDVALUETYPE type)
	{
		foreach (RunBasedAchievementData runBasedAchievement in runBasedAchievements)
		{
			if (runBasedAchievement.valueType == type && runBasedAchievement.IsAchieved())
			{
				ThrowAchievement(runBasedAchievement.achievementType);
			}
		}
	}

	public static bool IsRealAchievement(ACHIEVEMENTTYPE cheevo)
	{
		if ((uint)(cheevo - 33) <= 6u || cheevo == ACHIEVEMENTTYPE.Ascent8)
		{
			return false;
		}
		return true;
	}

	private void CheckNewAchievements()
	{
		if (runBasedValueData.steamAchievementsPreviouslyUnlocked == null)
		{
			return;
		}
		foreach (ACHIEVEMENTTYPE value in Enum.GetValues(typeof(ACHIEVEMENTTYPE)))
		{
			if (IsRealAchievement(value) && !runBasedValueData.steamAchievementsPreviouslyUnlocked.Contains(value) && IsAchievementUnlocked(value))
			{
				if (!runBasedValueData.achievementsEarnedThisRun.Contains(value))
				{
					runBasedValueData.achievementsEarnedThisRun.Add(value);
				}
				runBasedValueData.steamAchievementsPreviouslyUnlocked.Add(value);
				GlobalEvents.OnAchievementThrown(value);
			}
		}
	}

	public void SetSteamStat(STEAMSTATTYPE steamStatType, int value)
	{
		SetSteamStatInternal(steamStatType, value);
	}

	private void SetSteamStatInternal(STEAMSTATTYPE steamStatType, int value)
	{
		if (PlatformManager.Platform.Initialized && GotStats && !RunSettings.blockingAchievements)
		{
			PlatformManager.Platform.SetStat(steamStatType.ToString(), value);
			StoreUserStats();
			if (Object.op_Implicit((Object)(object)Character.localCharacter) && !Character.localCharacter.inAirport)
			{
				CheckNewAchievements();
			}
		}
	}

	public bool GetSteamStatInt(STEAMSTATTYPE steamStatType, out int value)
	{
		if (!PlatformManager.Platform.Initialized)
		{
			value = -1;
			return false;
		}
		return PlatformManager.Platform.GetStat(steamStatType.ToString(), ref value);
	}

	private ACHIEVEMENTTYPE GetAchievementFromSteamStat(STEAMSTATTYPE steamStatType)
	{
		foreach (SteamStatBasedAchievementData steamStatBasedAchievement in steamStatBasedAchievements)
		{
			if (steamStatBasedAchievement.statType == steamStatType)
			{
				return steamStatBasedAchievement.achievementType;
			}
		}
		return ACHIEVEMENTTYPE.NONE;
	}

	public void TriggerSeenGuidebookPage(GuidebookData.GUIDEBOOKPAGEFLAGS flag)
	{
		guidebookData.SetPageSeen(flag);
		guidebookData.PushGuidebookPagesSeen();
		guidebookData.DebugSeenPages();
	}

	public int IncrementSteamStat(STEAMSTATTYPE steamStatType, int value)
	{
		try
		{
			if (!PlatformManager.Platform.Initialized)
			{
				return 0;
			}
			if (RunSettings.blockingAchievements)
			{
				return 0;
			}
			string text = steamStatType.ToString();
			int num = 0;
			if (0 != 0)
			{
				PlatformManager.Platform.GetProgress(text, ref num, false);
				num += value;
				PlatformManager.Platform.SetProgress(text, num, false);
			}
			else
			{
				PlatformManager.Platform.GetStat(text, ref num);
				num += value;
				PlatformManager.Platform.SetStat(text, num);
			}
			StoreUserStats();
			CheckNewAchievements();
			return num;
		}
		catch (Exception ex)
		{
			Debug.LogError((object)ex);
			return 0;
		}
	}

	[ConsoleCommand]
	public static void UnlockAll()
	{
		foreach (ACHIEVEMENTTYPE value in Enum.GetValues(typeof(ACHIEVEMENTTYPE)))
		{
			Grant(value);
		}
	}

	[ConsoleCommand]
	public static void UnlockAllExceptFinal()
	{
		foreach (object value in Enum.GetValues(typeof(ACHIEVEMENTTYPE)))
		{
			if ((ACHIEVEMENTTYPE)value != ACHIEVEMENTTYPE.RuleZeroBadge)
			{
				Grant((ACHIEVEMENTTYPE)value);
			}
		}
	}

	[ConsoleCommand]
	public static void Grant(ACHIEVEMENTTYPE type)
	{
		Singleton<AchievementManager>.Instance.ThrowAchievement(type);
	}

	[ConsoleCommand]
	public static void GiveAscentLevel(int level)
	{
		Singleton<AchievementManager>.Instance.SetSteamStat(STEAMSTATTYPE.MaxAscent, level);
	}

	internal void ThrowAchievement(ACHIEVEMENTTYPE type)
	{
		try
		{
			if (!PlatformManager.Platform.Initialized)
			{
				if (!CurrentPlayer.Tags.Contains("NoSteam"))
				{
					Debug.LogError((object)($"Tried to throw achievement of type {type} before Steam Manager was initialized. " + "This probably resulted in the achievement not being granted."));
				}
			}
			else
			{
				if (RunSettings.blockingAchievements)
				{
					return;
				}
				if (!IsAchievementUnlocked(type))
				{
					bool flag = runBasedValueData.steamAchievementsPreviouslyUnlocked != null && runBasedValueData.achievementsEarnedThisRun != null;
					if (!flag || !runBasedValueData.steamAchievementsPreviouslyUnlocked.Contains(type))
					{
						if (!TryThrowStatLinkedAchievement(type) && flag && !runBasedValueData.achievementsEarnedThisRun.Contains(type))
						{
							runBasedValueData.achievementsEarnedThisRun.Add(type);
						}
						PlatformManager.Platform.UnlockAchievement(type.ToString());
						GlobalEvents.OnAchievementThrown(type);
						if (flag)
						{
							runBasedValueData.steamAchievementsPreviouslyUnlocked.Add(type);
						}
					}
				}
				StoreUserStats();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError((object)ex);
		}
	}

	public void SetRunBasedInt(RUNBASEDVALUETYPE type, int value)
	{
		runBasedValueData.runBasedInts[type] = value;
		CheckRunBasedAchievement(type);
		Player.localPlayer.OnAchievementProgressChanged();
	}

	public int GetRunBasedInt(RUNBASEDVALUETYPE type)
	{
		if (!runBasedValueData.runBasedInts.ContainsKey(type))
		{
			SetRunBasedInt(type, 0);
		}
		try
		{
			return runBasedValueData.runBasedInts[type];
		}
		catch
		{
			Debug.LogError((object)$"Tried to retrieve run based int {type} that is not an int.");
		}
		return 0;
	}

	public void AddToRunBasedInt(RUNBASEDVALUETYPE type, int valueToAdd)
	{
		int runBasedInt = GetRunBasedInt(type);
		SetRunBasedInt(type, runBasedInt + valueToAdd);
	}

	public void SetRunBasedFloat(RUNBASEDVALUETYPE type, float value)
	{
		runBasedValueData.runBasedFloats[type] = value;
		CheckRunBasedAchievement(type);
		Player.localPlayer.OnAchievementProgressChanged();
	}

	public float GetRunBasedFloat(RUNBASEDVALUETYPE type)
	{
		if (!runBasedValueData.runBasedFloats.ContainsKey(type))
		{
			SetRunBasedFloat(type, 0f);
		}
		try
		{
			return Convert.ToSingle(runBasedValueData.runBasedFloats[type]);
		}
		catch (Exception ex)
		{
			Debug.LogError((object)$"Tried to retrieve run based float {type} that is not a float.\n{ex.ToString()}");
		}
		return 0f;
	}

	public void AddToRunBasedFloat(RUNBASEDVALUETYPE type, float valueToAdd)
	{
		float runBasedFloat = GetRunBasedFloat(type);
		SetRunBasedFloat(type, runBasedFloat + valueToAdd);
	}

	private void SubscribeToEvents()
	{
		if (!_isSubscribedToGlobalEvents)
		{
			GlobalEvents.OnItemRequested = (Action<Item, Character>)Delegate.Combine(GlobalEvents.OnItemRequested, new Action<Item, Character>(TestRequestedItem));
			GlobalEvents.OnItemConsumed = (Action<Item, Character>)Delegate.Combine(GlobalEvents.OnItemConsumed, new Action<Item, Character>(TestItemConsumed));
			GlobalEvents.OnLocalStatusIncremented = (Action<Character, CharacterAfflictions.STATUSTYPE, bool>)Delegate.Combine(GlobalEvents.OnLocalStatusIncremented, new Action<Character, CharacterAfflictions.STATUSTYPE, bool>(TestStatusIncremented));
			GlobalEvents.OnRespawnChestOpened = (Action<RespawnChest, Character>)Delegate.Combine(GlobalEvents.OnRespawnChestOpened, new Action<RespawnChest, Character>(TestRespawnChestOpened));
			GlobalEvents.OnLuggageOpened = (Action<Luggage, Character>)Delegate.Combine(GlobalEvents.OnLuggageOpened, new Action<Luggage, Character>(TestLuggageOpened));
			GlobalEvents.OnLocalCharacterWonRun = (Action)Delegate.Combine(GlobalEvents.OnLocalCharacterWonRun, new Action(TestWonRun));
			GlobalEvents.OnCharacterPassedOut = (Action<Character>)Delegate.Combine(GlobalEvents.OnCharacterPassedOut, new Action<Character>(TestCharacterPassedOut));
			GlobalEvents.OnSomeoneWonRun = (Action)Delegate.Combine(GlobalEvents.OnSomeoneWonRun, new Action(TestSomeoneWonRun));
			GlobalEvents.OnRunEnded = (Action)Delegate.Combine(GlobalEvents.OnRunEnded, new Action(TestRunEnded));
			GlobalEvents.OnCharacterDied = (Action<Character>)Delegate.Combine(GlobalEvents.OnCharacterDied, new Action<Character>(TestPlayerDied));
			IPlatform platform = PlatformManager.Platform;
			platform.OnStatsReceived = (Action<bool>)Delegate.Combine(platform.OnStatsReceived, new Action<bool>(OnUserStatsReceived));
			if (GotStats)
			{
				OnUserStatsReceived(success: true);
			}
			_isSubscribedToGlobalEvents = true;
		}
	}

	private void UnsubscribeFromEvents()
	{
		_ = _isSubscribedToGlobalEvents;
		GlobalEvents.OnItemRequested = (Action<Item, Character>)Delegate.Remove(GlobalEvents.OnItemRequested, new Action<Item, Character>(TestRequestedItem));
		GlobalEvents.OnItemConsumed = (Action<Item, Character>)Delegate.Remove(GlobalEvents.OnItemConsumed, new Action<Item, Character>(TestItemConsumed));
		GlobalEvents.OnLocalStatusIncremented = (Action<Character, CharacterAfflictions.STATUSTYPE, bool>)Delegate.Remove(GlobalEvents.OnLocalStatusIncremented, new Action<Character, CharacterAfflictions.STATUSTYPE, bool>(TestStatusIncremented));
		GlobalEvents.OnRespawnChestOpened = (Action<RespawnChest, Character>)Delegate.Remove(GlobalEvents.OnRespawnChestOpened, new Action<RespawnChest, Character>(TestRespawnChestOpened));
		GlobalEvents.OnLuggageOpened = (Action<Luggage, Character>)Delegate.Remove(GlobalEvents.OnLuggageOpened, new Action<Luggage, Character>(TestLuggageOpened));
		GlobalEvents.OnLocalCharacterWonRun = (Action)Delegate.Remove(GlobalEvents.OnLocalCharacterWonRun, new Action(TestWonRun));
		GlobalEvents.OnCharacterPassedOut = (Action<Character>)Delegate.Remove(GlobalEvents.OnCharacterPassedOut, new Action<Character>(TestCharacterPassedOut));
		GlobalEvents.OnSomeoneWonRun = (Action)Delegate.Remove(GlobalEvents.OnSomeoneWonRun, new Action(TestSomeoneWonRun));
		GlobalEvents.OnRunEnded = (Action)Delegate.Remove(GlobalEvents.OnRunEnded, new Action(TestRunEnded));
		GlobalEvents.OnCharacterDied = (Action<Character>)Delegate.Remove(GlobalEvents.OnCharacterDied, new Action<Character>(TestPlayerDied));
		IPlatform platform = PlatformManager.Platform;
		platform.OnStatsReceived = (Action<bool>)Delegate.Remove(platform.OnStatsReceived, new Action<bool>(OnUserStatsReceived));
		_isSubscribedToGlobalEvents = false;
	}

	private void OnUserStatsReceived(bool success)
	{
		if (success)
		{
			GotStats = true;
			InitGuidebookData();
			OneTimeAscentCheck();
		}
	}

	private void OneTimeAscentCheck()
	{
		if (!ignoreOneTimeAscentCheck && GetSteamStatInt(STEAMSTATTYPE.RanOneTimeAscentCheck, out var value) && value == 0)
		{
			SetSteamStat(STEAMSTATTYPE.RanOneTimeAscentCheck, 1);
			if (GetSteamStatInt(STEAMSTATTYPE.MaxAscent, out var value2) && value2 >= 9)
			{
				SetSteamStat(STEAMSTATTYPE.MaxAscent, 8);
			}
		}
	}

	private void InitGuidebookData()
	{
		guidebookData = new GuidebookData();
		guidebookData.LoadGuidebookPagesSeen();
	}

	private void TestRequestedItem(Item item, Character character)
	{
		if (character.IsLocal && item.itemTags.HasFlag(Item.ItemTags.Mystical))
		{
			ThrowAchievement(ACHIEVEMENTTYPE.EsotericaBadge);
		}
	}

	private void TestItemConsumed(Item item, Character character)
	{
		if (!character.IsLocal)
		{
			return;
		}
		if (item.itemTags.HasFlag(Item.ItemTags.Berry))
		{
			AddToRunBasedFruitsEaten(item.itemID);
			if (item.itemTags.HasFlag(Item.ItemTags.Mushroom))
			{
				AddToShroomBerriesEaten(item.itemID);
			}
		}
		if (item.itemTags.HasFlag(Item.ItemTags.Bird) && !Character.localCharacter.data.cannibalismPermitted)
		{
			ThrowAchievement(ACHIEVEMENTTYPE.ResourcefulnessBadge);
		}
		if (item.itemTags.HasFlag(Item.ItemTags.PackagedFood))
		{
			AddToRunBasedInt(RUNBASEDVALUETYPE.PackagedFoodEaten, 1);
		}
		if (item.itemTags.HasFlag(Item.ItemTags.Mushroom) && !item.itemTags.HasFlag(Item.ItemTags.Berry) && (Object)(object)((Component)item).GetComponent<Action_InflictPoison>() == (Object)null)
		{
			AddToNonToxicMushroomsEaten(item.itemID);
		}
		if (item.itemTags.HasFlag(Item.ItemTags.GourmandRequirement) && item.GetData<IntItemData>(DataEntryKey.CookedAmount).Value >= 1)
		{
			AddToGourmandRequirementsEaten(item.itemID);
		}
	}

	private void TestStatusIncremented(Character character, CharacterAfflictions.STATUSTYPE statusType, bool changeWasPositive)
	{
		if (!changeWasPositive && GetRunBasedInt(RUNBASEDVALUETYPE.BitByZombie) > 0)
		{
			bool flag = character.refs.afflictions.GetCurrentStatus(CharacterAfflictions.STATUSTYPE.Spores) >= 0.025f;
			bool flag2 = character.refs.afflictions.HasAfflictionType(Affliction.AfflictionType.ZombieBite, out var _);
			if (!flag && !flag2)
			{
				ThrowAchievement(ACHIEVEMENTTYPE.UndeadEncounterBadge);
			}
		}
	}

	private void TestRespawnChestOpened(RespawnChest chest, Character opener)
	{
		if (!opener.IsLocal)
		{
			return;
		}
		foreach (Character allCharacter in Character.AllCharacters)
		{
			if (allCharacter.data.dead || allCharacter.data.fullyPassedOut)
			{
				AddToRunBasedInt(RUNBASEDVALUETYPE.ScoutsResurrected, 1);
			}
		}
	}

	private void TestLuggageOpened(Luggage luggage, Character opener)
	{
		if (opener.IsLocal)
		{
			if (!((Component)luggage).gameObject.CompareTag("RespawnStatue"))
			{
				AddToRunBasedInt(RUNBASEDVALUETYPE.LuggageOpened, 1);
			}
			if (((Component)luggage).gameObject.CompareTag("ClownLuggage"))
			{
				AddToRunBasedInt(RUNBASEDVALUETYPE.ClownLuggageOpened, 1);
			}
		}
	}

	public void TestTimeAchievements()
	{
		int num = Mathf.FloorToInt(RunManager.Instance.TimeSinceRunStarted);
		if ((float)num <= 3600f)
		{
			ThrowAchievement(ACHIEVEMENTTYPE.SpeedClimberBadge);
		}
		GetSteamStatInt(STEAMSTATTYPE.BestTime, out var value);
		if (num < value)
		{
			SetSteamStat(STEAMSTATTYPE.BestTime, num);
		}
	}

	private void TestRunEnded()
	{
		TestAscentAchievements();
	}

	public void TestCoolCucumberAchievement()
	{
		if (GetRunBasedFloat(RUNBASEDVALUETYPE.MaxHeatTakenInMesa) <= 0.1f)
		{
			ThrowAchievement(ACHIEVEMENTTYPE.CoolCucumberBadge);
		}
	}

	public void TestNoTrapsAchievement()
	{
		if (GetRunBasedInt(RUNBASEDVALUETYPE.HitByTraps) < 1)
		{
			ThrowAchievement(ACHIEVEMENTTYPE.MedievalHistoryBadge);
		}
	}

	public void TestTreadLightlyAchievement()
	{
		if (GetRunBasedFloat(RUNBASEDVALUETYPE.MaxSporesTakenInRoots) <= 0.25f)
		{
			ThrowAchievement(ACHIEVEMENTTYPE.TreadLightlyBadge);
		}
	}

	public void TestBundledUpAchievement()
	{
		if (GetRunBasedFloat(RUNBASEDVALUETYPE.MaxColdTakenInAlpine) <= 0.2f)
		{
			ThrowAchievement(ACHIEVEMENTTYPE.BundledUpBadge);
		}
	}

	private void TestWonRun()
	{
		ThrowAchievement(ACHIEVEMENTTYPE.PeakBadge);
		IncrementSteamStat(STEAMSTATTYPE.TimesPeaked, 1);
		if (Character.AllCharacters.Count == 1)
		{
			ThrowAchievement(ACHIEVEMENTTYPE.LoneWolfBadge);
		}
		if (Mathf.Approximately(0f, GetRunBasedFloat(RUNBASEDVALUETYPE.FallDamageTaken)))
		{
			ThrowAchievement(ACHIEVEMENTTYPE.BalloonBadge);
		}
		if (GetRunBasedInt(RUNBASEDVALUETYPE.PackagedFoodEaten) == 0)
		{
			ThrowAchievement(ACHIEVEMENTTYPE.NaturalistBadge);
		}
		if (GetRunBasedInt(RUNBASEDVALUETYPE.TimesPassedOut) == 0)
		{
			ThrowAchievement(ACHIEVEMENTTYPE.SurvivalistBadge);
		}
		if (GetRunBasedInt(RUNBASEDVALUETYPE.PermanentItemsPlaced) == 0)
		{
			ThrowAchievement(ACHIEVEMENTTYPE.LeaveNoTraceBadge);
		}
		if (HasBingBong(Character.localCharacter))
		{
			GameUtils.instance.ThrowBingBongAchievement();
		}
		if (runBasedValueData.gourmandRequirementsEaten.Count >= 4)
		{
			ThrowAchievement(ACHIEVEMENTTYPE.GourmandBadge);
		}
	}

	private bool HasBingBong(Character character)
	{
		if (Object.op_Implicit((Object)(object)character.data.currentItem) && character.data.currentItem.itemTags.HasFlag(Item.ItemTags.BingBong))
		{
			return true;
		}
		ItemSlot[] itemSlots = character.player.itemSlots;
		foreach (ItemSlot itemSlot in itemSlots)
		{
			if (itemSlot != null && (Object)(object)itemSlot.prefab != (Object)null && itemSlot.prefab.itemTags.HasFlag(Item.ItemTags.BingBong))
			{
				return true;
			}
		}
		if (!character.player.backpackSlot.IsEmpty() && character.player.backpackSlot.data.TryGetDataEntry<BackpackData>(DataEntryKey.BackpackData, out var value))
		{
			itemSlots = value.itemSlots;
			foreach (ItemSlot itemSlot2 in itemSlots)
			{
				if (itemSlot2 != null && (Object)(object)itemSlot2.prefab != (Object)null && itemSlot2.prefab.itemTags.HasFlag(Item.ItemTags.BingBong))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void TestCharacterPassedOut(Character character)
	{
		if (character.IsLocal)
		{
			AddToRunBasedInt(RUNBASEDVALUETYPE.TimesPassedOut, 1);
		}
	}

	private void TestSomeoneWonRun()
	{
		if (Character.localCharacter.refs.stats.lost)
		{
			ThrowAchievement(ACHIEVEMENTTYPE.TriedYourBestBadge);
		}
		TryCompleteAscent();
	}

	private void TryCompleteAscent()
	{
		if (RunSettings.blockingAchievements || !GetSteamStatInt(STEAMSTATTYPE.MaxAscent, out var i))
		{
			return;
		}
		if (Ascents.currentAscent >= i)
		{
			for (; i <= Ascents.currentAscent; i++)
			{
				if (!runBasedValueData.completedAscentsThisRun.Contains(i))
				{
					runBasedValueData.completedAscentsThisRun.Add(i);
					Player.localPlayer.OnAchievementProgressChanged();
				}
			}
			SetSteamStat(STEAMSTATTYPE.MaxAscent, Ascents.currentAscent + 1);
		}
		TestAscentAchievements(i);
	}

	private void AddToRunBasedFruitsEaten(ushort value)
	{
		if (!runBasedValueData.runBasedFruitsEaten.Contains(value))
		{
			runBasedValueData.runBasedFruitsEaten.Add(value);
			Player.localPlayer.OnAchievementProgressChanged();
			if (runBasedValueData.runBasedFruitsEaten.Count >= 5)
			{
				ThrowAchievement(ACHIEVEMENTTYPE.ForagingBadge);
			}
		}
	}

	private void AddToShroomBerriesEaten(ushort value)
	{
		if (!runBasedValueData.shroomBerriesEaten.Contains(value))
		{
			runBasedValueData.shroomBerriesEaten.Add(value);
			Player.localPlayer.OnAchievementProgressChanged();
			if (runBasedValueData.shroomBerriesEaten.Count >= 5)
			{
				ThrowAchievement(ACHIEVEMENTTYPE.AdvancedMycologyBadge);
			}
		}
	}

	private void AddToNonToxicMushroomsEaten(ushort value)
	{
		if (!runBasedValueData.nonToxicMushroomsEaten.Contains(value))
		{
			runBasedValueData.nonToxicMushroomsEaten.Add(value);
			Player.localPlayer.OnAchievementProgressChanged();
			if (runBasedValueData.nonToxicMushroomsEaten.Count >= 4)
			{
				ThrowAchievement(ACHIEVEMENTTYPE.MycologyBadge);
			}
		}
	}

	private void AddToGourmandRequirementsEaten(ushort value)
	{
		if (!runBasedValueData.gourmandRequirementsEaten.Contains(value))
		{
			runBasedValueData.gourmandRequirementsEaten.Add(value);
		}
	}

	public void LocalCharacterHitByTrap()
	{
		if (!Character.localCharacter.statusesLocked && Object.op_Implicit((Object)(object)Singleton<MapHandler>.Instance) && Singleton<MapHandler>.Instance.GetCurrentBiome() == Biome.BiomeType.Swamp)
		{
			AddToRunBasedInt(RUNBASEDVALUETYPE.HitByTraps, 1);
		}
	}

	internal void RecordMaxHeight(int meters)
	{
		if (meters >= 25)
		{
			int runBasedInt = GetRunBasedInt(RUNBASEDVALUETYPE.MaxHeightReached);
			if (meters >= runBasedInt + 5)
			{
				IncrementSteamStat(STEAMSTATTYPE.HeightClimbed, meters - runBasedInt);
				SetRunBasedInt(RUNBASEDVALUETYPE.MaxHeightReached, meters);
			}
		}
	}

	internal void TestAscentAchievements(int maxAscent = -1)
	{
		if (maxAscent == -1)
		{
			GetSteamStatInt(STEAMSTATTYPE.MaxAscent, out maxAscent);
		}
		for (int i = 0; i <= maxAscent - 2 && i < ascentAchievements.Length; i++)
		{
			ThrowAchievement(ascentAchievements[i]);
		}
	}

	public void TestPlayerDied(Character c)
	{
		if (c.IsLocal)
		{
			SetRunBasedInt(RUNBASEDVALUETYPE.BitByZombie, 0);
		}
	}

	public void AddStatusBlockedByMilk(float amount)
	{
		int num = 0;
		statusBlockedByMilk += amount;
		while (statusBlockedByMilk >= 0.01f)
		{
			num++;
			statusBlockedByMilk -= 0.01f;
		}
		if (num > 0)
		{
			IncrementSteamStat(STEAMSTATTYPE.DamageBlockedByMilk, num);
		}
	}
}
