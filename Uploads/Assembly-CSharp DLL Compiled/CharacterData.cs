using System;
using System.Collections;
using System.Collections.Generic;
using Peak.Afflictions;
using Photon.Pun;
using Photon.Realtime;
using Portningsbolaget.Platforms;
using UnityEngine;
using UnityEngine.Serialization;
using Zorro.Settings;

public class CharacterData : MonoBehaviourPunCallbacks
{
	public const float deathSpectateLingerTime = 5f;

	[Range(0f, 1f)]
	public float passOutValue;

	public bool passedOut;

	public bool fullyPassedOut;

	public float lastPassedOut;

	public float deathTimer;

	public Segment lastRevivedSegment;

	public float timeInAntigrav;

	private bool _isSkeleton;

	public bool hasParachute;

	[NonSerialized]
	public ItemSlot currentParachuteSlot;

	[NonSerialized]
	public Item currentParachuteItem;

	private int AN_INWATER = Animator.StringToHash("InWater");

	private bool _dead;

	private bool _zombified;

	[SerializeField]
	private bool _cannibalismPermitted = true;

	[SerializeField]
	internal bool isInvincible;

	internal int lowGravAmount;

	[SerializeField]
	internal bool isInvincibleMilk;

	[NonSerialized]
	public bool isGrounded;

	[NonSerialized]
	public float sinceGrounded;

	public Vector3 groundPos;

	public Vector3 groundNormal;

	public float targetHeadHeight;

	public float targetHipHeight;

	public Vector3 worldMovementInput;

	public Vector3 worldMovementInput_Grounded;

	public Vector3 worldMovementInput_Lerp;

	public Vector2 lookValues;

	public Vector3 lookDirection;

	public Vector3 lookDirection_Flat;

	public Vector3 lookDirection_Right;

	public Vector3 lookDirection_Up;

	public bool isSprinting;

	public float lastBouncedTime;

	public float lastFroggedTime;

	public List<CheckpointFlag> checkpointFlags = new List<CheckpointFlag>();

	private Item _currentitem;

	[HideInInspector]
	public StickyItemComponent currentStickyItem;

	public Vector3 avarageVelocity;

	public Vector3 avarageLastFrameVelocity;

	public float sinceJump;

	public float sinceClimb;

	public float currentHeadHeight;

	public bool isJumping;

	public float groundedFor;

	public float lastGroundedHeight;

	public bool chargingJump;

	public bool isClimbing;

	public bool isRopeClimbing;

	public bool isVineClimbing;

	public Vector3 climbPos;

	public Vector3 climbNormal;

	public float spectateZoom;

	public bool isBlind;

	public bool wearingSunscreen;

	private float _stam;

	[FormerlySerializedAs("lastFrameStamina")]
	public float lastFrameTotalStamina;

	public float staminaDelta;

	public Rope heldRope;

	public JungleVine heldVine;

	private float _vinePercent;

	public float ropePercent;

	public Vector3 ropeClimbNormal;

	public Vector3 ropeClimbWorldNormal;

	public Vector3 ropeClimbWorldUp;

	public float sinceUseStamina;

	public bool isCrouching;

	public bool isReaching;

	public bool isKicking;

	public FixedJoint grabJoint;

	public float sincePressClimb = 10f;

	public float sincePressReach = 10f;

	public float lastConsumedItem;

	public bool debugToggleReach;

	[NonSerialized]
	public bool reachToggleOn;

	public float sinceHeldItem;

	public float lastAddedStatusAmount;

	public bool isInFog;

	public bool[] badgeStatus;

	public string userID;

	public string productUserID;

	private PhotonView m_photonView;

	public PlatformFamily platformFamily;

	private static Dictionary<Player, CharacterData> m_instances;

	public bool isMuted;

	public bool isBlocked;

	public bool canCommunicateWith;

	public const string PARACHUTE_TAG = "Parachute";

	public float overrideIKForSeconds;

	public float extraStamina;

	public float outOfStaminaFor;

	public float outOfStaminaClimbingFor;

	public float staminaMod;

	public float sinceClimbJump;

	public int climbingSpikeCount;

	public float grabFriendDistance;

	public float sinceFallSlide;

	public ClimbHandle currentClimbHandle;

	public float sinceClimbHandle;

	public float sinceGrabFriend;

	public bool usingEmoteWheel;

	public bool usingBackpackWheel;

	public float fallSeconds;

	[HideInInspector]
	public bool launchedByCannon;

	public float sinceAddedCold = 10f;

	public float sinceStartClimb;

	public Character carriedPlayer;

	public Character carrier;

	public Condor carrierCondor;

	public int jumpsRemaining = 1;

	public int extraJumps;

	public ClimbModifierSurface climbMod;

	public float slippy;

	public RaycastHit climbHit;

	internal Character grabbedPlayer;

