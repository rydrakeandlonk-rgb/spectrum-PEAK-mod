using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Peak;
using Photon.Pun;
using Photon.Realtime;
using Photon.Voice.Unity;
using Portningsbolaget.Photon;
using Portningsbolaget.Platforms;
using Unity.Multiplayer.PlayMode;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using Zorro.Core;
using Zorro.Core.CLI;
using Zorro.Settings;

[DefaultExecutionOrder(-100)]
public class Character : MonoBehaviourPun
{
	[Serializable]
	public class CharacterRefs
	{
		public Transform carryPosRef;

		public CharacterRopeHandling ropeHandling;

		public CharacterClimbing climbing;

		public CharacterMovement movement;

		public CharacterRagdoll ragdoll;

		public CharacterBalloons balloons;

		public CharacterInteractible interactible;

		public CharacterVoiceHandler voice;

		public RigCreator rigCreator;

		public Bodypart head;

		public Bodypart hip;

		public CharacterAnimations animations;

		public Animator animator;

		public RigBuilder ikRigBuilder;

		public Rig ikRig;

		public TwoBoneIKConstraint ikLeft;

		public TwoBoneIKConstraint ikRight;

		public CharacterItems items;

		public AnimatedMouth animatedMouth;

		public AnimatedVariables animatedVariables;

		public CharacterAfflictions afflictions;

		public BadgeUnlocker badgeUnlocker;

		public PhotonView view;

		public CharacterVoiceTransformProvider voicePositionProvider;

		public CharacterHeatEmission heatEmission;

		public CharacterVineClimbing vineClimbing;

		public SkinnedMeshRenderer mainRenderer;

		public CharacterCarrying carriying;

		public CharacterCustomization customization;

		public CharacterStats stats;

		public CharacterGrabbing grabbing;

		public HideTheBody hideTheBody;

		public ParticleSystem poof;

		public CharacterBackpackHandler backpackHandler;

		public Transform IKHandTargetLeft;

		public Transform IKHandTargetRight;

		public Transform helperObjects;

		public Transform animationHeadTransform;

		public Transform animationHipTransform;

		public Transform animationItemTransform;

		public Transform animationLookTransform;

		public Transform animationPositionTransform;

		public Transform backpackTransform;

		public Parachute parachute;

		public TurtleShell turtleShell;

		public InfiniteStamSphere infiniteStamSphere;
	}

	public bool isBot;

	public bool isZombie;

	public bool isScoutmaster;

	public static Character localCharacter;

	public CharacterInput input;

	public CharacterData data;

	public CharacterRefs refs;

	private PhotonView view;

	public static List<Character> AllCharacters = new List<Character>();

	public static List<Character> AllBotCharacters = new List<Character>();

	private Vector3 smoothedCamPos;

	private bool _refsInitialized;

	private bool started;

	private float passOutFailsafeTick;

	private float lastZombified;

	private Vector3 debugLastDied;

	public const string SKELETON_PREFAB = "Skeleton";

	public const string PETRIFIED_PREFAB = "PetrifiedScout";

	[NonSerialized]
	public bool gameOver;

	public SFX_Instance[] poofSFX;

	private static bool forceWin;

	private bool UnPassOutCalled;

	public Action UnPassOutAction;

	private bool unPassOutCalled;

	[NonSerialized]
	public bool reachBlockedUntilPress;

	public Action<float> landAction;

	public Action startJumpAction;

	public Action jumpAction;

	internal Action startClimbAction;

	public Action<Vector3, float> dragTowardsAction;

	public Action reviveAction;

	private Vector3 _lastWarpTarget;

	private static WaitForSeconds warpWait = new WaitForSeconds(0.5f);

	private static WaitForFixedUpdate waitForFixedUpdate = new WaitForFixedUpdate();

	private Coroutine _warpRoutine;

	public static readonly Vector3 ScoutmasterHideySpot = new Vector3(0f, 0f, 5000f);

	public Action<string, float> illegalStatusAction;

	private List<StickPart> stickParts = new List<StickPart>();

	public bool IsPlayerControlled
	{
		get
		{
			if (!isBot && !isZombie)
			{
				return !isScoutmaster;
			}
			return false;
		}
	}

	public static bool localCharacterExists => (Object)(object)localCharacter != (Object)null;

	public Player player => PlayerHandler.GetPlayer(view.Owner);

	public static Character observedCharacter
	{
		get
		{
			Character specCharacter = MainCameraMovement.specCharacter;
			if (Object.op_Implicit((Object)(object)specCharacter))
			{
				return specCharacter;
			}
			return localCharacter;
		}
	}

	public bool inAirport => refs.afflictions.m_inAirport;

	public PlayerGhost Ghost { get; set; }

	public bool IsGhost => (Object)(object)Ghost != (Object)null;

	public bool IsRegisteredToPlayer
	{
		get
		{
			if (IsPlayerControlled && PlayerHandler.TryGetCharacter(((MonoBehaviourPun)this).photonView.OwnerActorNr, out var character))
			{
				return (Object)(object)character == (Object)(object)this;
			}
			return false;
		}
	}

	public bool IsLocal => (Object)(object)this == (Object)(object)localCharacter;

	public bool IsObserved => (Object)(object)this == (Object)(object)observedCharacter;

	public bool IsInitialized
	{
		get
		{
			if (_refsInitialized)
			{
				return refs.stats.IsInitialized;
			}
			return false;
		}
	}

