using Photon.Pun;
using UnityEngine;
using Zorro.Core;

[RequireComponent(typeof(PhotonView))]
public class Glider : MonoBehaviour
{
	public Item item;

	public float extraYDrag = 0.8f;

	public float extraXZDrag = 1f;

	public float soarForwardForce = 10f;

	public float sinceGroundedOnClose = 2f;

	public Animator anim;

	public TrailRenderer trailLeft;

	public TrailRenderer trailRight;

	public float trailTime = 2f;

	public float stamUse = 10f;

	private bool _gliding;

	private bool _usedExtraOpeningCost;

	public float extraOpeningCost = 0.05f;

	private float totalGlideDistance;

	private Vector3 previousPosition;

	public const int GLIDER_ACHIEVEMENT_DISTANCE = 100;

	private bool threwAchievement;

	public GameObject sfxLoop;

	private void Start()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		totalGlideDistance = 0f;
		previousPosition = ((Component)this).transform.position;
	}

	private void FixedUpdate()
	{
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		_gliding = false;
		item.blocksSprint = false;
		if (Object.op_Implicit((Object)(object)item.holderCharacter) && item.holderCharacter.data.fullyConscious)
		{
			if (!item.holderCharacter.data.isGrounded)
			{
				if (!item.holderCharacter.OutOfStamina())
				{
					if (item.holderCharacter.IsLocal)
					{
						if (!_usedExtraOpeningCost)
						{
							item.holderCharacter.UseStamina(extraOpeningCost);
							_usedExtraOpeningCost = true;
						}
						item.holderCharacter.UseStamina(stamUse * Time.fixedDeltaTime);
					}
					item.holderCharacter.data.sinceGrounded = Mathf.Clamp01(item.holderCharacter.data.sinceGrounded);
					if (item.holderCharacter.data.fallSeconds <= 0f)
					{
						item.holderCharacter.refs.movement.ApplyGlider(extraYDrag, extraXZDrag, soarForwardForce * item.holderCharacter.data.sinceGrounded);
					}
					else
					{
						item.holderCharacter.refs.movement.ApplyGlider(extraYDrag, extraXZDrag, 0f);
					}
					_gliding = true;
					item.blocksSprint = true;
				}
				if (!threwAchievement && item.holderCharacter.IsLocal)
				{
					totalGlideDistance += Vector3.Distance(Util.ZeroY(previousPosition), Util.ZeroY(((Component)this).transform.position)) * CharacterStats.unitsToMeters;
					if (totalGlideDistance >= 100f)
					{
						threwAchievement = true;
						Singleton<AchievementManager>.Instance.ThrowAchievement(ACHIEVEMENTTYPE.HangGlidingBadge);
					}
				}
			}
			else if (item.holderCharacter.IsLocal)
			{
				totalGlideDistance = 0f;
				_usedExtraOpeningCost = true;
			}
			previousPosition = ((Component)this).transform.position;
		}
		sfxLoop.SetActive(_gliding);
	}

	private void Update()
	{
		trailLeft.time = Mathf.Lerp(trailLeft.time, _gliding ? trailTime : 0f, Time.deltaTime * 4f);
		trailRight.time = trailLeft.time;
		if (trailLeft.time < 0.15f)
		{
			trailLeft.Clear();
			trailRight.Clear();
		}
	}
}