	internal Character grabbingPlayer;

	public Transform spawnPoint;

	private Character character;

	public bool isKinecmatic;

	public bool isCarried;

	public float sinceLetGoOfFriend;

	public float sinceStandOnPlayer;

	public float sincePalJump = 10f;

	public Character lastStoodOnPlayer;

	public float myersDistance;

	public float sinceItemAttach = 10f;

	public float sinceCanClimb = 10f;

	public bool hasClimbedSinceGrounded;

	public float passedOutOnTheBeach;

	public float sinceDied;

	public float sinceDead;

	public Vector3 groundedForward;

	public Vector3 groundedRight;

	public float ragdollControlClamp;

	public bool staticClimbCost;

	public float sinceUnstuck = 10f;

	public bool isScoutmaster;

	public float inWater;

	public float currentRagdollControll { get; set; }

	public bool isInWater => character.refs.animator.GetFloat(AN_INWATER) < 0.9f;

	public bool isSkeleton
	{
		get
		{
			return _isSkeleton;
		}
		private set
		{
			_isSkeleton = value;
			if (!character.isBot)
			{
				character.refs.customization.refs.SetSkeleton(_isSkeleton, character.IsLocal);
			}
		}
	}

	public bool canBeSpectated
	{
		get
		{
			if (!dead)
			{
				return true;
			}
			return sinceDied < 5f;
		}
	}

	public bool dead
	{
		get
		{
			return _dead;
		}
		set
		{
			if (!value)
			{
				zombified = false;
			}
			_dead = value;
			CharacterStateUpdated?.Invoke();
		}
	}

	public float lastZombified { get; private set; }

	public bool zombified
	{
		get
		{
			return _zombified;
		}
		set
		{
			if (!_zombified & value)
			{
				lastZombified = Time.time;
			}
			_zombified = value;
		}
	}

	public int petrifyAmount { get; private set; }

	public bool shouldPetrify => petrifyAmount >= 100;

	public bool cannibalismPermitted
	{
		get
		{
			if (_cannibalismPermitted)
			{
				return !isSkeleton;
			}
			return false;
		}
		private set
		{
			if (_cannibalismPermitted != value)
			{
				_cannibalismPermitted = value;
			}
		}
	}

	public bool fullyConscious
	{
		get
		{
			if (!passedOut && !fullyPassedOut)
			{
				return !dead;
			}
			return false;
		}
	}

	public bool isClimbingAnything
	{
		get
		{
			if (!isClimbing && !isRopeClimbing)
			{
				return isVineClimbing;
			}
			return true;
		}
	}

	public Item currentItem
	{
		get
		{
			return _currentitem;
		}
		set
		{
			if ((Object)(object)_currentitem != (Object)(object)value)
			{
				_currentitem = value;
				StickyItemComponent stickyItemComponent = default;
				if ((Object)(object)value != (Object)null && ((Component)value).TryGetComponent<StickyItemComponent>(ref stickyItemComponent))
				{
					currentStickyItem = stickyItemComponent;
				}
				else
				{
					currentStickyItem = null;
				}
			}
		}
	}

	public float currentStamina
	{
		get
		{
			return _stam;
		}
		set
		{
			if (!character.infiniteStam || !(value < _stam))
			{
				_stam = value;
			}
		}
	}

	public float vinePercent
	{
		get
		{
			return _vinePercent;
		}
		set
		{
			_vinePercent = Mathf.Clamp01(value);
		}
	}

	public float TotalStamina => currentStamina + extraStamina;

	public bool usingWheel
	{
		get
		{
			if (!usingEmoteWheel)
			{
				return usingBackpackWheel;
			}
			return true;
		}
	}

	public bool IsCarryingCharacter => carriedPlayer != null;

	public event Action CharacterStateUpdated;

	public float GetTargetRagdollControll()
	{
		if (Object.op_Implicit((Object)(object)carrier))
		{
			return 1f;
		}
		if (fallSeconds > 0f)
		{
			return 0f;
		}
		if (passedOut)
		{
			return 0f;
		}
		if (fullyPassedOut)
		{
			return 0f;
		}
		if (dead)
		{
			return 0f;
		}
		float num = 1f;
		if (!shouldPetrify || !(passOutValue < 1f))
		{
			float num2 = 1f - passOutValue;
			num = Mathf.Min(num, num2);
		}
		return Mathf.Clamp(num, 0f, ragdollControlClamp);
	}

	public void SetPetrify(int amount)
	{
		if (petrifyAmount != amount)
		{
			if (((MonoBehaviourPun)this).photonView.IsMine)
			{
				((MonoBehaviourPun)this).photonView.RPC("RPC_SyncPetrify", (RpcTarget)1, new object[1] { amount });
			}
			if (amount > 100)
			{
				amount = 100;
			}
			else if (amount < 0)
			{
				amount = 0;
			}
			if (amount > petrifyAmount && character.IsLocal)
			{
				GUIManager.instance.PlayPertrifyFX((float)amount / 100f);
			}
			petrifyAmount = amount;
			character.SetExtraStamina(extraStamina);
		}
	}

