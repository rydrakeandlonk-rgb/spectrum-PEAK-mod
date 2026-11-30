using System;
using Peak.Afflictions;
using Peak.Math;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class Mob : MonoBehaviourPunCallbacks
{
	internal enum MobState
	{
		RigidbodyControlled,
		Walking,
		Flipping,
		Dead
	}

	private MobItem _mobItem;

	public float movementSpeed = 5f;

	public float turnRate = 300f;

	public float aggroDistance = 5f;

	[SerializeField]
	[Range(0f, 10f)]
	private float targetSwitchCooldown = 5f;

	[SerializeField]
	[Range(0f, 5f)]
	private float targetCheckCooldown = 2f;

	public float closeToTargetFactor = 1f;

	public float overShootFactor = 1f;

	[SerializeField]
	public float distanceToTarget;

	public float closestDistance;

	public float attackStartDistance = 2.5f;

	public float attackDistance = 1.5f;

	[SerializeField]
	private float attackCooldown = 2f;

	[Range(0f, 10f)]
	[SerializeField]
	private float postAttackRest;

	[SerializeField]
	private float whiffRefund = 0.5f;

	public float maxVelocityToStartFlipping = 5f;

	public float minTimeToStartFlipping = 1f;

	public float maxStandingAngle = 70f;

	public float moveTimeBeforeAttack;

	private Vector3 juicedViewForward;

	private Vector3 viewForwardSpringVelocity;

	private Vector3 juicedViewUp;

	private Vector3 viewUpSpringVelocity;

	public float spring = 35f;

	public float drag = 15f;

	public float attackTime = 1f;

	public float attackAngle = 180f;

	public Transform mesh;

	public Animator anim;

	public Transform visuals;

	public float sleepDistance = 50f;

	public bool sleeping;

	[SerializeField]
	private MobState _mobState;

	protected Rigidbody rig;

	[SerializeField]
	private bool attacking;

	private float _timeLastSwitchedTarget;

	private float _timeLastCheckedForTarget;

	private float _timeLastAttacked;

	private float _timeSpawned;

	private Vector3 targetPos;

	private float untilNextPatrolPos;

	private Vector3 patrolPos;

	private float lastStartedFlipping;

	private static readonly int WALKSPEED = Animator.StringToHash("WalkSpeed");

	public bool hasBrain = true;

	private Vector3 startPos;

	private Vector3 startUp;

	private float lerpedWalkSpeed;

	private float fallTick;

	[SerializeField]
	internal bool forceNoMovement;

	[SerializeField]
	private float inRangeForAttackTime;

	[SerializeField]
	private Character _targetChar;

	private float startFlippingTick;

	private Vector3 normal;

	private bool hitGround = true;

	private float lastFell;

	private RaycastHit groundCheckHitWalking;

	private RaycastHit groundCheckHitDown;

	private Vector3 lastPos;

	private float timeSpentWalking;

	public Character forcedCharacterTarget { get; private set; }

	private bool InTargetingCooldown => Time.time < Mathf.Max(_timeLastCheckedForTarget + targetCheckCooldown, _timeLastSwitchedTarget + targetSwitchCooldown);

	private bool IsResting => Time.time < _timeLastAttacked + postAttackRest;

	private bool IsInAttackCooldown
	{
		get
		{
			if (Time.time < _timeLastAttacked + attackCooldown)
			{
				return timeSpentWalking >= moveTimeBeforeAttack;
			}
			return false;
		}
	}

	internal MobState mobState
	{
		get
		{
			return _mobState;
		}
		set
		{
			if (_mobState != value)
			{
				_mobState = value;
				if (value == MobState.Flipping)
				{
					lastStartedFlipping = Time.time;
				}
				if (((MonoBehaviourPun)this).photonView.IsMine)
				{
					((MonoBehaviourPun)this).photonView.RPC("RPC_SyncMobState", (RpcTarget)1, new object[1] { (int)value });
				}
			}
		}
	}

	private bool dead => mobState == MobState.Dead;

	private Character targetChar
	{
		get
		{
			return _targetChar;
		}
		set
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			if (!((Object)(object)value == (Object)(object)_targetChar))
			{
				if (value != null)
				{
					_timeLastSwitchedTarget = Time.time;
				}
				_targetChar = value;
				if (((MonoBehaviourPun)this).photonView.IsMine)
				{
					int num = (((Object)(object)value == (Object)null) ? (-1) : ((MonoBehaviourPun)value).photonView.ViewID);
					((MonoBehaviourPun)this).photonView.RPC("RPC_SyncTargetCharacter", (RpcTarget)1, new object[1] { num });
				}
				GetTargetPos();
			}
		}
	}

	public void SetForcedTarget(Character character)
	{
		forcedCharacterTarget = character;
	}

	public override void OnPlayerEnteredRoom(Player newPlayer)
	{
		if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			((MonoBehaviourPun)this).photonView.RPC("RPC_SyncMobState", newPlayer, new object[1] { (int)mobState });
		}
	}

	[PunRPC]
	protected void RPC_SyncMobState(int newMobState)
	{
		mobState = (MobState)newMobState;
	}

	private void Awake()
	{
		rig = ((Component)this).GetComponent<Rigidbody>();
		_mobItem = ((Component)this).GetComponent<MobItem>();
	}

	private void Start()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		_timeSpawned = Time.time;
		_timeLastAttacked = _timeSpawned + attackCooldown + postAttackRest;
		juicedViewForward = ((Component)this).transform.forward;
		juicedViewUp = ((Component)this).transform.up;
		normal = ((Component)this).transform.up;
		ResetPatrolCounter();
		GetNewPatrolPos();
		startPos = ((Component)this).transform.position;
		lastPos = ((Component)this).transform.position;
		startUp = ((Component)this).transform.up;
		MobManager.instance.Register(this);
	}

	public void OnDestroy()
	{
		if ((Object)(object)MobManager.instance != (Object)null)
		{
			MobManager.instance.Unregister(this);
		}
	}

	private void GetNewPatrolPos()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		Vector3 onUnitSphere = Random.onUnitSphere;
		Vector3 val = startPos + startUp * 1f;
		RaycastHit val2 = HelperFunctions.LineCheck(val, val + onUnitSphere * 15f, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
		if (Object.op_Implicit((Object)(object)val2.transform))
		{
			patrolPos = val2.point;
		}
		else
		{
			untilNextPatrolPos = 0f;
		}
	}

	private void ResetPatrolCounter()
	{
		untilNextPatrolPos = Random.Range(0.5f, 5f);
	}

	protected virtual void Update()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (sleeping)
		{
			return;
		}
		if (dead)
		{
			HandleDeath();
		}
		else
		{
			if (Time.time - _timeSpawned < 0.2f || !hasBrain)
			{
				return;
			}
			UpdateAnimation();
			GetTargetPos();
			CalcVars();
			if (((MonoBehaviourPun)this).photonView.IsMine)
			{
				if (forceNoMovement)
				{
					Attacking();
					Targeting();
					return;
				}
				if (mobState == MobState.Walking)
				{
					Attacking();
					Targeting();
					Patrol();
				}
			}
			else if (forceNoMovement || mobState == MobState.Walking)
			{
				Attacking();
			}
			if (!forceNoMovement)
			{
				JiggleViewTowardsTransform();
			}
		}
	}

	public void UpdateAnimation()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		lerpedWalkSpeed = Mathf.Lerp(lerpedWalkSpeed, Vector3.Distance(((Component)this).transform.position, lastPos) / Time.fixedDeltaTime, 5f * Time.deltaTime);
		anim.SetFloat(WALKSPEED, (mobState == MobState.Walking) ? lerpedWalkSpeed : 0f);
	}

	public void UpdateSleeping()
	{
		((Component)visuals).gameObject.SetActive(!sleeping);
		if (((Behaviour)anim).enabled && sleeping)
		{
			((Behaviour)anim).enabled = false;
		}
		else if (!((Behaviour)anim).enabled && !sleeping)
		{
			((Behaviour)anim).enabled = true;
		}
	}

	protected virtual void FixedUpdate()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		if (sleeping)
		{
			return;
		}
		if (mobState == MobState.Dead)
		{
			rig.constraints = (RigidbodyConstraints)0;
		}
		else
		{
			if (Time.time - _timeSpawned < 0.2f)
			{
				return;
			}
			DoGroundRaycast();
			lastPos = ((Component)this).transform.position;
			if (forceNoMovement)
			{
				rig.constraints = (RigidbodyConstraints)0;
				return;
			}
			if (!((MonoBehaviourPun)this).photonView.IsMine)
			{
				rig.constraints = (RigidbodyConstraints)0;
				return;
			}
			if (mobState == MobState.RigidbodyControlled)
			{
				rig.constraints = (RigidbodyConstraints)0;
				fallTick = 0f;
				TestStartFlippingMyself();
				return;
			}
			rig.angularVelocity = Vector3.zero;
			rig.linearVelocity = Vector3.zero;
			rig.constraints = (RigidbodyConstraints)112;
			if (mobState == MobState.Walking)
			{
				Movement();
				GroundSnapping();
				SetRotationWalking();
				TestFalling();
			}
			else if (mobState == MobState.Flipping)
			{
				SetRotationFlipping();
				if (hitGround && Time.time - lastStartedFlipping > 1f)
				{
					mobState = MobState.Walking;
				}
			}
		}
	}

	protected virtual void LateUpdate()
	{
		if (!(Time.time - _timeSpawned < 0.2f) && mobState == MobState.Walking)
		{
			VisualSnapping();
		}
	}

	private void HandleDeath()
	{
		anim.SetBool("Cooked", true);
	}

	private void TestFalling()
	{
		if (!hitGround)
		{
			fallTick += Time.fixedDeltaTime;
			if (fallTick > 0.5f)
			{
				lastFell = Time.time;
				mobState = MobState.RigidbodyControlled;
			}
		}
		else
		{
			fallTick = 0f;
		}
	}

	private bool TargetWithinAngle()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (!Object.op_Implicit((Object)(object)targetChar))
		{
			return false;
		}
		Vector3 val = ((Component)this).transform.forward + Vector3.up;
		Vector3 normalized = val.normalized;
		val = targetChar.Center - ((Component)this).transform.position;
		return Vector3.Angle(normalized, val.normalized) < attackAngle;
	}

	private void Attacking()
	{
		if (Object.op_Implicit((Object)(object)targetChar))
		{
			if (!attacking)
			{
				if (distanceToTarget < attackStartDistance && TargetWithinAngle() && !IsInAttackCooldown && !IsResting && ((MonoBehaviourPun)this).photonView.IsMine)
				{
					((MonoBehaviourPun)this).photonView.RPC("RPC_StartAttack", (RpcTarget)0, Array.Empty<object>());
				}
				inRangeForAttackTime = 0f;
			}
			if (!attacking)
			{
				return;
			}
			if (inRangeForAttackTime == 0f)
			{
				anim.SetTrigger("Attack");
			}
			inRangeForAttackTime += Time.deltaTime;
			if (inRangeForAttackTime > attackTime)
			{
				if (distanceToTarget < attackDistance && TargetWithinAngle())
				{
					InflictAttack(targetChar);
					_timeLastAttacked = Time.time;
				}
				else
				{
					_timeLastAttacked = Time.time - whiffRefund;
				}
				attacking = false;
			}
		}
		else
		{
			inRangeForAttackTime = 0f;
		}
	}

	[PunRPC]
	protected void RPC_StartAttack()
	{
		attacking = true;
	}

	[PunRPC]
	protected void RPC_SyncTargetCharacter(int viewID)
	{
		if (viewID == -1)
		{
			targetChar = null;
			return;
		}
		PhotonView val = PhotonView.Find(viewID);
		Character character = default;
		if (Object.op_Implicit((Object)(object)val) && ((Component)val).TryGetComponent<Character>(ref character))
		{
			targetChar = character;
		}
	}

	protected virtual void InflictAttack(Character character)
	{
	}

	private void Targeting()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		if (InTargetingCooldown || (attacking && (Object)(object)targetChar != (Object)null))
		{
			return;
		}
		_timeLastCheckedForTarget = Time.time;
		Character character = null;
		float num = aggroDistance;
		foreach (Character allCharacter in Character.AllCharacters)
		{
			if (!allCharacter.data.fullyConscious || !TargetValid(allCharacter))
			{
				continue;
			}
			float num2 = Vector3.Distance(((Component)this).transform.position, allCharacter.Center);
			if (num2 < num && (!((Object)(object)forcedCharacterTarget != (Object)null) || !((Object)(object)allCharacter != (Object)(object)forcedCharacterTarget)) && !allCharacter.refs.afflictions.HasAfflictionType(Affliction.AfflictionType.PoisonOverTime, out var _))
			{
				RaycastHit val = HelperFunctions.LineCheck(Center(), allCharacter.Center, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
				if (!Object.op_Implicit((Object)(object)val.transform))
				{
					num = num2;
					character = allCharacter;
				}
			}
		}
		targetChar = character;
	}

	protected virtual bool TargetValid(Character target)
	{
		return true;
	}

	private void JiggleViewTowardsTransform()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		viewForwardSpringVelocity = FRILerp.Lerp(viewForwardSpringVelocity, (((Component)this).transform.forward - juicedViewForward) * spring, drag);
		viewUpSpringVelocity = FRILerp.Lerp(viewUpSpringVelocity, (((Component)this).transform.up - juicedViewUp) * spring, drag);
		juicedViewForward += viewForwardSpringVelocity * Time.deltaTime;
		juicedViewUp += viewUpSpringVelocity * Time.deltaTime;
		if (juicedViewForward.NearZero())
		{
			juicedViewForward = ((Component)this).transform.forward;
		}
		if (juicedViewUp.NearZero())
		{
			juicedViewUp = ((Component)this).transform.up;
		}
		Quaternion rotation = Quaternion.LookRotation(juicedViewForward.normalized, juicedViewUp.normalized);
		mesh.rotation = rotation;
	}

	private void Patrol()
	{
		untilNextPatrolPos -= Time.deltaTime * Mathf.Lerp(30f, 1f, overShootFactor);
		if (untilNextPatrolPos <= 0f)
		{
			ResetPatrolCounter();
			GetNewPatrolPos();
		}
	}

	private void CalcVars()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		distanceToTarget = Vector3.Distance(((Component)this).transform.position, targetPos);
		if (distanceToTarget < closestDistance)
		{
			closestDistance = distanceToTarget;
		}
		Mathf.Clamp01(distanceToTarget - closestDistance);
		overShootFactor = 1f;
		if (TargetWithinAngle())
		{
			closeToTargetFactor = Mathf.InverseLerp(1.2f, 1.5f, distanceToTarget);
		}
		else
		{
			closeToTargetFactor = 1f;
		}
	}

	private void SetRotationWalking()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (!IsResting)
		{
			Vector3 val = targetPos - ((Component)this).transform.position;
			val = Vector3.ProjectOnPlane(val, normal);
			Quaternion val2 = ((val.sqrMagnitude > 0.01f) ? Quaternion.LookRotation(val.normalized, normal) : ((Component)this).transform.rotation);
			((Component)this).transform.rotation = Quaternion.RotateTowards(((Component)this).transform.rotation, val2, turnRate * Time.deltaTime * overShootFactor);
		}
	}

	private void SetRotationFlipping()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Vector3 up = Vector3.up;
		if (Object.op_Implicit((Object)(object)groundCheckHitDown.collider))
		{
			up = groundCheckHitDown.normal;
		}
		((Component)this).transform.up = Vector3.Slerp(((Component)this).transform.up, up, 8f * Time.fixedDeltaTime);
	}

	private void TestStartFlippingMyself()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (Time.time - lastFell > 0.5f)
		{
			Vector3 linearVelocity = rig.linearVelocity;
			if (linearVelocity.magnitude < maxVelocityToStartFlipping)
			{
				startFlippingTick += Time.fixedDeltaTime;
				if (startFlippingTick > minTimeToStartFlipping)
				{
					mobState = MobState.Flipping;
				}
				return;
			}
		}
		startFlippingTick = 0f;
	}

	private Vector3 GetTargetPos()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Vector3 center = patrolPos;
		if (Object.op_Implicit((Object)(object)targetChar))
		{
			center = targetChar.Center;
		}
		if (!targetPos.Same(center, 0.1f))
		{
			targetPos = center;
			closestDistance = float.PositiveInfinity;
		}
		return targetPos;
	}

	private bool DoGroundRaycast()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		hitGround = false;
		Vector3 position = ((Component)this).transform.position;
		groundCheckHitWalking = HelperFunctions.LineCheck(lastPos, position, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
		groundCheckHitDown = HelperFunctions.LineCheck(position, position + Vector3.down * 2f, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
		if (!Object.op_Implicit((Object)(object)groundCheckHitWalking.transform))
		{
			groundCheckHitWalking = HelperFunctions.LineCheck(Center(), Under(), HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
		}
		if (Object.op_Implicit((Object)(object)groundCheckHitWalking.transform))
		{
			Vector3 val = groundCheckHitWalking.normal;
			if (Vector3.Angle(val, Vector3.up) < maxStandingAngle)
			{
				normal = val;
				hitGround = true;
				return true;
			}
		}
		return false;
	}

	private void GroundSnapping()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)groundCheckHitWalking.transform))
		{
			rig.MovePosition(groundCheckHitWalking.point);
		}
	}

	private void VisualSnapping()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)groundCheckHitWalking.transform))
		{
			((Component)visuals).transform.position = groundCheckHitWalking.point;
		}
		else
		{
			((Component)visuals).transform.localPosition = Vector3.zero;
		}
	}

	private Vector3 Under()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		return ((Component)this).transform.position - normal * 1f;
	}

	private Vector3 Center()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		return ((Component)this).transform.position + normal * 0.2f;
	}

	private void Movement()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (IsResting)
		{
			timeSpentWalking = 0f;
			return;
		}
		Vector3 val = ((Component)this).transform.forward * movementSpeed * Time.deltaTime * overShootFactor * closeToTargetFactor;
		Transform transform = ((Component)this).transform;
		transform.position += val;
		timeSpentWalking += Time.deltaTime;
	}

	public bool IsNearCharacter()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		foreach (Character allCharacter in Character.AllCharacters)
		{
			if ((Object)(object)allCharacter != (Object)null && Vector3.Distance(Center(), allCharacter.Center) < sleepDistance)
			{
				return true;
			}
		}
		return false;
	}

	public void TestSleepMode()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (sleeping)
		{
			if (IsNearCharacter())
			{
				sleeping = false;
				UpdateSleeping();
			}
		}
		else if ((mobState == MobState.Walking || !hasBrain) && (!Object.op_Implicit((Object)(object)_mobItem) || _mobItem.itemState == ItemState.Ground))
		{
			Vector3 linearVelocity = rig.linearVelocity;
			if (linearVelocity.magnitude < 1f && !IsNearCharacter())
			{
				sleeping = true;
				UpdateSleeping();
			}
		}
	}
}
