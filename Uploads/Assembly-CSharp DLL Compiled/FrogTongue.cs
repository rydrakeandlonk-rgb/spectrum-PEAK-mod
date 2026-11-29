using System;
using System.Collections;
using Photon.Pun;
using UnityEngine;

public class FrogTongue : Mob
{
	public enum FrogActionType
	{
		Reposition,
		Attack,
		JumpAway,
		LetGo,
		RepositionAndAttack
	}

	public MobItem mobItem;

	public Transform dragPoint;

	public AnimationCurve pullStrengthCurve;

	public Transform tongueEnd;

	public Transform tongueRotation;

	public float maxDistance = 40f;

	public float maxAngle = 20f;

	public float dragForce = 100f;

	public float liftDragForce = 100f;

	public float extraDragOther = 0.95f;

	public float extraDragLetGo = 0.1f;

	public float launchForce = 10f;

	public float liftForce = 1000f;

	public float maxScoutHookTime = 2f;

	public float maxLiftDistance = 10f;

	public float stopPullFriendDistance = 5f;

	public float minRaycastDistance = 5f;

	public float jumpForwardForce = 100f;

	public float jumpUpwardForce = 100f;

	private float _currentDistance;

	private float _sinceFire;

	private float _tongueLength;

	private bool _isPulling;

	private Character _targetCharacter;

	private Rigidbody _targetRig;

	private Vector3 _targetPos;

	private Vector3 _startingPos;

	private Vector3 _rescuedCharacterStartingPos;

	public float checkFrequency = 1f;

	public float hopAwayCooldown = 1.5f;

	public float repositionCooldown = 3f;

	public float lickCooldown = 6f;

	public float throwCooldown = 2.5f;

	private float _checkTimer;

	private float _attackCheckTimer;

	public float leapAwayDistance = 10f;

	public float hopAwayYieldTime = 1f;

	public SFX_Instance[] lickSFX;

	public SFX_Instance[] dropSFX;

	public SFX_Instance tongueConnectSFX;

	public SFX_Instance tongueConnectSFXLocal;

	private bool t;

	private TagHandle _waterTag;

	public float floatForce = 100f;

	public float floatDrag = 2f;

	public float floatCastLength = 2f;

	public float globalFrogCooldown = 10f;

	public SFX_Instance splashSFX;

	private int AN_AIRBORNE = Animator.StringToHash("Airborne");

	private RaycastHit waterCastHit;

	private bool inWater;

	public float curRange;

	public float afterLetGoDragSeconds = 1f;

	private float afterLetGoDragTime;

	private bool _thrown;

