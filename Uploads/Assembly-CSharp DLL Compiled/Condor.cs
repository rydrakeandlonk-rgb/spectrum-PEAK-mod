using System;
using System.Collections;
using Photon.Pun;
using UnityEngine;

public class Condor : MonoBehaviour
{
	public enum CondorState
	{
		Looping,
		Swooping,
		Carrying,
		ReturnToLoop
	}

	public enum CondorActionType
	{
		Swoop,
		Carry,
		LetGo,
		GiveUp
	}

	public PhotonView view;

	public Rigidbody rb;

	public float radius = 20f;

	public float loopDuration = 20f;

	public float noiseStrength = 3f;

	public int seed;

	public float extraDrag = 0.5f;

	public float grabForce = 100f;

	public AnimationCurve swoopCurve;

	public float swoopTime;

	private float _currentSwoopTime;

	public float scanCharacterSuccessDistance = 5f;

	private Vector3 _initPos;

	private Vector3 _lastPos;

	private float _swoopHeight;

	public Transform dragToPoint;

	public GameObject nest;

	public GameObject carryTrigger;

	public SFX_Instance sfxDrop;

	public SFX_Instance sfxDive;

	public Animator anim;

	[SerializeField]
	private CondorState _state;

	[SerializeField]
	private Character _targetChar;

	private Vector3 _initialSwoopPos;

	private Vector3 _swoopTarget;

	private float _carryStartTime;

	public float headGrabMult;

	public float bodyGrabMult;

	private Vector3 _grabPos;

	public float carryTime = 5f;

	public float moveToNestSpeed = 10f;

	public float nestDropHeight = 10f;

	private float _returnToLoopSpeed = 1f;

	private float _timeCarrying;

	public float nestDropDistance = 1f;

	public float returnToLoopDistance = 1f;

	public float letGoForceFalloffTime = 1f;

	private Vector3 _dir;

	private float _mag;

	private Coroutine _swoopRoutine;

	private float time => RunManager.Instance.TimeSinceRunStarted;

