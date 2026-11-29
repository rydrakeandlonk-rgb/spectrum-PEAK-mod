using System;
using System.Collections;
using System.Collections.Generic;
using Peak.Afflictions;
using Photon.Pun;
using UnityEngine;
using Zorro.ControllerSupport;
using Zorro.Core;
using Zorro.Settings;

public class CharacterMovement : MonoBehaviour
{
	[Serializable]
	public readonly struct PlayerGroundSample(Vector3 point, Vector3 normal)
	{
		public readonly bool IsValid = true;

		public readonly Vector3 point = point;

		public readonly Vector3 normal = normal;

		public static PlayerGroundSample Null => default;
	}

	private Character character;

	public float movementForce = 10f;

	public float movementModifier = 1f;

	private float waterMovementModifier = 1f;

	private float waterJumpModifier = 1f;

	public bool sprintAnimationDisabled;

	public float sprintMultiplier = 1f;

	public float sprintStaminaUsage = 0.025f;

	public float drag = 0.85f;

	public float movementTurnSpeed = 2f;

	public float animationForce = 100f;

	public float animationTorque = 10f;

	public float standForce;

	public float standSmooth = 0.2f;

	public float jumpImpulse;

	public float jumpGravity = 10f;

	public float jumpStaminaUsage;

	public float jumpStaminaUsageSprinting;

	public float maxGravity = -20f;

	public AnimationCurve jumpGravityCurve;

	public float gravityCurveSpeed = 1f;

	public float airMovementTurnSpeed = 2f;

	public SFX_Instance[] boostPlayer;

	private MouseSensitivitySetting mouseSensSetting;

	private ControllerSensitivitySetting controllerSensSetting;

	private InvertXSetting invertXSetting;

	private InvertYSetting invertYSetting;

	[HideInInspector]
	public bool rocketActive;

	[HideInInspector]
	public bool rocketLit;

	private bool rocketExploded;

	private float _currentRocketTime;

	public float rocketTime = 3f;

	public float rocketForce = 30f;

	public float rocketTorque = 200f;

	public float rocketDrag = 0.95f;

	public float jetpackFuelDecaySpeed = 20f;

	public float jetpackSinceGroundedDecay = 5f;

	public float jetpackForce = 10f;

	private float tsMul;

	private bool sprintToggleEnabled;

	private bool crouchToggleEnabled;

	public float balloonFloatMultiplier;

	public float balloonJumpMultiplier;

	public AnimationCurve superJumpCurve;

	public float sinceGrounded;

	private float fallDamageCap;

	private float fallDamageCapEndTime;

	private float fallDamageTime = 1.5f;

	private float shakeCooldown;

	private float maxAngle = 50f;

	private List<PlayerGroundSample> groundSamples = new List<PlayerGroundSample>();

	private List<PlayerGroundSample> groundSamples_All = new List<PlayerGroundSample>();

	public GameObject explosionPrefab;

	private float CurrentMovementForce
	{
		get
		{
			if (!Application.isPlaying || !((Object)(object)character != (Object)null) || !((Object)(object)character.data != (Object)null))
			{
				return 0f;
			}
			return GetMovementForce();
		}
	}

	public bool hasJetpack
	{
		get
		{
			BackpackSlot backpackSlot = character.player.GetBackpackSlot();
			if (backpackSlot.IsEmpty())
			{
				return false;
			}
			return backpackSlot.backpackType == BackpackSlot.BackpackType.Jetpack;
		}
	}

	private void Start()
	{
		character = ((Component)this).GetComponent<Character>();
		mouseSensSetting = GameHandler.Instance.SettingsHandler.GetSetting<MouseSensitivitySetting>();
		controllerSensSetting = GameHandler.Instance.SettingsHandler.GetSetting<ControllerSensitivitySetting>();
		invertXSetting = GameHandler.Instance.SettingsHandler.GetSetting<InvertXSetting>();
		invertYSetting = GameHandler.Instance.SettingsHandler.GetSetting<InvertYSetting>();
	}

	internal bool CanMoveCamera()
	{
		if (character.data.usingWheel)
		{
			return false;
		}
		return true;
	}

