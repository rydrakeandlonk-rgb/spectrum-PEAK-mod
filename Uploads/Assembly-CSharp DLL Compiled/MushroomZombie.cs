using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using Zorro.Core;
using Zorro.Settings;

public class MushroomZombie : MonoBehaviourPunCallbacks
{
	public enum State
	{
		Sleeping,
		WakingUp,
		Idle,
		Chasing,
		Lunging,
		LungeRecovery,
		Dead
	}

	public float reachForce;

	public float targetForcedUntil;

	public AnimatedMouth animatedMouth;

	public Character _currentTarget;

	public float zombieSprintDistance = 20f;

	public float lookAngleBeforeWakeup = 30f;

	public float distanceBeforeWakeup = 30f;

	public float initialWakeUpTime = 5f;

	public float distanceBeforeChase = 30f;

	public float chaseTimeBeforeSprint = 3f;

	public float zombieLungeDistance = 10f;

	public float lungeTime = 1.5f;

	public float lungeRecoveryTime = 5f;

	public float biteStunTime = 3f;

	public float biteInitialInjury;

	public float biteInitialSpores;

	public float biteDelayBeforeSpores;

	public float biteSporesPerSecond;

	public float totalBiteSporesTime;

	public GameObject skirt;

	public GameObject shorts;

	public Texture zombieEyeTexture;

	public bool isNPCZombie = true;

	public float distanceToEnable;

	public List<GameObject> mushroomVisuals;

	public SFX_Instance gruntSFX;

	public SFX_Instance knockoutSFX;

	public SFX_Instance[] biteSFX;

	public AudioSource gruntSource;

	private Character spawnedFromCharacter;

	public float lifetime = 120f;

	private bool mushroomsGrowing = true;

	public Vector2 minMaxMushroomGrowTime;

	public GameObject biteColliderObject;

	private bool wearingSkirt = true;

	private float timeDiedAt;

	public RuntimeAnimatorController animatorMushroomMan;

	public MushroomZombieSpawner spawner;

	public State _currentState;

	public Character discovered;

	internal Character character;

	private PhotonView view;

	private float timeAwoke;

	private ZombiePhobiaSetting _setting;

	public Vector2 zombieGruntWaitTimeMinMax = new Vector2(10f, 20f);

	private List<float> mushroomGrowTimes = new List<float>();

	public float sinceLookForTarget = 99f;

	public float distanceToTarget;

	private float sinceSeenTarget;

	private float achievementTestTick;

	public bool visible;

	private float idledFor;

	private float timeSpentLunging;

	private float timeSpentRecoveringFromLunge;

	private float timeSpentWakingUp;

	private float timeSpentChasing;

	private float attackHeightDelta = 100f;

	private Vector3 lungeTargetForward;

	private bool targetForced => Time.time < targetForcedUntil;

