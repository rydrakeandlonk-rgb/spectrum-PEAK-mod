using Photon.Pun;
using UnityEngine;

public class CharacterVineClimbing : MonoBehaviour
{
	private Character character;

	private float _currentClimbInput;

	public float climbForce;

	public float climbSpeed;

	public float climbSpeedMod = 1f;

	[Range(1f, 2f)]
	public float slideFactor = 1.3f;

	[Range(0.9f, 0.9999f)]
	public float slideDeceleration = 0.985f;

	public float staminaUsage;

	private const float minVinePercent = 0.01f;

	private const float maxVinePercent = 0.99f;

	public float staminaUsageGrab = 0.01f;

	private PhotonView view;

	private float attachVel;

	private const float syncPeriod = 0.25f;

	private const float idleStaminaCost = 0.005f;

	private float syncC;

	private float lastInteractedVineTime;

	private const float vineTimeout = 0.2f;

	public bool canInteractVine => lastInteractedVineTime + 0.2f < Time.time;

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
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (!character.IsLocal || !character.data.isVineClimbing || Time.timeScale == 0f)
		{
			return;
		}
		if ((Object)(object)character.data.heldVine == (Object)null)
		{
			Stop();
			return;
		}
		float sign = character.data.heldVine.GetSign(character.data.lookDirection_Flat, character.data.vinePercent);
		_currentClimbInput = sign * character.input.movementInput.y;
		float num = ((Sliding() || Mathf.Abs(character.input.movementInput.y) < 0.01f) ? 0.005f : staminaUsage);
		if (character.input.jumpWasPressed || !character.UseStamina(num * Time.deltaTime) || character.data.currentRagdollControll < 0.5f)
		{
			view.RPC("StopVineClimbingRpc", (RpcTarget)0, new object[1] { character.input.jumpWasPressed });
			return;
		}
		syncC += Time.deltaTime;
		if (syncC > 0.25f)
		{
			syncC = 0f;
			view.RPC("RPCA_SyncVineClimb", (RpcTarget)1, new object[2]
			{
				character.data.vinePercent,
				attachVel
			});
		}
	}

	[PunRPC]
	private void RPCA_SyncVineClimb(float p, float vel)
	{
		character.data.vinePercent = p;
		attachVel = vel;
	}

	private void FixedUpdate()
	{
		if (!character.data.isVineClimbing)
		{
			return;
		}
		if ((Object)(object)character.data.heldVine == (Object)null)
		{
			Stop();
			return;
		}
		float num = character.data.heldVine.LengthFactor();
		if (Sliding())
		{
			float vinePercent = character.data.vinePercent;
			if (vinePercent > 0.99f || vinePercent < 0.01f)
			{
				attachVel = 0f;
			}
			else
			{
				attachVel *= slideDeceleration;
			}
			character.data.vinePercent += slideFactor * num * Time.deltaTime * attachVel;
		}
		else
		{
			attachVel = 0f;
			float num2 = num * climbSpeed * climbSpeedMod * Time.deltaTime * _currentClimbInput;
			character.data.vinePercent = Mathf.Clamp(character.data.vinePercent + num2, 0.01f, 0.99f);
		}
		Climbing();
	}

	public bool Sliding()
	{
		return Mathf.Abs(attachVel) > 3f;
	}

	public void Stop()
	{
		lastInteractedVineTime = Time.time;
		view.RPC("StopVineClimbingRpc", (RpcTarget)0, new object[1] { false });
	}

	[PunRPC]
	private void StopVineClimbingRpc(bool jumped)
	{
		character.data.isVineClimbing = false;
		character.data.isJumping = false;
		character.data.sinceGrounded = 0f;
		syncC = 0f;
		if (jumped)
		{
			character.refs.movement.TryJumpOffVineOrRope();
		}
	}

	private void Climbing()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		Vector3 move = (character.data.heldVine.GetPosition(character.data.vinePercent, 1, 1) + Vector3.down - character.TorsoPos()) * climbForce;
		character.AddForce(move);
	}

	[PunRPC]
	public void GrabVineRpc(PhotonView ropeView, int segmentIndex)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		JungleVine component = ((Component)ropeView).GetComponent<JungleVine>();
		if (!((Object)(object)component == (Object)null))
		{
			lastInteractedVineTime = Time.time;
			character.data.isRopeClimbing = false;
			character.data.isClimbing = false;
			character.data.isVineClimbing = true;
			character.data.jumpsRemaining = 1;
			character.data.heldVine = component;
			character.data.vinePercent = Mathf.Clamp(component.GetPercentFromSegmentIndex(segmentIndex), 0.01f, 0.99f);
			attachVel = component.GetVineVel(character.data.avarageVelocity, character.data.vinePercent);
			if (view.IsMine)
			{
				Vector3 position = character.data.heldVine.GetPosition(character.data.vinePercent, 1, 1);
				character.UseStamina(Mathf.Clamp(staminaUsageGrab * Vector3.Distance(position, character.TorsoPos()), 0f, 0.05f));
			}
		}
	}
}
