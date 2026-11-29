using System;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class CharacterGrabbing : MonoBehaviour
{
	public ParticleSystem kickParticle;

	private const float _maxKickTime = 1f;

	private float _kickTime;

	private Character character;

	public float kickForce = 10f;

	public float kickRange = 3f;

	public float kickRagdollTime = 1f;

	public float kickDistance = 1f;

	public float kickAngle = 45f;

	public float kickDelay = 0.6f;

	public SFX_Instance kickImpactSFX;

	public float extendReachDistance = 1f;

	public bool isKickMode => RunSettings.GetValue(RunSettings.SETTINGTYPE.HelpingHand) == 1;

	private void Start()
	{
		character = ((Component)this).GetComponent<Character>();
		Bodypart bodypart = character.GetBodypart(BodypartType.Hand_R);
		bodypart.collisionStayAction = (Action<Collision>)Delegate.Combine(bodypart.collisionStayAction, new Action<Collision>(GrabAction));
	}

	private void GrabAction(Collision collision)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		if (this.character.data.isScoutmaster && ((MonoBehaviourPun)this.character).photonView.IsMine && !Object.op_Implicit((Object)(object)this.character.data.grabJoint) && this.character.data.isReaching && !(this.character.data.sinceLetGoOfFriend < 0.35f) && Object.op_Implicit((Object)(object)collision.rigidbody) && CharacterRagdoll.TryGetCharacterFromCollider(collision.collider, out var character) && Object.op_Implicit((Object)(object)character) && !((Object)(object)character == (Object)(object)this.character))
		{
			BodypartType partType = character.GetPartType(collision.rigidbody);
			if (partType != (BodypartType)(-1))
			{
				((MonoBehaviourPun)this.character).photonView.RPC("RPCA_GrabAttach", (RpcTarget)0, new object[3]
				{
					((MonoBehaviourPun)character).photonView,
					(int)partType,
					((Component)collision.rigidbody).transform.InverseTransformPoint(((Component)this.character.GetBodypart(BodypartType.Hand_R).Rig).transform.position)
				});
			}
		}
	}

	[PunRPC]
	public void RPCA_GrabAttach(PhotonView view, int bodyPartID, Vector3 relativePos)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Character component = ((Component)view).GetComponent<Character>();
		if (Object.op_Implicit((Object)(object)component))
		{
			Rigidbody rig = component.GetBodypart((BodypartType)bodyPartID).Rig;
			Rigidbody rig2 = character.GetBodypart(BodypartType.Hand_R).Rig;
			((Component)rig2).transform.position = ((Component)rig).transform.TransformPoint(relativePos);
			character.data.grabJoint = ((Component)rig2).gameObject.AddComponent<FixedJoint>();
			((Joint)character.data.grabJoint).connectedBody = rig;
			component.BreakCharacterCarrying();
			character.data.grabbedPlayer = component;
			component.data.grabbingPlayer = character;
		}
	}

	[PunRPC]
	public void RPCA_GrabUnattach()
	{
		if (Object.op_Implicit((Object)(object)character.data.grabbedPlayer))
		{
			character.data.grabbedPlayer.data.grabbingPlayer = null;
		}
		character.data.grabbedPlayer = null;
		Object.Destroy((Object)(object)character.data.grabJoint);
		character.data.sinceLetGoOfFriend = 0f;
	}

	private void Update()
	{
		if (!character.refs.view.IsMine)
		{
			return;
		}
		if (Object.op_Implicit((Object)(object)character.data.grabbingPlayer) && character.input.jumpWasPressed && !character.data.grabbingPlayer.isBot)
		{
			character.data.grabbingPlayer.refs.view.RPC("RPCA_GrabUnattach", (RpcTarget)0, Array.Empty<object>());
		}
		if (isKickMode)
		{
			if (character.data.isKicking)
			{
				_kickTime += Time.deltaTime;
				if (_kickTime > 1f)
				{
					character.data.isKicking = false;
					_kickTime = 0f;
				}
			}
			if (character.data.sincePressReach < 0.2f && !character.data.isKicking && !character.data.isClimbingAnything && character.data.isGrounded && !character.OutOfRegularStamina())
			{
				character.refs.view.RPC("RPCA_Kick", (RpcTarget)0, Array.Empty<object>());
			}
			return;
		}
		if (!CanGrab())
		{
			if (Object.op_Implicit((Object)(object)character.data.grabJoint) || character.data.isReaching)
			{
				character.refs.view.RPC("RPCA_StopReaching", (RpcTarget)0, Array.Empty<object>());
			}
			return;
		}
		if (character.data.sincePressReach < 0.2f)
		{
			if (!character.data.isReaching)
			{
				character.refs.view.RPC("RPCA_StartReaching", (RpcTarget)0, Array.Empty<object>());
			}
		}
		else if (character.data.isReaching)
		{
			character.refs.view.RPC("RPCA_StopReaching", (RpcTarget)0, Array.Empty<object>());
		}
		if (Object.op_Implicit((Object)(object)character.data.grabJoint))
		{
			if (Object.op_Implicit((Object)(object)character.data.grabbedPlayer))
			{
				character.data.grabbedPlayer.LimitFalling();
			}
			if (!character.data.isReaching)
			{
				character.refs.view.RPC("RPCA_GrabUnattach", (RpcTarget)0, Array.Empty<object>());
			}
		}
	}

	private void FixedUpdate()
	{
		character.data.grabFriendDistance = 1000f;
		if (character.data.isReaching)
		{
			Reach();
		}
	}

	[PunRPC]
	private void RPCA_StopReaching()
	{
		character.data.isReaching = false;
		if (Object.op_Implicit((Object)(object)character.data.grabJoint))
		{
			Object.Destroy((Object)(object)character.data.grabJoint);
		}
	}

	[PunRPC]
	private void RPCA_StartGrabbing()
	{
		character.data.isReaching = false;
	}

	[PunRPC]
	private void RPCA_StartReaching()
	{
		character.data.isReaching = true;
	}

	[PunRPC]
	private void RPCA_Kick()
	{
		character.refs.animator.SetTrigger("Kick");
		character.data.isKicking = true;
		if (character.refs.view.IsMine)
		{
			KickCast();
		}
	}

	[PunRPC]
	private void RPCA_KickImpact(Vector3 position)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		kickImpactSFX.Play(position);
	}

	public void KickCast()
	{
		List<Character> characters = new List<Character>(Character.AllCharacters);
		if (Object.op_Implicit((Object)(object)ZombieManager.Instance))
		{
			foreach (MushroomZombie zombie in ZombieManager.Instance.zombies)
			{
				characters.Add(zombie.character);
			}
		}
		float currentStamina = character.data.currentStamina;
		character.UseStamina(1f);
		((MonoBehaviour)this).StartCoroutine(KickRoutine(currentStamina));
		((MonoBehaviour)this).StartCoroutine(ParticleRoutineIDK());
		IEnumerator KickRoutine(float usedStamina)
		{
			yield return (object)new WaitForSeconds(kickDelay);
			foreach (Character item in characters)
			{
				if (!((Object)(object)item == (Object)(object)character))
				{
					float num = Vector3.Distance(character.Center, item.Center);
					Vector3 lookDirection = character.data.lookDirection;
					if (lookDirection.y > 0f)
					{
						lookDirection.y = 0f;
						lookDirection.Normalize();
					}
					if (!(num > kickDistance) && !(Vector3.Angle(lookDirection, item.Center - character.Center) > kickAngle))
					{
						if (item.IsStuck() && item.IsLocal)
						{
							item.UnStick();
						}
						if (lookDirection.y > 0f)
						{
							lookDirection.y = 0f;
							lookDirection.Normalize();
						}
						Vector3 val = character.Center + lookDirection * num;
						character.refs.view.RPC("RPCA_KickImpact", (RpcTarget)0, new object[1] { val });
						float num2 = 1f + (usedStamina - 0.1f) * 2f;
						item.Fall(kickRagdollTime);
						item.AddForceAtPosition(lookDirection * kickForce * num2, val, kickRange);
						item.refs.afflictions.SubtractStatus(CharacterAfflictions.STATUSTYPE.Web, 1f);
						item.refs.afflictions.SubtractStatus(CharacterAfflictions.STATUSTYPE.FlyTrap, 1f);
					}
				}
			}
		}
		IEnumerator ParticleRoutineIDK()
		{
			yield return (object)new WaitForSeconds(kickDelay);
			kickParticle.Play();
		}
	}

	private void Reach()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = character.Center + Util.ZeroY(character.data.lookDirection * extendReachDistance);
		foreach (Character allCharacter in Character.AllCharacters)
		{
			float num = Vector3.Distance(character.Center, allCharacter.Center);
			if (!(num > 4f) && !(Vector3.Angle(character.data.lookDirection, allCharacter.Center - character.Center) > 60f) && TargetCanBeHelped(allCharacter, character))
			{
				if (allCharacter.IsStuck() && allCharacter.IsLocal)
				{
					allCharacter.UnStick();
				}
				allCharacter.refs.afflictions.SubtractStatus(CharacterAfflictions.STATUSTYPE.Web, 1f);
				allCharacter.refs.afflictions.SubtractStatus(CharacterAfflictions.STATUSTYPE.FlyTrap, 1f);
				Vector3 target = val;
				if (num < character.data.grabFriendDistance)
				{
					character.data.grabFriendDistance = num;
				}
				if (character.refs.view.IsMine)
				{
					character.data.sinceGrabFriend = 0f;
					GUIManager.instance.Grasp();
				}
				if (allCharacter.refs.view.IsMine)
				{
					allCharacter.DragTowards(target, 70f);
					allCharacter.LimitFalling();
					allCharacter.data.sinceGrabFriend = 0f;
					GUIManager.instance.Grasp();
				}
			}
		}
	}

	public void EnviroGrab(GameObject hand, float grabForce)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (character.refs.view.IsMine)
		{
			GUIManager.instance.Grasp();
		}
		character.data.sinceGrabFriend = 0f;
		character.DragTowards(hand.transform.position, grabForce);
		character.LimitFalling();
	}

	public static bool TargetCanBeHelped(Character target, Character helper)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)target != (Object)(object)helper)
		{
			return TargetCanBeHelped(target, helper.Center);
		}
		return false;
	}

	public static bool TargetCanBeHelped(Character target, Vector3 pullTarget)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (target.IsStuck() || target.data.sinceUnstuck < 1f)
		{
			return true;
		}
		if (target.refs.afflictions.isStruggling)
		{
			return true;
		}
		if (target.data.isClimbing && target.Center.y < pullTarget.y + 1f)
		{
			return true;
		}
		return false;
	}

	private bool CanGrab()
	{
		if ((Object)(object)character.data.currentItem != (Object)null)
		{
			return false;
		}
		if (character.data.isClimbing)
		{
			return false;
		}
		if (character.data.isRopeClimbing)
		{
			return false;
		}
		if (character.data.isVineClimbing)
		{
			return false;
		}
		return true;
	}

	internal void Throw(Vector3 force, float fallSeconds)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		character.data.grabbedPlayer.RPCA_Fall(1f, 0f);
		character.data.grabbedPlayer.AddForce(force, 0.7f);
		RPCA_GrabUnattach();
	}
}