	public override void OnEnable()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		((MonoBehaviourPunCallbacks)this).OnEnable();
		_tongueLength = 0f;
		_checkTimer = Random.value * checkFrequency;
		_isPulling = false;
		_targetCharacter = null;
		_targetRig = null;
		GlobalEvents.OnItemThrown = (Action<Item>)Delegate.Combine(GlobalEvents.OnItemThrown, new Action<Item>(OnItemThrown));
		_waterTag = TagHandle.GetExistingTag("Water");
	}

	public override void OnDisable()
	{
		((MonoBehaviourPunCallbacks)this).OnDisable();
		GlobalEvents.OnItemThrown = (Action<Item>)Delegate.Remove(GlobalEvents.OnItemThrown, new Action<Item>(OnItemThrown));
	}

	private void OnItemThrown(Item obj)
	{
		if ((Object)(object)obj == (Object)(object)mobItem && PhotonNetwork.IsMasterClient)
		{
			((MonoBehaviour)this).StartCoroutine(CheckThrowRoutine());
		}
		IEnumerator CheckThrowRoutine()
		{
			yield return (object)new WaitForFixedUpdate();
			yield return (object)new WaitForFixedUpdate();
			yield return (object)new WaitForFixedUpdate();
			Vector3 linearVelocity = rig.linearVelocity;
			if (linearVelocity.sqrMagnitude > 20f)
			{
				((MonoBehaviourPun)this).photonView.RPC("RPCA_FrogAction", (RpcTarget)0, new object[3]
				{
					((MonoBehaviourPun)mobItem.lastThrownCharacter).photonView,
					FrogActionType.RepositionAndAttack,
					Vector3.zero
				});
				_checkTimer = throwCooldown;
			}
		}
	}

	protected override void LateUpdate()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if (mobItem.itemState == ItemState.Ground)
		{
			if (Object.op_Implicit((Object)(object)_targetCharacter))
			{
				tongueRotation.LookAt(_targetCharacter.Center);
				tongueRotation.Rotate(90f, 0f, 0f);
				((Component)tongueEnd).transform.position = Vector3.Lerp(((Component)tongueEnd).transform.position, _targetCharacter.Center - tongueRotation.up * 0.5f, Mathf.Clamp01(_tongueLength));
			}
			else if (PhotonNetwork.IsMasterClient)
			{
				_checkTimer -= Time.deltaTime;
				_attackCheckTimer -= Time.deltaTime;
				if (_checkTimer < 0f)
				{
					CheckAllCharacters();
				}
			}
		}
		else
		{
			anim.SetBool(AN_AIRBORNE, true);
		}
	}

	public void CheckAllCharacters()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		Character[] array = Character.AllCharacters.ToArray();
		float num = float.MaxValue;
		float num2 = float.MaxValue;
		Character character = null;
		Character character2 = null;
		foreach (Character character3 in array)
		{
			if ((Object)(object)character3 == (Object)null)
			{
				continue;
			}
			float num3 = Vector3.Distance(((Component)this).transform.position, character3.Center);
			float num4 = Vector3.Angle(((Component)this).transform.forward, character3.Center - ((Component)this).transform.position);
			if (!(num3 > maxDistance))
			{
				if (num4 < num2)
				{
					num2 = num4;
					character2 = character3;
				}
				if (num3 < leapAwayDistance)
				{
					Vector3 val = ((Component)this).transform.position - character3.Center;
					val.y = 0f;
					((MonoBehaviourPun)this).photonView.RPC("RPCA_FrogAction", (RpcTarget)0, new object[3]
					{
						((MonoBehaviourPun)character3).photonView,
						FrogActionType.JumpAway,
						val.normalized
					});
					_checkTimer = hopAwayCooldown;
					return;
				}
				if (!(num4 > maxAngle) && num3 < num && !Physics.Linecast(dragPoint.position, character3.Center, LayerMask.op_Implicit(HelperFunctions.terrainMapMask)))
				{
					character = character3;
					num = num3;
				}
			}
		}
		if ((Object)(object)character != (Object)null && character.data.fallSeconds <= 0f && _attackCheckTimer <= 0f && character.data.lastFroggedTime + globalFrogCooldown < Time.time)
		{
			((MonoBehaviourPun)this).photonView.RPC("RPCA_FrogAction", (RpcTarget)0, new object[3]
			{
				((MonoBehaviourPun)character).photonView,
				FrogActionType.Attack,
				Vector3.zero
			});
			_checkTimer = hopAwayCooldown;
			_attackCheckTimer = lickCooldown;
		}
		else if ((Object)(object)character2 != (Object)null)
		{
			((MonoBehaviourPun)this).photonView.RPC("RPCA_FrogAction", (RpcTarget)0, new object[3]
			{
				((MonoBehaviourPun)character2).photonView,
				FrogActionType.Reposition,
				Vector3.zero
			});
			_checkTimer = repositionCooldown;
		}
		else
		{
			_checkTimer = checkFrequency;
		}
	}

	public void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.green;
		Gizmos.DrawWireSphere(((Component)this).transform.position + ((Component)this).transform.forward * maxDistance, 1f);
		Gizmos.DrawLine(((Component)this).transform.position, ((Component)this).transform.position + ((Component)this).transform.forward * maxDistance);
		Gizmos.DrawWireSphere(((Component)this).transform.position + Quaternion.Euler(0f, maxAngle, 0f) * ((Component)this).transform.forward * maxDistance, 1f);
		Gizmos.DrawLine(((Component)this).transform.position, ((Component)this).transform.position + Quaternion.Euler(0f, maxAngle, 0f) * ((Component)this).transform.forward * maxDistance);
		Gizmos.DrawWireSphere(((Component)this).transform.position + Quaternion.Euler(0f, 0f - maxAngle, 0f) * ((Component)this).transform.forward * maxDistance, 1f);
		Gizmos.DrawLine(((Component)this).transform.position, ((Component)this).transform.position + Quaternion.Euler(0f, 0f - maxAngle, 0f) * ((Component)this).transform.forward * maxDistance);
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(((Component)this).transform.position + ((Component)this).transform.forward * leapAwayDistance, 1f);
	}

	private void WaterRaycast()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = ((Component)this).transform.position + Vector3.up * 0.5f;
		waterCastHit = HelperFunctions.LineCheck(val, val + Vector3.down * floatCastLength, HelperFunctions.LayerType.Map, 0f, (QueryTriggerInteraction)1);
		if (Object.op_Implicit((Object)(object)waterCastHit.transform))
		{
			if (!inWater)
			{
				inWater = true;
				WaterZone componentInChildren = ((Component)waterCastHit.transform.parent).GetComponentInChildren<WaterZone>();
				Vector3 position = ((Component)this).transform.position;
				Vector3 linearVelocity = rig.linearVelocity;
				Vector3 pos = position + Vector3.ClampMagnitude(linearVelocity.normalized, 1f);
				componentInChildren.PlaySplash(pos);
				splashSFX.Play(pos);
			}
			if (((Component)waterCastHit.transform).gameObject.CompareTag(_waterTag))
			{
				rig.AddForce(Vector3.up * floatForce * (floatCastLength - waterCastHit.distance));
			}
			rig.linearDamping = floatDrag;
		}
		else
		{
			inWater = false;
			rig.linearDamping = 0f;
		}
	}

	protected override void FixedUpdate()
	{
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		if (mobItem.itemState != ItemState.Ground)
		{
			return;
		}
		WaterRaycast();
		_sinceFire += Time.fixedDeltaTime;
		if (!_isPulling && t)
		{
			t = false;
			for (int i = 0; i < dropSFX.Length; i++)
			{
				if (Object.op_Implicit((Object)(object)_targetRig))
				{
					dropSFX[i].Play(_targetRig.position);
				}
			}
		}
		if (!_isPulling)
		{
			return;
		}
		if (!t)
		{
			for (int j = 0; j < lickSFX.Length; j++)
			{
				if (Object.op_Implicit((Object)(object)_targetRig))
				{
					lickSFX[j].Play(_targetRig.position);
				}
			}
		}
		t = true;
		if (Object.op_Implicit((Object)(object)_targetCharacter))
		{
			_targetPos = _targetRig.position;
			if (_thrown)
			{
				Quaternion val = Quaternion.LookRotation(_targetCharacter.Center - ((Component)this).transform.position, Vector3.up);
				rig.MoveRotation(val);
			}
		}
		if (_sinceFire > 0.25f && Object.op_Implicit((Object)(object)_targetCharacter))
		{
			_targetCharacter.refs.movement.ApplyExtraDrag(extraDragOther, ignoreRagdoll: true);
			_targetCharacter.data.sinceGrounded = Mathf.Clamp(_targetCharacter.data.sinceGrounded, 0f, 1f);
			if (((MonoBehaviourPun)this).photonView.IsMine)
			{
				Vector3 val2 = dragPoint.position - _targetCharacter.Center;
				Vector3 normalized = val2.normalized;
				Vector3 val3 = Mathf.Clamp((dragPoint.position - _targetCharacter.Center).y, 0f, maxLiftDistance) * Vector3.up * liftDragForce;
				Vector3 val4 = dragForce * normalized;
				val4 *= pullStrengthCurve.Evaluate(Vector3.Distance(dragPoint.position, _targetCharacter.Center));
				_targetCharacter.AddForceToBodyPart(_targetRig, (val4 + val3) * 0.2f, val4 + val3);
			}
			if ((Vector3.Distance(dragPoint.position, _targetRig.position) < stopPullFriendDistance || _sinceFire > maxScoutHookTime) && ((MonoBehaviourPun)this).photonView.IsMine)
			{
				((MonoBehaviourPun)this).photonView.RPC("RPCA_FrogAction", (RpcTarget)0, new object[3]
				{
					((MonoBehaviourPun)_targetCharacter).photonView,
					FrogActionType.LetGo,
					Vector3.zero
				});
			}
		}
		_currentDistance = Vector3.Distance(dragPoint.position, _targetPos);
	}

	[PunRPC]
	public void RPCA_FrogAction(PhotonView characterView, FrogActionType frogActionType, Vector3 hopDir)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		_tongueLength = 0f;
		_sinceFire = 0f;
		switch (frogActionType)
		{
		case FrogActionType.Reposition:
			Reposition(characterView);
			break;
		case FrogActionType.JumpAway:
			HopAway(hopDir);
			break;
		case FrogActionType.Attack:
			if (RunSettings.GetValue(RunSettings.SETTINGTYPE.Hazard_FrogTongues) != 0)
			{
				Attack(characterView);
			}
			break;
		case FrogActionType.LetGo:
			LetGo();
			break;
		case FrogActionType.RepositionAndAttack:
			if (RunSettings.GetValue(RunSettings.SETTINGTYPE.Hazard_FrogTongues) != 0)
			{
				Attack(characterView, 0.5f, thrown: true);
				if (PhotonNetwork.IsMasterClient)
				{
					_attackCheckTimer = lickCooldown;
				}
			}
			break;
		}
	}

	public void Reposition(PhotonView characterView)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = ((Component)characterView).GetComponent<Character>().Center - ((Component)this).transform.position;
		Quaternion finalRot = Quaternion.LookRotation(val, Vector3.up);
		val.y = 0f;
		anim.SetTrigger("Jump");
		((MonoBehaviour)this).StartCoroutine(JumpRoutine(finalRot, 0.5f));
	}

	private IEnumerator JumpRoutine(Quaternion finalRot, float rotationTime)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		float t = 0f;
		while (t < 1f)
		{
			t += Time.deltaTime / rotationTime;
			rig.MoveRotation(Quaternion.Lerp(rig.rotation, finalRot, t));
			yield return null;
		}
	}

	public void Attack(PhotonView characterView, float extraDelay = 0f, bool thrown = false)
	{
		((MonoBehaviour)this).StartCoroutine(LickRoutine());
		if (thrown)
		{
			((MonoBehaviour)this).StartCoroutine(ThrowRoutine());
		}
		IEnumerator LickRoutine()
		{
			yield return (object)new WaitForSeconds(extraDelay);
			_targetCharacter = ((Component)characterView).GetComponent<Character>();
			Vector3 dir = _targetCharacter.Center - ((Component)this).transform.position;
			if (!thrown)
			{
				dir.y = 0f;
			}
			dir = dir.normalized;
			Quaternion finalRot = Quaternion.LookRotation(dir, Vector3.up);
			((MonoBehaviour)this).StartCoroutine(JumpRoutine(finalRot, 0.5f));
			anim.SetTrigger("Lick");
			yield return (object)new WaitForSeconds(0.2f);
			float t = 0f;
			while (_tongueLength < 1f)
			{
				_tongueLength += Time.deltaTime * 4f;
				Vector3 val = HelperFunctions.LookToDirection(Vector2.op_Implicit(_targetCharacter.data.lookValues), Vector3.forward);
				Vector3 val2 = -dir;
				Vector3 dir2 = Vector3.Slerp(val, val2, _tongueLength);
				_targetCharacter.data.lookValues = Vector2.op_Implicit(HelperFunctions.DirectionToLook(dir2));
				t += Time.deltaTime;
				yield return null;
			}
			tongueConnectSFX.Play(_targetCharacter.Center);
			if (_targetCharacter.IsLocal)
			{
				tongueConnectSFXLocal.Play(_targetCharacter.Center);
			}
			if (((MonoBehaviourPun)this).photonView.IsMine && (Object)(object)_targetCharacter.data.currentClimbHandle != (Object)null)
			{
				_targetCharacter.refs.climbing.CancelHandle(grabWall: false);
			}
			_targetRig = _targetCharacter.GetBodypart(BodypartType.Torso).Rig;
			_sinceFire = 0f;
			if (((MonoBehaviourPun)_targetCharacter).photonView.IsMine)
			{
				GamefeelHandler.instance.perlin.AddShake(((Component)this).transform.position, 5f, 0.2f, 15f, 40f);
			}
			float t2 = 0f;
			while (t2 < 1f)
			{
				t2 += Time.deltaTime * 2f;
				_targetCharacter.data.lookValues = Vector2.Lerp(_targetCharacter.data.lookValues, Vector2.op_Implicit(HelperFunctions.DirectionToLook(-dir)), Mathf.Clamp01(t * 0.8f));
				yield return null;
			}
			_isPulling = true;
			_rescuedCharacterStartingPos = _targetCharacter.Center;
			_targetCharacter.Fall(1f);
			yield return (object)new WaitForSeconds(0.75f);
			while (_tongueLength > 0f)
			{
				_tongueLength -= Time.deltaTime * 5f;
				yield return null;
			}
			yield return (object)new WaitForSeconds(hopAwayYieldTime);
			HopAway(-dir);
		}
		IEnumerator ThrowRoutine()
		{
			_thrown = true;
			yield return (object)new WaitForSeconds(3f);
			_thrown = false;
		}
	}

	private void LetGo()
	{
		if (!((Object)(object)_targetCharacter == (Object)null))
		{
			_targetCharacter.refs.movement.ApplyExtraDrag(extraDragLetGo, ignoreRagdoll: true);
			_targetCharacter.data.sinceGrounded = 0f;
			_targetCharacter.data.lastFroggedTime = Time.time;
			_targetRig = null;
			_targetCharacter = null;
			_isPulling = false;
			afterLetGoDragTime = afterLetGoDragSeconds;
		}
	}

	public void HopAway(Vector3 dir)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		anim.SetTrigger("Jump");
		Vector3 val = dir;
		val.y = 0f;
		Quaternion finalRot = Quaternion.LookRotation(val, Vector3.up);
		((MonoBehaviour)this).StartCoroutine(JumpRoutine(finalRot, 0.25f));
		rig.AddForce(dir * jumpForwardForce + Vector3.up * jumpUpwardForce);
	}

	public void OnCollisionEnter(Collision collision)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		if (PhotonNetwork.IsMasterClient && !_thrown && mobItem.itemState == ItemState.Ground && IsInLayerMask(((Component)collision.collider).gameObject.layer, HelperFunctions.terrainMapMask) && Vector3.Dot(collision.contacts[0].normal, Vector3.up) < 0.5f)
		{
			Vector3 val = collision.contacts[0].normal;
			val.y = 0.4f;
			((MonoBehaviourPun)this).photonView.RPC("RPCA_FrogAction", (RpcTarget)0, new object[3]
			{
				((MonoBehaviourPun)Character.localCharacter).photonView,
				FrogActionType.JumpAway,
				val
			});
		}
	}

	private bool IsInLayerMask(int layerIndex, LayerMask mask)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return LayerMask.op_Implicit(mask) == (LayerMask.op_Implicit(mask) | (1 << layerIndex));
	}
}