	private void Update()
	{
		sinceGrounded = character.data.sinceGrounded;
		if (Object.op_Implicit((Object)(object)character.data.lastStoodOnPlayer))
		{
			CheckForPalJump(character.data.lastStoodOnPlayer);
		}
		if (character.IsLocal)
		{
			if (Object.op_Implicit((Object)(object)Singleton<MainCameraMovement>.Instance) && Singleton<MainCameraMovement>.Instance.isGodCam)
			{
				character.input.ResetInput();
			}
			else
			{
				character.input.Sample(character.CanDoInput());
			}
		}
		if (CanMoveCamera())
		{
			CameraLook();
		}
		if (character.input.jumpWasPressed)
		{
			TryToJump();
		}
		else if (character.input.jumpIsPressed && hasJetpack && !TryJetpack())
		{
			character.refs.backpackHandler.jetpack.ForceStopJetpack();
		}
		SetMovementState();
		character.CalculateWorldMovementDir();
	}

	private void SetCrouch(bool setCrouch)
	{
		if (setCrouch != character.data.isCrouching)
		{
			character.refs.view.RPC("RPCA_SetCrouch", (RpcTarget)0, new object[1] { setCrouch });
		}
	}

	[PunRPC]
	public void RPCA_SetCrouch(bool setCrouch)
	{
		character.data.isCrouching = setCrouch;
	}

	private void SetMovementState()
	{
		if (!character.refs.view.IsMine)
		{
			return;
		}
		if (character.input.crouchToggleWasPressed)
		{
			crouchToggleEnabled = !crouchToggleEnabled;
		}
		if ((crouchToggleEnabled || character.input.crouchIsPressed) && character.data.isGrounded)
		{
			SetCrouch(setCrouch: true);
		}
		else
		{
			SetCrouch(setCrouch: false);
		}
		if (character.data.sinceGrounded > 0.2f || character.data.isSprinting || character.data.isClimbing || character.data.isRopeClimbing)
		{
			SetCrouch(setCrouch: false);
		}
		if (!character.data.isGrounded || character.data.isSprinting)
		{
			crouchToggleEnabled = false;
		}
		if (character.data.isGrounded)
		{
			if ((character.input.sprintWasPressed || character.input.sprintToggleWasPressed) && ((EnumSetting<SprintInputSetting.InputMode>)GameHandler.Instance.SettingsHandler.GetSetting<SprintInputSetting>()).Value == SprintInputSetting.InputMode.SettingToggle)
			{
				sprintToggleEnabled = !sprintToggleEnabled;
			}
			character.data.isSprinting = character.input.movementInput.y > 0.01f && (character.input.sprintIsPressed || character.input.sprintToggleIsPressed || sprintToggleEnabled) && character.CheckSprint() && !character.OutOfRegularStamina() && !character.refs.afflictions.isStruggling;
			if (character.data.isSprinting)
			{
				character.UseStamina(sprintStaminaUsage * Time.deltaTime);
			}
			else
			{
				sprintToggleEnabled = false;
			}
		}
		else
		{
			character.data.isSprinting = character.input.movementInput.y > 0.01f && (character.input.sprintIsPressed || character.input.sprintToggleIsPressed || sprintToggleEnabled) && character.CheckSprint();
			if (!character.data.isSprinting)
			{
				sprintToggleEnabled = false;
			}
		}
	}

