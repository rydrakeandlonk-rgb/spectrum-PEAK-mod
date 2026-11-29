using System;
using Photon.Pun;
using UnityEngine;
using Zorro.Core;
using Zorro.Settings;

public class CharacterClimbing : MonoBehaviour
{
	private Character character;

	public float outOfStamAttachSlide = 1f;

	public float climbForce;

	public float climbSpeed;

	public float climbSpeedMod = 1f;

	public float climbDrag = 0.85f;

	public float maxStaminaUsage = 0.2f;

	public float minStaminaUsage = 0.02f;

	[HideInInspector]
	public float climbingStamMinimumMultiplier = 1f;

	private PhotonView view;

	private Vector2 _playerSlide;

	private float sinceShake;

	private float lastInteractedPitonTime;

	private const float pitonTimeout = 0.2f;

	private Vector2 handleOffset;

	private bool sprintHasBeenPressedSinceClimb;

	[Header("Nick Stuff")]
	public float maxOutOfStamClimbTimeOnStartClimb = 2f;

	public float newSlideToOutOfStamClimbTimeFactor = 0.2f;

	public AnimationCurve convertFallVelToSlideCurve;

	private bool climbToggledOn;

	private bool lettingGo;

	private float sinceLastClimbStarted;

	public Vector2 playerSlide
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _playerSlide;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_playerSlide = value;
		}
	}

	public bool canInteractWithPiton => lastInteractedPitonTime + 0.2f < Time.time;

	private bool validJumpToClimb
	{
		get
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Invalid comparison between Unknown and I4
			if (character.input.jumpWasPressed && character.data.sinceGrounded > 0.1f && (int)((EnumSetting<OffOnMode>)(object)GameHandler.Instance.SettingsHandler.GetSetting<JumpToClimbSetting>()).Value == 1)
			{
				return true;
			}
			return false;
		}
	}

	private void Start()
	{
		view = ((Component)this).GetComponent<PhotonView>();
		this.character = ((Component)this).GetComponent<Character>();
		Character character = this.character;
		character.dragTowardsAction = (Action<Vector3, float>)Delegate.Combine(character.dragTowardsAction, new Action<Vector3, float>(GetDragged));
	}

	private void FixedUpdate()
	{
		if (Object.op_Implicit((Object)(object)character.data.currentClimbHandle))
		{
			HandleClimbHandle();
		}
		if (character.data.isClimbing)
		{
			Climbing();
		}
	}

	private void Update()
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		if (!view.IsMine)
		{
			return;
		}
		ClimbHandleUpdate();
		sinceLastClimbStarted += Time.deltaTime;
		if (character.input.usePrimaryWasReleased && lettingGo)
		{
			lettingGo = false;
			climbToggledOn = false;
			character.data.sincePressClimb = 1f;
		}
		else if (!character.data.isClimbing)
		{
			sprintHasBeenPressedSinceClimb = false;
			if ((Object)(object)character.data.currentClimbHandle == (Object)null)
			{
				TryToStartWallClimb();
			}
			return;
		}
		if (character.input.sprintWasPressed || character.input.sprintToggleWasPressed)
		{
			sprintHasBeenPressedSinceClimb = true;
		}
		if (sprintHasBeenPressedSinceClimb && (character.input.sprintIsPressed || character.input.sprintToggleIsPressed) && character.data.sinceClimbJump > 1f && character.data.outOfStaminaFor < 0.5f && character.input.movementInput.magnitude > 0.1f && character.input.movementInput.normalized.y > -0.9f)
		{
			character.refs.view.RPC("RPCA_ClimbJump", (RpcTarget)0, Array.Empty<object>());
		}
		sinceShake += Time.deltaTime;
		if (character.OutOfStamina() && sinceShake > 0.1f && character.refs.view.IsMine)
		{
			GamefeelHandler.instance.AddPerlinShake(3f * Mathf.Clamp01(character.data.outOfStaminaFor * 1f), 0.2f, 10f);
			sinceShake = 0f;
		}
		float num = maxStaminaUsage * Mathf.Clamp(character.input.movementInput.magnitude, 0f, 1f);
		float num2 = minStaminaUsage * climbingStamMinimumMultiplier;
		num = Mathf.Clamp(num, num2, maxStaminaUsage);
		if (!character.data.staticClimbCost)
		{
			num *= GetAngleUsage();
		}
		num *= character.data.staminaMod;
		if (Object.op_Implicit((Object)(object)character.data.climbMod))
		{
			num *= character.data.climbMod.staminaUsageMultiplier;
		}
		character.UseStamina(num * Time.deltaTime);
		TestAchievement();
		if (character.input.jumpWasPressed || (character.input.usePrimaryWasReleased && !climbToggledOn) || (character.input.usePrimaryWasPressed && climbToggledOn) || character.data.currentRagdollControll < 0.25f)
		{
			if (character.input.usePrimaryWasPressed && climbToggledOn)
			{
				lettingGo = true;
			}
			view.RPC("StopClimbingRpc", (RpcTarget)0, new object[1] { GetFallSpeed() });
		}
		climbingStamMinimumMultiplier = 1f;
	}

	private float GetAngleUsage()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		float num = Vector3.Angle(Vector3.up, character.data.climbNormal);
		float num2 = Mathf.InverseLerp(40f, 60f, num);
		return Mathf.Lerp(0.2f, 1f, num2);
	}

	private void ClimbHandleUpdate()
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Invalid comparison between Unknown and I4
		if (Object.op_Implicit((Object)(object)character.data.currentClimbHandle) && view.IsMine)
		{
			if (character.data.fullyPassedOut || character.data.dead)
			{
				CancelHandle(grabWall: false);
			}
			else if (character.input.interactWasPressed && canInteractWithPiton)
			{
				CancelHandle();
			}
			else if (character.input.jumpWasPressed)
			{
				if ((int)((EnumSetting<OffOnMode>)(object)GameHandler.Instance.SettingsHandler.GetSetting<JumpToClimbSetting>()).Value == 1)
				{
					CancelHandle();
				}
				else
				{
					CancelHandle(grabWall: false);
				}
			}
			else if (character.data.isRopeClimbing)
			{
				CancelHandle(grabWall: false);
			}
			else if (character.data.isVineClimbing)
			{
				CancelHandle(grabWall: false);
			}
		}
		else
		{
			handleOffset = Vector2.zero;
		}
	}

	public void CancelHandle(bool grabWall = true)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (grabWall && character.IsLocal)
		{
			TryToStartWallClimb(forceAttempt: true, ((Component)character.data.currentClimbHandle).transform.forward);
		}
		character.data.currentClimbHandle.view.RPC("RPCA_UnHang", (RpcTarget)0, new object[1] { view });
		handleOffset = Vector2.zero;
		lastInteractedPitonTime = Time.time;
	}

	private void HandleClimbHandle()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		handleOffset = Vector2.Lerp(handleOffset, character.input.movementInput, Time.fixedDeltaTime);
		if (handleOffset.magnitude > 0.3f && view.IsMine)
		{
			CancelHandle();
			return;
		}
		character.data.sinceGrounded = 0f;
		Vector3 val = (character.GetBodypartRig(BodypartType.Hand_R).position + character.GetBodypartRig(BodypartType.Hand_L).position) * 0.5f;
		Vector3 val2 = ((Component)character.data.currentClimbHandle).transform.TransformPoint(new Vector3(0f, -0.7f, -0.3f));
		character.MoveBodypartTowardsPoint(BodypartType.Hand_L, val2, 100f);
		character.MoveBodypartTowardsPoint(BodypartType.Hand_R, val2, 100f);
		Vector3 val3 = character.TorsoPos() - val;
		Vector3 val4 = val2 + val3 - character.TorsoPos();
		val4 += ((Component)character.data.currentClimbHandle).transform.up * handleOffset.y;
		val4 += ((Component)character.data.currentClimbHandle).transform.right * handleOffset.x;
		character.AddForce(val4 * 50f);
	}

	public void StopClimbing()
	{
		if (view.IsMine)
		{
			view.RPC("StopClimbingRpc", (RpcTarget)0, new object[1] { GetFallSpeed() });
		}
	}

	[PunRPC]
	public void RPCA_ClimbJump(PhotonMessageInfo info)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (character.IsLocal && !info.Sender.IsLocal)
		{
			Debug.LogError((object)"Only the local player can execute their own ClimbJump!");
			return;
		}
		character.data.sinceClimbJump = 0f;
		character.UseStamina(0.2f);
		playerSlide += character.input.movementInput.normalized * 8f;
		if (view.IsMine && !character.isBot)
		{
			GamefeelHandler.instance.AddPerlinShake(10f, 0.5f, 10f);
			GUIManager.instance.ClimbJump();
		}
	}

	private void GetDragged(Vector3 targetPos, float force)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		CharacterData data = character.data;
		data.climbPos += Vector3.ClampMagnitude(targetPos - character.Center, 1f) * (force * Time.fixedDeltaTime * 0.1f);
	}

	private void Climbing()
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		if (!character.OutOfStamina())
		{
			character.data.sinceGrounded = 0f;
		}
		if (character.data.sinceClimbJump > 0.5f)
		{
			playerSlide += Vector2.down * 200f * Mathf.Clamp01(Mathf.Pow(Mathf.Clamp(character.data.outOfStaminaClimbingFor, 0f, 5f) * 0.15f, 2f)) * Time.fixedDeltaTime;
		}
		RaycastHit val = SampleWall(GetRequestedPostition());
		if (!Object.op_Implicit((Object)(object)val.transform))
		{
			if (view.IsMine)
			{
				view.RPC("StopClimbingRpc", (RpcTarget)0, new object[1] { GetFallSpeed() });
			}
		}
		else
		{
			character.refs.movement.ApplyExtraDrag(climbDrag);
			character.AddForce(GetClimbDirection());
		}
	}

	private float GetFallSpeed()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		float num = Mathf.InverseLerp(-5f, -60f, playerSlide.y) * 5f;
		float num2 = 0f;
		return Mathf.Max(num, num2);
	}

	private Vector3 GetRequestedPostition()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = Vector3.ProjectOnPlane(Vector3.up, character.data.climbNormal);
		Vector3 normalized = val.normalized;
		val = Vector3.Cross(normalized, character.data.climbNormal);
		Vector3 normalized2 = val.normalized;
		Vector3 val2 = Vector3.zero;
		ClimbModifierSurface climbMod = character.data.climbMod;
		float num = 1f;
		if (Object.op_Implicit((Object)(object)climbMod))
		{
			num = climbMod.speedMultiplier;
		}
		if (Object.op_Implicit((Object)(object)climbMod) && climbMod.onlySlideDown)
		{
			val2 += normalized * -3f;
		}
		else if (character.data.sinceClimbJump > 0.5f && !character.OutOfStamina())
		{
			val2 = ((!(character.input.movementInput.y < 0f)) ? (val2 + normalized * (character.input.movementInput.y * character.data.staminaMod * num)) : (val2 + normalized * -3f));
		}
		val2 += playerSlide.y * normalized * num;
		val2 += playerSlide.x * -normalized2 * num;
		val2 += normalized * -0.5f * Mathf.Clamp01(character.data.slippy);
		UpdateClimbDrag(climbMod);
		val2 += -normalized2 * (character.input.movementInput.x * character.data.staminaMod * num);
		if (Object.op_Implicit((Object)(object)character.data.currentClimbHandle))
		{
			Vector3 val3 = Vector3.ClampMagnitude(HandlePos() - character.data.climbPos, 1f) * 5f;
			float num2 = 1f;
			if (character.data.sinceClimbHandle > 0.5f)
			{
				num2 = Mathf.Lerp(1f, 0.15f, character.input.movementInput.magnitude);
			}
			val2 = Vector3.Lerp(val2, val3, num2);
		}
		return character.data.climbPos + val2 * (climbSpeed * Time.fixedDeltaTime * climbSpeedMod);
	}

	private void UpdateClimbDrag(ClimbModifierSurface climbMod)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		float num = 1f;
		Object.op_Implicit((Object)(object)climbMod);
		float num2 = Mathf.Clamp01((0f - playerSlide.y - 10f) / 10f);
		num2 = 1f;
		if (playerSlide.y < 0f && character.OutOfStamina())
		{
			playerSlide = new Vector2(playerSlide.x * 0.97f, playerSlide.y * Mathf.Lerp(1f, 0.97f, num2));
			playerSlide = Vector2.MoveTowards(playerSlide, new Vector2(0f, Mathf.Lerp(playerSlide.y, 0f, num2)), Time.fixedDeltaTime * 15f);
		}
		else
		{
			playerSlide = new Vector2(playerSlide.x * 0.97f, playerSlide.y * 0.97f);
			playerSlide = Vector2.MoveTowards(playerSlide, Vector2.zero, Time.fixedDeltaTime * 15f);
		}
	}

	[PunRPC]
	private void StartClimbRpc(Vector3 climbPos, Vector3 climbNormal)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		float num = 0f;
		if (character.data.hasClimbedSinceGrounded)
		{
			Vector3 val = GetVisualClimberPos(climbPos, climbNormal) - (character.Center + Vector3.up * 0.5f);
			val = Vector3.ProjectOnPlane(val * 1.5f, climbNormal);
			float num2 = val.magnitude;
			if (Vector3.Dot(val, Vector3.up) < 0f)
			{
				num2 = 0f;
			}
			num2 = Mathf.Max(num2, 0.1f);
			if (character.data.sinceGrabFriend > 0.5f)
			{
				character.UseStamina(0.15f * num2);
			}
			if (character.OutOfStamina())
			{
				num += (0f - num2) * outOfStamAttachSlide;
			}
		}
		if (character.data.avarageVelocity.y < 0f)
		{
			num += 0f - convertFallVelToSlideCurve.Evaluate(0f - character.data.avarageVelocity.y);
		}
		character.OutOfStamina();
		playerSlide = new Vector2(playerSlide.x, num);
		if (num < 0f && character.data.outOfStaminaClimbingFor < maxOutOfStamClimbTimeOnStartClimb)
		{
			character.data.outOfStaminaClimbingFor *= 0.5f;
			character.data.outOfStaminaClimbingFor += num * (0f - newSlideToOutOfStamClimbTimeFactor);
			character.data.outOfStaminaClimbingFor = Mathf.Clamp(character.data.outOfStaminaClimbingFor, 0f, maxOutOfStamClimbTimeOnStartClimb);
		}
		character.data.climbPos = climbPos;
		character.data.climbNormal = climbNormal;
		character.data.hasClimbedSinceGrounded = true;
		character.data.isClimbing = true;
		character.data.isGrounded = false;
		character.data.sinceStartClimb = 0f;
		character.OnStartClimb();
	}

	private Vector3 HandlePos()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		return ((Component)character.data.currentClimbHandle).transform.position + Vector3.down * 1.5f;
	}

	private Vector3 GetClimbDirection()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		return (VisualClimberPos() - character.TorsoPos()) * climbForce;
	}

	private Vector3 VisualClimberPos()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		return GetVisualClimberPos(character.data.climbPos, character.data.climbNormal);
	}

	private Vector3 GetVisualClimberPos(Vector3 samplePos, Vector3 sampleNormal)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return samplePos + sampleNormal * 0.4f;
	}

	private RaycastHit SampleWall(Vector3 samplePos)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		character.data.staticClimbCost = false;
		Vector3 val = RaycastPos();
		Vector3 to = samplePos + character.data.climbNormal * 0.5f;
		Vector3 to2 = samplePos + character.data.climbNormal * -1f;
		RaycastHit val2 = HelperFunctions.LineCheck(val, to, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
		if ((Object)(object)val2.transform == (Object)null)
		{
			val2 = HelperFunctions.LineCheck(val, to2, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
		}
		if ((Object)(object)val2.transform == (Object)null)
		{
			val2 = HelperFunctions.LineCheck(val, to2, HelperFunctions.LayerType.TerrainMap, 0.1f, (QueryTriggerInteraction)1);
		}
		if ((Object)(object)val2.transform == (Object)null)
		{
			val2 = HelperFunctions.LineCheck(val, to2, HelperFunctions.LayerType.TerrainMap, 0.2f, (QueryTriggerInteraction)1);
		}
		if ((Object)(object)val2.transform == (Object)null)
		{
			val2 = HelperFunctions.LineCheck(val, to2, HelperFunctions.LayerType.TerrainMap, 0.3f, (QueryTriggerInteraction)1);
		}
		if ((Object)(object)val2.transform == (Object)null)
		{
			val2 = HelperFunctions.LineCheck(val, to2, HelperFunctions.LayerType.TerrainMap, 0.4f, (QueryTriggerInteraction)1);
		}
		if ((Object)(object)val2.transform == (Object)null)
		{
			return default;
		}
		if (Object.op_Implicit((Object)(object)val2.transform))
		{
			character.data.climbMod = ((Component)val2.collider).GetComponent<ClimbModifierSurface>();
			float num = Vector3.Angle(val2.normal, Vector3.up);
			if (Object.op_Implicit((Object)(object)character.data.climbMod))
			{
				num = character.data.climbMod.OverrideClimbAngle(character, num);
				character.data.staticClimbCost = character.data.climbMod.staticClimbCost;
			}
			float num2 = num - 90f;
			if (num2 > 0f)
			{
				if (Mathf.Abs(num2) > (float)(character.OutOfStamina() ? 60 : 80))
				{
					return default;
				}
			}
			else if (character.data.sinceClimbJump > 0.3f)
			{
				if (character.input.movementInput.magnitude < 0.1f)
				{
					if (Mathf.Abs(num2) > 60f)
					{
						CheckFallDamage(val2);
						return default;
					}
				}
				else if (Mathf.Abs(num2) > 40f)
				{
					CheckFallDamage(val2);
					return default;
				}
			}
			if ((Object)(object)character.data.climbMod != (Object)null)
			{
				character.data.climbMod.OnClimb(character);
			}
			character.data.climbPos = val2.point;
			character.data.climbNormal = val2.normal;
			character.data.climbHit = val2;
		}
		return val2;
	}

	private void CheckFallDamage(RaycastHit hit)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (playerSlide.y > 0f)
		{
			return;
		}
		float num = (Mathf.Abs(playerSlide.y) - 15f) * 0.035f;
		if (!(num < 0.1f))
		{
			num -= 0.05f;
			character.data.sinceGrounded = 0f;
			playerSlide = Vector2.zero;
			if (num > 0.3f && character.IsLocal)
			{
				character.Fall(num * 5f);
			}
			num *= Ascents.fallDamageMultiplier;
			if (character.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Injury, num) && num >= 0.025f)
			{
				Singleton<AchievementManager>.Instance.AddToRunBasedFloat(RUNBASEDVALUETYPE.FallDamageTaken, num);
			}
		}
	}

	private bool AcceptableGrabAngle(Vector3 normal, Collider collider)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		float num = Vector3.Angle(normal, Vector3.up);
		ClimbModifierSurface component = ((Component)collider).GetComponent<ClimbModifierSurface>();
		if (Object.op_Implicit((Object)(object)component))
		{
			num = component.OverrideClimbAngle(character, num);
		}
		float num2 = num - 90f;
		if (num2 > 0f)
		{
			if (Mathf.Abs(num2) > 80f)
			{
				return false;
			}
		}
		else if (Mathf.Abs(num2) > 40f)
		{
			return false;
		}
		return true;
	}

	private void TryToStartWallClimb(bool forceAttempt = false, Vector3 overide = default(Vector3), bool botGrab = false, float raycastDistance = 1.25f)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		string text = "Trying to start wall climb.";
		if (!CanClimb() || lettingGo || (character.isBot && !botGrab) || !view.IsMine)
		{
			return;
		}
		Vector3 val = ((Component)MainCamera.instance).transform.position;
		Vector3 val2 = character.data.lookDirection;
		if (botGrab)
		{
			val = character.Center;
			val2 = character.data.lookDirection_Flat.normalized;
		}
		if (forceAttempt)
		{
			val2 = overide;
		}
		Vector3 to = val + val2 * raycastDistance;
		RaycastHit val3 = HelperFunctions.LineCheck(val, to, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
		if (!Object.op_Implicit((Object)(object)val3.transform))
		{
			val3 = HelperFunctions.LineCheck(val, to, HelperFunctions.LayerType.TerrainMap, 0.05f, (QueryTriggerInteraction)1);
		}
		if (!Object.op_Implicit((Object)(object)val3.transform))
		{
			val3 = HelperFunctions.LineCheck(val, to, HelperFunctions.LayerType.TerrainMap, 0.1f, (QueryTriggerInteraction)1);
		}
		if (!Object.op_Implicit((Object)(object)val3.transform) || !AcceptableGrabAngle(val3.normal, val3.collider) || (!(sinceLastClimbStarted > 1f) && character.OutOfStamina()) || Object.op_Implicit((Object)(object)character.data.carrierCondor))
		{
			return;
		}
		character.data.sinceCanClimb = 0f;
		if ((character.data.sincePressClimb < 0.1f || validJumpToClimb) | forceAttempt | botGrab)
		{
			character.refs.items.EquipSlot(Optionable<byte>.None);
			if (((EnumSetting<ClimbInputSetting.InputMode>)GameHandler.Instance.SettingsHandler.GetSetting<ClimbInputSetting>()).Value == ClimbInputSetting.InputMode.SettingToggle)
			{
				climbToggledOn = true;
			}
			sinceLastClimbStarted = 0f;
			view.RPC("StartClimbRpc", (RpcTarget)0, new object[2] { val3.point, val3.normal });
			text += "\nClimb started.";
		}
	}

	public bool CanClimb()
	{
		if (character.data.sinceClimb < 0.2f)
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

	private Vector3 RaycastPos()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return character.data.climbPos + character.data.climbNormal * 0.4f;
	}

	public void StopAnyClimbing()
	{
		if (Object.op_Implicit((Object)(object)character))
		{
			character.data.carrierCondor = null;
			if (character.data.isVineClimbing)
			{
				character.refs.vineClimbing.Stop();
			}
			else if (character.data.isRopeClimbing)
			{
				character.refs.ropeHandling.Stop();
			}
			else if (Object.op_Implicit((Object)(object)character.data.currentClimbHandle))
			{
				CancelHandle(grabWall: false);
			}
			else if (character.data.isClimbing)
			{
				view.RPC("StopClimbingRpc", (RpcTarget)0, new object[1] { 0f });
			}
		}
	}

	[PunRPC]
	public void StopClimbingRpc(float setFall, PhotonMessageInfo info)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (character.IsLocal && !info.Sender.IsMasterClient && !info.Sender.IsLocal)
		{
			Debug.LogError((object)(info.Sender.NickName + " [" + info.Sender.UserId + "] tried to stop me (" + ((Object)this).name + ") from climbing. They can't do that!"));
			return;
		}
		character.data.isClimbing = false;
		character.data.isJumping = false;
		character.data.sinceGrounded = setFall;
		if (character.OutOfStamina())
		{
			character.data.sinceGrounded = Mathf.Clamp(character.data.sinceGrounded, 0.5f, 1000f);
		}
		playerSlide = Vector2.zero;
		climbToggledOn = false;
	}

	internal void StartHang(ClimbHandle climbHandle)
	{
		character.data.currentClimbHandle = climbHandle;
		character.data.sinceClimbHandle = 0f;
		character.data.sinceGrounded = 0f;
		lastInteractedPitonTime = Time.time;
		character.data.carrierCondor = null;
	}

	internal void TryClimb(float raycastDistance = 1.25f)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		TryToStartWallClimb(forceAttempt: false, default, botGrab: true, raycastDistance);
	}

	internal void TestAchievement()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (character.IsLocal && character.data.isClimbing && (character.Center.y - character.data.lastGroundedHeight) * CharacterStats.unitsToMeters >= 50f)
		{
			Singleton<AchievementManager>.Instance.ThrowAchievement(ACHIEVEMENTTYPE.EnduranceBadge);
		}
	}
}