	public bool isMushroomMan
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Invalid comparison between Unknown and I4
			return (int)((EnumSetting<OffOnMode>)(object)_setting).Value == 1;
		}
	}

	public State currentState
	{
		get
		{
			return _currentState;
		}
		set
		{
			if (_currentState != value)
			{
				_currentState = value;
				if (value == State.Dead)
				{
					timeDiedAt = Time.time;
				}
				if (((MonoBehaviourPun)this).photonView.IsMine)
				{
					PushState();
				}
			}
		}
	}

	public Character currentTarget
	{
		get
		{
			return _currentTarget;
		}
		set
		{
			if (!targetForced)
			{
				_currentTarget = value;
			}
		}
	}

	private float timeSpentAwake => Time.time - timeAwoke;

	private bool readyToSprint => timeSpentChasing > chaseTimeBeforeSprint;

	internal void SetCurrentTarget(Character setCurrentTarget, float forceForTime = 0f)
	{
		if ((Object)(object)setCurrentTarget != (Object)(object)currentTarget)
		{
			view.RPC("RPCA_SetCurrentTarget", (RpcTarget)0, new object[2]
			{
				((Object)(object)setCurrentTarget == (Object)null) ? (-1) : ((MonoBehaviourPun)setCurrentTarget).photonView.ViewID,
				forceForTime
			});
		}
	}

	[PunRPC]
	private void RPCA_SetCurrentTarget(int targetViewID, float forceForTime)
	{
		if (targetViewID == -1)
		{
			currentTarget = null;
		}
		else
		{
			currentTarget = ((Component)PhotonNetwork.GetPhotonView(targetViewID)).GetComponent<Character>();
		}
		if (forceForTime > 0f)
		{
			targetForcedUntil = Time.time + forceForTime;
		}
	}

	private void OnDestroy()
	{
		GlobalEvents.OnCharacterFell = (Action<Character, float>)Delegate.Remove(GlobalEvents.OnCharacterFell, new Action<Character, float>(TestCharacterFell));
		GlobalEvents.OnCharacterPassedOut = (Action<Character>)Delegate.Remove(GlobalEvents.OnCharacterPassedOut, new Action<Character>(TestCharacterPassedOut));
		ZombieManager.Instance.DeRegisterZombie(this);
	}

	private void Awake()
	{
		character = ((Component)this).GetComponent<Character>();
		view = ((Component)this).GetComponent<PhotonView>();
		timeAwoke = Time.time;
		GlobalEvents.OnCharacterFell = (Action<Character, float>)Delegate.Combine(GlobalEvents.OnCharacterFell, new Action<Character, float>(TestCharacterFell));
		GlobalEvents.OnCharacterPassedOut = (Action<Character>)Delegate.Combine(GlobalEvents.OnCharacterPassedOut, new Action<Character>(TestCharacterPassedOut));
		if (isNPCZombie)
		{
			ZombieManager.Instance.RegisterZombie(this);
		}
		_setting = GameHandler.Instance.SettingsHandler.GetSetting<ZombiePhobiaSetting>();
		((MonoBehaviour)GameUtils.instance).StartCoroutine(AwakeRoutine());
		InitMushroomVisuals();
	}

	private void Start()
	{
		if (isNPCZombie)
		{
			StartSleeping();
			((MonoBehaviour)this).StartCoroutine(RevealZombie());
		}
		character.isZombie = true;
		((MonoBehaviour)this).StartCoroutine(ZombieGrunts());
	}

	private IEnumerator ZombieGrunts()
	{
		while (true)
		{
			if (!((MonoBehaviourPun)this).photonView.IsMine)
			{
				yield return null;
				continue;
			}
			if (currentState != State.Dead && currentState != State.Sleeping)
			{
				float num = Random.Range(zombieGruntWaitTimeMinMax.x, zombieGruntWaitTimeMinMax.y);
				yield return (object)new WaitForSeconds(num);
				((MonoBehaviourPun)this).photonView.RPC("RPC_PlaySFX", (RpcTarget)0, new object[1] { 0 });
			}
			yield return null;
		}
	}

	[PunRPC]
	private void RPC_PlaySFX(int index)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (isMushroomMan)
		{
			return;
		}
		switch (index)
		{
		case 0:
			gruntSFX.PlayFromSource(character.Center, gruntSource);
			break;
		case 1:
			knockoutSFX.Play(character.Center);
			break;
		case 2:
		{
			SFX_Instance[] array = biteSFX;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Play(character.Center);
			}
			break;
		}
		}
	}

	private void InitMushroomVisuals()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		mushroomGrowTimes.Clear();
		foreach (GameObject mushroomVisual in mushroomVisuals)
		{
			mushroomGrowTimes.Add(Random.Range(minMaxMushroomGrowTime.x, minMaxMushroomGrowTime.y));
			mushroomVisual.SetActive(true);
			mushroomVisual.transform.localScale = new Vector3(0.001f, 0.001f, 0.001f);
		}
	}

	private void ClearMushroomVisuals()
	{
		foreach (GameObject mushroomVisual in mushroomVisuals)
		{
			mushroomVisual.SetActive(false);
		}
	}

	[PunRPC]
	private void RPC_SetOutfit(bool hasSkirt)
	{
		wearingSkirt = hasSkirt;
		skirt.SetActive(hasSkirt);
		shorts.SetActive(!hasSkirt);
	}

	private IEnumerator AwakeRoutine()
	{
		yield return null;
		if (character.refs.customization.overridePhotonPlayer != null)
		{
			((Object)((Component)this).gameObject).name = $"Zombie [{character.refs.customization.overridePhotonPlayer.NickName} : {character.refs.customization.overridePhotonPlayer.ActorNumber}]";
		}
		else
		{
			((Object)((Component)this).gameObject).name = "Zombie (NPC)";
			bool flag = Util.Coinflip();
			((MonoBehaviourPun)this).photonView.RPC("RPC_SetOutfit", (RpcTarget)0, new object[1] { flag });
		}
		SetZombieEyes();
	}

	private void SetZombieEyes()
	{
		CustomizationRefs refs = character.refs.customization.refs;
		for (int i = 0; i < refs.EyeRenderers.Length; i++)
		{
			refs.EyeRenderers[i].material.SetTexture(CharacterCustomization.MainTex, zombieEyeTexture);
		}
	}

	[PunRPC]
	public void RPC_Arise(int sourceCharacterPhotonID)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		PhotonView photonView = PhotonNetwork.GetPhotonView(sourceCharacterPhotonID);
		if ((Object)(object)photonView == (Object)null)
		{
			return;
		}
		isNPCZombie = false;
		spawnedFromCharacter = ((Component)photonView).GetComponent<Character>();
		Bodypart[] componentsInChildren = ((Component)((Component)this).transform).GetComponentsInChildren<Bodypart>();
		foreach (Bodypart bodypart in componentsInChildren)
		{
			Bodypart bodypart2 = spawnedFromCharacter.GetBodypart(bodypart.partType);
			if (!((Object)(object)bodypart2 == (Object)null))
			{
				bodypart.Rig.MovePosition(bodypart2.Rig.position);
				bodypart.Rig.MoveRotation(bodypart2.Rig.rotation);
			}
		}
		character.data.currentRagdollControll = 0f;
		((Object)((Component)this).gameObject).name = $"Zombie [{photonView.Owner.NickName} : {photonView.Owner.ActorNumber}]";
		character.refs.customization.overridePhotonPlayer = ((MonoBehaviourPun)spawnedFromCharacter).photonView.Owner;
		spawnedFromCharacter.FinishZombifying();
		currentState = State.WakingUp;
		SetMushroomMan();
	}

	private void CalcVars()
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		sinceLookForTarget += Time.deltaTime;
		bool flag = Object.op_Implicit((Object)(object)currentTarget) && CanSeeTarget(currentTarget);
		if (Object.op_Implicit((Object)(object)currentTarget))
		{
			if (!flag)
			{
				sinceSeenTarget += Time.deltaTime;
			}
			else
			{
				sinceSeenTarget = 0f;
			}
		}
		else
		{
			sinceSeenTarget = 0f;
		}
		if (Object.op_Implicit((Object)(object)currentTarget))
		{
			distanceToTarget = Vector3.Distance(character.Center, currentTarget.Center);
		}
	}

	private bool CanSeeTarget(Character currentTarget)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)currentTarget == (Object)null)
		{
			return false;
		}
		RaycastHit val = HelperFunctions.LineCheck(character.Head, currentTarget.Center + Random.insideUnitSphere * 0.5f, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
		return (Object)(object)val.transform == (Object)null;
	}

	private void FixedUpdate()
	{
	}

	private void Update()
	{
		if (mushroomsGrowing)
		{
			UpdateMushroomGrowth();
		}
		if (view.IsMine)
		{
			if (Object.op_Implicit((Object)(object)spawnedFromCharacter) && !spawnedFromCharacter.data.dead)
			{
				PhotonNetwork.Destroy(((Component)this).gameObject);
				return;
			}
			ResetInput();
			CalcVars();
			ValidateTarget();
			switch (currentState)
			{
			case State.Sleeping:
				DoSleeping();
				break;
			case State.WakingUp:
				DoWakingUp();
				break;
			case State.Idle:
				DoIdle();
				break;
			case State.Chasing:
				DoChasing();
				break;
			case State.Lunging:
				DoLunging();
				break;
			case State.LungeRecovery:
				DoLungeRecovery();
				break;
			case State.Dead:
				character.data.passedOut = true;
				character.data.fallSeconds = 10f;
				break;
			}
		}
		else if (currentState == State.Dead || currentState == State.Sleeping)
		{
			character.data.passedOut = true;
		}
		else if (currentState == State.WakingUp)
		{
			DoWakingUp();
		}
		UpdateMouth();
		biteColliderObject.SetActive(currentState == State.Lunging);
	}

	private void UpdateMushroomGrowth()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		for (int i = 0; i < mushroomVisuals.Count; i++)
		{
			GameObject val = mushroomVisuals[i];
			if (val.transform.localScale.x < 1f)
			{
				float num = mushroomGrowTimes[i];
				val.transform.localScale = Vector3.MoveTowards(val.transform.localScale, Vector3.one, 1f / num * Time.deltaTime);
				flag = true;
			}
		}
		if (!flag)
		{
			mushroomsGrowing = false;
		}
	}

	public void StartSleeping()
	{
		currentState = State.Sleeping;
	}

	public void HideAllRenderers()
	{
		character.refs.customization.HideAllRenderers();
		visible = false;
	}

	public IEnumerator RevealZombie()
	{
		character.refs.customization.HideAllRenderers();
		yield return (object)new WaitForSeconds(1f);
		if ((Object)(object)this != (Object)null)
		{
			FadeInRenderers();
		}
		visible = true;
	}

	private void DoSleeping()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		character.data.fallSeconds = 10f;
		if (!visible)
		{
			return;
		}
		foreach (Character allCharacter in Character.AllCharacters)
		{
			if (TargetIsValid(allCharacter))
			{
				float num = Vector3.Distance(character.Center, allCharacter.Center);
				float num2 = Vector3.Angle(allCharacter.refs.head.transform.forward, character.Center - allCharacter.refs.head.transform.position);
				if (num < distanceBeforeWakeup && num2 <= lookAngleBeforeWakeup && HasLineOfSight(allCharacter))
				{
					WakeUpFromSleep();
					break;
				}
			}
		}
	}

	private void WakeUpFromSleep()
	{
		character.data.fallSeconds = 0f;
		character.data.currentRagdollControll = 0f;
		character.refs.animations.ResetForceSpeed();
		character.refs.ragdoll.ToggleKinematic(enableKinematic: false);
		currentState = State.WakingUp;
	}

	private bool HasLineOfSight(Character otherCharacter)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		return !Physics.Linecast(otherCharacter.Center, character.Center + Vector3.up, LayerMask.op_Implicit(HelperFunctions.terrainMapMask));
	}

	private void FadeInRenderers()
	{
		character.refs.customization.ShowAllRenderers();
		SetMushroomMan();
		for (int i = 0; i < character.refs.customization.refs.AllRenderers.Length; i++)
		{
			for (int j = 0; j < character.refs.customization.refs.AllRenderers[i].materials.Length; j++)
			{
				character.refs.customization.refs.AllRenderers[i].materials[j].SetFloat("_Opacity", 0f);
				ShortcutExtensions.DOFloat(character.refs.customization.refs.AllRenderers[i].materials[j], 1f, "_Opacity", 1.5f);
			}
		}
	}

	private void SetMushroomMan()
	{
		if (isMushroomMan)
		{
			character.refs.customization.refs.SetMushroomMan(active: true);
			character.refs.animator.runtimeAnimatorController = animatorMushroomMan;
			ClearMushroomVisuals();
			character.refs.customization.refs.sashRenderer.enabled = false;
			character.refs.customization.refs.medalRenderer.enabled = false;
			for (int i = 0; i < character.refs.customization.refs.skeletonRenderer.materials.Length; i++)
			{
				character.refs.customization.refs.skeletonRenderer.materials[i].SetFloat("_Opacity", 0f);
				ShortcutExtensions.DOFloat(character.refs.customization.refs.skeletonRenderer.materials[i], 1f, "_Opacity", 1.5f);
			}
		}
	}

	private void ValidateTarget()
	{
		if (Object.op_Implicit((Object)(object)currentTarget) && !TargetIsValid(currentTarget))
		{
			currentTarget = null;
		}
	}

	private void StartIdle()
	{
		if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			((MonoBehaviourPun)this).photonView.RPC("RPC_PlaySFX", (RpcTarget)0, new object[1] { 0 });
		}
		currentState = State.Idle;
	}

	private void DoIdle()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		idledFor += Time.deltaTime;
		if (!(idledFor > 2f))
		{
			return;
		}
		TryLookForTarget();
		if (Object.op_Implicit((Object)(object)currentTarget))
		{
			LookAt(currentTarget.Head);
			if ((distanceToTarget >= distanceBeforeChase || timeSpentAwake > 2f) && HasLineOfSight(currentTarget))
			{
				StartChasing();
			}
		}
	}

	private void StartLunging()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)currentTarget == (Object)null))
		{
			lungeTargetForward = character.Center + (currentTarget.Head - character.Center) * 100f;
			character.input.jumpWasPressed = true;
			currentState = State.Lunging;
			timeSpentLunging = 0f;
		}
	}

	private void DoLungeRecovery()
	{
		if (!(character.data.fallSeconds > 0f) && !character.data.passedOut && !character.data.fullyPassedOut)
		{
			timeSpentRecoveringFromLunge += Time.deltaTime;
			if (timeSpentRecoveringFromLunge >= lungeRecoveryTime)
			{
				timeSpentRecoveringFromLunge = 0f;
				StartChasing();
			}
		}
	}

	private void DoLunging()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		WalkTowards(lungeTargetForward, 1.2f, tryClimb: false, tryJump: false, forceSprint: true);
		timeSpentLunging += Time.deltaTime;
		if (timeSpentLunging >= lungeTime)
		{
			timeSpentLunging = 0f;
			currentState = State.LungeRecovery;
			character.Fall(3f);
			PushState();
		}
	}

	private void DoWakingUp()
	{
		character.data.passedOut = true;
		character.data.currentRagdollControll = 0f;
		if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			timeSpentWakingUp += Time.deltaTime;
			if (timeSpentWakingUp >= initialWakeUpTime)
			{
				timeSpentWakingUp = 0f;
				character.data.passedOut = false;
				StartIdle();
			}
		}
	}

	private void StartChasing()
	{
		timeSpentChasing = 0f;
		currentState = State.Chasing;
	}

	private void DoChasing()
	{
		timeSpentChasing += Time.deltaTime;
		TryLookForTarget();
		if ((Object)(object)currentTarget != (Object)null)
		{
			Chase();
			TryLunge();
			VerifyTarget();
		}
	}

	private void VerifyTarget()
	{
		if (!((Object)(object)currentTarget == (Object)null) && !TargetIsValid(currentTarget))
		{
			SetCurrentTarget(null);
		}
	}

	private void Chase()
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (character.data.isClimbing)
		{
			ClimbTowards(currentTarget.Head, 1f);
			if (currentTarget.Center.y < character.Center.y)
			{
				RaycastHit val = HelperFunctions.LineCheck(character.Center, currentTarget.Center, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
				if (!Object.op_Implicit((Object)(object)val.transform))
				{
					character.refs.climbing.StopClimbing();
				}
			}
		}
		else
		{
			WalkTowards(currentTarget.Head, 1f);
		}
	}

	private void TryLunge()
	{
		if (currentState == State.Chasing && readyToSprint && character.data.isGrounded && character.input.sprintIsPressed && distanceToTarget <= zombieLungeDistance && CanSeeTarget(currentTarget))
		{
			StartLunging();
		}
	}

	private void ResetInput()
	{
		character.input.ResetInput();
	}

	private void ClimbTowards(Vector3 targetPos, float mult)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		LookAt(targetPos);
		float num = Mathf.Clamp(character.GetBodypart(BodypartType.Torso).transform.InverseTransformPoint(targetPos).x * 0.25f, -1f, 1f);
		character.input.movementInput = new Vector2(num, mult);
		character.data.currentStamina = 1f;
	}

	private void SetSprint(bool sprinting)
	{
		character.input.sprintIsPressed = sprinting;
		if (sprinting != character.data.isSprinting)
		{
			character.data.isSprinting = sprinting;
			PushState();
		}
	}

	private void WalkTowards(Vector3 targetPos, float mult, bool tryClimb = true, bool tryJump = true, bool forceSprint = false)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		float num = HelperFunctions.FlatDistance(character.Center, targetPos);
		if (Vector3.Distance(character.Center, targetPos) < 5f && num < 1.5f)
		{
			mult *= 0f;
		}
		character.input.movementInput = new Vector2(0f, mult);
		SetSprint(forceSprint || (readyToSprint && distanceToTarget < zombieSprintDistance && CanSeeTarget(currentTarget)));
		if (character.input.sprintIsPressed)
		{
			LookAt(targetPos);
		}
		else
		{
			LookAt(targetPos);
		}
		if (tryClimb)
		{
			character.refs.climbing.TryClimb();
		}
		if (tryJump)
		{
			RaycastHit val = HelperFunctions.LineCheck(character.Center, character.Center + Vector3.down * 3f, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
			if ((Object)(object)val.transform == (Object)null)
			{
				SetSprint(sprinting: false);
				character.input.jumpWasPressed = true;
			}
		}
	}

	private void LookAt(Vector3 lookAtPos)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		character.data.lookValues = Vector2.op_Implicit(HelperFunctions.DirectionToLook(lookAtPos - character.Head));
	}

	private void TryLookForTarget()
	{
		if (!(sinceLookForTarget < 10f))
		{
			Character closestCharacter = GetClosestCharacter(null);
			SetCurrentTarget(closestCharacter);
			sinceLookForTarget = 0f;
		}
	}

	private bool TargetIsValid(Character target)
	{
		if (target.isBot)
		{
			return false;
		}
		if (target.data.dead || target.data.fullyPassedOut)
		{
			return false;
		}
		return true;
	}

	private Character GetClosestCharacter(Character ignoredCharacter)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		List<Character> allCharacters = Character.AllCharacters;
		Character character = null;
		float num = float.MaxValue;
		foreach (Character item in allCharacters)
		{
			if (!((Object)(object)item == (Object)(object)ignoredCharacter) && TargetIsValid(item))
			{
				float num2 = Vector3.Distance(item.Center, this.character.Center);
				if ((Object)(object)character == (Object)null || num2 < num)
				{
					character = item;
					num = num2;
				}
			}
		}
		return character;
	}

	private void PushState()
	{
		if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			((MonoBehaviourPun)this).photonView.RPC("RPC_SyncState", (RpcTarget)1, new object[4]
			{
				(int)currentState,
				character.data.isSprinting,
				character.data.fallSeconds,
				character.data.passedOut
			});
		}
	}

	[PunRPC]
	private void RPC_SyncState(int state, bool isSprinting, float fallSeconds, bool passedOut)
	{
		currentState = (State)state;
		character.data.isSprinting = isSprinting;
		character.data.fallSeconds = fallSeconds;
		character.data.passedOut = passedOut;
	}

	private void TestCharacterFell(Character c, float time)
	{
		if (view.IsMine && (Object)(object)c == (Object)(object)character && currentState != State.Dead)
		{
			if (currentState != State.Lunging && currentState != State.LungeRecovery)
			{
				((MonoBehaviourPun)this).photonView.RPC("RPC_PlaySFX", (RpcTarget)0, new object[1] { 1 });
			}
			if (timeSpentAwake > lifetime)
			{
				Die();
			}
			else if (currentState != State.LungeRecovery)
			{
				timeSpentLunging = 0f;
				currentState = State.LungeRecovery;
				character.data.fallSeconds = 3f;
				PushState();
			}
		}
	}

	private void Die()
	{
		currentState = State.Dead;
	}

	private void TestCharacterPassedOut(Character c)
	{
		if (view.IsMine && (Object)(object)c == (Object)(object)character && currentState != State.Dead)
		{
			if (currentState != State.Lunging)
			{
				((MonoBehaviourPun)this).photonView.RPC("RPC_PlaySFX", (RpcTarget)0, new object[1] { 1 });
			}
			if (timeSpentAwake > lifetime)
			{
				Die();
				return;
			}
			timeSpentLunging = 0f;
			currentState = State.LungeRecovery;
		}
	}

	public override void OnPlayerEnteredRoom(Player newPlayer)
	{
		if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			PushState();
			((MonoBehaviourPun)this).photonView.RPC("RPC_SetOutfit", newPlayer, new object[1] { wearingSkirt });
		}
	}

	private void UpdateMouth()
	{
		if (currentState == State.Lunging)
		{
			animatedMouth.mouthRenderer.material.SetInt("_UseTalkSprites", 1);
			animatedMouth.mouthRenderer.material.SetTexture("_TalkSprite", (Texture)(object)animatedMouth.mouthTextures[^1]);
		}
		else
		{
			animatedMouth.mouthRenderer.material.SetInt("_UseTalkSprites", 0);
		}
	}

	public void OnBitCharacter(Character c)
	{
		character.Fall(8f);
		if (c.IsLocal)
		{
			if (currentState != State.Lunging)
			{
				((MonoBehaviourPun)this).photonView.RPC("RPC_PlaySFX", (RpcTarget)0, new object[1] { 2 });
			}
			Singleton<AchievementManager>.Instance.SetRunBasedInt(RUNBASEDVALUETYPE.BitByZombie, 1);
		}
	}

	public void DestroyZombie()
	{
		if (!((MonoBehaviourPun)this).photonView.IsMine)
		{
			return;
		}
		if (currentState == State.Dead)
		{
			((MonoBehaviourPun)this).photonView.RPC("RPC_SpawnSkelly", (RpcTarget)0, Array.Empty<object>());
			if (Object.op_Implicit((Object)(object)spawner))
			{
				Object.Destroy((Object)(object)((Component)spawner).gameObject);
			}
			PhotonNetwork.Destroy(((Component)this).gameObject);
		}
		else
		{
			PhotonNetwork.Destroy(((Component)this).gameObject);
		}
	}

	[PunRPC]
	private void RPC_SpawnSkelly()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		((GameObject)Object.Instantiate(Resources.Load("Skeleton"))).GetComponent<Skelleton>().SpawnSkelly(character);
	}

	public bool ReadyToDisable()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (currentState == State.Dead && timeDiedAt + 10f < Time.time)
		{
			return true;
		}
		bool flag = false;
		bool flag2 = false;
		foreach (Character allCharacter in Character.AllCharacters)
		{
			float num = Vector3.Distance(allCharacter.Center, character.Center);
			if (num <= 100f)
			{
				flag2 = true;
			}
			if (num <= distanceToEnable + 5f)
			{
				flag = true;
			}
		}
		if (!flag2)
		{
			return true;
		}
		if (currentState != State.Dead && currentState != State.Sleeping)
		{
			return false;
		}
		return !flag;
	}

	public MushroomZombie()
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
	}
}
