using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Peak.Afflictions;
using Peak.Dev;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Zorro.Core;
using Zorro.Core.CLI;
using Zorro.Core.Serizalization;

[ConsoleClassCustomizer("Afflictions")]
public class CharacterAfflictions : MonoBehaviourPunCallbacks, IPrettyPrintable
{
	public enum STATUSTYPE
	{
		Injury,
		Hunger,
		Cold,
		Poison,
		Crab,
		Curse,
		Drowsy,
		Weight,
		Hot,
		Thorns,
		Spores,
		Web,
		Arrow,
		Petrify,
		FlyTrap
	}

	private enum WhirlwindStage
	{
		Start,
		WarnBeforeStop,
		Stop
	}

	public const float ZOMBIFICATION_SPORES_THRESHOLD = 0.5f;

	private bool _pushStatuses;

	private Dictionary<STATUSTYPE, float> statusCaps = new Dictionary<STATUSTYPE, float> { 
	{
		STATUSTYPE.Injury,
		1f
	} };

	[SerializeField]
	public float[] currentStatuses;

	private float[] currentIncrementalStatuses;

	private float[] currentDecrementalStatuses;

	private float[] lastAddedStatus;

	private float[] lastAddedIncrementalStatus;

	public float poisonReductionPerSecond;

	public float poisonReductionCooldown;

	public float drowsyReductionPerSecond;

	public float drowsyReductionCooldown;

	public float hotReductionPerSecond;

	public float hotReductionCooldown;

	public float sporesReductionPerSecond;

	public float sporesReductionCooldown;

	public float sporesAddPerSecondSlow;

	public float sporesAddPerSecondFast;

	public float hungerPerSecond = 0.0005f;

	public float thornsReductionPerSecond;

	public float thornsReductionCooldown;

	public float nightColdPerSecond = 0.002f;

	public Character character;

	[SerializeReference]
	public List<Affliction> afflictionList = new List<Affliction>();

	[FormerlySerializedAs("headVFX")]
	public Transform headVfxTransform;

	[ColorUsage(false, true)]
	public Color colorInjury;

	[ColorUsage(false, true)]
	public Color colorCold;

	[ColorUsage(false, true)]
	public Color colorCrab;

	[ColorUsage(false, true)]
	public Color colorPoison;

	[ColorUsage(false, true)]
	public Color colorCurse;

	[ColorUsage(false, true)]
	public Color colorDrowsy;

	[ColorUsage(false, true)]
	public Color colorHot;

	[ColorUsage(false, true)]
	public Color colorThorns;

	[ColorUsage(false, true)]
	public Color colorSpores;

	[ColorUsage(false, true)]
	public Color colorPetrify;

	public SFX_Instance injurySmall;

	public SFX_Instance injuryMid;

	public SFX_Instance injuryHeavy;

	public SFX_Instance injuryIce;

	public SFX_Instance injuryFire;

	public SFX_Instance injuryPoison;

	public SFX_Instance injuryHunger;

	public SFX_Instance injuryThorns;

	public SFX_Instance injurySpore;

	public SFX_Instance injuryPetrify;

	public SFX_Instance fullPetrifySFX;

	public Action<STATUSTYPE, float> OnAddedStatus;

	public Action<STATUSTYPE, float> OnAddedIncrementalStatus;

	internal bool m_inAirport;

	public List<ThornOnMe> physicalThorns;

	public List<MeshRenderer> webWraps;

	public GameObject zombieScriptsPrefab;

	private List<ushort> availableThornIndices = new List<ushort>();

	public ThornSyncData thornData;

	public bool isWebbed;

	private bool isFlyTrapped;

	public static readonly int NumStatusTypes = Enum.GetNames(typeof(STATUSTYPE)).Length;

	private float lastAddedPoison;

	public const float STATUS_INCREMENT = 0.025f;

	private float currentPetrify;

	public const float MAX_TOTAL_STATUS = 2f;

	public const float SKELETON_INJURY_MULTIPLIER = 8f;

	public STATUSTYPE debugStatusType;

	public int totalExtraJumps;

	[NonSerialized]
	public bool killedByDagger;

	public GameObject whirlwind;

	public AudioSource whirlwindSFX;

	public bool isStruggling
	{
		get
		{
			if (!isWebbed)
			{
				return isFlyTrapped;
			}
			return true;
		}
	}

	public bool canGetHungry
	{
		get
		{
			Affliction affliction;
			return !HasAfflictionType(Affliction.AfflictionType.NoHunger, out affliction);
		}
	}

	public bool shouldPassOut => statusSum > 0.99f;

	public float statusSum
	{
		get
		{
			float num = 0f;
			for (int i = 0; i < currentStatuses.Length; i++)
			{
				num += currentStatuses[i];
			}
			return num;
		}
	}

	public bool willZombify
	{
		get
		{
			if (GetCurrentStatus(STATUSTYPE.Spores) >= 0.5f)
			{
				return Ascents.shouldSpawnZombie;
			}
			return false;
		}
	}

	public event Action<Character> StatusesUpdated;

	private void GetThorns()
	{
		physicalThorns = ((Component)this).GetComponentsInChildren<ThornOnMe>(true).ToList();
	}

	public int GetThornCount(int type)
	{
		int num = 0;
		foreach (ushort stuckThornIndex in thornData.stuckThornIndices)
		{
			if (physicalThorns[stuckThornIndex].type == type)
			{
				num++;
			}
		}
		return num;
	}