	private void CameraLook()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		float num = (((int)InputHandler.GetCurrentUsedInputScheme() == 0) ? ((FloatSetting)mouseSensSetting).Value : ((FloatSetting)controllerSensSetting).Value);
		int num2 = 1;
		character.data.lookValues.x += character.input.lookInput.x * num * (float)(((int)((EnumSetting<OffOnMode>)(object)invertXSetting).Value == 0) ? 1 : (-1));
		character.data.lookValues.y += character.input.lookInput.y * num * (float)(((int)((EnumSetting<OffOnMode>)(object)invertYSetting).Value == 0) ? 1 : (-1)) * (float)num2;
		character.data.lookValues.y = Mathf.Clamp(character.data.lookValues.y, -85f, 85f);
		character.RecalculateLookDirections();
	}

	private void FixedUpdate()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		UpdateVariables();
		RaycastGroundCheck();
		EvaluateGroundChecks();
		if (character.data.isGrounded && character.CheckStand())
		{
			Stand();
		}
		Vector3 gravityForce = GetGravityForce();
		float num = GetMovementForce();
		if (character.data.shouldPetrify)
		{
			num *= 1f - character.data.passOutValue;
		}
		if (Object.op_Implicit((Object)(object)character.data.currentItem))
		{
			character.refs.items.AddGravity(gravityForce);
			character.refs.items.AddMovementForce(num);
			character.refs.items.AddDrag(drag);
		}
		float currentRagdollControll = character.data.currentRagdollControll;
		Vector3 gravity = gravityForce * (currentRagdollControll * balloonFloatMultiplier);
		float num2 = num * currentRagdollControll;
		float force = animationForce * currentRagdollControll;
		float torque = animationTorque * currentRagdollControll;
		List<Bodypart> partList = character.refs.ragdoll.partList;
		int count = partList.Count;
		for (int i = 0; i < count; i++)
		{
			Bodypart bodypart = partList[i];
			bodypart.Animate(force, torque);
			if (!character.data.isGrounded)
			{
				bodypart.Gravity(gravity);
			}
			bodypart.ToggleUseGravity(currentRagdollControll < 0.9f);
			bodypart.AddMovementForce(num2);
			bodypart.Drag(drag);
			bodypart.ApplyForces();
		}
		ResetFixedVars();
	}

	public void SetWaterMovementModifier(float movement, float jump, bool sprintAnimationDisabled)
	{
		waterMovementModifier = Mathf.Min(movement, waterMovementModifier);
		waterJumpModifier = Mathf.Min(jump, waterJumpModifier);
		this.sprintAnimationDisabled = sprintAnimationDisabled;
	}

	private void ResetFixedVars()
	{
		waterMovementModifier = 1f;
		waterJumpModifier = 1f;
	}

	public void ApplyExtraDrag(float extraDrag, bool ignoreRagdoll = false)
	{
		if (Object.op_Implicit((Object)(object)character.data.currentItem))
		{
			character.refs.items.AddDrag(Mathf.Lerp(1f, extraDrag, character.data.currentRagdollControll));
		}
		for (int i = 0; i < character.refs.ragdoll.partList.Count; i++)
		{
			character.refs.ragdoll.partList[i].Drag(extraDrag, ignoreRagdoll);
		}
	}

	public void ApplyParasolDrag(float extraDrag, float extraXZDrag, bool ignoreRagdoll = false)
	{
		if (Object.op_Implicit((Object)(object)character.data.currentItem))
		{
			character.refs.items.AddParasolDrag(Mathf.Lerp(1f, extraDrag, character.data.currentRagdollControll), Mathf.Lerp(1f, extraXZDrag, character.data.currentRagdollControll));
		}
		for (int i = 0; i < character.refs.ragdoll.partList.Count; i++)
		{
			character.refs.ragdoll.partList[i].ParasolDrag(extraDrag, extraXZDrag, ignoreRagdoll);
		}
	}

	public void ApplyGlider(float extraDrag, float extraXZDrag, float soarForwardForce)
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)character.data.currentItem) && character.data.currentItem.rig.linearVelocity.y < 0f)
		{
			character.data.currentItem.rig.linearVelocity = new Vector3(character.data.currentItem.rig.linearVelocity.x * extraXZDrag, character.data.currentItem.rig.linearVelocity.y * extraDrag, character.data.currentItem.rig.linearVelocity.z * extraXZDrag);
		}
		Vector3 forward = character.GetBodypart(BodypartType.Hip).transform.forward;
		forward.y = 0f;
		Vector3 linearVelocity = character.GetBodypartRig(BodypartType.Hip).linearVelocity;
		linearVelocity.y = Mathf.Min(linearVelocity.y, 0f);
		for (int i = 0; i < character.refs.ragdoll.partList.Count; i++)
		{
			character.refs.ragdoll.partList[i].ParasolDrag(extraDrag, extraXZDrag);
			character.refs.ragdoll.partList[i].AddForce(forward * soarForwardForce, (ForceMode)5);
		}
	}

	private float GetMovementForce()
	{
		if (!character.CheckMovement())
		{
			return 0f;
		}
		float num = Mathf.Max(movementForce * movementModifier, 0f);
		if (character.data.isSprinting)
		{
			num *= sprintMultiplier;
		}
		if (character.data.isCrouching)
		{
			num *= 0.5f;
		}
		return num * waterMovementModifier;
	}

	private void TryToJump()
	{
		bool flag = character.refs.afflictions.isStruggling && !character.OutOfStamina();
		if ((character.data.jumpsRemaining > 0 || character.data.extraJumps > 0 || flag) && character.CheckJump() && (!(character.data.sinceGrounded > 0.2f) || character.data.extraJumps > 0 || flag) && !(character.data.sinceJump < 0.1f) && (!(character.data.sinceJump < 0.3f) || character.data.extraJumps > 0) && !character.data.chargingJump)
		{
			character.refs.view.RPC("JumpRpc", (RpcTarget)0, new object[1] { false });
		}
	}

	public void TryJumpOffVineOrRope()
	{
		if (character.IsLocal)
		{
			TryToJump();
		}
	}

	private bool TryJetpack()
	{
		if (!character.IsLocal)
		{
			return false;
		}
		if (character.refs.items.currentSelectedSlot.IsSome && character.refs.items.currentSelectedSlot.Value == 3)
		{
			return false;
		}
		if (character.refs.afflictions.isStruggling)
		{
			return false;
		}
		if (!character.CheckJump())
		{
			return false;
		}
		if (character.data.sinceJump < 0.3f)
		{
			return false;
		}
		if (Character.localCharacter.player.backpackSlot.data.TryGetDataEntry<FloatItemData>(DataEntryKey.Fuel, out var value))
		{
			if (value.Value > 0f)
			{
				value.Value -= Time.deltaTime * jetpackFuelDecaySpeed;
				if (Character.localCharacter.player.backpackSlot.data.TryGetDataEntry<FloatItemData>(DataEntryKey.UseRemainingPercentage, out var value2))
				{
					value2.Value = Mathf.Clamp01(value.Value / 100f);
				}
				if (value.Value < 0f)
				{
					value.Value = 0f;
				}
			}
			character.refs.view.RPC("JetpackRPC", (RpcTarget)0, new object[1] { value.Value });
			return true;
		}
		return false;
	}

	public bool TryRocket()
	{
		BackpackSlot backpackSlot = character.player.GetBackpackSlot();
		if (backpackSlot.IsEmpty())
		{
			return false;
		}
		if (backpackSlot.backpackType != BackpackSlot.BackpackType.Rocketpack)
		{
			return false;
		}
		if (character.refs.afflictions.isStruggling)
		{
			return false;
		}
		character.refs.view.RPC("RocketRPC", (RpcTarget)0, new object[1] { 0 });
		return true;
	}

	public void DoSuperJump(float force, float time, int lowGravAmount, float lowGravTime)
	{
		((MonoBehaviour)this).StartCoroutine(SuperJumpRoutine());
		Affliction_LowGravity affliction = new Affliction_LowGravity(lowGravAmount, lowGravTime);
		character.refs.afflictions.AddAffliction(affliction);
		IEnumerator SuperJumpRoutine()
		{
			Debug.Log((object)$"Super jump {force} {time}");
			foreach (Bodypart part in character.refs.ragdoll.partList)
			{
				part.Drag(0f, ignoreRagdoll: true);
			}
			float t = 0f;
			while (t < time)
			{
				t += Time.fixedDeltaTime;
				character.data.sinceGrounded = 0f;
				foreach (Bodypart part2 in character.refs.ragdoll.partList)
				{
					float num = 1f;
					if (character.data.fallSeconds > 0f)
					{
						num = 0.5f;
					}
					part2.AddForce(superJumpCurve.Evaluate(t / time) * Vector3.up * force * num, (ForceMode)5);
				}
				yield return (object)new WaitForFixedUpdate();
			}
			while (t < lowGravTime + 2f && character.data.sinceGrounded > 0.2f)
			{
				t += Time.fixedDeltaTime;
				character.data.sinceJump = 0f;
				yield return (object)new WaitForFixedUpdate();
			}
		}
	}

	[PunRPC]
	public void RocketRPC(int type)
	{
		rocketActive = true;
		rocketExploded = false;
		if ((Object)(object)character == (Object)(object)Character.localCharacter)
		{
			Singleton<MainCameraMovement>.Instance.StartRocketing();
		}
		((MonoBehaviour)this).StartCoroutine(RocketRoutine());
		IEnumerator RocketRoutine()
		{
			Rigidbody torso = character.GetBodypartRig(BodypartType.Torso);
			Rigidbody hip = character.GetBodypartRig(BodypartType.Hip);
			foreach (Bodypart part in character.refs.ragdoll.partList)
			{
				part.Drag(0f, ignoreRagdoll: true);
			}
			float t = 0f;
			while (t < rocketTime && rocketActive)
			{
				t += Time.fixedDeltaTime;
				_currentRocketTime += Time.fixedDeltaTime;
				character.data.sinceGrounded = 0f;
				character.Fall(0.1f);
				Vector3 val = ((Component)torso).transform.up + ((Component)torso).transform.forward * 0.25f;
				foreach (Bodypart part2 in character.refs.ragdoll.partList)
				{
					part2.AddForce(val * rocketForce, (ForceMode)5);
					part2.Drag(rocketDrag, ignoreRagdoll: true);
				}
				Vector2 movementInput = character.input.movementInput;
				Vector3 right = ((Component)MainCamera.instance.cam).transform.right;
				Vector3 forward = ((Component)character.GetBodypartRig(BodypartType.Hip)).transform.forward;
				right.y = 0f;
				right.Normalize();
				forward.Normalize();
				torso.AddTorque(right * movementInput.y * rocketTorque, (ForceMode)5);
				hip.AddTorque(right * movementInput.y * rocketTorque, (ForceMode)5);
				torso.AddTorque(forward * (0f - movementInput.x) * rocketTorque, (ForceMode)5);
				hip.AddTorque(forward * (0f - movementInput.x) * rocketTorque, (ForceMode)5);
				yield return (object)new WaitForFixedUpdate();
			}
			rocketActive = false;
			_currentRocketTime = 0f;
			if (!rocketExploded)
			{
				GameObject val2 = Object.Instantiate<GameObject>(Resources.Load<GameObject>("InertRocket"), ((Component)character.refs.backpackHandler.rocketpackVisuals.rocketFX).transform.position, ((Component)character.refs.backpackHandler.rocketpackVisuals.rocketFX).transform.rotation);
				val2.GetComponent<Rigidbody>().linearVelocity = hip.linearVelocity * 1.5f;
				val2.GetComponent<Rigidbody>().angularVelocity = hip.angularVelocity;
				Object.Destroy((Object)(object)val2, 3f);
			}
			yield return (object)new WaitForSeconds(1f);
			if ((Object)(object)character == (Object)(object)Character.localCharacter)
			{
				Singleton<MainCameraMovement>.Instance.StopRocketing();
			}
		}
	}

	[PunRPC]
	public void JetpackRPC(float fuel)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		if (!character.IsLocal)
		{
			if (character.player.backpackSlot.data.TryGetDataEntry<FloatItemData>(DataEntryKey.Fuel, out var value))
			{
				value.Value = fuel;
			}
			if (character.player.backpackSlot.data.TryGetDataEntry<FloatItemData>(DataEntryKey.UseRemainingPercentage, out var value2))
			{
				value2.Value = Mathf.Clamp01(value.Value / 100f);
			}
		}
		if (!(fuel > 0f))
		{
			return;
		}
		character.refs.backpackHandler.jetpack.ActivateJetpack();
		Vector3 up = Vector3.up;
		character.data.isJumping = true;
		if (character.data.sinceGrounded > 0f)
		{
			character.data.sinceGrounded -= Time.deltaTime * jetpackSinceGroundedDecay;
			if (character.data.sinceGrounded < 0f)
			{
				character.data.sinceGrounded = 0f;
			}
		}
		foreach (Bodypart part in character.refs.ragdoll.partList)
		{
			part.AddForce(up * jetpackForce, (ForceMode)5);
		}
	}

	[PunRPC]
	public void JumpRpc(bool isPalJump)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		float staminaCostMult = 1f;
		float jumpMult = 1f;
		Vector3 jumpDir = Vector3.up;
		if (isPalJump)
		{
			staminaCostMult = 0f;
			jumpMult++;
			character.data.sincePalJump = 0f;
			jumpDir += character.data.lookDirection_Flat * 0.25f;
			for (int i = 0; i < boostPlayer.Length; i++)
			{
				boostPlayer[i].Play(character.Center);
			}
		}
		bool flag = false;
		if (character.data.jumpsRemaining > 0)
		{
			character.data.jumpsRemaining--;
		}
		else if (character.data.extraJumps > 0)
		{
			flag = true;
			character.data.extraJumps--;
		}
		character.data.isCrouching = false;
		character.data.chargingJump = true;
		if (flag && !isPalJump)
		{
			jumpMult++;
		}
		character.OnStartJump();
		((MonoBehaviour)this).StartCoroutine(IDoJump());
		GlobalEvents.TriggerCharacterJumped(character, flag);
		IEnumerator IDoJump()
		{
			character.refs.afflictions.SubtractStatus(CharacterAfflictions.STATUSTYPE.Web, 0.05f, fromRPC: true);
			character.refs.afflictions.SubtractStatus(CharacterAfflictions.STATUSTYPE.FlyTrap, 0.03f, fromRPC: true);
			float c = 0f;
			while (c < 0.1f)
			{
				character.data.sinceGrounded = 0f;
				character.data.sinceJump = 0f;
				c += Time.deltaTime;
				yield return null;
			}
			character.OnJump();
			character.data.chargingJump = false;
			character.data.isJumping = true;
			bool flag2 = !sprintAnimationDisabled && character.data.isSprinting;
			character.UseStamina((flag2 ? jumpStaminaUsageSprinting : jumpStaminaUsage) * staminaCostMult, useBonusStamina: false);
			if (character.refs.afflictions.isStruggling)
			{
				yield break;
			}
			foreach (Bodypart part in character.refs.ragdoll.partList)
			{
				part.AddForce(jumpDir * jumpImpulse * jumpMult * balloonJumpMultiplier * waterJumpModifier, (ForceMode)5);
			}
		}
	}

	private void UpdateVariables()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)character.refs.ragdoll == (Object)null) && character.refs.ragdoll.partList != null)
		{
			character.data.avarageLastFrameVelocity = character.data.avarageVelocity;
			character.data.avarageVelocity = Vector3.zero;
			List<Bodypart> partList = character.refs.ragdoll.partList;
			int count = partList.Count;
			for (int i = 0; i < count; i++)
			{
				CharacterData data = character.data;
				data.avarageVelocity += partList[i].Rig.linearVelocity;
			}
			CharacterData data2 = character.data;
			data2.avarageVelocity /= (float)count;
		}
	}

	private Vector3 GetGravityForce()
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		float num = 0f;
		if (!character.data.isGrounded && character.CheckGravity())
		{
			float num2 = character.data.sinceGrounded;
			float num3 = jumpGravityCurve.Evaluate(num2 * gravityCurveSpeed);
			num = ((!character.data.isJumping) ? Mathf.Lerp(0f, maxGravity, num3) : Mathf.Lerp(jumpGravity, maxGravity, num3));
		}
		return num * Vector3.up;
	}

	private void Stand()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		float targetHeadHeight = character.data.targetHeadHeight;
		float num = Mathf.InverseLerp(targetHeadHeight, targetHeadHeight - standSmooth, character.data.currentHeadHeight);
		float num2 = Mathf.InverseLerp(targetHeadHeight, targetHeadHeight + standSmooth, character.data.currentHeadHeight);
		Vector3 force = new Vector3(0f, (num - num2) * standForce * character.data.currentRagdollControll, 0f);
		character.GetBodypart(BodypartType.Head).AddForce(force, (ForceMode)5);
		character.GetBodypart(BodypartType.Torso).AddForce(force, (ForceMode)5);
		character.GetBodypart(BodypartType.Hip).AddForce(force, (ForceMode)5);
	}

	protected virtual void EvaluateGroundChecks()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		PlayerGroundSample playerGroundSample = PlayerGroundSample.Null;
		for (int i = 0; i < groundSamples.Count; i++)
		{
			if (!playerGroundSample.IsValid)
			{
				playerGroundSample = groundSamples[i];
			}
			else if (groundSamples[i].point.y > playerGroundSample.point.y)
			{
				playerGroundSample = groundSamples[i];
			}
		}
		if (!playerGroundSample.IsValid)
		{
			playerGroundSample = IsLodged();
		}
		if (playerGroundSample.IsValid && CanStand())
		{
			if (!character.data.isGrounded)
			{
				Land();
			}
			character.data.hasClimbedSinceGrounded = false;
			character.data.jumpsRemaining = 1;
			character.data.extraJumps = character.refs.afflictions.totalExtraJumps;
			character.data.isJumping = false;
			character.data.isGrounded = true;
			character.data.groundNormal = playerGroundSample.normal;
			character.data.groundPos = playerGroundSample.point;
			character.data.currentHeadHeight = ((Component)character.GetBodypart(BodypartType.Head).Rig).transform.position.y - playerGroundSample.point.y;
		}
		else
		{
			character.data.isGrounded = false;
		}
		groundSamples.Clear();
		groundSamples_All.Clear();
	}

	private PlayerGroundSample IsLodged()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = Vector3.zero;
		Vector3 val2 = Vector3.zero;
		PlayerGroundSample result = PlayerGroundSample.Null;
		for (int i = 0; i < groundSamples_All.Count; i++)
		{
			Vector3 normal = groundSamples_All[i].normal;
			if (normal.y > 0f)
			{
				val2 = new Vector3(Mathf.Min(val2.x, normal.x), Mathf.Min(val2.y, normal.y), Mathf.Min(val2.z, normal.z));
				val = new Vector3(Mathf.Max(val.x, normal.x), Mathf.Max(val.y, normal.y), Mathf.Max(val.z, normal.z));
			}
			if (!result.IsValid)
			{
				result = groundSamples_All[i];
			}
			else if (groundSamples_All[i].point.y > result.point.y)
			{
				result = groundSamples_All[i];
			}
		}
		Vector3 val3 = (val + val2) / 2f;
		if (val3.magnitude < 0.1f)
		{
			result = PlayerGroundSample.Null;
		}
		if (result.IsValid && !AcceptableAngle(Vector3.Angle(val3, Vector3.up)))
		{
			result = PlayerGroundSample.Null;
		}
		return result;
	}

	private bool CanStand()
	{
		if (character.data.sinceJump > 0.3f && (Object)(object)character.data.currentClimbHandle == (Object)null)
		{
			return !character.data.isClimbing;
		}
		return false;
	}

	public void CapFallDamage(float max, float time)
	{
		fallDamageCap = max;
		fallDamageCapEndTime = Time.time + time;
	}

	private void Land()
	{
		if (character.data.sinceGrounded > 0.5f)
		{
			CheckFallDamage();
			if (character.IsLocal)
			{
				GUIManager.instance.ReticleLand();
			}
			character.OnLand(character.data.sinceGrounded);
			GlobalEvents.TriggerCharacterLanded(character);
		}
	}

	private void CheckFallDamage()
	{
		if (!(FallTime() > fallDamageTime))
		{
			return;
		}
		float num = Mathf.Max(FallFactor(), 0.05f);
		num = Mathf.Min(num, MaxVelDmg());
		if (num >= 0.025f)
		{
			if (num > 0.3f && character.IsLocal)
			{
				character.Fall(num * 5f);
			}
			if (Time.time < fallDamageCapEndTime)
			{
				num = Mathf.Min(num, fallDamageCap);
				fallDamageCapEndTime = Time.time;
			}
			num *= Ascents.fallDamageMultiplier;
			num /= Ascents.etcDamageMultiplier;
			if (character.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Injury, num) && num >= 0.025f)
			{
				Singleton<AchievementManager>.Instance.AddToRunBasedFloat(RUNBASEDVALUETYPE.FallDamageTaken, num);
			}
		}
	}

	private float MaxVelDmg()
	{
		float num = Mathf.Abs(Mathf.Min(character.data.avarageLastFrameVelocity.y, 0f));
		return Mathf.Pow(Mathf.InverseLerp(10f, 20f, num), 1.5f);
	}

	public float FallTime()
	{
		float num = Mathf.Min(character.data.sinceJump, character.data.sinceGrounded);
		num = ((!(character.data.sinceGrounded - character.data.sinceJump > -0.05f)) ? (num - 0.125f) : (num - 0.375f));
		if (character.data.lastBouncedTime + 2.25f > Time.time)
		{
			num -= character.data.lastBouncedTime + 2.5f - Time.time;
		}
		return num;
	}

	private float FallFactor(float maxTime = 3f, float pow = 1.5f)
	{
		float num = FallTime();
		return Mathf.Pow(Mathf.InverseLerp(fallDamageTime, maxTime, num), 1.5f);
	}

	public void AddGroundSample(PlayerGroundSample sample)
	{
		groundSamples.Add(sample);
	}

	public void AddGroundSample_All(PlayerGroundSample sample)
	{
		groundSamples_All.Add(sample);
	}

	private bool AcceptableAngle(float angle)
	{
		float num = maxAngle;
		return angle < num;
	}

	private void RaycastGroundCheck()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = character.GetBodypartRig(BodypartType.Hip).position;
		Vector3 to = position + Vector3.down * (character.data.targetHipHeight + 0.3f);
		RaycastHit val = HelperFunctions.LineCheck(position, to, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
		if (!Object.op_Implicit((Object)(object)val.transform))
		{
			return;
		}
		CollisionModifier component = ((Component)val.collider).GetComponent<CollisionModifier>();
		if (Object.op_Implicit((Object)(object)component) && (!component.standable || !component.CanStand(character)))
		{
			return;
		}
		float num = Vector3.Angle(Vector3.up, val.normal);
		if (!AcceptableAngle(num))
		{
			if (character.data.isClimbing || character.data.isRopeClimbing || (!((double)character.data.sinceFallSlide < 0.2) && !(character.data.sinceGrounded < 2f)))
			{
				return;
			}
			character.data.sinceFallSlide = 0f;
			shakeCooldown += Time.deltaTime;
			ApplyExtraDrag(0.9f);
			LowerFall(num);
			if (shakeCooldown > 0.1f && FallTime() > fallDamageTime)
			{
				if (character.IsLocal)
				{
					GamefeelHandler.instance.AddPerlinShake(5f * FallFactor(3f, 1f), 0.2f, 10f);
				}
				shakeCooldown = 0f;
			}
		}
		else if (StandableRig(val.rigidbody) && DoGroundChecks() && character.data.groundedFor > 0.1f)
		{
			AddGroundSample(new PlayerGroundSample(val.point, val.normal));
		}
	}

	private void LowerFall(float upAngle)
	{
		float num = Mathf.InverseLerp(60f, 40f, upAngle);
		if (character.data.sinceGrounded > 1f)
		{
			character.data.sinceGrounded = Mathf.MoveTowards(character.data.sinceGrounded, 1f, num * Time.deltaTime * 2f);
		}
	}

	internal void OnCollision(Collision collision, bool collisionEnter, Bodypart bodypart)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		CollisionModifier component = ((Component)collision.collider).GetComponent<CollisionModifier>();
		if (Object.op_Implicit((Object)(object)component))
		{
			component.Collide(character, collision.contacts[0], collision, bodypart);
			if (!component.standable || !component.CanStand(character))
			{
				return;
			}
		}
		bool flag = false;
		if (StandOnPlayer(collision))
		{
			flag = true;
		}
		else if (!StandableRig(collision.rigidbody))
		{
			return;
		}
		if (rocketActive && _currentRocketTime > 1f && character.IsLocal)
		{
			character.refs.view.RPC("RocketExplodeRPC", (RpcTarget)0, Array.Empty<object>());
			rocketActive = false;
		}
		float angle = Vector3.Angle(Vector3.up, collision.contacts[0].normal);
		if (DoGroundChecks())
		{
			if (AcceptableAngle(angle) | flag)
			{
				AddGroundSample(new PlayerGroundSample(collision.contacts[0].point, collision.contacts[0].normal));
			}
			AddGroundSample_All(new PlayerGroundSample(collision.contacts[0].point, collision.contacts[0].normal));
		}
	}

	[PunRPC]
	private void RocketExplodeRPC()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Object.Instantiate<GameObject>(explosionPrefab, character.Center, Quaternion.identity);
		rocketActive = false;
		rocketExploded = true;
		_currentRocketTime = 0f;
	}

	private bool StandOnPlayer(Collision collision)
	{
		if (character.data.sincePalJump < 0.5f)
		{
			return false;
		}
		if (!Object.op_Implicit((Object)(object)collision.rigidbody))
		{
			return false;
		}
		Character componentInParent = ((Component)collision.rigidbody).GetComponentInParent<Character>();
		if ((Object)(object)componentInParent == (Object)(object)character)
		{
			return false;
		}
		if (!Object.op_Implicit((Object)(object)componentInParent))
		{
			return false;
		}
		if (character.data.isCrouching)
		{
			return false;
		}
		if (!componentInParent.data.isCrouching)
		{
			return false;
		}
		character.data.sinceStandOnPlayer = 0f;
		character.data.lastStoodOnPlayer = componentInParent;
		return true;
	}

	private void CheckForPalJump(Character c)
	{
		if (character.data.sinceStandOnPlayer < 0.3f && c.data.sinceJump < 0.3f)
		{
			character.data.lastStoodOnPlayer = null;
			if (character.refs.view.IsMine)
			{
				character.refs.view.RPC("JumpRpc", (RpcTarget)0, new object[1] { true });
			}
		}
	}

	private bool StandableRig(Rigidbody rig)
	{
		if ((Object)(object)rig == (Object)null)
		{
			return true;
		}
		if (rig.mass > 500f)
		{
			return true;
		}
		if (rig.isKinematic)
		{
			return true;
		}
		return false;
	}

	private bool DoGroundChecks()
	{
		if (character.data.isClimbing)
		{
			return false;
		}
		return true;
	}
}