	private void Start()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		_initPos = ((Component)this).transform.position;
		_lastPos = _initPos;
	}

	private void FixedUpdate()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		_lastPos = rb.position;
		Vector3 val = rb.position;
		if (_state == CondorState.Looping)
		{
			val = GetPosition(time);
			if (PhotonNetwork.IsMasterClient)
			{
				Scan();
			}
			Rotate(val, 5f);
		}
		else if (_state == CondorState.Swooping)
		{
			Vector3 position = GetPosition(time);
			if (!_targetChar.IsLocal || !Physics.Linecast(((Component)this).transform.position, _swoopTarget, LayerMask.op_Implicit(HelperFunctions.terrainMapMask)))
			{
				float num = _currentSwoopTime / swoopTime;
				_swoopTarget = Vector3.Lerp(_swoopTarget, _targetChar.Head, Time.fixedDeltaTime * Mathf.Clamp01(1f - num * 2f) * 4f);
				Vector2 val2 = Vector2.LerpUnclamped(new Vector2(_initialSwoopPos.x, _initialSwoopPos.z), new Vector2(_swoopTarget.x, _swoopTarget.z), num * 2f);
				Vector3 val3 = new Vector3(val2.x, position.y, val2.y);
				val = Vector3.Lerp(val, val3, Time.fixedDeltaTime * 4f);
				Rotate(val, 5f);
				if (num >= 1f)
				{
					view.RPC("RPCA_CondorAction", (RpcTarget)0, new object[2]
					{
						((MonoBehaviourPun)_targetChar).photonView,
						CondorActionType.GiveUp
					});
				}
			}
			else
			{
				view.RPC("RPCA_CondorAction", (RpcTarget)0, new object[2]
				{
					((MonoBehaviourPun)_targetChar).photonView,
					CondorActionType.GiveUp
				});
			}
		}
		else if (_state == CondorState.Carrying)
		{
			_timeCarrying += Time.fixedDeltaTime;
			val = ((!(((Component)this).transform.position.y >= nest.transform.position.y)) ? (((Component)this).transform.position + Vector3.up * (Time.fixedDeltaTime * moveToNestSpeed)) : RotateAndMoveTo(nest.transform.position + Vector3.up * nestDropHeight, 1f, 1f + _timeCarrying * 0.2f));
			if (Object.op_Implicit((Object)(object)_targetChar) && ((MonoBehaviourPun)_targetChar).photonView.IsMine && (Object)(object)_targetChar.data.carrierCondor == (Object)null)
			{
				view.RPC("RPCA_CondorAction", (RpcTarget)0, new object[2]
				{
					((MonoBehaviourPun)_targetChar).photonView,
					CondorActionType.GiveUp
				});
			}
			else if (HelperFunctions.FlatDistance(((Component)this).transform.position, nest.transform.position) < nestDropDistance || time - _carryStartTime > carryTime)
			{
				view.RPC("RPCA_CondorAction", (RpcTarget)0, new object[2]
				{
					((MonoBehaviourPun)_targetChar).photonView,
					CondorActionType.LetGo
				});
			}
			else
			{
				PullCharacter();
			}
		}
		else if (_state == CondorState.ReturnToLoop)
		{
			_returnToLoopSpeed += Time.fixedDeltaTime * 0.25f;
			Vector3 position2 = GetPosition(time);
			val = Vector3.Lerp(val, position2, (_returnToLoopSpeed - 1f) * 0.2f);
			Rotate(val, 5f);
			if (HelperFunctions.FlatDistance(((Component)this).transform.position, position2) < returnToLoopDistance)
			{
				_state = CondorState.Looping;
				anim.SetBool("Flap", false);
			}
		}
		rb.MovePosition(val);
	}

	private bool PassedTargetWhileSwooping()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return Vector3.Distance(((Component)this).transform.position, _swoopTarget) < 1f;
	}

	private void Rotate(Vector3 newPos, float speedMult = 1f)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = newPos - _lastPos;
		if (val.sqrMagnitude > 0.0001f)
		{
			((Component)this).transform.forward = Vector3.Slerp(((Component)this).transform.forward, val.normalized, Time.fixedDeltaTime * speedMult);
		}
	}

	private Vector3 RotateAndMoveTo(Vector3 pos, float speedMult = 1f, float rotationMult = 1f)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		Rotate(pos, 1f * rotationMult);
		return ((Component)this).transform.position + ((Component)this).transform.forward * (Time.fixedDeltaTime * moveToNestSpeed * speedMult);
	}

	private void Scan()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		RaycastHit val = default;
		if (!Physics.SphereCast(GetPosition(time + swoopTime / 2f), 1f, Vector3.down, ref val, 1000f, LayerMask.op_Implicit(HelperFunctions.LayerType.TerrainMap.ToLayerMask())))
		{
			return;
		}
		foreach (Character allCharacter in Character.AllCharacters)
		{
			if (!allCharacter.data.dead && HelperFunctions.FlatDistance(allCharacter.Center, val.point) < scanCharacterSuccessDistance)
			{
				view.RPC("RPCA_CondorAction", (RpcTarget)0, new object[2]
				{
					((MonoBehaviourPun)allCharacter).photonView,
					CondorActionType.Swoop
				});
			}
		}
	}

	private void PullCharacter()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)_targetChar))
		{
			_targetChar.refs.movement.ApplyExtraDrag(extraDrag, ignoreRagdoll: true);
			Vector3 val = dragToPoint.position - _targetChar.Head;
			_dir = val.normalized;
			_mag = val.magnitude;
			_targetChar.GetBodypartRig(BodypartType.Head).AddForce(_dir * grabForce * headGrabMult * _mag, (ForceMode)5);
			_targetChar.AddForce(_dir * grabForce * bodyGrabMult * _mag);
			_targetChar.data.sinceGrounded = Mathf.Clamp(_targetChar.data.sinceGrounded, 0f, 0.5f);
		}
	}

	private IEnumerator PullCharacterRoutine(Character targetCharacter)
	{
		float t = 0.25f;
		while (t < 1f && (Object)(object)targetCharacter != (Object)null)
		{
			t += Time.fixedDeltaTime / letGoForceFalloffTime;
			targetCharacter.refs.movement.ApplyExtraDrag(0.5f, ignoreRagdoll: true);
			targetCharacter.GetBodypartRig(BodypartType.Head).AddForce(_dir * grabForce * headGrabMult * _mag * (1f - t), (ForceMode)5);
			targetCharacter.AddForce(_dir * grabForce * bodyGrabMult * _mag * (1f - t));
			targetCharacter.data.sinceGrounded = Mathf.Clamp(targetCharacter.data.sinceGrounded, 0f, 0.5f);
			yield return (object)new WaitForFixedUpdate();
		}
	}

	[PunRPC]
	public void RPCA_CondorAction(PhotonView characterView, CondorActionType condorActionType)
	{
		switch (condorActionType)
		{
		case CondorActionType.Swoop:
			Swoop(((Component)characterView).GetComponent<Character>());
			break;
		case CondorActionType.Carry:
			Carry(((Component)characterView).GetComponent<Character>());
			break;
		case CondorActionType.LetGo:
			LetGo();
			break;
		case CondorActionType.GiveUp:
			GiveUp();
			break;
		}
	}

	private void Swoop(Character character)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		anim.SetBool("Dive", true);
		sfxDive.Play(((Component)this).transform.position, ((Component)this).transform);
		_targetChar = character;
		_swoopTarget = _targetChar.Head;
		_state = CondorState.Swooping;
		carryTrigger.SetActive(true);
		_initialSwoopPos = ((Component)this).transform.position;
		if (_swoopRoutine != null)
		{
			((MonoBehaviour)this).StopCoroutine(_swoopRoutine);
		}
		_swoopRoutine = ((MonoBehaviour)this).StartCoroutine(SwoopRoutine());
		IEnumerator SwoopRoutine()
		{
			float swoopYDistance = ((Component)this).transform.position.y - character.Head.y;
			_currentSwoopTime = 0f;
			while (_currentSwoopTime < swoopTime)
			{
				_currentSwoopTime += Time.deltaTime;
				float num = _currentSwoopTime / swoopTime;
				_swoopHeight = swoopCurve.Evaluate(num) * swoopYDistance;
				yield return null;
			}
			_swoopHeight = 0f;
		}
	}

	private void Carry(Character character)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		_state = CondorState.Carrying;
		_targetChar = character;
		if (_targetChar.IsLocal)
		{
			_targetChar.refs.climbing.StopAnyClimbing();
		}
		_targetChar.data.carrierCondor = this;
		carryTrigger.SetActive(false);
		_carryStartTime = time;
		_grabPos = _targetChar.Head;
		anim.SetBool("Flap", true);
		anim.SetBool("Dive", false);
	}

	private void LetGo()
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		((MonoBehaviour)this).StartCoroutine(PullCharacterRoutine(_targetChar));
		_state = CondorState.ReturnToLoop;
		_returnToLoopSpeed = 1f;
		if (Object.op_Implicit((Object)(object)_targetChar))
		{
			_targetChar.data.carrierCondor = null;
		}
		_targetChar = null;
		anim.SetBool("Flap", false);
		anim.SetBool("Dive", false);
		sfxDrop.Play(((Component)this).transform.position);
		_timeCarrying = 0f;
	}

	private void GiveUp()
	{
		_state = CondorState.ReturnToLoop;
		_returnToLoopSpeed = 1f;
		if (Object.op_Implicit((Object)(object)_targetChar))
		{
			_targetChar.data.carrierCondor = null;
			_targetChar = null;
		}
		anim.SetBool("Flap", true);
		anim.SetBool("Dive", false);
		_timeCarrying = 0f;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (PhotonNetwork.IsMasterClient && _state == CondorState.Swooping && CharacterRagdoll.TryGetCharacterFromCollider(other, out var character))
		{
			view.RPC("RPCA_CondorAction", (RpcTarget)0, new object[2]
			{
				((MonoBehaviourPun)character).photonView,
				CondorActionType.Carry
			});
		}
	}

	private Vector3 GetPosition(float t)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		float num = t / loopDuration * MathF.PI * 2f;
		Vector3 val = new Vector3(Mathf.Cos(num) * radius, 0f, Mathf.Sin(num) * radius);
		Vector3 val2 = new Vector3(Mathf.PerlinNoise((float)seed + Mathf.Cos(num) * 2f, (float)seed + Mathf.Sin(num) * 2f), Mathf.PerlinNoise((float)(seed + 50) + Mathf.Cos(num) * 2f, (float)(seed + 50) + Mathf.Sin(num) * 2f), Mathf.PerlinNoise((float)(seed + 100) + Mathf.Cos(num) * 2f, (float)(seed + 100) + Mathf.Sin(num) * 2f));
		val2 = (val2 - Vector3.one * 0.5f) * noiseStrength;
		return val + val2 + _initPos + Vector3.up * _swoopHeight;
	}
}
