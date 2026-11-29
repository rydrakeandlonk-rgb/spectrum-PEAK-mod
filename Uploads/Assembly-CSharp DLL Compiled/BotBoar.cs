using System;
using UnityEngine;

public class BotBoar : MonoBehaviour
{
	private Bot bot;

	private Rigidbody rig_g;

	private Character character;

	private Vector3 startPosition;

	public float timeSinceSawTarget;

	public Character potentialTarget;

	public float timeLookingAtTarget;

	public float timeSprinting;

	private bool flee;

	private float outOfSightTime;

	private void Awake()
	{
		bot = ((Component)this).GetComponentInChildren<Bot>();
		character = ((Component)this).GetComponent<Character>();
	}

	private void Start()
	{
	}

	public void ClearTarget()
	{
		bot.ClearTarget();
	}

	private void Update()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		bot.navigator.SetAgentVelocity(character.GetBodypart(BodypartType.Torso).Rig.linearVelocity);
		if (bot.timeSprinting > 3f)
		{
			bot.IsSprinting = false;
		}
		if (flee)
		{
			if (bot.TargetCharacter != null && outOfSightTime < 4f)
			{
				bot.FleeFromPoint(bot.TargetCharacter.Center);
				if (bot.CanSee(bot.TargetCharacter.Head, bot.Center, 20f, 360f))
				{
					Debug.DrawLine(bot.TargetCharacter.Head, bot.Center, Color.green);
					outOfSightTime = 0f;
				}
				else
				{
					Debug.DrawLine(bot.TargetCharacter.Head, bot.Center, Color.red);
					outOfSightTime += Time.deltaTime;
				}
			}
			else
			{
				flee = false;
				outOfSightTime = 0f;
				bot.ClearTarget();
				potentialTarget = null;
			}
			return;
		}
		if (Object.op_Implicit((Object)(object)bot.TargetCharacter))
		{
			Nullable distanceToTargetCharacter = bot.DistanceToTargetCharacter;
			Vector3 valueOrDefault;
			if (distanceToTargetCharacter.HasValue)
			{
				valueOrDefault = distanceToTargetCharacter.GetValueOrDefault();
				if (valueOrDefault.magnitude > 4f)
				{
					goto IL_01c7;
				}
			}
			if (bot.timeWithTarget > 15f)
			{
				distanceToTargetCharacter = bot.DistanceToTargetCharacter;
				if (distanceToTargetCharacter.HasValue)
				{
					valueOrDefault = distanceToTargetCharacter.GetValueOrDefault();
					if (valueOrDefault.magnitude > 2f)
					{
						goto IL_01c7;
					}
				}
			}
			goto IL_01d2;
		}
		if (potentialTarget != null)
		{
			if (!bot.CanSee(bot.HeadPosition, potentialTarget.Center))
			{
				potentialTarget = null;
				timeLookingAtTarget = 0f;
				return;
			}
			bot.StandStill();
			bot.LookAtPoint(potentialTarget.Center);
			timeLookingAtTarget += Time.deltaTime;
			if (timeLookingAtTarget > 4f)
			{
				bot.TargetCharacter = potentialTarget;
				bot.IsSprinting = true;
				potentialTarget = null;
				timeLookingAtTarget = 0f;
			}
		}
		if ((Object)(object)potentialTarget == (Object)null)
		{
			bot.Patrol();
			Rigidbody val = bot.LookForPlayerHead(bot.HeadPosition, 20f);
			potentialTarget = ((val != null) ? ((Component)val).GetComponentInParent<Character>() : null);
		}
		return;
		IL_01d2:
		bot.Chase();
		bot.CanSeeTarget();
		if (bot.timeSinceSawTarget > 5f)
		{
			bot.ClearTarget();
		}
		if (!bot.IsSprinting)
		{
			flee = true;
		}
		return;
		IL_01c7:
		bot.ClearTarget();
		goto IL_01d2;
	}
}
