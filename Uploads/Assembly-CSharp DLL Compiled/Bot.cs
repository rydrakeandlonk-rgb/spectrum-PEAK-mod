using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.AI;

public class Bot : MonoBehaviour
{
	public Vector3 targetPos_Set;

	public Vector3 navigationDirection_read;

	public bool targetIsReachable;

	public float remainingNavDistance;

	public float timeSincePatrolEnded;

	public float timeWithTarget;

	public float timeWithoutTarget;

	public Navigator navigator;

	public Transform centerTransform;

	public float timeSinceSawTarget;

	public float timeSprinting;

	private bool isSprinting;

	private Vector3 lookDirection;

	private Vector2 movementInput;

	private Character targetCharacter;

	private Nullable fleePoint;

	private Nullable patrolHit = default(NavMeshHit);

	public Vector3 LookDirection
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return lookDirection;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			lookDirection = value;
		}
	}

	public Vector2 MovementInput
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return movementInput;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			movementInput = value;
		}
	}

	public bool IsSprinting
	{
		get
		{
			return isSprinting;
		}
		set
		{
			isSprinting = value;
		}
	}

	public Vector3 Center
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return centerTransform.position;
		}
	}

	[CanBeNull]
	public Character TargetCharacter
	{
		get
		{
			return targetCharacter;
		}
		set
		{
			targetCharacter = value;
		}
	}

	public Nullable DistanceToTargetCharacter
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			if (!((Object)(object)TargetCharacter == (Object)null))
			{
				return null;
			}
			return TargetCharacter.Center - Center;
		}
	}

	public Vector3 HeadPosition
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return Center + Vector3.up;
		}
	}

	private void Awake()
	{
		navigator = ((Component)this).GetComponentInChildren<Navigator>();
	}

	private void Update()
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		timeSprinting = (IsSprinting ? (timeSprinting + Time.deltaTime) : 0f);
		timeSincePatrolEnded += Time.deltaTime;
		if ((Object)(object)targetCharacter != (Object)null)
		{
			timeWithTarget += Time.deltaTime;
			timeWithoutTarget = 0f;
		}
		else
		{
			timeWithoutTarget += 0f;
			timeWithTarget = 0f;
		}
		if (timeSincePatrolEnded > 0.2f)
		{
			patrolHit = null;
		}
		Debug.DrawLine(Center, targetPos_Set, Color.cyan);
		Debug.DrawLine(Center, Center + navigationDirection_read, Color.blue);
		Debug.DrawLine(Center + Vector3.up, Center + Vector3.up + lookDirection, Color.yellow);
	}

	private void Start()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		LookDirection = ((Component)this).transform.forward;
	}

	public void ClearTarget()
	{
		targetCharacter = null;
	}

	public bool CanSee(Vector3 from, Vector3 to, float maxDistance = 70f, float maxAngle = 110f)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (Vector3.Distance(from, to) > maxDistance)
		{
			return false;
		}
		if (Vector3.Angle(lookDirection, to - from) > maxAngle)
		{
			return false;
		}
		RaycastHit val = HelperFunctions.LineCheck(from, to, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
		if (Object.op_Implicit((Object)(object)val.transform))
		{
			return false;
		}
		return true;
	}

	public Rigidbody LookForPlayerHead(Vector3 searcherHeadPos, float maxRange = 70f, float maxAngle = 110f)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		using (IEnumerator<Character> enumerator = (from character in Object.FindObjectsByType<Character>((FindObjectsSortMode)0)
			where !character.isBot
			select character).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				Character current = enumerator.Current;
				if ((Object)(object)current == (Object)null)
				{
					return null;
				}
				if (Vector3.Distance(Center, current.TorsoPos()) > maxRange)
				{
					return null;
				}
				if (Vector3.Angle(current.TorsoPos() - Center, lookDirection) > maxAngle)
				{
					return null;
				}
				Bodypart bodypart = current.GetBodypart(BodypartType.Head);
				Debug.DrawLine(searcherHeadPos, bodypart.Rig.position, Color.red);
				RaycastHit val = HelperFunctions.LineCheck(searcherHeadPos, bodypart.Rig.position, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
				if (Object.op_Implicit((Object)(object)val.transform))
				{
					return null;
				}
				return bodypart.Rig;
			}
		}
		return null;
	}

	public void Patrol()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		timeSincePatrolEnded = 0f;
		if ((!patrolHit.HasValue || remainingNavDistance < 1f) && navigator.TryGetPointOnNavMeshCloseTo(PatrolBoss.me.GetPoint(), out var hit))
		{
			patrolHit = hit;
			NavMeshHit value = patrolHit.Value;
			targetPos_Set = value.position;
		}
		MoveForward();
		LookInDirection(navigationDirection_read);
	}

	public void RotateThenMove(Vector3 dir, float rotationSpeed = 3f)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (HelperFunctions.FlatAngle(dir, lookDirection) < 5f)
		{
			MoveForward();
		}
		else
		{
			StandStill();
		}
		LookInDirection(dir, rotationSpeed);
	}

	public void StandStill()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		MovementInput = new Vector2(0f, 0f);
	}

	public void MoveForward()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		MovementInput = new Vector2(0f, 1f);
	}

	public void Chase()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)TargetCharacter == (Object)null)
		{
			StandStill();
			return;
		}
		targetPos_Set = TargetCharacter.Center;
		MoveForward();
		LookInDirection(navigationDirection_read);
	}

	public void LookAtPoint(Vector3 point, float rotationSpeed = 3f)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = point - Center;
		LookInDirection(val.normalized, rotationSpeed);
	}

	public void LookInDirection(Vector3 direction, float rotationSpeed = 3f)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		LookDirection = Vector3.RotateTowards(LookDirection, direction, Time.deltaTime * rotationSpeed, 0f);
	}

	public bool CanSeeTarget(float maxDistance = 20f, float maxAngle = 120f)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (TargetCharacter != null && CanSee(HeadPosition, TargetCharacter.Center, maxDistance, maxAngle))
		{
			timeSinceSawTarget = 0f;
			return true;
		}
		timeSinceSawTarget += Time.deltaTime;
		return false;
	}

	public void FleeFromPoint(Vector3 point)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (!fleePoint.HasValue || remainingNavDistance < 2f)
		{
			Vector3 val = Center - point;
			Vector3 normalized = val.normalized;
			if (navigator.TryGetPointOnNavMeshCloseTo(Center + normalized * 6f, out var hit))
			{
				fleePoint = hit;
				NavMeshHit value = fleePoint.Value;
				targetPos_Set = value.position;
			}
		}
		MoveForward();
		LookInDirection(navigationDirection_read);
	}

	public Bot()
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
	}
}
