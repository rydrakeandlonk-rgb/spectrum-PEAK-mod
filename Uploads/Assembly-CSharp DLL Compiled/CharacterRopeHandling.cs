using Photon.Pun;
using UnityEngine;
using Zorro.Core;

public class CharacterRopeHandling : MonoBehaviour
{
	private Character character;

	public float climbForce;

	public float climbSpeed;

	public float climbSpeedMod = 1f;

	public float climbDrag = 0.85f;

	public float staminaUsage;

	public float staminaUsageUp;

	public float staminaUsageGrab = 5f;

	private float lastInteractedRopeTime;

	private const float ropeTimeout = 0.2f;

	private PhotonView view;

	public float maxRopeAngle = 90f;

	public bool canInteractWithRope => lastInteractedRopeTime + 0.2f < Time.time;

	private void Awake()
	{
		view = ((Component)this).GetComponent<PhotonView>();
	}

	private void Start()
	{
		character = ((Component)this).GetComponent<Character>();
	}

	private void Update()
	{
		if (!view.IsMine || !character.data.isRopeClimbing)
		{
			return;
		}
		if (!ClassExtensionsMethods.UnityObjectExists<Rope>(character.data.heldRope))
		{
			view.RPC("StopRopeClimbingRpc", (RpcTarget)0, new object[1] { false });
			return;
		}
		if ((Object)(object)character.data.heldRope != (Object)null)
		{
			float angleAtPercent = character.data.heldRope.climbingAPI.GetAngleAtPercent(character.data.ropePercent);
			if (!character.data.heldRope.IsActive() || (angleAtPercent > maxRopeAngle && 180f - angleAtPercent > maxRopeAngle))
			{
				view.RPC("StopRopeClimbingRpc", (RpcTarget)0, new object[1] { false });
				return;
			}
		}
		float num = ((character.input.movementInput.y < 0f) ? 3f : 1f);
		character.data.ropePercent += character.data.heldRope.climbingAPI.GetMove() * character.input.movementInput.y * num * climbSpeed * climbSpeedMod * Time.deltaTime * character.data.heldRope.climbingAPI.UpMult(character.data.ropePercent);
		character.data.ropePercent = Mathf.Clamp01(character.data.ropePercent);
		float num2 = staminaUsage;
		if (character.input.movementInput.y > 0.01f)
		{
			num2 = staminaUsageUp;
		}
		if (character.IsLocal && (character.input.jumpWasPressed || !character.UseStamina(num2 * Time.deltaTime) || character.data.currentRagdollControll < 0.3f))
		{
			view.RPC("StopRopeClimbingRpc", (RpcTarget)0, new object[1] { character.input.jumpWasPressed });
		}
	}

	public void Stop()
	{
		lastInteractedRopeTime = Time.time;
		view.RPC("StopRopeClimbingRpc", (RpcTarget)0, new object[1] { false });
	}

	[PunRPC]
	private void StopRopeClimbingRpc(bool jumped)
	{
		if ((Object)(object)character.data.heldRope != (Object)null)
		{
			character.data.heldRope.RemoveCharacterClimbing(character);
		}
		character.data.isRopeClimbing = false;
		character.data.isJumping = false;
		character.data.sinceGrounded = 0f;
		character.data.heldRope = null;
		if (jumped)
		{
			character.refs.movement.TryJumpOffVineOrRope();
		}
	}

	private void FixedUpdate()
	{
		if (character.data.isRopeClimbing)
		{
			Climbing();
		}
		else
		{
			TryToStartWallClimb();
		}
	}

	private void Climbing()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)character.data.heldRope == (Object)null || (Object)(object)((MonoBehaviourPun)character.data.heldRope).photonView == (Object)null)
		{
			if (((MonoBehaviourPun)character).photonView.IsMine)
			{
				character.refs.climbing.StopAnyClimbing();
			}
		}
		else
		{
			character.data.ropeClimbWorldNormal = character.data.ropeClimbNormal;
			character.data.ropeClimbWorldUp = character.data.heldRope.climbingAPI.GetUp(character.data.ropePercent);
			character.AddForce(ClimbForce());
		}
	}

	private Vector3 ClimbForce()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		return (GetPosition() - character.TorsoPos()) * climbForce;
	}

	private Vector3 GetPosition()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		return character.data.heldRope.climbingAPI.GetPosition(character.data.ropePercent) + character.data.ropeClimbWorldNormal * 0.5f;
	}

	private void TryToStartWallClimb()
	{
	}

	[PunRPC]
	public void GrabRopeRpc(PhotonView ropeView, int segmentIndex)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		Rope componentInChildren = ((Component)ropeView).GetComponentInChildren<Rope>();
		if (!((Object)(object)componentInChildren == (Object)null))
		{
			lastInteractedRopeTime = Time.time;
			componentInChildren.AddCharacterClimbing(character);
			character.data.isRopeClimbing = true;
			character.data.heldRope = componentInChildren;
			character.data.ropePercent = componentInChildren.climbingAPI.GetPercentFromSegmentIndex(segmentIndex);
			character.data.ropeClimbNormal = -character.data.lookDirection_Flat;
			character.data.isClimbing = false;
			character.data.isVineClimbing = false;
			character.data.jumpsRemaining = 1;
		}
	}
}
