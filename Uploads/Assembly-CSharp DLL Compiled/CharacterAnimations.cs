using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Photon.Pun;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using Zorro.Core;
using Zorro.Settings;

public class CharacterAnimations : MonoBehaviour
{
	private RuntimeAnimatorController _lastHashCachedController;

	private HashSet<int> _animatorHashes;

	public GameObject point;

	private Character character;

	public Transform lookRef;

	[HideInInspector]
	public float throwTime;

	private bool _headBobRemoved;

	private int _idle;

	public int holdingItemIdleIndex = 2;

	public RuntimeAnimatorController defaultController;

	public RuntimeAnimatorController noHeadBobController;

	public HeadBobSetting headBobSetting;

	public StormAudio stormAudio;

	public AmbienceAudio ambienceAudio;

	private int AN_POINT = Animator.StringToHash("Point");

	private int AN_POINTX = Animator.StringToHash("Point X");

	private int AN_POINTY = Animator.StringToHash("Point Y");

	private int AN_CLIMB_SURFACE = Animator.StringToHash("Climb Surface");

	private int AN_CLIMB_ROPE = Animator.StringToHash("Climb Rope");

	private int AN_CLIMB_JUMP = Animator.StringToHash("Climb Jump");

	private int AN_IDLE = Animator.StringToHash("Idle");

	private int AN_INPUTX = Animator.StringToHash("Input X");

	private int AN_INPUTY = Animator.StringToHash("Input Y");

	private int AN_THROW_CHARGE = Animator.StringToHash("Throw Charge");

	private int AN_THROW = Animator.StringToHash("Throw");

	private int AN_IS_GROUNDED = Animator.StringToHash("Is Grounded");

	private int AN_VELOCITY_Y = Animator.StringToHash("Velocity Y");

	private int AN_VELOCITY_Z = Animator.StringToHash("Velocity Z");

	private int AN_LOOK_Y = Animator.StringToHash("Look Y");

	private int AN_LOOK_X = Animator.StringToHash("Look X");

	private int AN_SPRINT = Animator.StringToHash("Sprint");

	private int AN_CROUCH = Animator.StringToHash("Crouch");

	private int AN_REACH = Animator.StringToHash("Reach");

	private int AN_GRAB = Animator.StringToHash("Grab");

	private int AN_VINE_HANG = Animator.StringToHash("Vine Hang");

	private int AN_VINE_SLIDE = Animator.StringToHash("Vine Slide");

	private int AN_VINE_TYPE = Animator.StringToHash("Vine Type");

	private int AN_IS_SLIDING = Animator.StringToHash("Is Sliding");

	private int AN_CHARGE_JUMP = Animator.StringToHash("Charge Jump");

	private int AN_JUMP = Animator.StringToHash("Jump");

	private int AN_SINCE_GROUNDED = Animator.StringToHash("Since Grounded");

	private int AN_REACH_TYPE = Animator.StringToHash("Reach Type");

	private int AN_MYERS_DISTANCE = Animator.StringToHash("Myers Distance");

	private int AN_HANG = Animator.StringToHash("Hang");

	private int AN_HELP = Animator.StringToHash("Help");

	private int AN_WEBBED = Animator.StringToHash("Webbed");

	private int AN_FLOOR_LEAN_FORWARD = Animator.StringToHash("Floor Lean Forward");

	private int AN_FLOOR_LEAN_RIGHT = Animator.StringToHash("Floor Lean Right");

	private int AN_EMOTE = Animator.StringToHash("Emote");

	private int AN_INWATER = Animator.StringToHash("InWater");

	private float forceSpeed = -1f;

	private Vector3 ReachHandPos = new Vector3(-30f, -90f, -70f);

	private bool emoting;

	private float sinceEmoteStart = 10f;

	private void Awake()
	{
		character = ((Component)this).GetComponent<Character>();
	}