	private void Awake()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		character = ((Component)this).GetComponent<Character>();
		InitStatusArrays();
		InitThorns();
		Scene activeScene = SceneManager.GetActiveScene();
		m_inAirport = activeScene.name == "Airport";
	}

	public string ToPrettyString()
	{
		return PrettyPrintStaminaBar(currentStatuses);
	}

	public static string PrettyPrintStaminaBar(float[] statuses, int stamBarCharLength = 40, bool applyColor = true)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		applyColor = false;
		int numStatusTypes = NumStatusTypes;
		if (statuses.Length != numStatusTypes)
		{
			return string.Empty;
		}
		StaminaBar bar = GUIManager.instance.bar;
		_ = bar.afflictions.Length;
		Color[] array = new Color[numStatusTypes];
		BarAffliction[] afflictions = bar.afflictions;
		foreach (BarAffliction barAffliction in afflictions)
		{
			array[(int)barAffliction.afflictionType] = ((Graphic)barAffliction.icon).color;
		}
		float totalNumChars = stamBarCharLength;
		float num = statuses.Sum();
		float statusValue = Mathf.Clamp01(1f - num);
		StringBuilder sb = new StringBuilder();
		int numCharsAdded = 0;
		sb.Append("[");
		Color color = default;
		ColorUtility.TryParseHtmlString("#59C800", ref color);
		AddCharacters('=', statusValue, color);
		for (int j = 0; j < numStatusTypes; j++)
		{
			AddCharacters("/"[j % "/".Length], statuses[j], array[j]);
		}
		sb.Append("]");
		return sb.ToString();
		void AddCharacters(char character, float value, Color color2)
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num2 = NumCharacters(value);
			if (num2 >= 1)
			{
				if (numCharsAdded <= stamBarCharLength && num2 + numCharsAdded > stamBarCharLength)
				{
					int num3 = stamBarCharLength - numCharsAdded;
					sb.Append(FormatCharacters(character, num3, color2));
					sb.Append("|");
					num2 -= num3;
					numCharsAdded += num3;
				}
				sb.Append(FormatCharacters(character, num2, color2));
			}
		}
		string FormatCharacters(char character, int numCharacters, Color val)
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			string text = new string(character, numCharacters);
			if (!applyColor)
			{
				return text;
			}
			return "<color=#" + ColorUtility.ToHtmlStringRGBA(val) + ">" + text + "</color>";
		}
		int NumCharacters(float value)
		{
			return Mathf.RoundToInt(value * totalNumChars);
		}
	}

	public override void OnPlayerEnteredRoom(Player newPlayer)
	{
		((MonoBehaviourPunCallbacks)this).OnPlayerEnteredRoom(newPlayer);
		PushStatuses(newPlayer);
		PushThorns(newPlayer);
	}

	private void InitStatusArrays()
	{
		currentStatuses = new float[NumStatusTypes];
		currentIncrementalStatuses = new float[currentStatuses.Length];
		currentDecrementalStatuses = new float[currentStatuses.Length];
		lastAddedStatus = new float[currentStatuses.Length];
		lastAddedIncrementalStatus = new float[currentStatuses.Length];
	}

	private void InitThorns()
	{
		availableThornIndices.Clear();
		thornData = new ThornSyncData
		{
			stuckThornIndices = new List<ushort>()
		};
		for (ushort num = 0; num < physicalThorns.Count; num++)
		{
			if (!((Object)(object)physicalThorns[num] == (Object)null))
			{
				physicalThorns[num].character = character;
				availableThornIndices.Add(num);
				((Component)physicalThorns[num]).gameObject.SetActive(false);
				if (character.IsLocal && Object.op_Implicit((Object)(object)physicalThorns[num].moveToLocalParent))
				{
					((Component)physicalThorns[num]).transform.SetParent(physicalThorns[num].moveToLocalParent, true);
				}
			}
		}
	}

	private void Update()
	{
		for (int num = afflictionList.Count - 1; num >= 0; num--)
		{
			afflictionList[num].UpdateEffectNetworked();
			if (((MonoBehaviourPun)character).photonView.IsMine && afflictionList[num].Tick())
			{
				character.refs.afflictions.RemoveAffliction(afflictionList[num]);
			}
		}
		UpdateNormalStatuses();
		if (((MonoBehaviourPun)character).photonView.IsMine)
		{
			UpdateThorns();
			if (_pushStatuses)
			{
				ActuallyPushStatuses();
			}
		}
	}

	private void UpdateThorns()
	{
		for (int num = physicalThorns.Count - 1; num >= 0; num--)
		{
			if ((Object)(object)physicalThorns[num] != (Object)null && physicalThorns[num].ShouldPopOut())
			{
				RemoveThorn(physicalThorns[num], removedByPlayer: false);
			}
		}
	}

	internal void UpdateWeight()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		float currentStatus = GetCurrentStatus(STATUSTYPE.Thorns);
		float currentStatus2 = GetCurrentStatus(STATUSTYPE.Arrow);
		for (int i = 0; i < character.player.itemSlots.Length; i++)
		{
			ItemSlot itemSlot = character.player.itemSlots[i];
			if ((Object)(object)itemSlot.prefab != (Object)null)
			{
				num += itemSlot.prefab.CarryWeight;
			}
		}
		BackpackSlot backpackSlot = character.player.backpackSlot;
		if (!backpackSlot.IsEmpty() && backpackSlot.data.TryGetDataEntry<BackpackData>(DataEntryKey.BackpackData, out var value))
		{
			for (int j = 0; j < value.itemSlots.Length; j++)
			{
				ItemSlot itemSlot2 = value.itemSlots[j];
				if (!itemSlot2.IsEmpty())
				{
					num += itemSlot2.prefab.CarryWeight;
				}
			}
			if (!backpackSlot.IsEmpty() && ItemDatabase.TryGetItem(backpackSlot.GetPrefabName(), out var item))
			{
				num += item.CarryWeight;
			}
		}
		ItemSlot itemSlot3 = character.player.GetItemSlot(250);
		if (!itemSlot3.IsEmpty())
		{
			num += itemSlot3.prefab.CarryWeight;
		}
		if ((Object)(object)character.data.carriedPlayer != (Object)null)
		{
			num += 8;
		}
		foreach (StickyItemComponent aLL_STUCK_ITEM in StickyItemComponent.ALL_STUCK_ITEMS)
		{
			if ((Object)(object)aLL_STUCK_ITEM.stuckToCharacter == (Object)(object)character)
			{
				num += aLL_STUCK_ITEM.addWeightToStuckPlayer;
				num2 += aLL_STUCK_ITEM.addThornsToStuckPlayer;
			}
		}
		if (Object.op_Implicit((Object)(object)character.data.currentStickyItem))
		{
			num2 += character.data.currentStickyItem.addThornsToStuckPlayer;
		}
		GetTotalThornStatusIncrements(out var totalThorn, out var totalArrow);
		num2 += totalThorn;
		num3 += totalArrow;
		if (character.data.isSkeleton)
		{
			num2 = 0;
		}
		float num4 = 0.025f * (float)num2;
		if (num4 > currentStatus)
		{
			StatusSFX(STATUSTYPE.Thorns, num4 - currentStatus);
			if (character.IsLocal && (Object)(object)character == (Object)(object)Character.observedCharacter)
			{
				GUIManager.instance.AddStatusFX(STATUSTYPE.Thorns, num4 - currentStatus);
			}
			PlayParticle(STATUSTYPE.Thorns);
		}
		float num5 = 0.025f * (float)num3;
		if (num5 > currentStatus2 + 0.005f)
		{
			StatusSFX(STATUSTYPE.Arrow, num5 - currentStatus2);
			if (character.IsLocal && (Object)(object)character == (Object)(object)Character.observedCharacter)
			{
				GUIManager.instance.AddStatusFX(STATUSTYPE.Arrow, num5 - currentStatus2);
			}
			PlayParticle(STATUSTYPE.Arrow);
		}
		SetStatus(STATUSTYPE.Weight, 0.025f * (float)num);
		SetStatus(STATUSTYPE.Thorns, num4);
		SetStatus(STATUSTYPE.Arrow, num5);
	}

	private void UpdateNormalStatuses()
	{
		isWebbed = GetCurrentStatus(STATUSTYPE.Web) > 0f;
		isFlyTrapped = GetCurrentStatus(STATUSTYPE.FlyTrap) > 0f;
		if (!((MonoBehaviourPun)this).photonView.IsMine)
		{
			return;
		}
		if (GetCurrentStatus(STATUSTYPE.Drowsy) > 0f && Time.time - LastAddedStatus(STATUSTYPE.Drowsy) > drowsyReductionCooldown)
		{
			SubtractStatus(STATUSTYPE.Drowsy, drowsyReductionPerSecond * Time.deltaTime, fromRPC: false, decreasedNaturally: true);
		}
		if (character.IsLocal)
		{
			if (Ascents.isNightCold && Object.op_Implicit((Object)(object)Singleton<MountainProgressHandler>.Instance) && Singleton<MountainProgressHandler>.Instance.maxProgressPointReached < 3 && (Object)(object)DayNightManager.instance != (Object)null && DayNightManager.instance.isDay < 0.5f)
			{
				AddStatus(STATUSTYPE.Cold, Time.deltaTime * (1f - DayNightManager.instance.isDay) * Ascents.nightColdRate);
			}
			if (character.data.fullyConscious)
			{
				AddStatus(STATUSTYPE.Hunger, Time.deltaTime * hungerPerSecond * Ascents.hungerRateMultiplier);
			}
			if (GetCurrentStatus(STATUSTYPE.Poison) > 0f && Time.time - LastAddedStatus(STATUSTYPE.Poison) > poisonReductionCooldown)
			{
				SubtractStatus(STATUSTYPE.Poison, poisonReductionPerSecond * Time.deltaTime, fromRPC: false, decreasedNaturally: true);
			}
			if (GetCurrentStatus(STATUSTYPE.Hot) > 0f && Time.time - LastAddedStatus(STATUSTYPE.Hot) > hotReductionCooldown)
			{
				SubtractStatus(STATUSTYPE.Hot, hotReductionPerSecond * Time.deltaTime, fromRPC: false, decreasedNaturally: true);
			}
			if ((character.data.fullyConscious || !willZombify) && GetCurrentStatus(STATUSTYPE.Spores) > 0f && Time.time - LastAddedStatus(STATUSTYPE.Spores) > sporesReductionCooldown)
			{
				SubtractStatus(STATUSTYPE.Spores, sporesReductionPerSecond * Time.deltaTime, fromRPC: false, decreasedNaturally: true);
			}
		}
	}

	public void AddAffliction(Affliction affliction, bool fromRPC = false)
	{
		if (character.data.isCarried || affliction == null)
		{
			return;
		}
		if (affliction.worksOnBot)
		{
			if (!((MonoBehaviourPun)this).photonView.IsMine && !fromRPC)
			{
				return;
			}
		}
		else if (character.isBot || (!character.IsLocal && !fromRPC))
		{
			return;
		}
		Affliction affliction2 = affliction.Copy();
		if (HasAfflictionType(afflictionList, affliction2.GetAfflictionType(), out var affliction3))
		{
			affliction3.Stack(affliction2);
			affliction3.OnStacked();
		}
		else
		{
			afflictionList.Add(affliction2);
			affliction2.character = character;
			affliction2.OnApplied();
		}
		if (!fromRPC && character.IsLocal)
		{
			PushAfflictions(null, (int)affliction2.GetAfflictionType());
		}
	}

	public void RemoveAffliction(Affliction affliction, bool fromRPC = false, bool pushAfflictions = true)
	{
		if (character.IsLocal || fromRPC)
		{
			afflictionList.Remove(affliction);
			affliction.OnRemoved();
			if ((!fromRPC && character.IsLocal) & pushAfflictions)
			{
				PushAfflictions();
			}
		}
	}

	public void RemoveAffliction(Affliction.AfflictionType afflictionType)
	{
		if (HasAfflictionType(afflictionType, out var affliction))
		{
			RemoveAffliction(affliction);
		}
	}

	public float GetCurrentStatus(STATUSTYPE statusType)
	{
		if (ArrayExtensions.WithinRange<float>(currentStatuses, (int)statusType))
		{
			return currentStatuses[(int)statusType];
		}
		return 0f;
	}

	public float GetIncrementalStatus(STATUSTYPE statusType)
	{
		return currentIncrementalStatuses[(int)statusType];
	}

	public float LastAddedStatus(STATUSTYPE statusType)
	{
		return lastAddedStatus[(int)statusType];
	}

	public float LastAddedIncrementalStatus(STATUSTYPE statusType)
	{
		return lastAddedIncrementalStatus[(int)statusType];
	}

	public float GetCurableStatusSum(bool curseIsCurable)
	{
		float num = 0f;
		for (int i = 0; i < currentStatuses.Length; i++)
		{
			STATUSTYPE statusType = (STATUSTYPE)i;
			if (StatusIsCurable(statusType, curseIsCurable))
			{
				num += currentStatuses[i];
			}
		}
		return num;
	}

	public float RoundStatus(float startingValue)
	{
		int num = Mathf.RoundToInt(40f);
		return (float)Mathf.RoundToInt(startingValue * (float)num) / (float)num;
	}

	public void SetStatus(STATUSTYPE statusType, float amount, bool pushStatus = true)
	{
		if ((character.isZombie && !StatusAffectsZombie(statusType)) || !((MonoBehaviourPun)character).photonView.IsMine)
		{
			return;
		}
		if (statusType == STATUSTYPE.Petrify)
		{
			int petrify = Mathf.FloorToInt(amount * 100f);
			character.data.SetPetrify(petrify);
			return;
		}
		currentStatuses[(int)statusType] = amount;
		currentStatuses[(int)statusType] = Mathf.Clamp(currentStatuses[(int)statusType], 0f, GetStatusCap(statusType));
		currentStatuses[(int)statusType] = RoundStatus(currentStatuses[(int)statusType]);
		currentIncrementalStatuses[(int)statusType] = 0f;
		currentDecrementalStatuses[(int)statusType] = 0f;
		character.ClampStamina();
		GUIManager.instance.bar.ChangeBar();
		if (statusType == STATUSTYPE.Web && currentStatuses[(int)statusType] == 0f)
		{
			ReleaseFromWebs();
		}
		if (statusType == STATUSTYPE.FlyTrap && currentStatuses[(int)statusType] == 0f)
		{
			ReleaseFromFlyTrap();
		}
		if (pushStatus)
		{
			PushStatuses();
		}
	}

	public void AdjustStatus(STATUSTYPE statusType, float amount, bool fromRPC = false)
	{
		if (amount > 0f)
		{
			AddStatus(statusType, amount, fromRPC);
		}
		else if (amount < 0f)
		{
			SubtractStatus(statusType, Mathf.Abs(amount), fromRPC);
		}
	}

	public void AddSunHeat(float amount)
	{
		Parasol parasol = default;
		if ((!Object.op_Implicit((Object)(object)character.data.currentItem) || !((Component)character.data.currentItem).TryGetComponent<Parasol>(ref parasol) || !parasol.isOpen) && (!Object.op_Implicit((Object)(object)character.data.currentItem) || !character.data.currentItem.gliderHold) && !character.data.wearingSunscreen && (!RunSettings.IsCustomRun || RunSettings.GetValue(RunSettings.SETTINGTYPE.Hazard_Heat) != 0))
		{
			AddStatus(STATUSTYPE.Hot, amount);
		}
	}

	private bool StatusAffectsSkeleton(STATUSTYPE type)
	{
		if (type == STATUSTYPE.Injury || type == STATUSTYPE.Curse || type == STATUSTYPE.Petrify || type == STATUSTYPE.FlyTrap || type == STATUSTYPE.Web)
		{
			return true;
		}
		return false;
	}

	private bool StatusAffectsZombie(STATUSTYPE type)
	{
		if (type == STATUSTYPE.Drowsy || type == STATUSTYPE.Web)
		{
			return true;
		}
		return false;
	}

	private bool StatusAffectedByDifficultyMod(STATUSTYPE type)
	{
		if (type != STATUSTYPE.Injury && type != STATUSTYPE.Curse && type != STATUSTYPE.Poison && type != STATUSTYPE.Spores && type != STATUSTYPE.Cold && type != STATUSTYPE.Hot)
		{
			return type == STATUSTYPE.Drowsy;
		}
		return true;
	}

	public bool AddStatus(STATUSTYPE statusType, float amount, bool fromRPC = false, bool playEffects = true, bool notify = true, bool ignoreInvincibility = false, bool ignoreSkeleton = false)
	{
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		if (character.isZombie && !StatusAffectsZombie(statusType))
		{
			return false;
		}
		if (character.statusesLocked)
		{
			return false;
		}
		if (character.data.isSkeleton)
		{
			if (!StatusAffectsSkeleton(statusType))
			{
				return false;
			}
			if (statusType == STATUSTYPE.Injury && !ignoreSkeleton)
			{
				amount *= 8f;
			}
		}
		if (character.isScoutmaster)
		{
			return false;
		}
		if (amount == 0f)
		{
			return false;
		}
		if (m_inAirport)
		{
			return false;
		}
		if (!ignoreInvincibility && character.data.isInvincible && statusType != STATUSTYPE.Curse && statusType != STATUSTYPE.Petrify)
		{
			if (((MonoBehaviourPun)this).photonView.IsMine && character.data.isInvincibleMilk)
			{
				Singleton<AchievementManager>.Instance.AddStatusBlockedByMilk(amount);
			}
			return false;
		}
		if (statusType == STATUSTYPE.Hunger && !character.refs.afflictions.canGetHungry)
		{
			return false;
		}
		if (!((MonoBehaviourPun)this).photonView.IsMine && !fromRPC)
		{
			return false;
		}
		if (statusType == STATUSTYPE.Petrify)
		{
			int num = Mathf.FloorToInt(amount * 100f);
			if (num <= 0)
			{
				return false;
			}
			character.refs.afflictions.AddPetrify(num);
			return true;
		}
		float num2 = 2f - statusSum;
		if (StatusAffectedByDifficultyMod(statusType))
		{
			amount *= Ascents.etcDamageMultiplier;
		}
		float currentStatus = GetCurrentStatus(STATUSTYPE.Hot);
		float currentStatus2 = GetCurrentStatus(STATUSTYPE.Cold);
		if (statusType == STATUSTYPE.Cold && currentStatus > 0f)
		{
			SubtractStatus(STATUSTYPE.Hot, amount, fromRPC);
			amount -= currentStatus;
			if (amount <= 0f)
			{
				return false;
			}
		}
		else if (statusType == STATUSTYPE.Hot && currentStatus2 > 0f)
		{
			SubtractStatus(STATUSTYPE.Cold, amount, fromRPC);
			amount -= currentStatus2;
			if (amount <= 0f)
			{
				return false;
			}
		}
		currentIncrementalStatuses[(int)statusType] += amount;
		lastAddedIncrementalStatus[(int)statusType] = Time.time;
		OnAddedIncrementalStatus?.Invoke(statusType, amount);
		if (statusType == STATUSTYPE.Web && currentStatuses[(int)statusType] == 0f)
		{
			if (character.IsLocal && character.data.fullyConscious)
			{
				((Component)GUIManager.instance.strugglePrompt).gameObject.SetActive(true);
				GUIManager.instance.strugglePrompt.alpha = 0f;
				DOTweenModuleUI.DOFade(GUIManager.instance.strugglePrompt, 1f, 1f);
			}
			foreach (MeshRenderer webWrap in webWraps)
			{
				float num3 = Random.value + 1f;
				((Component)webWrap).gameObject.SetActive(true);
				((Renderer)webWrap).material.SetFloat("_Clip", 1f);
				TweenSettingsExtensions.SetEase<TweenerCore<float, float, FloatOptions>>(ShortcutExtensions.DOFloat(((Renderer)webWrap).material, 0.25f, "_Clip", num3), (Ease)3);
				ShortcutExtensions.DOLocalRotate(((Component)webWrap).transform, new Vector3(0f, 720f, 0f), num3, (RotateMode)0);
				((Component)webWrap).transform.parent.localScale = Vector3.one * 2f;
				TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOScale(((Component)webWrap).transform.parent, 1f, num3), (Ease)3);
			}
		}
		else if (statusType == STATUSTYPE.FlyTrap && character.IsLocal && character.data.fullyConscious)
		{
			((Component)GUIManager.instance.strugglePrompt).gameObject.SetActive(true);
			GUIManager.instance.strugglePrompt.alpha = 0f;
			DOTweenModuleUI.DOFade(GUIManager.instance.strugglePrompt, 1f, 1f);
		}
		if (currentIncrementalStatuses[(int)statusType] >= 0.025f)
		{
			float num4 = (float)Mathf.FloorToInt(currentIncrementalStatuses[(int)statusType] / 0.025f) * 0.025f;
			num4 = Mathf.Min(num4, num2);
			currentStatuses[(int)statusType] += num4;
			currentStatuses[(int)statusType] = Mathf.Clamp(currentStatuses[(int)statusType], 0f, GetStatusCap(statusType));
			if (notify)
			{
				OnAddedStatus?.Invoke(statusType, num4);
			}
			currentIncrementalStatuses[(int)statusType] = 0f;
			currentStatuses[(int)statusType] = RoundStatus(currentStatuses[(int)statusType]);
			character.ClampStamina();
			GUIManager.instance.bar.ChangeBar();
			if (playEffects)
			{
				StatusSFX(statusType, amount);
				if (character.IsLocal && (Object)(object)character == (Object)(object)Character.observedCharacter)
				{
					GUIManager.instance.AddStatusFX(statusType, amount);
				}
				PlayParticle(statusType);
			}
			lastAddedStatus[(int)statusType] = Time.time;
			if (!fromRPC)
			{
				PushStatuses();
			}
			if (character.IsLocal)
			{
				GlobalEvents.TriggerLocalCharacterStatusIncremented(character, statusType, changeWasPositive: true);
			}
		}
		if (statusType == STATUSTYPE.Hot && character.IsLocal && Object.op_Implicit((Object)(object)Singleton<MapHandler>.Instance) && Singleton<MapHandler>.Instance.GetCurrentBiome() == Biome.BiomeType.Mesa)
		{
			float currentStatus3 = GetCurrentStatus(STATUSTYPE.Hot);
			if (currentStatus3 > Singleton<AchievementManager>.Instance.GetRunBasedFloat(RUNBASEDVALUETYPE.MaxHeatTakenInMesa))
			{
				Singleton<AchievementManager>.Instance.SetRunBasedFloat(RUNBASEDVALUETYPE.MaxHeatTakenInMesa, currentStatus3);
			}
		}
		if (statusType == STATUSTYPE.Cold && character.IsLocal && Object.op_Implicit((Object)(object)Singleton<MapHandler>.Instance) && Singleton<MapHandler>.Instance.GetCurrentBiome() == Biome.BiomeType.Alpine)
		{
			float currentStatus4 = GetCurrentStatus(STATUSTYPE.Cold);
			if (currentStatus4 > Singleton<AchievementManager>.Instance.GetRunBasedFloat(RUNBASEDVALUETYPE.MaxColdTakenInAlpine))
			{
				Singleton<AchievementManager>.Instance.SetRunBasedFloat(RUNBASEDVALUETYPE.MaxColdTakenInAlpine, currentStatus4);
			}
		}
		if (statusType == STATUSTYPE.Spores && character.IsLocal && Object.op_Implicit((Object)(object)Singleton<MapHandler>.Instance) && Singleton<MapHandler>.Instance.GetCurrentBiome() == Biome.BiomeType.Roots)
		{
			float currentStatus5 = GetCurrentStatus(STATUSTYPE.Spores);
			if (currentStatus5 > Singleton<AchievementManager>.Instance.GetRunBasedFloat(RUNBASEDVALUETYPE.MaxSporesTakenInRoots))
			{
				Singleton<AchievementManager>.Instance.SetRunBasedFloat(RUNBASEDVALUETYPE.MaxSporesTakenInRoots, currentStatus5);
			}
		}
		return true;
	}

	public void SubtractStatus(STATUSTYPE statusType, float amount, bool fromRPC = false, bool decreasedNaturally = false)
	{
		if ((character.isZombie && !StatusAffectsZombie(statusType)) || character.statusesLocked || (!((MonoBehaviourPun)character).photonView.IsMine && !fromRPC))
		{
			return;
		}
		if (statusType == STATUSTYPE.Poison && !decreasedNaturally && character.IsLocal)
		{
			SubtractStatus(STATUSTYPE.Spores, amount);
		}
		if ((statusType == STATUSTYPE.Poison || statusType == STATUSTYPE.Spores) && amount <= 0.1f)
		{
			ClearPoisonAfflictions();
		}
		if (statusType == STATUSTYPE.Petrify)
		{
			int num = Mathf.FloorToInt(amount * 100f);
			character.refs.afflictions.AddPetrify(-num);
			return;
		}
		if (currentStatuses[(int)statusType] == 0f)
		{
			currentDecrementalStatuses[(int)statusType] = 0f;
			return;
		}
		currentDecrementalStatuses[(int)statusType] += amount;
		if (currentDecrementalStatuses[(int)statusType] >= 0.025f)
		{
			float num2 = (float)Mathf.FloorToInt(currentDecrementalStatuses[(int)statusType] / 0.025f) * 0.025f;
			currentStatuses[(int)statusType] -= num2;
			currentStatuses[(int)statusType] = Mathf.Clamp(currentStatuses[(int)statusType], 0f, GetStatusCap(statusType));
			if (statusType == STATUSTYPE.Hunger)
			{
				currentIncrementalStatuses[(int)statusType] = 0f;
			}
			currentDecrementalStatuses[(int)statusType] = 0f;
			currentStatuses[(int)statusType] = RoundStatus(currentStatuses[(int)statusType]);
			character.ClampStamina();
			GUIManager.instance.bar.ChangeBar();
			if (!fromRPC)
			{
				PushStatuses();
			}
			if (character.IsLocal)
			{
				GlobalEvents.TriggerLocalCharacterStatusIncremented(character, statusType, changeWasPositive: false);
			}
		}
		if (statusType == STATUSTYPE.Web && currentStatuses[(int)statusType] == 0f)
		{
			ReleaseFromWebs();
		}
		if (statusType == STATUSTYPE.FlyTrap && currentStatuses[(int)statusType] == 0f)
		{
			ReleaseFromFlyTrap();
		}
	}

	private void ReleaseFromWebs()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected Obj, but got Unknown
		if (character.IsLocal)
		{
			((Component)GUIManager.instance.strugglePrompt).gameObject.SetActive(false);
		}
		foreach (MeshRenderer wrap in webWraps)
		{
			float num = 0.25f;
			ShortcutExtensions.DOFloat(((Renderer)wrap).material, 1f, "_Clip", num);
			ShortcutExtensions.DOLocalRotate(((Component)wrap).transform, new Vector3(0f, 0f, 0f), num, (RotateMode)0);
			((Component)wrap).transform.parent.localScale = Vector3.one;
			TweenSettingsExtensions.OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>(TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOScale(((Component)wrap).transform.parent, 4f, num), (Ease)3), (TweenCallback)(() =>
			{
				((Component)wrap).gameObject.SetActive(false);
			}));
		}
	}

	private void ReleaseFromFlyTrap()
	{
		if (character.IsLocal)
		{
			((Component)GUIManager.instance.strugglePrompt).gameObject.SetActive(false);
		}
	}

	private void StatusSFX(STATUSTYPE sT, float ammount)
	{
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		switch (sT)
		{
		case STATUSTYPE.Injury:
			if (ammount > 0f && Object.op_Implicit((Object)(object)injurySmall))
			{
				injurySmall.Play(((Component)character.GetBodypartRig(BodypartType.Hip)).transform.position);
			}
			if (ammount > 0.4f && Object.op_Implicit((Object)(object)injuryMid))
			{
				injuryMid.Play(((Component)character.GetBodypartRig(BodypartType.Hip)).transform.position);
			}
			if (ammount > 0.75f && Object.op_Implicit((Object)(object)injuryHeavy))
			{
				injuryHeavy.Play(((Component)character.GetBodypartRig(BodypartType.Hip)).transform.position);
			}
			break;
		case STATUSTYPE.Hunger:
			if (Object.op_Implicit((Object)(object)injuryHunger))
			{
				injuryHunger.Play(((Component)character.GetBodypartRig(BodypartType.Hip)).transform.position);
			}
			break;
		case STATUSTYPE.Cold:
			if (Object.op_Implicit((Object)(object)injuryIce))
			{
				injuryIce.Play(((Component)character.GetBodypartRig(BodypartType.Hip)).transform.position);
			}
			break;
		case STATUSTYPE.Hot:
			if (Object.op_Implicit((Object)(object)injuryFire))
			{
				injuryFire.Play(((Component)character.GetBodypartRig(BodypartType.Hip)).transform.position);
			}
			break;
		case STATUSTYPE.Poison:
			if (Object.op_Implicit((Object)(object)injuryPoison))
			{
				injuryPoison.Play(((Component)character.GetBodypartRig(BodypartType.Hip)).transform.position);
			}
			break;
		case STATUSTYPE.Thorns:
			if (Object.op_Implicit((Object)(object)injuryThorns))
			{
				injuryThorns.Play(((Component)character.GetBodypartRig(BodypartType.Hip)).transform.position);
			}
			break;
		case STATUSTYPE.Spores:
			if (Object.op_Implicit((Object)(object)injurySpore))
			{
				injurySpore.Play(((Component)character.GetBodypartRig(BodypartType.Hip)).transform.position);
			}
			break;
		case STATUSTYPE.Petrify:
			if (Object.op_Implicit((Object)(object)injuryPetrify))
			{
				injuryPetrify.settings.volume = Mathf.Lerp(0.25f, 0.5f, (float)character.data.petrifyAmount / 100f);
				injuryPetrify.settings.pitch = Mathf.Lerp(0.5f, 2f, (float)character.data.petrifyAmount / 100f);
				injuryPetrify.Play(((Component)character.GetBodypartRig(BodypartType.Hip)).transform.position);
			}
			break;
		}
	}

	public void PlayDebugParticle()
	{
		PlayParticle(debugStatusType);
	}

	public void PlayParticle(STATUSTYPE statusType)
	{
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		switch (statusType)
		{
		case STATUSTYPE.Cold:
			character.refs.customization.PulseStatus(colorCold);
			break;
		case STATUSTYPE.Poison:
			character.refs.customization.PulseStatus(colorPoison);
			break;
		case STATUSTYPE.Thorns:
			character.refs.customization.PulseStatus(colorThorns);
			break;
		case STATUSTYPE.Spores:
			character.refs.customization.PulseStatus(colorSpores);
			break;
		case STATUSTYPE.Crab:
			character.refs.customization.PulseStatus(colorCrab);
			break;
		case STATUSTYPE.Injury:
			character.refs.customization.PulseStatus(colorInjury);
			break;
		case STATUSTYPE.Arrow:
			character.refs.customization.PulseStatus(colorInjury);
			break;
		case STATUSTYPE.Curse:
			character.refs.customization.PulseStatus(colorCurse);
			break;
		case STATUSTYPE.Drowsy:
			character.refs.customization.PulseStatus(colorDrowsy);
			break;
		case STATUSTYPE.Hot:
			character.refs.customization.PulseStatus(colorHot);
			break;
		case STATUSTYPE.Petrify:
			character.refs.customization.PulseStatus(colorPetrify);
			break;
		case STATUSTYPE.Hunger:
		case STATUSTYPE.Weight:
		case STATUSTYPE.Web:
			break;
		}
	}

	public void ForcePushStatus(float delayInSeconds = 1f)
	{
		((MonoBehaviour)this).StartCoroutine(PushAfterDelay());
		IEnumerator PushAfterDelay()
		{
			yield return (object)new WaitForSeconds(delayInSeconds);
			_pushStatuses = true;
		}
	}

	public void PushStatuses(Player specificPlayer = null)
	{
		_pushStatuses = true;
	}

	private void ActuallyPushStatuses()
	{
		_pushStatuses = false;
		if (((MonoBehaviourPun)character).photonView.IsMine)
		{
			byte[] array = IBinarySerializable.ToManagedArray<StatusSyncData>(new StatusSyncData
			{
				statusList = new List<float>(currentStatuses)
			});
			((MonoBehaviourPun)character).photonView.RPC("SyncStatusesRPC", (RpcTarget)1, new object[1] { array });
			PushThorns();
			StatusesUpdated?.Invoke(character);
		}
	}

	private float[] DeserializeStatusArray(in byte[] data)
	{
		return IBinarySerializable.GetFromManagedArray<StatusSyncData>(data).statusList.ToArray();
	}

	[PunRPC]
	private void SyncStatusesRPC(byte[] data)
	{
		if (!((MonoBehaviourPun)character).photonView.IsMine)
		{
			float[] statuses = DeserializeStatusArray(in data);
			SetAll(statuses);
			StatusesUpdated?.Invoke(character);
		}
	}

	public void PushThorns(Player specificPlayer = null)
	{
		if (character.IsLocal)
		{
			byte[] array = IBinarySerializable.ToManagedArray<ThornSyncData>(thornData);
			if (specificPlayer == null)
			{
				((MonoBehaviourPun)character).photonView.RPC("SyncThornsRPC_Remote", (RpcTarget)1, new object[1] { array });
			}
			else
			{
				((MonoBehaviourPun)character).photonView.RPC("SyncThornsRPC_Remote", specificPlayer, new object[1] { array });
			}
		}
	}

	[PunRPC]
	private void SyncThornsRPC_Remote(byte[] data)
	{
		if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			return;
		}
		thornData.stuckThornIndices = IBinarySerializable.GetFromManagedArray<ThornSyncData>(data).stuckThornIndices;
		for (ushort num = 0; num < physicalThorns.Count; num++)
		{
			if (thornData.stuckThornIndices.Contains(num))
			{
				physicalThorns[num].EnableThorn();
			}
			else
			{
				physicalThorns[num].DisableThorn();
			}
		}
	}

	public void ApplyReconnectData(ReconnectData data)
	{
		SetAll(data.currentStatuses, ignoreSkeleton: true);
		foreach (ushort stuckThornIndex in data.thornState.stuckThornIndices)
		{
			AddThorn(-1, stuckThornIndex, updateWeight: false);
		}
		UpdateWeight();
		PushStatuses();
	}

	private void SetAll(float[] statuses, bool ignoreSkeleton = false)
	{
		if (statuses.Length != currentStatuses.Length)
		{
			string text = "Deserialized data length for " + ((Object)((Component)character).gameObject).name + " does not match current status length!!!\ndeserialized data:";
			for (int i = 0; i < statuses.Length; i++)
			{
				text = text + statuses[i] + ", ";
			}
			text += "\nlocal data:";
			for (int j = 0; j < currentStatuses.Length; j++)
			{
				text = text + currentStatuses[j] + ", ";
			}
			return;
		}
		for (int k = 0; k < statuses.Length; k++)
		{
			if (k != 13)
			{
				float num = statuses[k] - currentStatuses[k];
				if (num > 0f)
				{
					AddStatus((STATUSTYPE)k, num, fromRPC: true, k == 3, notify: true, ignoreInvincibility: false, ignoreSkeleton);
				}
				if (num < 0f)
				{
					SubtractStatus((STATUSTYPE)k, 0f - num, fromRPC: true);
				}
			}
		}
	}

	[PunRPC]
	public void RPC_ApplyStatusesFromFloatArray(float[] data, PhotonMessageInfo info)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if (info.Sender.IsMasterClient)
		{
			ApplyStatusesFromFloatArray(data);
		}
	}

	public void ApplyStatusesFromFloatArray(float[] data)
	{
		for (int i = 0; i < data.Length; i++)
		{
			STATUSTYPE sTATUSTYPE = (STATUSTYPE)i;
			if (sTATUSTYPE != STATUSTYPE.Weight && sTATUSTYPE != STATUSTYPE.Thorns && sTATUSTYPE != STATUSTYPE.Arrow)
			{
				float num = data[i];
				if (num > 0f)
				{
					AddStatus(sTATUSTYPE, num, fromRPC: true);
				}
				if (num < 0f)
				{
					SubtractStatus(sTATUSTYPE, 0f - num, fromRPC: true);
				}
			}
		}
	}

	public void ForcePushAfflictions(float delayInSeconds = 1f)
	{
		((MonoBehaviour)this).StartCoroutine(PushAfterDelay());
		IEnumerator PushAfterDelay()
		{
			yield return (object)new WaitForSeconds(delayInSeconds);
			PushAfflictions();
		}
	}

	public void PushAfflictions(Player specificPlayer = null, int newAfflictionType = -1)
	{
		if (character.IsLocal)
		{
			byte[] array = IBinarySerializable.ToManagedArray<AfflictionSyncData>(new AfflictionSyncData
			{
				afflictions = new List<Affliction>(afflictionList)
			});
			if (specificPlayer == null)
			{
				((MonoBehaviourPun)character).photonView.RPC("SyncAfflictionsRPC", (RpcTarget)1, new object[2] { array, newAfflictionType });
			}
			else
			{
				((MonoBehaviourPun)character).photonView.RPC("SyncAfflictionsRPC", specificPlayer, new object[2] { array, newAfflictionType });
			}
		}
	}

	[PunRPC]
	private void SyncAfflictionsRPC(byte[] data, int newAfflictionType)
	{
		if (character.IsLocal)
		{
			return;
		}
		Affliction[] array = IBinarySerializable.GetFromManagedArray<AfflictionSyncData>(data).afflictions.ToArray();
		for (int num = afflictionList.Count - 1; num >= 0; num--)
		{
			Affliction affliction = afflictionList[num];
			if (!HasAfflictionType(array, affliction.GetAfflictionType(), out var _))
			{
				RemoveAffliction(affliction, fromRPC: true);
			}
		}
		foreach (Affliction affliction3 in array)
		{
			Affliction.AfflictionType afflictionType = affliction3.GetAfflictionType();
			int num2 = (int)afflictionType;
			if (HasAfflictionType(afflictionList, afflictionType, out var affliction4))
			{
				if (num2 == newAfflictionType)
				{
					affliction4.Stack(affliction3);
					affliction4.OnStacked();
				}
			}
			else
			{
				AddAffliction(affliction3, fromRPC: true);
			}
		}
	}

	public bool HasAfflictionType(Affliction.AfflictionType type, out Affliction affliction)
	{
		foreach (Affliction affliction2 in afflictionList)
		{
			if (affliction2.GetAfflictionType() == type)
			{
				affliction = affliction2;
				return true;
			}
		}
		affliction = null;
		return false;
	}

	private bool HasAfflictionType(IEnumerable<Affliction> afflictionList, Affliction.AfflictionType type, out Affliction affliction)
	{
		foreach (Affliction affliction2 in afflictionList)
		{
			if (affliction2.GetAfflictionType() == type)
			{
				affliction = affliction2;
				return true;
			}
		}
		affliction = null;
		return false;
	}

	public float GetStatusCap(STATUSTYPE type)
	{
		if (statusCaps.ContainsKey(type))
		{
			return statusCaps[type];
		}
		return 2f;
	}

	[ConsoleCommand]
	public static void TestExactStatus()
	{
		float amount = 1f - Character.localCharacter.refs.afflictions.statusSum;
		Character.localCharacter.refs.afflictions.AddStatus(STATUSTYPE.Injury, amount);
	}

	[ConsoleCommand]
	public static void PetrifyFully()
	{
		Character.localCharacter.data.SetPetrify(100);
	}

	[ConsoleCommand]
	public static void PetrifyMore()
	{
		Character.localCharacter.data.SetPetrify((ushort)(Character.localCharacter.data.petrifyAmount + 20));
	}

	[ConsoleCommand]
	public static void PetrifyClear()
	{
		Character.localCharacter.data.SetPetrify(0);
	}

	public void DieToRitualDagger()
	{
		if (character.IsLocal)
		{
			if (character.WillDoCheckpoint(out var _))
			{
				character.SpawnStatue(killedByDagger: true);
				character.TryCheckpoint();
			}
			else
			{
				((MonoBehaviourPun)this).photonView.RPC("RPC_PetrifyInstantly", (RpcTarget)0, Array.Empty<object>());
			}
		}
	}

	public void UpdateExtraJumps()
	{
		if (HasAfflictionType(Affliction.AfflictionType.DoubleJumpAmulet, out var affliction))
		{
			totalExtraJumps = (affliction as Affliction_DoubleJumpAmulet).stacks;
		}
		else
		{
			totalExtraJumps = 0;
		}
	}

	[PunRPC]
	public void RPC_PetrifyInstantly(PhotonMessageInfo info)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		Debug.Log((object)(((Object)this).name + " is getting PETRIFIED"));
		if (character.IsLocal && !info.Sender.IsLocal)
		{
			Debug.LogError((object)("Sender " + info.Sender.NickName + "/" + info.Sender.UserId + " tried to kill me(" + ((Object)this).name + ") with an invalid Petrify call... Refusing!"));
		}
		else
		{
			killedByDagger = true;
			character.data.SetPetrify(100);
			character.DieInstantlyLocal();
		}
	}

	public void AddPetrify(int petrify)
	{
		character.data.SetPetrify(Character.localCharacter.data.petrifyAmount + petrify);
		if (petrify > 0)
		{
			StatusSFX(STATUSTYPE.Petrify, 1f);
			PlayParticle(STATUSTYPE.Petrify);
		}
	}

	[ConsoleCommand]
	public static void Starve()
	{
		Character.localCharacter.refs.afflictions.AddStatus(STATUSTYPE.Hunger, 1f);
	}

	[ContextMenu("Test Poison over Time")]
	public void AddPoisonOverTime()
	{
		AddAffliction(new Affliction_PoisonOverTime(10f, 0f, 0.05f));
	}

	[ConsoleCommand]
	public static void Hungry()
	{
		Character.localCharacter.refs.afflictions.AddStatus(STATUSTYPE.Hunger, 0.75f);
	}

	private bool StatusIsCurable(STATUSTYPE statusType, bool isCurseCurable = false, bool isPetrifyCurable = false)
	{
		switch (statusType)
		{
		case STATUSTYPE.Crab:
		case STATUSTYPE.Weight:
		case STATUSTYPE.Thorns:
		case STATUSTYPE.Arrow:
			return false;
		case STATUSTYPE.Curse:
			return isCurseCurable;
		case STATUSTYPE.Petrify:
			return isPetrifyCurable;
		default:
			return true;
		}
	}

	public void ClearAllStatus(bool excludeCurse = true, bool excludePetrify = true)
	{
		int num = Enum.GetNames(typeof(STATUSTYPE)).Length;
		for (int i = 0; i < num; i++)
		{
			STATUSTYPE statusType = (STATUSTYPE)i;
			if (StatusIsCurable(statusType, !excludeCurse, !excludePetrify))
			{
				character.refs.afflictions.SetStatus(statusType, 0f, pushStatus: false);
			}
		}
		PushStatuses();
	}

	[ConsoleCommand]
	public static void ClearHunger()
	{
		Character.localCharacter.refs.afflictions.SetStatus(STATUSTYPE.Hunger, 0f);
	}

	[ConsoleCommand]
	public static void ClearDrowsy()
	{
		Character.localCharacter.refs.afflictions.SetStatus(STATUSTYPE.Drowsy, 0f);
	}

	[ConsoleCommand]
	public static void ClearInjury()
	{
		Character.localCharacter.refs.afflictions.SetStatus(STATUSTYPE.Injury, 0f);
	}

	[ConsoleCommand]
	public static void ClearCurse()
	{
		Character.localCharacter.refs.afflictions.SetStatus(STATUSTYPE.Curse, 0f);
	}

	[ConsoleCommand]
	public static void ClearCold()
	{
		Character.localCharacter.refs.afflictions.SetStatus(STATUSTYPE.Cold, 0f);
	}

	[ConsoleCommand]
	public static void ClearPoison()
	{
		Character.localCharacter.refs.afflictions.SetStatus(STATUSTYPE.Poison, 0f);
	}

	[ConsoleCommand]
	public static void ClearHot()
	{
		Character.localCharacter.refs.afflictions.SetStatus(STATUSTYPE.Hot, 0f);
	}

	[ConsoleCommand]
	public static void ClearAll()
	{
		Character.localCharacter.data.SetPetrify(0);
		Character.localCharacter.refs.afflictions.RemoveAllThorns();
		Character.localCharacter.refs.afflictions.ClearAllStatus(excludeCurse: false, excludePetrify: false);
	}

	public void ClearAllAfflictions()
	{
		for (int num = afflictionList.Count - 1; num >= 0; num--)
		{
			RemoveAffliction(afflictionList[num], fromRPC: false, pushAfflictions: false);
		}
		PushAfflictions();
	}

	public void ClearPoisonAfflictions()
	{
		List<Affliction> list = new List<Affliction>();
		foreach (Affliction affliction in afflictionList)
		{
			if (affliction is Affliction_PoisonOverTime)
			{
				list.Add(affliction);
			}
			if (affliction is Affliction_ZombieBite)
			{
				list.Add(affliction);
			}
		}
		foreach (Affliction item in list)
		{
			RemoveAffliction(item, fromRPC: false, pushAfflictions: false);
		}
		PushAfflictions();
	}

	[ContextMenu("Test Full Drowsy")]
	[ConsoleCommand]
	public static void AddDrowsy()
	{
		PlayerHandler.GetPlayerCharacter(PhotonNetwork.LocalPlayer).refs.afflictions.AddStatus(STATUSTYPE.Drowsy, 0.2f);
	}

	[ContextMenu("Test Curse")]
	[ConsoleCommand]
	public static void AddCurse()
	{
		PlayerHandler.GetPlayerCharacter(PhotonNetwork.LocalPlayer).refs.afflictions.AddStatus(STATUSTYPE.Curse, 0.2f);
	}

	[ContextMenu("Test Death")]
	[ConsoleCommand]
	public static void Die()
	{
		PlayerHandler.GetPlayerCharacter(PhotonNetwork.LocalPlayer).refs.afflictions.AddStatus(STATUSTYPE.Injury, 1f);
	}

	[ContextMenu("Add Poison")]
	[ConsoleCommand]
	public static void AddPoison()
	{
		PlayerHandler.GetPlayerCharacter(PhotonNetwork.LocalPlayer).refs.afflictions.AddStatus(STATUSTYPE.Poison, 0.2f);
	}

	[ContextMenu("Test Cold")]
	[ConsoleCommand]
	public static void AddCold()
	{
		PlayerHandler.GetPlayerCharacter(PhotonNetwork.LocalPlayer).refs.afflictions.AddStatus(STATUSTYPE.Cold, 0.2f);
	}

	[ContextMenu("Test Hot")]
	[ConsoleCommand]
	public static void AddHot()
	{
		PlayerHandler.GetPlayerCharacter(PhotonNetwork.LocalPlayer).refs.afflictions.AddStatus(STATUSTYPE.Hot, 0.2f);
	}

	[ContextMenu("Test Injury")]
	[ConsoleCommand]
	public static void AddInjury()
	{
		PlayerHandler.GetPlayerCharacter(PhotonNetwork.LocalPlayer).refs.afflictions.AddStatus(STATUSTYPE.Injury, 0.2f);
	}

	[ContextMenu("Test Spores")]
	[ConsoleCommand]
	public static void AddSpores()
	{
		PlayerHandler.GetPlayerCharacter(PhotonNetwork.LocalPlayer).refs.afflictions.AddStatus(STATUSTYPE.Spores, 0.2f);
	}

	[ConsoleCommand]
	public static void AddPetrify()
	{
		PlayerHandler.GetPlayerCharacter(PhotonNetwork.LocalPlayer).refs.afflictions.AddStatus(STATUSTYPE.Petrify, 0.2f);
	}

	[ContextMenu("Test Hunger")]
	[ConsoleCommand]
	public static void AddHunger()
	{
		PlayerHandler.GetPlayerCharacter(PhotonNetwork.LocalPlayer).refs.afflictions.AddStatus(STATUSTYPE.Hunger, 0.2f);
	}

	[ConsoleCommand]
	public static void AddTinyHunger()
	{
		PlayerHandler.GetPlayerCharacter(PhotonNetwork.LocalPlayer).refs.afflictions.AddStatus(STATUSTYPE.Hunger, 0.025f);
	}

	[ContextMenu("Test Crab")]
	public static void TestCrab()
	{
		PlayerHandler.GetPlayerCharacter(PhotonNetwork.LocalPlayer).refs.afflictions.AddStatus(STATUSTYPE.Crab, 0.2f);
	}

	[ConsoleCommand]
	public static void GetThorned()
	{
		Character.localCharacter.refs.afflictions.AddThorn(0, 999, true);
	}

	[ConsoleCommand]
	public static void GetArrowed()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Character.localCharacter.refs.afflictions.AddArrow(Character.localCharacter.Center, Vector3.up);
	}

	[ConsoleCommand]
	public static void GetUnThorned()
	{
		foreach (ThornOnMe physicalThorn in Character.localCharacter.refs.afflictions.physicalThorns)
		{
			if (((Component)physicalThorn).gameObject.activeInHierarchy)
			{
				Character.localCharacter.refs.afflictions.RemoveThorn(physicalThorn, removedByPlayer: false);
				break;
			}
		}
	}

	public void AddArrow(Vector3 position, Vector3 normal)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		if (!((MonoBehaviourPun)this).photonView.IsMine)
		{
			return;
		}
		float num = float.MaxValue;
		ThornOnMe thornOnMe = null;
		int num2 = 25;
		while ((Object)(object)thornOnMe == (Object)null && num2 <= 180)
		{
			foreach (ushort availableThornIndex in availableThornIndices)
			{
				if (physicalThorns[availableThornIndex].isArrow && !(Vector3.Angle(normal, ((Component)physicalThorns[availableThornIndex]).transform.up) > (float)num2))
				{
					float num3 = Vector3.Distance(((Component)physicalThorns[availableThornIndex]).transform.position, position);
					if (num3 < num)
					{
						num = num3;
						thornOnMe = physicalThorns[availableThornIndex];
					}
				}
			}
			if ((Object)(object)thornOnMe == (Object)null)
			{
				num2 += 20;
			}
		}
		if ((Object)(object)thornOnMe != (Object)null)
		{
			AddThorn(1, (ushort)physicalThorns.IndexOf(thornOnMe));
		}
	}

	public void AddThorn(Vector3 position, int type)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (!((MonoBehaviourPun)this).photonView.IsMine || RunSettings.GetValue(RunSettings.SETTINGTYPE.Hazard_Thorns) == 0)
		{
			return;
		}
		float num = float.MaxValue;
		ThornOnMe thornOnMe = null;
		foreach (ushort availableThornIndex in availableThornIndices)
		{
			if (physicalThorns[availableThornIndex].type == type)
			{
				float num2 = Vector3.Distance(((Component)physicalThorns[availableThornIndex]).transform.position, position);
				if (num2 < num)
				{
					num = num2;
					thornOnMe = physicalThorns[availableThornIndex];
				}
			}
		}
		if ((Object)(object)thornOnMe != (Object)null)
		{
			AddThorn(type, (ushort)physicalThorns.IndexOf(thornOnMe));
		}
	}

	public void AddThorns(int type, int count)
	{
		for (int i = 0; i < count; i++)
		{
			AddThorn(type, 999, true);
		}
	}

	public void AddThorn(int type = -1, ushort thornIndex = 999, bool updateWeight = true)
	{
		if (!((MonoBehaviourPun)this).photonView.IsMine || availableThornIndices.Count == 0 || character.data.isInvincible || (character.data.isSkeleton && type == 0))
		{
			return;
		}
		if (thornIndex == 999 || !availableThornIndices.Contains(thornIndex))
		{
			IEnumerable<ushort> enumerable;
			if (type != -1)
			{
				enumerable = availableThornIndices.Where((ushort i) => physicalThorns[i].type == type);
			}
			else
			{
				IEnumerable<ushort> enumerable2 = availableThornIndices;
				enumerable = enumerable2;
			}
			thornIndex = enumerable.RandomSelection((ushort u) => 1);
		}
		((MonoBehaviourPun)this).photonView.RPC("RPC_EnableThorn", (RpcTarget)0, new object[1] { (int)thornIndex });
		availableThornIndices.Remove(thornIndex);
		thornData.stuckThornIndices.Add(thornIndex);
		if (updateWeight)
		{
			UpdateWeight();
		}
	}

	[PunRPC]
	public void RPC_EnableThorn(int thornIndex)
	{
		physicalThorns[thornIndex].EnableThorn();
	}

	[PunRPC]
	public void RPC_DisableThorn(int thornIndex)
	{
		physicalThorns[thornIndex].DisableThorn();
	}

	public void RemoveAllThorns()
	{
		foreach (ThornOnMe physicalThorn in physicalThorns)
		{
			RemoveThorn(physicalThorn, removedByPlayer: false);
		}
	}

	[PunRPC]
	public void RemoveThornRPC(int index, bool removedByPlayer)
	{
		if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			ThornOnMe thornOnMe = physicalThorns[index];
			if (thornOnMe.stuckIn)
			{
				((MonoBehaviourPun)this).photonView.RPC("RPC_DisableThorn", (RpcTarget)0, new object[1] { index });
				availableThornIndices.Add((ushort)index);
				thornData.stuckThornIndices.Remove((ushort)index);
				thornOnMe.OnPulledOut(removedByPlayer);
				UpdateWeight();
			}
		}
		else
		{
			((MonoBehaviourPun)this).photonView.RPC("RemoveThornRPC", ((MonoBehaviourPun)this).photonView.Owner, new object[2] { index, removedByPlayer });
		}
	}

	public void RemoveRandomThornLinq(int type = 0)
	{
		ThornOnMe thornToRemove = physicalThorns.Where((ThornOnMe t) => t.type == type && t.stuckIn).RandomSelection((ThornOnMe t1) => 1);
		RemoveThorn(thornToRemove, removedByPlayer: false);
	}

	public void RemoveThorn(ThornOnMe thornToRemove, bool removedByPlayer)
	{
		for (ushort num = 0; num < physicalThorns.Count; num++)
		{
			if ((Object)(object)physicalThorns[num] == (Object)(object)thornToRemove)
			{
				RemoveThornRPC(num, removedByPlayer);
				break;
			}
		}
	}

	public void GetTotalThornStatusIncrements(out int totalThorn, out int totalArrow)
	{
		totalThorn = 0;
		totalArrow = 0;
		foreach (ThornOnMe physicalThorn in physicalThorns)
		{
			if (physicalThorn.stuckIn)
			{
				if (physicalThorn.isThorn)
				{
					totalThorn += physicalThorn.GetThornDamage();
				}
				else if (physicalThorn.isArrow)
				{
					totalArrow += physicalThorn.GetThornDamage();
				}
			}
		}
	}

	public void StartWhirlwind()
	{
		((MonoBehaviourPun)this).photonView.RPC("SetWhirlwindStageRPC", (RpcTarget)0, new object[1] { WhirlwindStage.Start });
	}

	[PunRPC]
	private void SetWhirlwindStageRPC(WhirlwindStage stage)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected Obj, but got Unknown
		switch (stage)
		{
		case WhirlwindStage.Start:
			((Component)whirlwind.transform.GetChild(0)).gameObject.SetActive(true);
			whirlwind.gameObject.SetActive(true);
			whirlwind.transform.localScale = Vector3.zero;
			TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOScale(whirlwind.transform, 1f, 1f), (Ease)27);
			whirlwindSFX.Play();
			break;
		case WhirlwindStage.WarnBeforeStop:
			WarnStopWhirlwindRoutine();
			break;
		case WhirlwindStage.Stop:
			whirlwind.transform.localScale = Vector3.one;
			TweenSettingsExtensions.OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>(TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOScale(whirlwind.transform, new Vector3(3f, 0f, 3f), 0.33f), (Ease)26), (TweenCallback)(() =>
			{
				whirlwind.gameObject.SetActive(false);
			}));
			break;
		}
	}

	public void WarnStopWhirlwind()
	{
		((MonoBehaviourPun)this).photonView.RPC("SetWhirlwindStageRPC", (RpcTarget)0, new object[1] { WhirlwindStage.WarnBeforeStop });
	}

	private void WarnStopWhirlwindRoutine()
	{
		GameObject childObject = ((Component)whirlwind.transform.GetChild(0)).gameObject;
		((MonoBehaviour)this).StartCoroutine(WarnStopWhirlwindRoutine());
		IEnumerator WarnStopWhirlwindRoutine()
		{
			while (whirlwind.gameObject.activeSelf)
			{
				childObject.SetActive(false);
				whirlwindSFX.volume = 0.2f;
				whirlwindSFX.pitch = 0.9f;
				yield return (object)new WaitForSeconds(0.075f);
				childObject.SetActive(true);
				whirlwindSFX.volume = 0.3f;
				whirlwindSFX.pitch = 1f;
				yield return (object)new WaitForSeconds(0.175f);
			}
			childObject.SetActive(true);
		}
	}

	public void StopWhirlwind()
	{
		((MonoBehaviourPun)this).photonView.RPC("SetWhirlwindStageRPC", (RpcTarget)0, new object[1] { WhirlwindStage.Stop });
	}
}