	public void RecalculateInvincibility()
	{
		isInvincible = false;
		isInvincibleMilk = false;
		Affliction affliction2;
		if (character.refs.afflictions.HasAfflictionType(Affliction.AfflictionType.BingBongShield, out var _))
		{
			isInvincible = true;
		}
		else if (character.refs.afflictions.HasAfflictionType(Affliction.AfflictionType.Invincibility, out affliction2))
		{
			isInvincible = true;
			isInvincibleMilk = (affliction2 as Affliction_Invincibility).isFromMilk;
		}
	}

	public void RecalculateLowGrav()
	{
		lowGravAmount = 0;
		if (character.refs.afflictions.HasAfflictionType(Affliction.AfflictionType.LowGravity, out var affliction) && affliction is Affliction_LowGravity affliction_LowGravity)
		{
			lowGravAmount = affliction_LowGravity.lowGravAmount;
		}
	}

	private void Awake()
	{
		character = ((Component)this).GetComponent<Character>();
		SetBadgeStatus();
		m_photonView = ((Component)this).GetComponentInParent<PhotonView>();
		if (m_instances == null)
		{
			m_instances = new Dictionary<Player, CharacterData>();
		}
		if (!character.isBot)
		{
			m_instances.TryAdd(m_photonView.Owner, this);
		}
	}

	private void OnDestroy()
	{
		m_instances.Remove(m_photonView.Owner);
	}