	private void Start()
	{
		Character character = this.character;
		character.landAction = (Action<float>)Delegate.Combine(character.landAction, new Action<float>(Land));
		Character character2 = this.character;
		character2.startJumpAction = (Action)Delegate.Combine(character2.startJumpAction, new Action(StartJump));
		Character character3 = this.character;
		character3.jumpAction = (Action)Delegate.Combine(character3.jumpAction, new Action(Jump));
		Character character4 = this.character;
		character4.startClimbAction = (Action)Delegate.Combine(character4.startClimbAction, new Action(StartClimb));
		headBobSetting = GameHandler.Instance.SettingsHandler.GetSetting<HeadBobSetting>();
		UpdateHeadBob();
	}

	public void SetAnimatorController(RuntimeAnimatorController controller)
	{
		character.refs.animator.runtimeAnimatorController = controller;
		CacheAnimatorHashes();
	}

	private void CacheAnimatorHashes()
	{
		_animatorHashes = new HashSet<int>(character.refs.animator.parameters.Select((AnimatorControllerParameter p) => p.nameHash));
		_lastHashCachedController = character.refs.animator.runtimeAnimatorController;
	}

	private void UpdateHeadBob()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		if ((Object)(object)character == (Object)(object)Character.localCharacter)
		{
			SetAnimatorController(((int)((EnumSetting<OffOnMode>)(object)headBobSetting).Value == 1) ? noHeadBobController : defaultController);
		}
	}

	private void Update()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_0746: Unknown result type (might be due to invalid IL or missing references)
		//IL_078d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0877: Unknown result type (might be due to invalid IL or missing references)
		Animator animator = character.refs.animator;
		bool flag = (int)((EnumSetting<OffOnMode>)(object)headBobSetting).Value == 1;
		if (flag != _headBobRemoved)
		{
			_headBobRemoved = flag;
			UpdateHeadBob();
		}
		if ((Object)(object)_lastHashCachedController != (Object)(object)animator.runtimeAnimatorController)
		{
			CacheAnimatorHashes();
		}
		if (Object.op_Implicit((Object)(object)point))
		{
			animator.SetBool(AN_POINT, true);
			animator.SetFloat(AN_POINTX, character.GetBodypart(BodypartType.Hip).transform.InverseTransformPoint(point.transform.position).x / (Vector3.Distance(character.GetBodypart(BodypartType.Hip).transform.position, point.transform.position) / 5f));
			animator.SetFloat(AN_POINTY, character.GetBodypart(BodypartType.Hip).transform.InverseTransformPoint(point.transform.position).y / (Vector3.Distance(character.GetBodypart(BodypartType.Hip).transform.position, point.transform.position) / 5f));
		}
		else
		{
			animator.SetBool(AN_POINT, false);
		}
		animator.SetBool(AN_CLIMB_SURFACE, character.data.isClimbing);
		animator.SetBool(AN_CLIMB_ROPE, character.data.isRopeClimbing);
		animator.SetFloat(AN_INPUTX, character.input.movementInput.x, 0.125f, Time.deltaTime);
		animator.SetFloat(AN_INPUTY, character.input.movementInput.y, 0.125f, Time.deltaTime);
		animator.SetFloat(AN_THROW_CHARGE, character.refs.items.throwChargeLevel);
		animator.SetFloat(AN_THROW, throwTime);
		if (Mathf.Abs(animator.GetFloat(AN_INPUTX)) < 0.125f && Mathf.Abs(character.input.movementInput.x) < 0.125f)
		{
			animator.SetFloat(AN_INPUTX, 0f);
		}
		if (Mathf.Abs(animator.GetFloat(AN_INPUTY)) < 0.125f && Mathf.Abs(character.input.movementInput.y) < 0.125f)
		{
			animator.SetFloat(AN_INPUTY, 0f);
		}
		animator.SetBool(AN_IS_GROUNDED, true);
		animator.SetFloat(AN_VELOCITY_Y, character.data.avarageVelocity.y);
		animator.SetFloat(AN_VELOCITY_Z, character.data.avarageVelocity.z);
		if (Object.op_Implicit((Object)(object)lookRef))
		{
			Vector3 cameraPos = character.GetCameraPos(0f);
			Vector3 lookDirection = character.data.lookDirection;
			Matrix4x4 val = Matrix4x4.TRS(cameraPos, Quaternion.LookRotation(lookDirection, Vector3.up), Vector3.one);
			Transform val2 = lookRef;
			Quaternion rotation = val.rotation;
			val2.rotation = Quaternion.Euler(0f, rotation.eulerAngles.y, 0f);
			animator.SetFloat(AN_LOOK_Y, Matrix4x4Extensions.TransformDirection(val.inverse, float3.op_Implicit(lookRef.forward)).y);
			animator.SetFloat(AN_LOOK_X, character.input.lookInput.x, 0.25f, Time.deltaTime);
		}
		if (character.data.sinceGrounded > 0.3f || character.data.avarageVelocity.y > 5f || character.data.isJumping || character.data.sinceClimb < 0.25f)
		{
			animator.SetBool(AN_IS_GROUNDED, false);
		}
		if (character.refs.movement.sprintAnimationDisabled)
		{
			animator.SetFloat(AN_SPRINT, 0f, 0.125f, Time.deltaTime);
		}
		else if (character.data.isSprinting)
		{
			animator.SetFloat(AN_SPRINT, 1f, 0.125f, Time.deltaTime);
		}
		else
		{
			animator.SetFloat(AN_SPRINT, 0f, 0.125f, Time.deltaTime);
		}
		animator.SetBool(AN_CROUCH, character.data.isCrouching);
		animator.SetBool(AN_REACH, character.data.isReaching);
		animator.SetBool(AN_GRAB, Object.op_Implicit((Object)(object)character.data.grabJoint));
		animator.SetBool(AN_VINE_HANG, character.data.isVineClimbing);
		if (character.data.isVineClimbing && Object.op_Implicit((Object)(object)character.data.heldVine))
		{
			animator.SetBool(AN_VINE_SLIDE, character.refs.vineClimbing.Sliding());
			animator.SetInteger(AN_VINE_TYPE, character.data.heldVine.vineType);
		}
		else if (_animatorHashes.Contains(AN_VINE_SLIDE))
		{
			animator.SetBool(AN_VINE_SLIDE, false);
		}
		animator.SetBool(AN_IS_SLIDING, character.IsSliding());
		animator.SetBool(AN_CLIMB_JUMP, character.data.sinceClimbJump < 0.3f);
		if (!character.data.isSprinting && animator.GetFloat(AN_SPRINT) < 0.75f)
		{
			animator.SetFloat(AN_SPRINT, 0f);
		}
		animator.SetBool(AN_CHARGE_JUMP, character.data.chargingJump);
		animator.SetBool(AN_JUMP, character.data.isJumping);
		animator.SetFloat(AN_SINCE_GROUNDED, character.data.sinceGrounded, 0.25f, Time.deltaTime);
		animator.SetInteger(AN_REACH_TYPE, 0);
		animator.SetFloat(AN_MYERS_DISTANCE, character.data.myersDistance);
		character.data.myersDistance = 1000f;
		animator.SetBool(AN_HANG, (Object)(object)character.data.currentClimbHandle != (Object)null);
		animator.SetBool(AN_HELP, false);
		animator.SetBool(AN_WEBBED, character.refs.afflictions.GetCurrentStatus(CharacterAfflictions.STATUSTYPE.Web) > 0f || character.refs.afflictions.GetCurrentStatus(CharacterAfflictions.STATUSTYPE.FlyTrap) > 0f);
		animator.SetFloat(AN_FLOOR_LEAN_FORWARD, character.data.groundedForward.normalized.y - (1f - character.data.inWater), 0.2f, Time.deltaTime);
		animator.SetFloat(AN_FLOOR_LEAN_RIGHT, character.data.groundedRight.normalized.y, 0.2f, Time.deltaTime);
		animator.SetFloat(AN_IDLE, (float)(Object.op_Implicit((Object)(object)character.data.currentItem) ? holdingItemIdleIndex : _idle));
		if (character.data.grabFriendDistance <= 3.5f && !character.data.isClimbing)
		{
			animator.SetBool(AN_HELP, true);
		}
		if (!animator.GetBool(AN_IS_GROUNDED))
		{
			animator.SetInteger(AN_REACH_TYPE, 1);
		}
		if (character.data.isCrouching)
		{
			animator.SetInteger(AN_REACH_TYPE, 2);
		}
		HandleIK();
		SetAnimSpeed();
		Bodypart bodypart = character.GetBodypart(BodypartType.Hip);
		character.refs.animationPositionTransform.position = bodypart.transform.position;
		throwTime -= Time.deltaTime;
		if (throwTime <= 0f)
		{
			throwTime = 0f;
		}
		sinceEmoteStart += Time.deltaTime;
		if (emoting && (sinceEmoteStart > 2f || (sinceEmoteStart > 0.7f && (character.input.movementInput.magnitude > 0.1f || character.input.jumpWasPressed || character.data.sinceGrounded > 0.2f))))
		{
			character.refs.animator.SetBool(AN_EMOTE, false);
			emoting = false;
		}
		character.refs.animator.SetFloat(AN_INWATER, character.data.inWater);
		character.data.inWater = 1f;
	}

	public void ResetForceSpeed()
	{
		forceSpeed = -1f;
	}

	public void ForceSpeed(float value)
	{
		forceSpeed = value;
	}

	private void SetAnimSpeed()
	{
		if (forceSpeed != -1f)
		{
			character.refs.animator.speed = forceSpeed;
		}
		else if (Object.op_Implicit((Object)(object)character.data.carrier))
		{
			character.refs.animator.speed = 1f;
		}
		else if (character.data.dead || character.data.fullyPassedOut)
		{
			character.refs.animator.speed = 0f;
		}
		else if (character.data.shouldPetrify)
		{
			character.refs.animator.speed = 1f - character.data.passOutValue;
		}
		else if (character.data.isClimbing && character.data.sinceClimbJump > 0.5f)
		{
			character.refs.animator.speed = character.data.staminaMod;
		}
		else
		{
			character.refs.animator.speed = 1f;
		}
	}

	private bool ReachIK()
	{
		if (!character.data.isCrouching && character.data.isReaching)
		{
			return character.data.sinceGrabFriend > 0.5f;
		}
		return false;
	}

	private void LateUpdate()
	{
		HandleIK();
	}

	private void HandleIK()
	{
		if (Object.op_Implicit((Object)(object)character.refs.ikRight))
		{
			if (ReachIK())
			{
				character.refs.ikRig.weight = 1f;
				((RigConstraint<TwoBoneIKConstraintJob, TwoBoneIKConstraintData, TwoBoneIKConstraintJobBinder<TwoBoneIKConstraintData>>)(object)character.refs.ikRight).weight = 1f;
				((RigConstraint<TwoBoneIKConstraintJob, TwoBoneIKConstraintData, TwoBoneIKConstraintJobBinder<TwoBoneIKConstraintData>>)(object)character.refs.ikLeft).weight = 0f;
			}
			else if (Object.op_Implicit((Object)(object)character.data.currentItem) && character.data.overrideIKForSeconds <= 0f)
			{
				character.refs.ikRig.weight = 1f;
				((RigConstraint<TwoBoneIKConstraintJob, TwoBoneIKConstraintData, TwoBoneIKConstraintJobBinder<TwoBoneIKConstraintData>>)(object)character.refs.ikRight).weight = 1f;
				((RigConstraint<TwoBoneIKConstraintJob, TwoBoneIKConstraintData, TwoBoneIKConstraintJobBinder<TwoBoneIKConstraintData>>)(object)character.refs.ikLeft).weight = ((!character.data.currentItem.rightHandOnly) ? 1 : 0);
			}
			else
			{
				character.refs.ikRig.weight = 0f;
			}
		}
	}

	private void Land(float sinceGrounded)
	{
	}

	private void Jump()
	{
	}

	private void StartJump()
	{
	}

	private void StartClimb()
	{
	}

	public void PlaySpecificAnimation(string animationName)
	{
		if (!((Object)(object)character.refs.animator == (Object)null))
		{
			character.refs.animator.Play(animationName, 0, 0f);
		}
	}

	public void PrepIK()
	{
	}

	public void ConfigureIK()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)character.refs.IKHandTargetLeft == (Object)null))
		{
			if (Object.op_Implicit((Object)(object)character.data.currentItem))
			{
				Transform iKHandTargetLeft = character.refs.IKHandTargetLeft;
				Vector3 itemPosLeft = character.refs.items.GetItemPosLeft(character.data.currentItem);
				Quaternion val = (character.refs.IKHandTargetLeft.rotation = character.refs.items.GetItemRotLeft(character.data.currentItem));
				iKHandTargetLeft.SetPositionAndRotation(itemPosLeft, val);
				character.refs.IKHandTargetRight.SetPositionAndRotation(character.refs.items.GetItemPosRight(character.data.currentItem), character.refs.items.GetItemRotRight(character.data.currentItem));
			}
			else if (ReachIK())
			{
				character.refs.IKHandTargetRight.position = character.refs.animationHeadTransform.position + character.refs.animationLookTransform.TransformDirection(new Vector3(0.15f, -0.1f, 1.5f));
				character.refs.IKHandTargetRight.localEulerAngles = new Vector3(ReachHandPos.x, ReachHandPos.y, ReachHandPos.z + character.data.lookValues.y);
			}
		}
	}

	internal void PlayEmote(string emoteName)
	{
		bool flag = Random.value > 0.5f;
		character.refs.view.RPC("RPCA_PlayRemove", (RpcTarget)0, new object[2] { emoteName, flag });
	}

	[PunRPC]
	private void RPCA_PlayRemove(string emoteName, bool succeeded)
	{
		if (emoteName == "A_Scout_Emote_PlayDead")
		{
			character.Fall(3f);
			character.refs.items.LockFromSwitching(3f);
			return;
		}
		if (emoteName == "A_Scout_Emote_BackFlip" && !emoting && character.data.fallSeconds <= 0f && character.data.fullyConscious)
		{
			((MonoBehaviour)this).StartCoroutine(BackflipRoutine(succeeded));
		}
		character.refs.animator.SetBool(AN_EMOTE, true);
		character.refs.animator.Play(emoteName, 0, 0f);
		sinceEmoteStart = 0f;
		emoting = true;
	}

	private IEnumerator BackflipRoutine(bool succeeded)
	{
		yield return (object)new WaitForSeconds(0.35f);
		if (character.IsLocal)
		{
			Vector3 val = -character.GetBodypart(BodypartType.Hip).transform.forward;
			val.y = 0f;
			character.AddForceAtPosition((val.normalized + Vector3.up) * 200f, character.GetBodypart(BodypartType.Hip).transform.position, 5f);
		}
		yield return (object)new WaitForSeconds(0.15f);
		if (succeeded)
		{
			character.Fall(1f);
		}
	}

	internal void SetBool(string boolKey, bool boolValue)
	{
		character.refs.animator.SetBool(boolKey, boolValue);
	}

	public void SetIdle(int index)
	{
		_idle = index;
	}

	public CharacterAnimations()
	{
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
	}
}
