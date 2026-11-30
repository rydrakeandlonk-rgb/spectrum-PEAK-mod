using System;
using DG.Tweening;
using Photon.Pun;
using UnityEngine;

public class VenusFlyTrap : MonoBehaviour
{
	public PhotonView view;

	public Animator anim;

	public float damage = 0.3f;

	public float fallTime = 1.5f;

	public float extraDrag = 0.5f;

	public float dragForce = 100f;

	public Transform trapRoot;

	private Character _targetPlayer;

	private Rigidbody _targetRig;

	private bool _isMunching;

	private float _cooldown;

	public float cooldownTime = 2f;

	public AnimationCurve forceCurve;

	public Transform dragToPoint;

	public float poisonFrequency = 1f;

	private bool _attacked;

	private float _sincePoison;

	public float poisonDamage = 0.05f;

	private Quaternion initRot;

	public bool onCooldown => _cooldown > 0f;

	private void Start()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		initRot = ((Component)trapRoot).transform.rotation;
		CollisionModifier componentInChildren = ((Component)this).GetComponentInChildren<CollisionModifier>();
		componentInChildren.onCollide = (Action<Character, CollisionModifier, Collision, Bodypart>)Delegate.Combine(componentInChildren.onCollide, new Action<Character, CollisionModifier, Collision, Bodypart>(OnCollide));
	}

	private void FixedUpdate()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		if (onCooldown)
		{
			_cooldown -= Time.fixedDeltaTime;
		}
		CheckForLetGo();
		if (!((Object)(object)_targetPlayer == (Object)null))
		{
			Quaternion val = Quaternion.LookRotation(_targetPlayer.Center - trapRoot.position, -((Component)this).transform.forward);
			((Component)trapRoot).transform.rotation = Quaternion.Slerp(((Component)trapRoot).transform.rotation, val, Time.fixedDeltaTime * 5f);
			Vector3 val2 = dragToPoint.position - _targetPlayer.Center;
			Vector3 normalized = val2.normalized;
			Vector3 val3 = new Vector3(val2.x, 0f, val2.z);
			float sqrMagnitude = val3.sqrMagnitude;
			float num = forceCurve.Evaluate(sqrMagnitude);
			_targetPlayer.refs.movement.ApplyExtraDrag(extraDrag, ignoreRagdoll: true);
			_targetPlayer.AddForceToBodyPart(_targetRig, normalized * (dragForce * 0.2f) * num, normalized * dragForce * num);
			if (_targetPlayer.IsLocal)
			{
				UpdateAttack();
			}
			if (_targetPlayer.IsLocal && _targetPlayer.refs.afflictions.GetCurrentStatus(CharacterAfflictions.STATUSTYPE.FlyTrap) < 0.025f)
			{
				view.RPC("RPC_LetGo", (RpcTarget)0, Array.Empty<object>());
			}
		}
	}

	private void CheckForLetGo()
	{
		if (_isMunching && ((view.IsMine && (Object)(object)_targetPlayer == (Object)null) || (_targetPlayer.IsLocal && _targetPlayer.data.dead)))
		{
			LetGo();
		}
	}

	private void UpdateAttack()
	{
		_sincePoison += Time.fixedDeltaTime;
		if (_sincePoison >= poisonFrequency - 0.25f && !_attacked)
		{
			_attacked = true;
		}
		if (_sincePoison > poisonFrequency)
		{
			_sincePoison = 0f;
			_attacked = false;
			_targetPlayer.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Poison, poisonDamage);
		}
	}

	private void OnCollide(Character character, CollisionModifier modifier, Collision collision, Bodypart bodypart)
	{
		if (character.IsLocal && !character.warping && bodypart.partType != BodypartType.Head && bodypart.partType != BodypartType.Torso && bodypart.partType != BodypartType.Hip && !(character.refs.afflictions.GetCurrentStatus(CharacterAfflictions.STATUSTYPE.FlyTrap) > 0.001f))
		{
			view.RPC("RPC_BitePlayer", (RpcTarget)0, new object[1] { ((MonoBehaviourPun)character).photonView });
		}
	}

	[PunRPC]
	private void RPC_BitePlayer(PhotonView characterView)
	{
		if (!((Object)(object)_targetPlayer != (Object)null) && !onCooldown)
		{
			Character component = ((Component)characterView).GetComponent<Character>();
			anim.SetBool("Biting", true);
			component.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.FlyTrap, damage, fromRPC: true);
			if (component.IsLocal)
			{
				component.Fall(fallTime);
			}
			_targetPlayer = component;
			_targetRig = _targetPlayer.GetBodypartRig(BodypartType.Torso);
			_isMunching = true;
		}
	}

	private void LetGo()
	{
		view.RPC("RPC_LetGo", (RpcTarget)0, Array.Empty<object>());
	}

	[PunRPC]
	private void RPC_LetGo()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		anim.SetBool("Biting", false);
		if ((Object)(object)_targetPlayer != (Object)null)
		{
			_targetPlayer.refs.afflictions.SubtractStatus(CharacterAfflictions.STATUSTYPE.FlyTrap, 1f);
		}
		_targetPlayer = null;
		_targetRig = null;
		_cooldown = cooldownTime;
		_isMunching = false;
		ShortcutExtensions.DORotateQuaternion(((Component)trapRoot).transform, initRot, 0.5f);
	}
}