	private void Start()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			CannibalismSetting setting = GameHandler.Instance.SettingsHandler.GetSetting<CannibalismSetting>();
			cannibalismPermitted = (int)((EnumSetting<OffOnMode>)(object)setting).Value == 1;
			if (PhotonNetwork.InRoom)
			{
				((MonoBehaviourPun)this).photonView.RPC("RPCA_SyncCanBeCannibalized", (RpcTarget)1, new object[1] { cannibalismPermitted });
			}
		}
	}

	public override void OnPlayerEnteredRoom(Player newPlayer)
	{
		((MonoBehaviourPunCallbacks)this).OnPlayerEnteredRoom(newPlayer);
		if (PhotonNetwork.IsMasterClient)
		{
			PhotonView val = (((Object)(object)heldVine == (Object)null) ? null : heldVine.photonView);
			PhotonView val2 = (((Object)(object)heldRope == (Object)null) ? null : ((MonoBehaviourPun)heldRope).photonView);
			PhotonView val3 = (((Object)(object)currentItem == (Object)null) ? null : ((MonoBehaviourPun)currentItem).photonView);
			((MonoBehaviourPun)character).photonView.RPC("RPC_SyncOnJoin", newPlayer, new object[19]
			{
				passedOut, fullyPassedOut, dead, isSprinting, val3, isJumping, isClimbing, isRopeClimbing, isVineClimbing, vinePercent,
				ropePercent, isCrouching, isReaching, val, val2, badgeStatus, cannibalismPermitted, isSkeleton, petrifyAmount
			});
		}
	}

	public void PushAll()
	{
		if (((MonoBehaviourPun)character).photonView.IsMine)
		{
			PhotonView val = (((Object)(object)heldVine == (Object)null) ? null : heldVine.photonView);
			PhotonView val2 = (((Object)(object)heldRope == (Object)null) ? null : ((MonoBehaviourPun)heldRope).photonView);
			PhotonView val3 = (((Object)(object)currentItem == (Object)null) ? null : ((MonoBehaviourPun)currentItem).photonView);
			((MonoBehaviourPun)character).photonView.RPC("RPC_SyncOnJoin", (RpcTarget)1, new object[19]
			{
				passedOut, fullyPassedOut, dead, isSprinting, val3, isJumping, isClimbing, isRopeClimbing, isVineClimbing, vinePercent,
				ropePercent, isCrouching, isReaching, val, val2, badgeStatus, cannibalismPermitted, isSkeleton, petrifyAmount
			});
		}
	}

	[PunRPC]
	public void RPC_SyncOnJoin(bool passedOut, bool fullyPassedOut, bool dead, bool isSprinting, PhotonView currentItem, bool isJumping, bool isClimbing, bool isRopeClimbing, bool isVineClimbing, float vinePercent, float ropePercent, bool isCrouching, bool isReaching, PhotonView heldVine, PhotonView heldRope, bool[] badgeStatus, bool cannibalismPermitted, bool isSkeleton, int petrifyAmount)
	{
		this.passedOut = passedOut;
		this.fullyPassedOut = fullyPassedOut;
		this.dead = dead;
		this.isSprinting = isSprinting;
		this.currentItem = ((currentItem != null) ? ((Component)currentItem).GetComponent<Item>() : null);
		this.isJumping = isJumping;
		this.isClimbing = isClimbing;
		this.isRopeClimbing = isRopeClimbing;
		this.isVineClimbing = isVineClimbing;
		this.vinePercent = vinePercent;
		this.ropePercent = ropePercent;
		this.isCrouching = isCrouching;
		this.isReaching = isReaching;
		this.heldVine = ((heldVine != null) ? ((Component)heldVine).GetComponent<JungleVine>() : null);
		this.heldRope = ((heldRope != null) ? ((Component)heldRope).GetComponent<Rope>() : null);
		this.badgeStatus = badgeStatus;
		this.cannibalismPermitted = cannibalismPermitted;
		character.InitializeRefs();
		this.isSkeleton = isSkeleton;
		SetPetrify((ushort)petrifyAmount);
		if (!((Object)(object)character.refs.badgeUnlocker == (Object)null))
		{
			character.refs.badgeUnlocker.BadgeUnlockVisual();
		}
	}

	internal void SetBadgeStatus()
	{
		if (character.IsLocal)
		{
			((MonoBehaviour)this).StartCoroutine(SetBadgeStatusRoutine());
		}
		IEnumerator SetBadgeStatusRoutine()
		{
			while (!AchievementManager.GotStats)
			{
				yield return null;
			}
			badgeStatus = new bool[GUIManager.instance.mainBadgeManager.badgeData.Length];
			for (int i = 0; i < badgeStatus.Length; i++)
			{
				if ((Object)(object)GUIManager.instance.mainBadgeManager.badgeData[i] != (Object)null)
				{
					badgeStatus[i] = !GUIManager.instance.mainBadgeManager.badgeData[i].IsLocked;
				}
				else
				{
					badgeStatus[i] = false;
				}
			}
			((MonoBehaviourPun)this).photonView.RPC("SyncBadgeStatus", (RpcTarget)0, new object[1] { badgeStatus });
		}
	}

	[PunRPC]
	public void RPC_SyncPetrify(int amount)
	{
		SetPetrify((ushort)amount);
	}

	[PunRPC]
	public void RPCA_SyncCanBeCannibalized(bool canBeCannibalized)
	{
		cannibalismPermitted = canBeCannibalized;
	}

	[PunRPC]
	private void SyncBadgeStatus(bool[] statusArray)
	{
		badgeStatus = statusArray;
		character.refs.badgeUnlocker.BadgeUnlockVisual();
	}

	public void SetSkeleton(bool active)
	{
		((MonoBehaviourPun)this).photonView.RPC("RPC_SyncSkeleton", (RpcTarget)0, new object[1] { active });
	}

	[PunRPC]
	public void RPC_SyncSkeleton(bool active)
	{
		isSkeleton = active;
		if (isSkeleton)
		{
			character.refs.customization.BecomeHuman();
		}
	}

	internal bool GetBadgeStatus(int index)
	{
		if (index >= 0 && index < badgeStatus.Length)
		{
			return badgeStatus[index];
		}
		return false;
	}

	public void DestroyCheckpointFlags()
	{
		for (int num = checkpointFlags.Count - 1; num >= 0; num--)
		{
			CheckpointFlag checkpointFlag = checkpointFlags[num];
			if ((Object)(object)checkpointFlag != (Object)null)
			{
				checkpointFlag.DestroySelf();
			}
		}
		checkpointFlags.Clear();
	}

	public void UpdateHasParachute()
	{
		if (character.isScoutmaster)
		{
			return;
		}
		hasParachute = false;
		currentParachuteSlot = null;
		currentParachuteItem = null;
		if ((Object)(object)character.data.currentItem != (Object)null && ((Component)character.data.currentItem).gameObject.CompareTag("Parachute"))
		{
			currentParachuteItem = character.data.currentItem;
			hasParachute = true;
			return;
		}
		ItemSlot[] itemSlots = character.player.itemSlots;
		foreach (ItemSlot itemSlot in itemSlots)
		{
			if (!itemSlot.IsEmpty() && ((Component)itemSlot.prefab).CompareTag("Parachute"))
			{
				currentParachuteSlot = itemSlot;
				hasParachute = true;
				return;
			}
		}
		if (Object.op_Implicit((Object)(object)character.refs.backpackHandler.activeBackpackVisuals) && character.refs.backpackHandler.activeBackpackVisuals.ContainsParachute(out var spawnedParachute))
		{
			currentParachuteItem = spawnedParachute;
			hasParachute = true;
		}
	}

	public static bool TryGetPlayerData(Player player, out CharacterData characterData)
	{
		if (m_instances == null)
		{
			characterData = null;
			return false;
		}
		return m_instances.TryGetValue(player, out characterData);
	}
}