	public Vector3 VirtualCenter
	{
		get
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			if (!data.dead)
			{
				if (!warping)
				{
					return Center;
				}
				return _lastWarpTarget;
			}
			return LastLivingPosition;
		}
	}

	public Vector3 Center
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return GetBodypart(BodypartType.Torso).transform.position;
		}
	}

	public Vector3 Head
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return GetBodypart(BodypartType.Head).transform.position;
		}
	}

	public string characterName { get; private set; }

	public Vector3 LastLivingPosition
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public float timeLastWarped { get; private set; }

	public bool warping { get; private set; }

	public bool infiniteStam { get; set; }

	public bool statusesLocked { get; private set; }

	public event Action<Character> WarpCompleted;

	public static bool GetCharacterWithPhotonID(int photonID, out Character characterResult)
	{
		for (int i = 0; i < AllCharacters.Count; i++)
		{
			if ((Object)(object)AllCharacters[i] != (Object)null && ((MonoBehaviourPun)AllCharacters[i]).photonView.ViewID == photonID)
			{
				characterResult = AllCharacters[i];
				return true;
			}
		}
		characterResult = null;
		return false;
	}

	private void OnDestroy()
	{
		AllCharacters.Remove(this);
		AllBotCharacters.Remove(this);
		if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			PhotonNetwork.Destroy(((MonoBehaviourPun)this).photonView);
		}
	}

	private void Awake()
	{
		if (!isBot)
		{
			AllCharacters.Add(this);
		}
		else
		{
			AllBotCharacters.Add(this);
		}
		view = ((Component)this).GetComponent<PhotonView>();
		if ((Object)(object)view != (Object)null)
		{
			if (!isBot)
			{
				PlayerHandler.RegisterCharacter(this);
				if (view.IsMine)
				{
					localCharacter = this;
					VoiceClientHandler.LocalPlayerAssigned(((Component)this).GetComponentInChildren<Recorder>());
				}
				((Object)((Component)this).gameObject).name = $"Character [{view.Owner.NickName} : {view.Owner.ActorNumber}]";
				PhotonUtility.IsOnPlatform(view.Owner, (Action<bool>)((bool isOnPlatform) =>
				{
					Debug.Log((object)$"[Character/IsOnPlatform] Is on platform {isOnPlatform} for player {view.Owner.NickName} {view.IsMine}");
					if (isOnPlatform)
					{
						characterName = view.Owner.NickName;
					}
					else
					{
						PlatformManager.Platform.FilterProfanity(view.Owner.NickName, (Action<string>)((string result) =>
						{
							characterName = result;
						}));
					}
				}));
			}
			else
			{
				((Object)((Component)this).gameObject).name = "Bot";
				characterName = ((Object)((Component)this).gameObject).name;
			}
		}
		InitializeRefs();
		input.Init();
	}

	public void InitializeRefs()
	{
		if (_refsInitialized)
		{
			return;
		}
		refs.animatedVariables = ((Component)this).GetComponentInChildren<AnimatedVariables>();
		refs.animatedMouth = ((Component)this).GetComponent<AnimatedMouth>();
		refs.movement = ((Component)this).GetComponent<CharacterMovement>();
		refs.carriying = ((Component)this).GetComponent<CharacterCarrying>();
		refs.ragdoll = ((Component)this).GetComponent<CharacterRagdoll>();
		refs.balloons = ((Component)this).GetComponent<CharacterBalloons>();
		refs.ropeHandling = ((Component)this).GetComponent<CharacterRopeHandling>();
		refs.rigCreator = ((Component)this).GetComponentInChildren<RigCreator>();
		refs.animations = ((Component)this).GetComponentInChildren<CharacterAnimations>();
		refs.animator = ((Component)refs.rigCreator).GetComponent<Animator>();
		refs.items = ((Component)this).GetComponent<CharacterItems>();
		refs.climbing = ((Component)this).GetComponent<CharacterClimbing>();
		refs.afflictions = ((Component)this).GetComponent<CharacterAfflictions>();
		refs.view = ((Component)this).GetComponent<PhotonView>();
		refs.heatEmission = ((Component)this).GetComponentInChildren<CharacterHeatEmission>();
		refs.vineClimbing = ((Component)this).GetComponentInChildren<CharacterVineClimbing>();
		refs.interactible = ((Component)this).GetComponent<CharacterInteractible>();
		refs.customization = ((Component)this).GetComponentInChildren<CharacterCustomization>();
		refs.stats = ((Component)this).GetComponentInChildren<CharacterStats>();
		refs.grabbing = ((Component)this).GetComponent<CharacterGrabbing>();
		refs.hideTheBody = ((Component)this).GetComponentInChildren<HideTheBody>();
		refs.badgeUnlocker = ((Component)this).GetComponent<BadgeUnlocker>();
		refs.voicePositionProvider = ((Component)this).GetComponentInChildren<CharacterVoiceTransformProvider>();
		refs.voice = ((Component)this).GetComponentInChildren<CharacterVoiceHandler>();
		refs.backpackHandler = ((Component)this).GetComponent<CharacterBackpackHandler>();
		jumpAction = (Action)Delegate.Combine(jumpAction, new Action(JumpStickEffect));
		refs.ikRigBuilder = ((Component)refs.rigCreator).GetComponent<RigBuilder>();
		if (Object.op_Implicit((Object)(object)refs.ikRigBuilder))
		{
			refs.ikRig = ((Component)refs.rigCreator).GetComponentInChildren<Rig>();
			refs.IKHandTargetLeft = ((Component)refs.ikRig).transform.Find("IK_Arm_Left/Target");
			refs.IKHandTargetRight = ((Component)refs.ikRig).transform.Find("IK_Arm_Right/Target");
			if (Object.op_Implicit((Object)(object)refs.IKHandTargetLeft))
			{
				refs.ikLeft = ((Component)((Component)refs.IKHandTargetLeft).transform.parent).GetComponent<TwoBoneIKConstraint>();
				refs.ikRight = ((Component)((Component)refs.IKHandTargetRight).transform.parent).GetComponent<TwoBoneIKConstraint>();
			}
		}
		CreateHelperObjects();
		_refsInitialized = true;
	}

	public void BreakCharacterCarrying(bool sendRPC = false)
	{
		if (data.isCarried)
		{
			data.carrier.DropCarriedCharacter(sendRPC);
		}
		else if (data.IsCarryingCharacter)
		{
			DropCarriedCharacter(sendRPC);
		}
	}

	private void DropCarriedCharacter(bool sendRPC)
	{
		if (data.IsCarryingCharacter)
		{
			if (sendRPC)
			{
				refs.carriying.Drop(data.carriedPlayer);
			}
			else
			{
				refs.carriying.RPCA_Drop(((MonoBehaviourPun)data.carriedPlayer).photonView);
			}
		}
	}

	internal void SetDeadAfterReconnect(Vector3 lastLivingPosition)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		LastLivingPosition = lastLivingPosition;
		((MonoBehaviourPun)this).photonView.RPC("RPCA_SetDead", (RpcTarget)0, Array.Empty<object>());
	}

	public Vector3 GetSpectatePosition()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (data.dead)
		{
			return LastLivingPosition;
		}
		return Center;
	}

	internal void AddForceAtPosition(Vector3 force, Vector3 point, float radius)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		view.RPC("RPCA_AddForceAtPosition", (RpcTarget)0, new object[3] { force, point, radius });
	}

	[PunRPC]
	public void RPCA_AddForceAtPosition(Vector3 force, Vector3 point, float radius)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		foreach (Bodypart part in refs.ragdoll.partList)
		{
			float num = Vector3.Distance(part.Rig.worldCenterOfMass, point);
			float num2 = Mathf.InverseLerp(radius, radius * 0.1f, num);
			Rigidbody rig = part.Rig;
			Vector3 val = Vector3.Lerp(point, rig.worldCenterOfMass, 0.5f);
			rig.AddForceAtPosition(force * num2, val, (ForceMode)1);
		}
	}

	[ConsoleCommand]
	public static void GainFullStamina()
	{
		localCharacter.AddStamina(1f);
	}

	private void CreateHelperObjects()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		refs.helperObjects = new GameObject("helperObjects").transform;
		((Component)refs.helperObjects).transform.SetParent(((Component)this).transform);
		((Component)refs.helperObjects).transform.localPosition = Vector3.zero;
		((Component)refs.helperObjects).transform.localRotation = Quaternion.identity;
		refs.animationHeadTransform = Object.Instantiate<GameObject>(((Component)refs.helperObjects).gameObject, refs.helperObjects).transform;
		((Object)((Component)refs.animationHeadTransform).gameObject).name = "animationHead";
		refs.animationHipTransform = Object.Instantiate<GameObject>(((Component)refs.animationHeadTransform).gameObject, refs.helperObjects).transform;
		((Object)((Component)refs.animationHipTransform).gameObject).name = "animationHip";
		refs.animationItemTransform = Object.Instantiate<GameObject>(((Component)refs.animationHeadTransform).gameObject, refs.helperObjects).transform;
		((Object)((Component)refs.animationItemTransform).gameObject).name = "animationItem";
		refs.animationLookTransform = Object.Instantiate<GameObject>(((Component)refs.animationHeadTransform).gameObject, refs.helperObjects).transform;
		((Object)((Component)refs.animationLookTransform).gameObject).name = "animationLook";
		refs.animationPositionTransform = Object.Instantiate<GameObject>(((Component)refs.animationHeadTransform).gameObject, refs.helperObjects).transform;
		((Object)((Component)refs.animationPositionTransform).gameObject).name = "animationPosition";
	}

	public void Start()
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		if (!started)
		{
			started = true;
			refs.hip = GetBodypart(BodypartType.Hip);
			refs.head = GetBodypart(BodypartType.Head);
			((Object)((Component)this).gameObject).name = (isBot ? "Bot Character" : $"Character [{view.Owner.NickName} : {view.Owner.ActorNumber}]");
			CharacterAfflictions afflictions = refs.afflictions;
			afflictions.OnAddedIncrementalStatus = (Action<CharacterAfflictions.STATUSTYPE, float>)Delegate.Combine(afflictions.OnAddedIncrementalStatus, new Action<CharacterAfflictions.STATUSTYPE, float>(OnAddedStatus));
			smoothedCamPos = GetBodypart(BodypartType.Head).transform.TransformPoint(Vector3.up * 1f);
		}
	}

	private void OnAddedStatus(CharacterAfflictions.STATUSTYPE sTATUSTYPE, float amount)
	{
		if (sTATUSTYPE == CharacterAfflictions.STATUSTYPE.Cold && amount > 0f)
		{
			data.sinceAddedCold = 0f;
		}
	}

	private void Update()
	{
		HandleStickUpdate();
		UpdateVariables();
		if (data.dead)
		{
			data.sinceDied += Time.deltaTime;
		}
		else
		{
			data.sinceDied = 0f;
		}
		if (!((MonoBehaviourPun)this).photonView.IsMine)
		{
			HandlePetrifyVisualsRemote();
			return;
		}
		data.UpdateHasParachute();
		if (data.dead)
		{
			HandleDeath();
		}
		else if (data.passedOut || data.fullyPassedOut)
		{
			HandlePassedOut();
		}
		else
		{
			HandleLife();
		}
	}

	private void UpdateVariables()
	{
		data.ragdollControlClamp = Mathf.MoveTowards(data.ragdollControlClamp, 1f, Time.deltaTime * 5f);
		data.sinceUnstuck += Time.deltaTime;
		if (input.useSecondaryWasPressed && (Object)(object)data.currentItem == (Object)null)
		{
			reachBlockedUntilPress = false;
		}
	}

	public static Vector3 DeathPos()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return new Vector3(0f, 5000f, -5000f);
	}

	private void HandleDeath()
	{
		data.sinceDied += Time.deltaTime;
	}

	private void HandlePassedOut()
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		if (data.shouldPetrify)
		{
			DieInstantly();
			return;
		}
		if (refs.afflictions.statusSum < 1f && Time.time - data.lastPassedOut > 3f)
		{
			if (!UnPassOutCalled)
			{
				view.RPC("RPCA_UnPassOut", (RpcTarget)0, Array.Empty<object>());
				passOutFailsafeTick = 0f;
			}
			else
			{
				passOutFailsafeTick += Time.deltaTime;
				if (passOutFailsafeTick > 3f)
				{
					UnPassOutCalled = false;
				}
			}
		}
		ZombieFailsafe();
		if (!(data.deathTimer > 1f))
		{
			return;
		}
		refs.items.EquipSlot(Optionable<byte>.None);
		if (TryCheckpoint())
		{
			return;
		}
		if (refs.afflictions.willZombify && !data.zombified)
		{
			if (!PhotonNetwork.IsMasterClient)
			{
				data.zombified = true;
			}
			view.RPC("RPCA_Zombify", (RpcTarget)2, Array.Empty<object>());
		}
		else
		{
			view.RPC("RPCA_Die", (RpcTarget)0, Array.Empty<object>());
		}
	}

	private void ZombieFailsafe()
	{
		if (data.zombified && !data.dead && Time.time > lastZombified + 5f)
		{
			data.zombified = false;
		}
	}

	public bool WillDoCheckpoint(out CheckpointFlag flag)
	{
		flag = null;
		if (data.checkpointFlags.Count == 0)
		{
			return false;
		}
		for (int num = data.checkpointFlags.Count - 1; num >= 0; num--)
		{
			if (Object.op_Implicit((Object)(object)data.checkpointFlags[num]))
			{
				flag = data.checkpointFlags[num];
				return true;
			}
		}
		return false;
	}

	public bool TryCheckpoint()
	{
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		if (WillDoCheckpoint(out var flag))
		{
			data.checkpointFlags.Remove(flag);
			data.deathTimer = 0f;
			data.passedOut = false;
			data.fullyPassedOut = false;
			data.dead = false;
			refs.afflictions.RemoveAllThorns();
			refs.afflictions.ClearAllStatus(excludeCurse: false, excludePetrify: false);
			refs.afflictions.ApplyStatusesFromFloatArray(flag.currentStatuses);
			data.SetPetrify(flag.currentPetrify);
			foreach (ushort stuckThornIndex in flag.stuckThornIndices)
			{
				refs.afflictions.AddThorn(-1, stuckThornIndex);
			}
			data.fallSeconds = 0f;
			data.currentRagdollControll = 0f;
			localCharacter.view.RPC("RegainItems", (RpcTarget)2, new object[1] { localCharacter.view });
			WarpPlayer(((Component)flag).transform.position + Vector3.up, poof: true);
			flag.DestroySelf();
			data.PushAll();
			return true;
		}
		return false;
	}

	[PunRPC]
	private void RegainItems(PhotonView regainingCharacterView)
	{
		Character component = ((Component)regainingCharacterView).GetComponent<Character>();
		if (!Object.op_Implicit((Object)(object)component))
		{
			return;
		}
		for (int i = 0; i < component.refs.items.droppedItems.Count; i++)
		{
			if (Object.op_Implicit((Object)(object)component.refs.items.droppedItems[i]))
			{
				Item component2 = ((Component)component.refs.items.droppedItems[i]).GetComponent<Item>();
				if (Object.op_Implicit((Object)(object)component2))
				{
					component.refs.items.lastEquippedSlotTime = 0f;
					component2.Interact(component);
				}
			}
		}
		component.refs.items.droppedItems.Clear();
	}

	[ConsoleCommand]
	public static void Die()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		localCharacter.refs.items.EquipSlot(Optionable<byte>.None);
		localCharacter.view.RPC("RPCA_Die", (RpcTarget)0, Array.Empty<object>());
	}

	internal void DieInstantly()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (!TryCheckpoint())
		{
			localCharacter.refs.items.EquipSlot(Optionable<byte>.None);
			view.RPC("RPCA_Die", (RpcTarget)0, Array.Empty<object>());
		}
		else
		{
			Debug.Log((object)"not dying because flag");
		}
	}

	internal void DieInstantlyLocal()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (!TryCheckpoint())
		{
			localCharacter.refs.items.EquipSlot(Optionable<byte>.None);
			GoDeadMode();
		}
		else
		{
			Debug.Log((object)"not dying because flag");
		}
	}

	[PunRPC]
	public void RPCA_SetDead(PhotonMessageInfo info)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (IsLocal && !info.Sender.IsMasterClient && !info.Sender.IsLocal)
		{
			Debug.LogError((object)("Sender " + info.Sender.NickName + " [" + info.Sender.UserId + "] does not have authority to kill me (" + ((Object)this).name + ")! Refusing."));
		}
		else
		{
			SetDead();
		}
	}

	private void SetDead()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (!data.dead && LastLivingPosition == Vector3.zero)
		{
			Debug.LogWarning((object)(((Object)this).name + " was killed before a single FixedUpdate happened. " + $"Setting their last known position to {Center}"));
			LastLivingPosition = Center;
		}
		data.dead = true;
		data.fullyPassedOut = true;
		data.deathTimer = 1f;
		data.passedOut = true;
		refs.ragdoll.ToggleCollision(enableCollision: false);
	}

	private static bool CouldBeEatenBy(Player otherPlayer)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		if ((int)((EnumSetting<OffOnMode>)(object)GameHandler.Instance.SettingsHandler.GetSetting<CannibalismSetting>()).Value == 1 && PlayerHandler.TryGetCharacter(otherPlayer.ActorNumber, out var character))
		{
			return character.data.cannibalismPermitted;
		}
		return false;
	}

	[PunRPC]
	public void RPCA_Die(PhotonMessageInfo info)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (IsLocal && !info.Sender.IsMasterClient && !info.Sender.IsLocal && !CouldBeEatenBy(info.Sender))
		{
			Debug.LogError((object)("Sender " + info.Sender.NickName + " [" + info.Sender.UserId + "] does not have authority to kill me (" + ((Object)this).name + ")! Refusing."));
		}
		else
		{
			GoDeadMode();
		}
	}

	private void GoDeadMode()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		refs.items.EquipSlot(Optionable<byte>.None);
		SetDead();
		refs.stats.justDied = true;
		refs.stats.Record();
		_ = player.itemSlots;
		refs.items.DropAllItems(includeBackpack: true);
		if (IsLocal)
		{
			SetExtraStamina(0f);
			debugLastDied = Center;
		}
		if (data.isSkeleton)
		{
			((GameObject)Object.Instantiate(Resources.Load("SkeletonExplosion"))).GetComponent<SkeletonExplosion>().Boom(this);
			if (IsLocal)
			{
				data.SetSkeleton(active: false);
			}
		}
		else
		{
			SpawnSkeletonOnDeath();
		}
		WarpPlayer(DeathPos(), poof: false);
		CheckEndGame();
		GlobalEvents.TriggerCharacterDied(this);
	}

	public void SpawnSkeletonOnDeath()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (data.shouldPetrify)
		{
			if (PhotonNetwork.IsMasterClient)
			{
				SpawnStatue(refs.afflictions.killedByDagger);
			}
			refs.afflictions.killedByDagger = false;
		}
		else
		{
			((GameObject)Object.Instantiate(Resources.Load("Skeleton"))).GetComponent<Skelleton>().SpawnSkelly(this);
		}
	}

	public void SpawnStatue(bool killedByDagger = false)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		GetBodypart(BodypartType.Hip);
		PhotonNetwork.Instantiate("PetrifiedScout", ((Component)refs.ragdoll.bodySpawnPoint).transform.position, ((Component)refs.ragdoll.bodySpawnPoint).transform.rotation, (byte)0, (object[])null).GetComponent<PhotonView>().RPC("RPC_SpawnPetrifiedScout", (RpcTarget)0, new object[2]
		{
			((MonoBehaviourPun)this).photonView.ViewID,
			killedByDagger
		});
	}

	[ConsoleCommand]
	public static void Zombify()
	{
		localCharacter.view.RPC("RPCA_Zombify", (RpcTarget)0, Array.Empty<object>());
	}

	[ConsoleCommand]
	public static void TestWarp()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		Bodypart[] componentsInChildren = ((Component)((Component)localCharacter).transform).GetComponentsInChildren<Bodypart>();
		foreach (Bodypart bodypart in componentsInChildren)
		{
			bodypart.transform.position = bodypart.transform.position + Vector3.up * 50f;
		}
	}

	[PunRPC]
	public void RPCA_Zombify()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (!data.zombified)
		{
			if (PhotonNetwork.IsMasterClient)
			{
				PhotonNetwork.Instantiate("MushroomZombie_Player", Center, ((Component)this).transform.rotation, (byte)0, (object[])null).GetComponent<PhotonView>().RPC("RPC_Arise", (RpcTarget)0, new object[1] { ((MonoBehaviourPun)this).photonView.ViewID });
			}
			data.zombified = true;
		}
	}

	public void FinishZombifying()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		refs.items.EquipSlot(Optionable<byte>.None);
		data.dead = true;
		data.zombified = true;
		data.fullyPassedOut = true;
		data.deathTimer = 1f;
		data.passedOut = true;
		refs.stats.justDied = true;
		refs.stats.Record();
		if (IsLocal)
		{
			SetExtraStamina(0f);
		}
		_ = player.itemSlots;
		refs.items.DropAllItems(includeBackpack: true);
		WarpPlayer(DeathPos(), poof: false);
		GlobalEvents.TriggerCharacterDied(this);
		CheckEndGame();
	}

	public void CheckEndGame()
	{
		if (!PhotonNetwork.IsMasterClient)
		{
			return;
		}
		bool flag = true;
		for (int i = 0; i < AllCharacters.Count; i++)
		{
			if (!AllCharacters[i].data.dead)
			{
				flag = false;
			}
		}
		if (flag)
		{
			EndGame();
		}
	}

	[ConsoleCommand]
	public static void TestWin()
	{
		((MonoBehaviourPun)localCharacter).photonView.RPC("RPCEndGame_ForceWin", (RpcTarget)0, Array.Empty<object>());
	}

	internal void EndGame()
	{
		((MonoBehaviourPun)this).photonView.RPC("RPCEndGame", (RpcTarget)0, Array.Empty<object>());
	}

	[PunRPC]
	public void RPCA_SyncScoutReport(CharacterStats.SyncData reconnectData, bool wasRevived, PhotonMessageInfo msgInfo)
	{
		refs.stats.GetCaughtUp(reconnectData, wasRevived);
	}

	[PunRPC]
	public void RPCA_InitializeScoutReport()
	{
		CharacterStats characterStats = default;
		if (((Component)this).TryGetComponent<CharacterStats>(ref characterStats) && !characterStats.IsInitialized)
		{
			characterStats.Initialize();
		}
	}

	[PunRPC]
	private void RPCEndGame_ForceWin()
	{
		forceWin = true;
		RPCEndGame();
		forceWin = false;
	}

	[PunRPC]
	private void RPCEndGame()
	{
		gameOver = true;
		Quicksave.DestroySaveData();
		bool flag = false;
		foreach (Character allCharacter in AllCharacters)
		{
			if (CheckWinCondition(allCharacter))
			{
				allCharacter.refs.stats.Win();
				allCharacter.refs.stats.FixLastEntry();
				flag = true;
			}
		}
		foreach (Character allCharacter2 in AllCharacters)
		{
			if (!CheckWinCondition(allCharacter2))
			{
				allCharacter2.refs.stats.Lose(flag);
			}
		}
		MenuWindow.CloseAllWindows();
		if (flag)
		{
			GlobalEvents.TriggerSomeoneWonRun();
			if (RunSettings.isMiniRun)
			{
				GUIManager.instance.endScreen.Open();
			}
			else
			{
				if (!Object.op_Implicit((Object)(object)Singleton<PeakHandler>.Instance) || !((Component)Singleton<PeakHandler>.Instance).gameObject.activeInHierarchy)
				{
					Singleton<MapHandler>.Instance.ForceEnablePeak();
				}
				if (Singleton<MapHandler>.Instance.inNadir)
				{
					Singleton<PeakHandler>.Instance.EndCutsceneFinal();
				}
				else
				{
					Singleton<PeakHandler>.Instance.EndCutscene();
				}
			}
		}
		else
		{
			GUIManager.instance.endScreen.Open();
		}
		GlobalEvents.TriggerRunEnded();
		RunManager.Instance.EndGame();
	}

	public static bool CheckWinCondition(Character c)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (forceWin)
		{
			return true;
		}
		if (RunSettings.isMiniRun || Singleton<MapHandler>.Instance.inNadir)
		{
			return !c.data.dead;
		}
		if ((c.data.isRopeClimbing && c.data.heldRope.isHelicopterRope) || Singleton<MountainProgressHandler>.Instance.IsAtPeak(c.Center))
		{
			return !c.data.dead;
		}
		return false;
	}

	[PunRPC]
	private void RPCA_UnPassOut()
	{
		UnPassOutCalled = true;
		data.deathTimer = 0f;
		if (IsLocal)
		{
			Transitions.instance.PlayTransition(TransitionType.FadeToBlack, UnPassOutDone);
		}
		else
		{
			UnPassOutDone();
		}
	}

	private void UnPassOutDone()
	{
		UnPassOutAction?.Invoke();
		data.fullyPassedOut = false;
		data.passedOut = false;
	}

	[ConsoleCommand]
	public static void PassOut()
	{
		CharacterAfflictions.Starve();
		localCharacter.view.RPC("RPCA_PassOut", (RpcTarget)0, Array.Empty<object>());
	}

	[PunRPC]
	public void RPCA_PassOut()
	{
		UnPassOutCalled = false;
		data.passedOut = true;
		refs.stats.justPassedOut = true;
		data.lastPassedOut = Time.time;
		if (refs.stats.CanRecord)
		{
			refs.stats.Record();
		}
		if (IsLocal)
		{
			((Component)GUIManager.instance.strugglePrompt).gameObject.SetActive(false);
		}
		GlobalEvents.TriggerCharacterPassedOut(this);
		if (PhotonNetwork.IsMasterClient)
		{
			refs.items.droppedItems.Clear();
		}
		if (IsLocal)
		{
			Transitions.instance.PlayTransition(TransitionType.FadeToBlack, PassOutDone);
		}
		else
		{
			PassOutDone();
		}
		void PassOutDone()
		{
			data.fullyPassedOut = true;
			refs.items.DropAllItems(includeBackpack: false);
		}
	}

	private void HandlePetrifyVisualsRemote()
	{
		if (!data.dead && !data.passedOut && !data.fullyPassedOut && data.shouldPetrify)
		{
			data.passOutValue = Mathf.MoveTowards(data.passOutValue, 1f, Time.deltaTime / 5f);
		}
		else
		{
			data.passOutValue = Mathf.MoveTowards(data.passOutValue, 0f, Time.deltaTime / 5f);
		}
	}

	private void HandleLife()
	{
		if (refs.afflictions.shouldPassOut || data.shouldPetrify)
		{
			if (data.isSkeleton)
			{
				if (!TryCheckpoint())
				{
					view.RPC("RPCA_Die", (RpcTarget)0, Array.Empty<object>());
				}
				return;
			}
			data.passOutValue = Mathf.MoveTowards(data.passOutValue, 1f, Time.deltaTime / 5f);
			if (data.passOutValue > 0.999f)
			{
				if (data.shouldPetrify)
				{
					DieInstantly();
				}
				else
				{
					view.RPC("RPCA_PassOut", (RpcTarget)0, Array.Empty<object>());
				}
			}
		}
		else
		{
			data.passOutValue = Mathf.MoveTowards(data.passOutValue, 0f, Time.deltaTime / 5f);
		}
	}

	public void PassOutInstantly()
	{
		data.passOutValue = 1f;
		view.RPC("RPCA_PassOut", (RpcTarget)0, Array.Empty<object>());
	}

	private void FixedUpdate()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		UpdateVariablesFixed();
		if (data.dead)
		{
			refs.ragdoll.MoveAllRigsInDirection(DeathPos() - Center);
			refs.ragdoll.HaltBodyVelocity();
		}
		else
		{
			LastLivingPosition = Center;
		}
	}

	private void UpdateVariablesFixed()
	{
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		float targetRagdollControll = data.GetTargetRagdollControll();
		if (targetRagdollControll < data.currentRagdollControll)
		{
			data.currentRagdollControll = targetRagdollControll;
		}
		else if (data.currentRagdollControll > 0.5f)
		{
			data.currentRagdollControll = Mathf.MoveTowards(data.currentRagdollControll, targetRagdollControll, Time.fixedDeltaTime * 1f);
		}
		else
		{
			data.currentRagdollControll = Mathf.MoveTowards(data.currentRagdollControll, targetRagdollControll, Time.fixedDeltaTime * 0.5f);
		}
		data.staminaDelta = data.currentStamina + data.extraStamina - data.lastFrameTotalStamina;
		data.lastFrameTotalStamina = data.currentStamina + data.extraStamina;
		if (data.isGrounded)
		{
			data.groundedFor += Time.fixedDeltaTime;
			data.sinceGrounded = 0f;
			data.outOfStaminaClimbingFor = 0f;
			data.lastGroundedHeight = Center.y;
			if (((MonoBehaviourPun)this).photonView.IsMine)
			{
				refs.balloons.SetParachute(shouldOpen: false);
			}
		}
		else
		{
			data.groundedFor = 0f;
			if (data.sinceGrounded < 1f || data.avarageVelocity.y < -1f)
			{
				data.sinceGrounded += Time.fixedDeltaTime;
			}
			if (((MonoBehaviourPun)this).photonView.IsMine && data.sinceGrounded > refs.balloons.sinceGroundedParachuteTime && !data.isClimbingAnything)
			{
				float num = refs.movement.FallTime();
				if (data.hasParachute && num > refs.balloons.sinceGroundedParachuteTime)
				{
					refs.balloons.SetParachute(shouldOpen: true);
					if ((Object)(object)data.currentParachuteItem != (Object)null)
					{
						data.currentParachuteItem.ClearDataFromBackpack();
						((MonoBehaviour)data.currentParachuteItem).StartCoroutine(data.currentParachuteItem.ConsumeDelayed());
					}
					if (data.currentParachuteSlot != null)
					{
						data.currentParachuteSlot.EmptyOut();
					}
				}
			}
		}
		if (data.isClimbing || data.isRopeClimbing || data.isVineClimbing)
		{
			data.sinceClimb = 0f;
		}
		if (data.dead)
		{
			data.sinceDead = 0f;
		}
		if (OutOfStamina())
		{
			data.outOfStaminaFor += Time.fixedDeltaTime;
			if (data.isClimbing)
			{
				data.outOfStaminaClimbingFor += Time.fixedDeltaTime;
			}
		}
		else
		{
			data.outOfStaminaFor = 0f;
			data.outOfStaminaClimbingFor = 0f;
		}
		data.staminaMod = Mathf.Max(Mathf.Clamp01(GetTotalStamina() * 5f), 0.2f);
		data.sinceClimbJump += Time.fixedDeltaTime;
		if (data.fallSeconds > 0f)
		{
			if (data.isGrounded)
			{
				data.fallSeconds -= Time.fixedDeltaTime;
			}
			else
			{
				data.fallSeconds -= Time.fixedDeltaTime * 0.2f;
			}
		}
		if (data.fullyPassedOut)
		{
			if (input.interactIsPressed)
			{
				data.deathTimer += Time.fixedDeltaTime * 0.33f;
			}
			else if (!Object.op_Implicit((Object)(object)data.carrier) || refs.afflictions.willZombify)
			{
				if (!HasMeaningfulTempStatuses() && NobodyIsAlive())
				{
					data.deathTimer += Time.fixedDeltaTime / 10f;
				}
				else
				{
					data.deathTimer += Time.fixedDeltaTime / 60f;
				}
			}
		}
		else
		{
			data.sinceDied = 0f;
		}
		if (input.usePrimaryIsPressed && (Object)(object)data.currentItem == (Object)null)
		{
			data.sincePressClimb = 0f;
		}
		if (input.useSecondaryIsPressed && (Object)(object)data.currentItem == (Object)null && !reachBlockedUntilPress)
		{
			if (data.debugToggleReach)
			{
				data.reachToggleOn = !data.reachToggleOn;
				if (data.reachToggleOn)
				{
					data.sincePressReach = 0f;
				}
				else
				{
					data.sincePressReach = 100f;
				}
				reachBlockedUntilPress = true;
			}
			else
			{
				data.sincePressReach = 0f;
			}
		}
		data.sincePressClimb += Time.fixedDeltaTime;
		if (!data.debugToggleReach)
		{
			data.sincePressReach += Time.fixedDeltaTime;
		}
		data.sinceAddedCold += Time.fixedDeltaTime;
		data.sinceStartClimb += Time.fixedDeltaTime;
		data.sinceGrabFriend += Time.fixedDeltaTime;
		data.sinceClimbHandle += Time.fixedDeltaTime;
		data.sinceFallSlide += Time.fixedDeltaTime;
		data.sinceUseStamina += Time.fixedDeltaTime;
		data.sinceClimb += Time.fixedDeltaTime;
		data.sinceJump += Time.fixedDeltaTime;
		data.sinceDead += Time.fixedDeltaTime;
		data.overrideIKForSeconds -= Time.fixedDeltaTime;
		data.slippy -= Time.deltaTime;
		data.sinceLetGoOfFriend += Time.fixedDeltaTime;
		data.sinceStandOnPlayer += Time.fixedDeltaTime;
		data.sincePalJump += Time.fixedDeltaTime;
		data.sinceItemAttach += Time.fixedDeltaTime;
		data.sinceCanClimb += Time.fixedDeltaTime;
		data.passedOutOnTheBeach -= Time.fixedDeltaTime;
		if (CanRegenStamina())
		{
			AddStamina(Time.fixedDeltaTime * 0.2f);
		}
	}

	private bool NobodyIsAlive()
	{
		List<Character> allCharacters = AllCharacters;
		for (int i = 0; i < allCharacters.Count; i++)
		{
			if (allCharacters[i].data.fullyConscious)
			{
				return false;
			}
		}
		return true;
	}

	private bool HasMeaningfulTempStatuses()
	{
		float num = refs.afflictions.GetCurrentStatus(CharacterAfflictions.STATUSTYPE.Drowsy) + refs.afflictions.GetCurrentStatus(CharacterAfflictions.STATUSTYPE.Hot) + refs.afflictions.GetCurrentStatus(CharacterAfflictions.STATUSTYPE.Poison) + refs.afflictions.GetCurrentStatus(CharacterAfflictions.STATUSTYPE.Thorns);
		if (!data.isInFog)
		{
			num += refs.afflictions.GetCurrentStatus(CharacterAfflictions.STATUSTYPE.Cold);
		}
		if (refs.afflictions.statusSum - num < 1f)
		{
			return true;
		}
		return false;
	}

	private bool CanRegenStamina()
	{
		if (Object.op_Implicit((Object)(object)data.currentClimbHandle))
		{
			return true;
		}
		if (IsStuck())
		{
			return true;
		}
		float num = ((data.currentStamina > 0f) ? 1f : 2f);
		if ((data.sinceGrounded > 0.2f && !refs.afflictions.isWebbed) || data.sinceUseStamina < num)
		{
			return false;
		}
		return true;
	}

	public float GetTotalStamina()
	{
		return data.currentStamina + data.extraStamina;
	}

	internal Bodypart GetBodypart(BodypartType head)
	{
		return refs.ragdoll.partDict[head];
	}

	internal Rigidbody GetBodypartRig(BodypartType head)
	{
		return refs.ragdoll.partDict[head].Rig;
	}

	internal void CalculateWorldMovementDir()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = default;
		val += data.lookDirection * input.movementInput.y;
		val.y = 0f;
		val = val.normalized;
		val += data.lookDirection_Right * input.movementInput.x;
		data.worldMovementInput = val.normalized;
		Vector3 lookDirection = data.lookDirection;
		Vector3 lookDirection_Right = data.lookDirection_Right;
		lookDirection.y = 0f;
		lookDirection.Normalize();
		Vector3 planeNormal = data.groundNormal;
		if (data.sinceGrounded > 0.2f)
		{
			planeNormal = Vector3.up;
		}
		Vector3 val2 = HelperFunctions.GroundDirection(planeNormal, -lookDirection_Right);
		Vector3 val3 = HelperFunctions.GroundDirection(planeNormal, lookDirection);
		if (data.sinceGrounded < 0.2f)
		{
			data.groundedForward = val2;
			data.groundedRight = val3;
		}
		Vector3 val4 = val2 * input.movementInput.y + val3 * input.movementInput.x;
		val4 = Vector3.ClampMagnitude(val4, 1f);
		data.worldMovementInput_Grounded = val4;
		Vector3 val5 = data.worldMovementInput_Grounded;
		float num = Mathf.Lerp(refs.movement.movementTurnSpeed, refs.movement.airMovementTurnSpeed, data.sinceGrounded * 4f);
		if (!data.isGrounded)
		{
			val5 = data.worldMovementInput;
		}
		data.worldMovementInput_Lerp = Vector3.MoveTowards(data.worldMovementInput_Lerp, val5, Time.deltaTime * num);
	}

	internal void RecalculateLookDirections()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = HelperFunctions.LookToDirection(Vector2.op_Implicit(data.lookValues), Vector3.forward);
		Vector3 normalized = val.normalized;
		data.lookDirection = normalized;
		normalized.y = 0f;
		normalized.Normalize();
		data.lookDirection_Flat = normalized;
		CharacterData characterData = data;
		val = Vector3.Cross(Vector3.up, data.lookDirection);
		characterData.lookDirection_Right = val.normalized;
		CharacterData characterData2 = data;
		val = Vector3.Cross(data.lookDirection, data.lookDirection_Right);
		characterData2.lookDirection_Up = val.normalized;
	}

	internal Vector3 GetCameraPos(float forwardOffset)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		return GetBodypart(BodypartType.Head).transform.TransformPoint(Vector3.up * 1f + Vector3.forward * forwardOffset);
	}

	internal Vector3 GetAnimationRelativePosition(Vector3 position)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = position - refs.animationHipTransform.position;
		return refs.hip.Rig.position + val;
	}

	internal void OnLand(float sinceGrounded)
	{
		landAction?.Invoke(sinceGrounded);
	}

	internal void OnStartJump()
	{
		startJumpAction?.Invoke();
	}

	internal void OnJump()
	{
		jumpAction?.Invoke();
	}

	internal void OnStartClimb()
	{
		startClimbAction?.Invoke();
	}

	internal Vector3 HipPos()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return GetBodypart(BodypartType.Hip).Rig.position;
	}

	internal Vector3 TorsoPos()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return GetBodypart(BodypartType.Torso).Rig.position;
	}

	internal void AddForce(Vector3 move, float minRandomMultiplier = 1f, float maxRandomMultiplier = 1f)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		foreach (Bodypart part in refs.ragdoll.partList)
		{
			Vector3 val = move;
			if (minRandomMultiplier != maxRandomMultiplier)
			{
				val *= Random.Range(minRandomMultiplier, maxRandomMultiplier);
			}
			part.AddForce(val, (ForceMode)5);
		}
	}

	internal bool CheckStand()
	{
		if (data.isClimbing)
		{
			return false;
		}
		if (data.isRopeClimbing)
		{
			return false;
		}
		if (data.isVineClimbing)
		{
			return false;
		}
		return true;
	}

	internal bool CheckGravity()
	{
		if (data.isClimbing)
		{
			return false;
		}
		if (data.isRopeClimbing)
		{
			return false;
		}
		if (data.isVineClimbing)
		{
			return false;
		}
		if ((Object)(object)data.currentClimbHandle != (Object)null)
		{
			return false;
		}
		return true;
	}

	internal bool CheckMovement()
	{
		if (data.isClimbing)
		{
			return false;
		}
		if (data.isRopeClimbing)
		{
			return false;
		}
		if (data.isVineClimbing)
		{
			return false;
		}
		if ((Object)(object)data.currentClimbHandle != (Object)null)
		{
			return false;
		}
		if (data.isKicking)
		{
			return false;
		}
		return true;
	}

	internal bool CheckJump()
	{
		if (data.fullyPassedOut)
		{
			return false;
		}
		if (data.isClimbing)
		{
			return false;
		}
		if (data.isRopeClimbing)
		{
			return false;
		}
		if (data.isVineClimbing)
		{
			return false;
		}
		if ((Object)(object)data.currentClimbHandle != (Object)null)
		{
			return false;
		}
		return true;
	}

	internal bool CheckSprint()
	{
		if (data.isClimbing)
		{
			return false;
		}
		if (data.isRopeClimbing)
		{
			return false;
		}
		if (data.isVineClimbing)
		{
			return false;
		}
		if ((Object)(object)data.currentClimbHandle != (Object)null)
		{
			return false;
		}
		if (!data.fullyConscious)
		{
			return false;
		}
		if (Object.op_Implicit((Object)(object)data.currentItem) && (data.currentItem.isUsingPrimary || data.currentItem.isUsingSecondary || data.currentItem.blocksSprint))
		{
			return false;
		}
		return true;
	}

	internal void SetRotation()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)data.carrier))
		{
			((Component)refs.rigCreator).transform.rotation = data.carrier.refs.carryPosRef.rotation;
		}
		else if (data.isRopeClimbing)
		{
			((Component)refs.rigCreator).transform.rotation = Quaternion.LookRotation(-data.ropeClimbWorldNormal, data.ropeClimbWorldUp);
		}
		else if (data.isClimbing)
		{
			((Component)refs.rigCreator).transform.rotation = Quaternion.LookRotation(-data.climbNormal);
		}
		else if (data.lookDirection_Flat != Vector3.zero)
		{
			((Component)refs.rigCreator).transform.rotation = Quaternion.LookRotation(data.lookDirection_Flat);
		}
	}

	internal bool UseStamina(float usage, bool useBonusStamina = true, bool ignoreAscents = false)
	{
		if (usage == 0f)
		{
			return false;
		}
		if (infiniteStam)
		{
			return true;
		}
		if (!ignoreAscents)
		{
			usage *= Ascents.climbStaminaMultiplier;
		}
		if (!view.IsMine)
		{
			return data.currentStamina + data.extraStamina > usage;
		}
		if (data.currentStamina == 0f)
		{
			if ((data.extraStamina > 0f) & useBonusStamina)
			{
				data.extraStamina -= usage;
				data.extraStamina = Mathf.Clamp(data.extraStamina, 0f, 1f);
				data.sinceUseStamina = 0f;
				GUIManager.instance.bar.ChangeBar();
				return true;
			}
			return false;
		}
		data.currentStamina -= usage;
		data.sinceUseStamina = 0f;
		GUIManager.instance.bar.ChangeBar();
		if (data.currentStamina <= 0f)
		{
			ClampStamina();
			if (data.extraStamina <= 0f)
			{
				return false;
			}
			return true;
		}
		return true;
	}

	[PunRPC]
	public void MoraleBoost(float staminaAdd, int scoutCount)
	{
		GUIManager.instance.bar.PlayMoraleBoost(scoutCount);
		AddExtraStamina(staminaAdd);
	}

	public void AddStamina(float add)
	{
		if (view.IsMine)
		{
			data.currentStamina += add;
			ClampStamina();
			GUIManager.instance.bar.ChangeBar();
		}
	}

	public void ClampStamina()
	{
		data.currentStamina = Mathf.Clamp(data.currentStamina, 0f, GetMaxStamina());
	}

	public float GetMaxStamina()
	{
		return Mathf.Max(1f - refs.afflictions.statusSum, 0f);
	}

	public void SetExtraStamina(float amt)
	{
		if (view.IsMine)
		{
			data.extraStamina = Mathf.Clamp(amt, 0f, 1f - (float)data.petrifyAmount * 0.01f);
			GUIManager.instance.bar.ChangeBar();
		}
	}

	public void AddExtraStamina(float add)
	{
		if (view.IsMine)
		{
			data.extraStamina += add;
			data.extraStamina = Mathf.Clamp(data.extraStamina, 0f, 1f - (float)data.petrifyAmount * 0.01f);
			GUIManager.instance.bar.ChangeBar();
		}
	}

	public void FeedItem(Item item)
	{
		((MonoBehaviourPun)this).photonView.RPC("GetFedItemRPC", ((MonoBehaviourPun)this).photonView.Owner, new object[1] { ((MonoBehaviourPun)item).photonView.ViewID });
	}

	[PunRPC]
	public void GetFedItemRPC(int itemPhotonID)
	{
		if (!((MonoBehaviourPun)this).photonView.IsMine)
		{
			return;
		}
		PhotonView val = PhotonView.Find(itemPhotonID);
		if ((Object)(object)val == (Object)null)
		{
			return;
		}
		Item item = ((val != null) ? ((Component)val).GetComponent<Item>() : null);
		if (!((Object)(object)item == (Object)null))
		{
			item.overrideHolderCharacter = this;
			if (item.OnPrimaryFinishedCast != null)
			{
				item.OnPrimaryFinishedCast();
			}
			IExtraFeedBehavior extraFeedBehavior = default;
			if (((Component)item).TryGetComponent<IExtraFeedBehavior>(ref extraFeedBehavior))
			{
				extraFeedBehavior.FeedeeAction(this, item.trueHolderCharacter);
			}
			if (!item.consuming)
			{
				item.overrideHolderCharacter = null;
			}
		}
	}

	internal void DragTowards(Vector3 target, float force)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		dragTowardsAction?.Invoke(target, force);
		Vector3 val = Vector3.ClampMagnitude(target - Center, 1f);
		AddForce(val * force);
	}

	internal bool OutOfStamina()
	{
		if (infiniteStam)
		{
			return false;
		}
		if (data.currentStamina < 0.005f)
		{
			return data.extraStamina < 0.001f;
		}
		return false;
	}

	internal bool OutOfRegularStamina()
	{
		if (infiniteStam)
		{
			return false;
		}
		return data.currentStamina < 0.005f;
	}

	internal bool IsSliding()
	{
		if (data.isClimbing)
		{
			return OutOfStamina();
		}
		return false;
	}

	internal bool CanDoInput()
	{
		if (GUIManager.instance.windowBlockingInput || GUIManager.instance.wheelActive)
		{
			return false;
		}
		return true;
	}

	internal int GetPlayerListID(List<Character> playerList)
	{
		for (int i = 0; i < playerList.Count; i++)
		{
			if ((Object)(object)playerList[i] == (Object)(object)this)
			{
				return i;
			}
		}
		return -1;
	}

	internal void Fall(float seconds, float screenShake = 0f)
	{
		if (!refs.view.IsMine || screenShake < 1E-05f)
		{
			screenShake = 0f;
		}
		refs.view.RPC("RPCA_Fall", (RpcTarget)0, new object[2] { seconds, screenShake });
		GlobalEvents.TriggerCharacterFell(this, seconds);
	}

	[PunRPC]
	public void RPCA_UnFall()
	{
		data.fallSeconds = 0f;
	}

	[PunRPC]
	public void RPCA_Fall(float seconds, float shake)
	{
		_ = ((MonoBehaviourPun)this).photonView.IsMine;
		if (shake > 0f)
		{
			GamefeelHandler.instance.AddPerlinShake(shake, 0.4f);
		}
		if (seconds > data.fallSeconds)
		{
			data.fallSeconds = seconds;
		}
	}

	[ConsoleCommand]
	public static void Revive()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (localCharacter.data.dead || localCharacter.data.fullyPassedOut)
		{
			localCharacter.view.RPC("RPCA_ReviveAtPosition", (RpcTarget)0, new object[3] { localCharacter.debugLastDied, true, -1 });
		}
	}

	[PunRPC]
	internal void ReviveCharacter(bool applyStatus)
	{
		reviveAction?.Invoke();
		refs.ragdoll.ToggleCollision(enableCollision: true);
		data.dead = false;
		data.deathTimer = 0f;
		data.passedOut = false;
		data.fullyPassedOut = false;
		data.sinceGrounded = 0f;
		refs.afflictions.RemoveAllThorns();
		refs.afflictions.ClearAllStatus();
		refs.afflictions.AdjustStatus(CharacterAfflictions.STATUSTYPE.Petrify, -0.75f);
		refs.afflictions.ClearAllAfflictions();
		data.fallSeconds = 0f;
		if (applyStatus)
		{
			ApplyPostReviveStatus(refs.afflictions);
		}
	}

	public static void ApplyPostReviveStatus(CharacterAfflictions afflictions)
	{
		afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Curse, Ascents.revivalCurse, fromRPC: true);
		afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Hunger, 0.3f, fromRPC: true);
	}

	[PunRPC]
	internal void RPCA_ReviveAtPosition(Vector3 position, bool applyStatus, int statueSegment)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		refs.items.DropAllItems(includeBackpack: true);
		ReviveCharacter(applyStatus);
		WarpPlayer(position, poof: true);
		if (statueSegment > -1)
		{
			data.lastRevivedSegment = (Segment)statueSegment;
			if (IsLocal)
			{
				MountainProgressHandler.MarkBiomeSkipped(MapHandler.GetBiomeForSegment(statueSegment));
			}
		}
		refs.stats.justDied = false;
		refs.stats.justRevived = true;
		refs.stats.Record(useOverridePosition: true, position.y);
		Singleton<ReconnectHandler>.Instance.UpdateFromRevive(this, position);
		if (IsLocal)
		{
			refs.afflictions.ForcePushAfflictions();
			refs.afflictions.ForcePushStatus(2f);
		}
	}

	[PunRPC]
	public void WarpPlayerRPC(Vector3 position, bool poof, PhotonMessageInfo info)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (!info.Sender.IsMasterClient && (!Debug.isDebugBuild || !info.Sender.IsLocal))
		{
			Debug.LogError((object)("Only the MasterClient can send a WarpPlayerRPC. " + info.Sender.NickName + " [" + info.Sender.UserId + " is not allowed!!"));
		}
		else
		{
			WarpPlayer(position, poof);
		}
	}

	public void PlayPoofVFX(Vector3 pos)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		((Component)refs.poof).transform.position = pos;
		MainModule main = refs.poof.main;
		main.startColor = MinMaxGradient.op_Implicit(refs.customization.PlayerColor);
		refs.poof.Play();
		for (int i = 0; i < poofSFX.Length; i++)
		{
			poofSFX[i].Play(pos);
		}
	}

	private void TryWarpAgain()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (!warping)
		{
			WarpPlayer(_lastWarpTarget, poof: false);
		}
	}

	internal void WarpPlayer(Vector3 position, bool poof)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (IsLocal)
		{
			refs.climbing.StopAnyClimbing();
		}
		if (warping)
		{
			Debug.LogError((object)"WHOA! We started a new warp before the old one wrapped up. Stopping the previous warp routine first, but this is very likely to break something.");
			((MonoBehaviour)this).StopCoroutine(_warpRoutine);
			warping = false;
		}
		if (!isBot || position != ScoutmasterHideySpot)
		{
			Debug.Log((object)$"Starting move {characterName} to position {position} from {Center} via MovePlayer routine");
		}
		_warpRoutine = ((MonoBehaviour)this).StartCoroutine(IMove());
		IEnumerator IMove()
		{
			warping = true;
			_lastWarpTarget = position;
			if (IsPlayerControlled && !IsRegisteredToPlayer)
			{
				Debug.Log((object)(((Object)this).name + " hasn't been registered yet! Will need to wait until that happens before trying to Warp."));
				int loopStop = 0;
				while (loopStop++ < 30 && !IsRegisteredToPlayer)
				{
					yield return null;
				}
				Debug.Log((object)$"Waited {loopStop} frames for registration.");
			}
			UnStick();
			statusesLocked = true;
			yield return waitForFixedUpdate;
			refs.ragdoll.ToggleCollision(enableCollision: false);
			if (Object.op_Implicit((Object)(object)data.currentItem))
			{
				Collider[] colliders = data.currentItem.colliders;
				for (int i = 0; i < colliders.Length; i++)
				{
					colliders[i].enabled = false;
				}
			}
			if (poof)
			{
				PlayPoofVFX(position);
			}
			yield return null;
			yield return waitForFixedUpdate;
			timeLastWarped = Time.time;
			int c = 0;
			if (!isBot)
			{
				Debug.Log((object)$"Ragdoll prepared and warp started. Moving {characterName} to position {position} from {Center} via MovePlayer routine");
			}
			while (c < 10 && Vector3.Distance(position, Center) > 0.2f)
			{
				c++;
				Vector3 val = position - Center;
				refs.ragdoll.HaltBodyVelocity();
				refs.ragdoll.MoveAllRigsInDirection(val);
				refs.ragdoll.HaltBodyVelocity();
				if (Object.op_Implicit((Object)(object)data.currentItem) && Object.op_Implicit((Object)(object)data.currentItem.rig))
				{
					Rigidbody rig = data.currentItem.rig;
					if (rig.isKinematic)
					{
						Transform transform = ((Component)rig).transform;
						transform.position += val;
					}
					else
					{
						rig.linearVelocity = Vector3.zero;
						rig.angularVelocity = Vector3.zero;
						rig.MovePosition(((Component)rig).transform.position + val);
						rig.linearVelocity = Vector3.zero;
						rig.angularVelocity = Vector3.zero;
					}
				}
				yield return waitForFixedUpdate;
			}
			if (Vector3.Magnitude(data.avarageVelocity) > 10f)
			{
				Debug.LogWarning((object)($"Warp left the ragdoll with v={data.avarageVelocity}! " + "Going to try and await a few more frames..."));
			}
			while (Vector3.Magnitude(data.avarageVelocity) > 10f && c++ < 20)
			{
				Vector3 delta = position - Center;
				refs.ragdoll.HaltBodyVelocity();
				refs.ragdoll.MoveAllRigsInDirection(delta);
				refs.ragdoll.HaltBodyVelocity();
				yield return waitForFixedUpdate;
			}
			yield return waitForFixedUpdate;
			refs.ragdoll.ToggleCollision(enableCollision: true);
			refs.ragdoll.HaltBodyVelocity();
			yield return waitForFixedUpdate;
			if (Object.op_Implicit((Object)(object)data.currentItem))
			{
				Collider[] colliders = data.currentItem.colliders;
				for (int i = 0; i < colliders.Length; i++)
				{
					colliders[i].enabled = true;
				}
				yield return waitForFixedUpdate;
				data.currentItem.rig.linearVelocity = Vector3.zero;
				data.currentItem.rig.angularVelocity = Vector3.zero;
			}
			yield return waitForFixedUpdate;
			data.sinceGrounded = 0f;
			yield return warpWait;
			yield return waitForFixedUpdate;
			refs.ragdoll.HaltBodyVelocity();
			yield return waitForFixedUpdate;
			statusesLocked = false;
			warping = false;
			Debug.Log((object)$"{characterName} finished warping to {position}", (Object)(object)this);
			WarpCompleted?.Invoke(this);
		}
	}

	internal void MoveBodypartTowardsPoint(BodypartType bodypart, Vector3 pos, float force, float clampDistance = 1f)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Bodypart bodypart2 = GetBodypart(bodypart);
		bodypart2.AddForce(Vector3.ClampMagnitude(pos - bodypart2.Rig.position, clampDistance) * force, (ForceMode)5);
	}

	public static bool PlayerIsDeadOrDown()
	{
		foreach (Character allCharacter in AllCharacters)
		{
			if (allCharacter.data.dead || allCharacter.data.fullyPassedOut)
			{
				return true;
			}
		}
		return false;
	}

	internal BodypartType GetPartType(Rigidbody rigidbody)
	{
		foreach (Bodypart part in refs.ragdoll.partList)
		{
			if ((Object)(object)part.Rig == (Object)(object)rigidbody)
			{
				return part.partType;
			}
		}
		return (BodypartType)(-1);
	}

	internal void LimitFalling()
	{
		data.sinceGrounded = Mathf.Min(data.sinceGrounded, 0.5f);
		data.sinceJump = Mathf.Min(data.sinceJump, 0.5f);
	}

	internal void AddIllegalStatus(string illegalStatus, float amount)
	{
		illegalStatusAction?.Invoke(illegalStatus, amount);
	}

	[ConsoleCommand]
	public static void InfiniteStamina()
	{
		if (!localCharacter.infiniteStam)
		{
			localCharacter.data.currentStamina = 1f;
		}
		localCharacter.infiniteStam = !localCharacter.infiniteStam;
	}

	[ConsoleCommand]
	public static void LockStatuses()
	{
		localCharacter.statusesLocked = !localCharacter.statusesLocked;
	}

	private void OnGetMic(float db)
	{
	}

	internal void StartPassedOutOnTheBeach()
	{
		if (!Enumerable.Contains(CurrentPlayer.ReadOnlyTags(), "SkipWakeup"))
		{
			data.passedOutOnTheBeach = 3f;
			Fall(7f);
		}
		float startingCurse = Ascents.startingCurse;
		if (startingCurse > 0f)
		{
			refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Curse, startingCurse);
		}
		TestSpawnChallengeItems();
	}

	private void TestSpawnChallengeItems()
	{
		if (IsLocal && RunSettings.GetValue(RunSettings.SETTINGTYPE.GrappleMode) == 1)
		{
			((MonoBehaviour)this).StartCoroutine(SpawnChallengeItem(RunSettings.GRAPPLE_MODE_ITEM));
		}
		IEnumerator SpawnChallengeItem(string itemName)
		{
			input.itemSwitchBlocked = true;
			while (data.passedOutOnTheBeach > 0f || warping)
			{
				yield return null;
			}
			float timeStartedWaiting = Time.realtimeSinceStartup;
			while (!data.isGrounded || Time.realtimeSinceStartup - timeStartedWaiting < 3f)
			{
				yield return null;
			}
			refs.items.SpawnItemInHand(itemName);
			while ((Object)(object)data.currentItem == (Object)null)
			{
				yield return null;
			}
			input.itemSwitchBlocked = false;
		}
	}

	public void AddForceToBodyPart(Rigidbody rig, Vector3 partForce, Vector3 wholeBodyForce)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		Bodypart component = ((Component)rig).GetComponent<Bodypart>();
		if (!((Object)(object)component == (Object)null))
		{
			view.RPC("RPCA_AddForceToBodyPart", (RpcTarget)0, new object[3] { component.partType, partForce, wholeBodyForce });
		}
	}

	[PunRPC]
	public void RPCA_AddForceToBodyPart(BodypartType bodypartType, Vector3 force, Vector3 wholeBodyForce)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		GetBodypart(bodypartType).AddForce(force, (ForceMode)5);
		AddForce(wholeBodyForce);
	}

	internal void ClampSinceGrounded(float maxSinceGrounded)
	{
		data.sinceGrounded = Mathf.Clamp(data.sinceGrounded, 0f, maxSinceGrounded);
	}

	internal void ClampRagdollControl(float maxRagdollControlClamp)
	{
		data.ragdollControlClamp = maxRagdollControlClamp;
	}

	private void HandleStickUpdate()
	{
		data.sinceUnstuck += Time.deltaTime;
		if (stickParts.Count == 0)
		{
			return;
		}
		bool flag = true;
		foreach (StickPart stickPart in stickParts)
		{
			if (Object.op_Implicit((Object)(object)stickPart.joint))
			{
				flag = false;
			}
			stickPart.sinceStick += Time.deltaTime;
			if (view.IsMine && stickPart.sinceStick > 4f && Object.op_Implicit((Object)(object)stickPart.joint))
			{
				view.RPC("RPCA_ClearJoint", (RpcTarget)0, new object[1] { stickPart.bodypart.partType });
			}
		}
		if (flag && view.IsMine)
		{
			view.RPC("RPCA_ClearStickData", (RpcTarget)0, Array.Empty<object>());
		}
		else
		{
			ClampSinceGrounded(0.5f);
		}
	}

	[PunRPC]
	public void RPCA_ClearStickData()
	{
		stickParts.Clear();
		data.sinceUnstuck = 0f;
	}

	[PunRPC]
	public void RPCA_ClearJoint(BodypartType bodypartType)
	{
		foreach (StickPart stickPart in stickParts)
		{
			if (bodypartType == stickPart.bodypart.partType)
			{
				Object.Destroy((Object)(object)stickPart.joint);
			}
		}
	}

	private void JumpStickEffect()
	{
		foreach (StickPart stickPart in stickParts)
		{
			stickPart.sinceStick += Random.Range(0.5f, 1.5f);
		}
	}

	public bool IsStuck()
	{
		if (stickParts.Count > 0)
		{
			return true;
		}
		return false;
	}

	internal bool TryStickBodypart(Bodypart bodypart, Vector3 stickAnchor, CharacterAfflictions.STATUSTYPE statusType, float statusAmount)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (data.sinceUnstuck < 3f)
		{
			return false;
		}
		if (StickPartExists(bodypart))
		{
			return false;
		}
		view.RPC("RPCA_Stick", (RpcTarget)0, new object[5]
		{
			bodypart.partType,
			bodypart.transform.position,
			stickAnchor,
			statusType,
			statusAmount
		});
		return true;
	}

	[PunRPC]
	private void RPCA_Stick(BodypartType bodypartType, Vector3 pos, Vector3 stickAnchor, CharacterAfflictions.STATUSTYPE statusType, float statusAmount)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		Bodypart bodypart = GetBodypart(bodypartType);
		((Component)bodypart.Rig).transform.position = pos;
		StickPart stickPart = new StickPart();
		stickPart.bodypart = bodypart;
		stickPart.sinceStick = 0f;
		ConfigurableJoint val = (ConfigurableJoint)(object)(stickPart.joint = (Joint)(object)((Component)bodypart.Rig).gameObject.AddComponent<ConfigurableJoint>());
		stickParts.Add(stickPart);
		val.xMotion = (ConfigurableJointMotion)0;
		val.yMotion = (ConfigurableJointMotion)0;
		val.zMotion = (ConfigurableJointMotion)0;
		val.angularXMotion = (ConfigurableJointMotion)2;
		val.angularYMotion = (ConfigurableJointMotion)2;
		val.angularZMotion = (ConfigurableJointMotion)2;
		((Joint)val).anchor = bodypart.transform.InverseTransformPoint(stickAnchor);
		if (statusAmount > 0f)
		{
			refs.afflictions.AddStatus(statusType, statusAmount, fromRPC: true);
		}
	}

	internal void UnStick()
	{
		refs.view.RPC("RPCA_Unstick", (RpcTarget)0, Array.Empty<object>());
	}

	[PunRPC]
	public void RPCA_Unstick()
	{
		for (int num = stickParts.Count - 1; num >= 0; num--)
		{
			Object.Destroy((Object)(object)stickParts[num].joint);
		}
		RPCA_ClearStickData();
	}

	private bool StickPartExists(Bodypart bodypart)
	{
		foreach (StickPart stickPart in stickParts)
		{
			if ((Object)(object)bodypart == (Object)(object)stickPart.bodypart)
			{
				return true;
			}
		}
		return false;
	}

	internal void AddForce(object value)
	{
		throw new NotImplementedException();
	}

	[ConsoleCommand]
	public static void RagdollExorcism()
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		CharacterSyncer.SnapToRemoteValues();
		foreach (Character allPlayerCharacter in PlayerHandler.GetAllPlayerCharacters())
		{
			if (Object.op_Implicit((Object)(object)allPlayerCharacter) && Object.op_Implicit((Object)(object)allPlayerCharacter.refs.ragdoll))
			{
				_ = allPlayerCharacter.data.avarageVelocity.sqrMagnitude;
				_ = 5f;
				if (Object.op_Implicit((Object)(object)allPlayerCharacter.data.currentItem) && allPlayerCharacter.refs.items.currentSelectedSlot.IsSome)
				{
					Item currentItem = allPlayerCharacter.data.currentItem;
					byte value = allPlayerCharacter.refs.items.currentSelectedSlot.Value;
					((MonoBehaviourPun)allPlayerCharacter.refs.items).photonView.RPC("DropItemRpc", (RpcTarget)0, new object[7]
					{
						0f,
						value,
						currentItem.transform.position,
						Vector3.zero,
						currentItem.transform.rotation,
						allPlayerCharacter.player.GetItemSlot(value).data,
						false
					});
				}
				FixedJoint[] componentsInChildren = ((Component)allPlayerCharacter.refs.ragdoll).GetComponentsInChildren<FixedJoint>();
				_ = componentsInChildren.LongLength;
				FixedJoint[] array = componentsInChildren;
				for (int i = 0; i < array.Length; i++)
				{
					Object.Destroy((Object)(object)array[i]);
				}
				if (!allPlayerCharacter.IsLocal)
				{
					Vector3 lastPosition = ((Component)allPlayerCharacter).GetComponent<CharacterSyncer>().LastPosition;
					allPlayerCharacter.WarpPlayer(lastPosition, poof: true);
				}
				((MonoBehaviour)allPlayerCharacter).StartCoroutine(ForceRagdollToChill(allPlayerCharacter));
			}
		}
		static IEnumerator ForceRagdollToChill(Character cursedCharacter)
		{
			while (cursedCharacter.warping)
			{
				yield return (object)new WaitForFixedUpdate();
			}
			_ = cursedCharacter.characterName;
			float timeStarted = Time.realtimeSinceStartup;
			CharacterRagdoll ragdoll = cursedCharacter.refs.ragdoll;
			while (Time.realtimeSinceStartup - timeStarted < 3f)
			{
				cursedCharacter.refs.ragdoll.SnapToAnimation();
				ragdoll.SetRigDamping(20f);
				yield return (object)new WaitForFixedUpdate();
			}
			ragdoll.SetRigDamping(0f);
			CharacterSyncer.SnapToRemoteValues();
			cursedCharacter.refs.ragdoll.SnapToAnimation();
		}
	}

	[ConsoleCommand]
	public static void WarpToSpawn()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		((MonoBehaviourPun)localCharacter).photonView.RPC("WarpPlayerRPC", (RpcTarget)0, new object[2]
		{
			((Component)SpawnPoint.allSpawnPoints[0]).transform.position,
			false
		});
	}

	public bool TryGetGlobalPlayerData(out CharacterData d)
	{
		return CharacterData.TryGetPlayerData(refs.view.Owner, out d);
	}

	[PunRPC]
	public void RPC_SetBlockedState(bool blocked)
	{
		if (!((Object)(object)data == (Object)null) || TryGetGlobalPlayerData(out data))
		{
			data.isBlocked = blocked;
		}
	}

	static Character()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
	}
}
