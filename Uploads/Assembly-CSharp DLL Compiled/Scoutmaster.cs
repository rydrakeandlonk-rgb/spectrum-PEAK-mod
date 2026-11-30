using System;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
using Zorro.Core;

public class Scoutmaster : MonoBehaviour
{
	public float reachForce;

	private float targetForcedUntil;

	private Character _currentTarget;

	public float furtherDistanceForTargetToClimbBeforeChase = 10f;

	internal static List<Scoutmaster> AllScoutmasters = new List<Scoutmaster>();

	public Character discovered;

	private ScoutmasterAnimVars animVars;

	public float achievementDistance;

	private int STRENGTHID = Shader.PropertyToID("_Strength");

	private int GRAINMULTID = Shader.PropertyToID("_GrainMult");

	private Character character;

	private PhotonView view;

	public Material mat;

	private float sinceLookForTarget;

	private float distanceToTarget;

	private float sinceAnyoneCanSeeMe = 10f;

	private float achievementTestTick;

	private float attackHeightDelta = 100f;

	private float tpCounter;

	public float targetHasSeenMeCounter;

	private float sinceSeenTarget;

	private bool isThrowing;

	private float chillForSeconds;

	private float maxAggroHeight = 825f;

	private float targetedPlayerAtHeight;

	private bool targetForced => Time.time < targetForcedUntil;

	public Character currentTarget
	{
		get
		{
			return _currentTarget;
		}
		set
		{
			if (!targetForced)
			{
				_currentTarget = value;
			}
		}
	}

	private bool readyToChaseTarget
	{
		get
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			if ((Object)(object)currentTarget != (Object)null && targetForced)
			{
				return true;
			}
			if ((Object)(object)currentTarget != (Object)null)
			{
				return currentTarget.Center.y - targetedPlayerAtHeight > furtherDistanceForTargetToClimbBeforeChase;
			}
			return false;
		}
	}

	private bool preventSpawning
	{
		get
		{
			if (RunSettings.IsCustomRun)
			{
				return RunSettings.GetValue(RunSettings.SETTINGTYPE.Hazard_Scoutmaster) == 0;
			}
			return Ascents.currentAscent < 0;
		}
	}

	public static bool GetPrimaryScoutmaster(out Scoutmaster scoutmaster)
	{
		if (AllScoutmasters.Count == 0)
		{
			scoutmaster = null;
			return false;
		}
		scoutmaster = AllScoutmasters[0];
		return true;
	}

	private void OnEnable()
	{
		AllScoutmasters.Add(this);
	}

	internal void SetCurrentTarget(Character setCurrentTarget, float forceForTime = 0f)
	{
		if ((!((Object)(object)setCurrentTarget != (Object)null) || !preventSpawning) && (Object)(object)setCurrentTarget != (Object)(object)currentTarget)
		{
			view.RPC("RPCA_SetCurrentTarget", (RpcTarget)0, new object[2]
			{
				((Object)(object)setCurrentTarget == (Object)null) ? (-1) : ((MonoBehaviourPun)setCurrentTarget).photonView.ViewID,
				forceForTime
			});
		}
	}

	[PunRPC]
	private void RPCA_SetCurrentTarget(int targetViewID, float forceForTime)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (targetViewID == -1)
		{
			currentTarget = null;
		}
		else
		{
			currentTarget = ((Component)PhotonNetwork.GetPhotonView(targetViewID)).GetComponent<Character>();
		}
		if (forceForTime > 0f)
		{
			targetForcedUntil = Time.time + forceForTime;
		}
		if ((Object)(object)currentTarget != (Object)null)
		{
			targetedPlayerAtHeight = currentTarget.Center.y;
		}
	}

	private void OnDestroy()
	{
		mat.SetFloat(STRENGTHID, 0f);
	}

	private void OnDisable()
	{
		mat.SetFloat(STRENGTHID, 0f);
		AllScoutmasters.Remove(this);
	}

	private void Start()
	{
		animVars = ((Component)this).GetComponentInChildren<ScoutmasterAnimVars>();
		character = ((Component)this).GetComponent<Character>();
		view = ((Component)this).GetComponent<PhotonView>();
		character.data.isScoutmaster = true;
		mat.SetFloat(STRENGTHID, 0f);
		mat.SetFloat(GRAINMULTID, (float)((!GUIManager.instance.photosensitivity) ? 1 : 0));
	}

	private void CalcVars()
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		sinceLookForTarget += Time.deltaTime;
		bool flag = Object.op_Implicit((Object)(object)currentTarget) && CanSeeTarget(currentTarget);
		if (Object.op_Implicit((Object)(object)currentTarget))
		{
			if (!flag)
			{
				sinceSeenTarget += Time.deltaTime;
			}
			else
			{
				sinceSeenTarget = 0f;
			}
		}
		else
		{
			sinceSeenTarget = 0f;
		}
		if (Object.op_Implicit((Object)(object)currentTarget))
		{
			distanceToTarget = Vector3.Distance(character.Center, currentTarget.Center);
		}
		sinceAnyoneCanSeeMe += Time.deltaTime;
		if (AnyoneCanSeeMe())
		{
			sinceAnyoneCanSeeMe = 0f;
		}
		if (Object.op_Implicit((Object)(object)currentTarget))
		{
			bool flag2 = Vector3.Distance(character.Center, currentTarget.Center) < 10f;
			RaycastHit val = HelperFunctions.LineCheck(character.Center, currentTarget.Head, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
			bool flag3 = (Object)(object)val.transform == (Object)null;
			if (Vector3.Angle(currentTarget.data.lookDirection, character.Center - currentTarget.Head) > 70f)
			{
				flag3 = false;
			}
			if (flag2 & flag3)
			{
				targetHasSeenMeCounter += Time.deltaTime * 1f;
			}
			else if (flag3)
			{
				targetHasSeenMeCounter += Time.deltaTime * 0.3f;
			}
			else if (flag2 & flag)
			{
				targetHasSeenMeCounter += Time.deltaTime * 0.15f;
			}
			else
			{
				targetHasSeenMeCounter = Mathf.MoveTowards(targetHasSeenMeCounter, 0f, Time.deltaTime * 0.1f);
			}
		}
		else
		{
			targetHasSeenMeCounter = 0f;
		}
	}

	private bool CanSeeTarget(Character currentTarget)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		RaycastHit val = HelperFunctions.LineCheck(character.Head, currentTarget.Center + Random.insideUnitSphere * 0.5f, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
		return (Object)(object)val.transform == (Object)null;
	}

	private void DoVisuals()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		float num = 0f;
		if (Object.op_Implicit((Object)(object)currentTarget))
		{
			currentTarget.data.myersDistance = Vector3.Distance(character.Center, currentTarget.Center);
		}
		if (Object.op_Implicit((Object)(object)currentTarget) && currentTarget.IsLocal)
		{
			num = Mathf.InverseLerp(50f, 5f, distanceToTarget);
			mat.SetFloat(GRAINMULTID, (float)((!GUIManager.instance.photosensitivity) ? 1 : 0));
		}
		mat.SetFloat(STRENGTHID, Mathf.Lerp(mat.GetFloat(STRENGTHID), num, Time.deltaTime * 0.5f));
	}

	private void FixedUpdate()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (animVars.reaching && (Object)(object)character.data.grabbedPlayer == (Object)null && Object.op_Implicit((Object)(object)currentTarget))
		{
			Rigidbody bodypartRig = character.GetBodypartRig(BodypartType.Hand_R);
			Vector3 val = currentTarget.Center - ((Component)bodypartRig).transform.position;
			Vector3 normalized = val.normalized;
			bodypartRig.AddForce(normalized * reachForce, (ForceMode)5);
		}
	}

	private void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(((Component)this).transform.position, achievementDistance);
	}

	private void Update()
	{
		if (!Object.op_Implicit((Object)(object)Player.localPlayer))
		{
			return;
		}
		UpdateAchievement();
		DoVisuals();
		if (!view.IsMine)
		{
			return;
		}
		tpCounter += Time.deltaTime;
		ResetInput();
		CalcVars();
		if (chillForSeconds > 0f)
		{
			chillForSeconds -= Time.deltaTime;
			return;
		}
		if ((Object)(object)currentTarget == (Object)null)
		{
			EvasiveBehaviour();
			LookForTarget();
			return;
		}
		if (readyToChaseTarget)
		{
			if (distanceToTarget > 80f)
			{
				TeleportCloseToTarget();
			}
			else
			{
				Chase();
			}
		}
		else
		{
			EvasiveBehaviour();
		}
		VerifyTarget();
	}

	private void UpdateAchievement()
	{
		achievementTestTick += Time.deltaTime;
		if (achievementTestTick > 1f && !Character.localCharacter.data.dead && !Character.localCharacter.warping)
		{
			achievementTestTick = 0f;
			TestAchievement();
		}
	}

	private void TestAchievement()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (!Character.localCharacter.warping && !character.warping && !((Object)(object)currentTarget == (Object)null) && Vector3.Distance(character.Center, Character.localCharacter.Center) <= achievementDistance)
		{
			Singleton<AchievementManager>.Instance.ThrowAchievement(ACHIEVEMENTTYPE.MentorshipBadge);
		}
	}

	private void VerifyTarget()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		if (ViableTargets() < 2 || preventSpawning)
		{
			SetCurrentTarget(null);
			return;
		}
		Character closestOther = GetClosestOther(currentTarget);
		Character highestCharacter = GetHighestCharacter(null);
		Character highestCharacter2 = GetHighestCharacter(highestCharacter);
		if (highestCharacter.Center.y > maxAggroHeight)
		{
			SetCurrentTarget(null);
		}
		else if ((Object)(object)currentTarget != (Object)(object)highestCharacter)
		{
			SetCurrentTarget(null);
		}
		else if (highestCharacter.Center.y < highestCharacter2.Center.y + attackHeightDelta - 20f)
		{
			SetCurrentTarget(null);
		}
		else if (Vector3.Distance(closestOther.Center, currentTarget.Center) < 15f)
		{
			SetCurrentTarget(null);
		}
	}

	private Character GetClosestOther(Character currentTarget)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		List<Character> allCharacters = Character.AllCharacters;
		float num = float.MaxValue;
		Character result = null;
		foreach (Character item in allCharacters)
		{
			if (!item.isBot && !((Object)(object)item == (Object)(object)currentTarget))
			{
				float num2 = Vector3.Distance(item.Center, currentTarget.Center);
				if (num2 < num)
				{
					num = num2;
					result = item;
				}
			}
		}
		return result;
	}

	private void EvasiveBehaviour()
	{
		if (!Object.op_Implicit((Object)(object)discovered))
		{
			discovered = GetPlayerWhoSeesMe();
		}
		if (Object.op_Implicit((Object)(object)discovered))
		{
			Flee();
			if (sinceAnyoneCanSeeMe > 0.5f)
			{
				TeleportFarAway();
			}
		}
	}

	public void TeleportFarAway()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (!(tpCounter < 5f))
		{
			tpCounter = 0f;
			view.RPC("WarpPlayerRPC", (RpcTarget)0, new object[2]
			{
				Character.ScoutmasterHideySpot,
				false
			});
			view.RPC("StopClimbingRpc", (RpcTarget)0, new object[1] { 0f });
			discovered = null;
		}
	}

	private Character GetPlayerWhoSeesMe()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = character.Center + Vector3.up * Random.Range(-0.5f, 0.5f);
		foreach (Character allCharacter in Character.AllCharacters)
		{
			if (!allCharacter.isBot && !(Vector3.Angle(val - allCharacter.Head, allCharacter.data.lookDirection) > 80f))
			{
				RaycastHit val2 = HelperFunctions.LineCheck(allCharacter.Head, val, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
				if ((Object)(object)val2.transform == (Object)null)
				{
					return allCharacter;
				}
			}
		}
		return null;
	}

	private void Flee()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = character.Center - discovered.Center;
		Vector3 normalized = val.normalized;
		Vector3 targetPos = character.Center + normalized * 10f;
		if (character.data.isClimbing)
		{
			ClimbTowards(targetPos, 1f);
			return;
		}
		WalkTowards(targetPos, 1f);
		character.input.sprintIsPressed = true;
	}

	private bool AnyoneCanSeeMe()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		Vector3 pos = character.Head + Vector3.up * 0.3f + Random.insideUnitSphere * 0.5f;
		Vector3 pos2 = character.HipPos() - Vector3.up * 0.3f + Random.insideUnitSphere * 0.5f;
		if (AnyoneCanSeePos(pos))
		{
			return true;
		}
		if (AnyoneCanSeePos(pos2))
		{
			return true;
		}
		return false;
	}

	private bool AnyoneCanSeePos(Vector3 pos)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		foreach (Character allCharacter in Character.AllCharacters)
		{
			if (!allCharacter.isBot && !(Vector3.Angle(pos - allCharacter.Head, allCharacter.data.lookDirection) > 80f))
			{
				RaycastHit val = HelperFunctions.LineCheck(allCharacter.Head, pos, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
				if ((Object)(object)val.transform == (Object)null)
				{
					Debug.DrawLine(allCharacter.Head, pos, Color.blue);
					return true;
				}
				Debug.DrawLine(allCharacter.Head, pos, Color.red);
			}
		}
		return false;
	}

	private void TeleportCloseToTarget()
	{
		Teleport(currentTarget, 50f, 70f);
	}

	private void Teleport(Character target, float minDistanceToTarget = 35f, float maxDistanceToTarget = 45f, float maxHeightDifference = 15f)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		if (tpCounter < 5f)
		{
			return;
		}
		tpCounter = 0f;
		if ((Object)(object)target == (Object)null)
		{
			target = GetHighestCharacter(null);
		}
		_ = character.Center;
		int num = 50;
		while (num > 0)
		{
			num--;
			Vector3 onUnitSphere = Random.onUnitSphere;
			Vector3 val = target.Center + Vector3.up * 500f + onUnitSphere * 95f;
			Vector3 val2 = Vector3.down;
			if (num < 25)
			{
				val = target.Center + Vector3.up;
				val2 = Random.onUnitSphere;
			}
			RaycastHit val3 = HelperFunctions.LineCheck(val, val + val2 * 1000f, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
			if (Object.op_Implicit((Object)(object)val3.transform))
			{
				float num2 = Vector3.Distance(val3.point, target.Center);
				float num3 = Mathf.Abs(val3.point.y - target.Center.y);
				if (num2 < maxDistanceToTarget && num3 < maxHeightDifference && num2 > minDistanceToTarget && !AnyoneCanSeePos(val3.point + Vector3.up))
				{
					view.RPC("WarpPlayerRPC", (RpcTarget)0, new object[2]
					{
						val3.point + Vector3.up,
						false
					});
					view.RPC("StopClimbingRpc", (RpcTarget)0, new object[1] { 0f });
					discovered = null;
					break;
				}
			}
		}
	}

	private void Chase()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		if (sinceSeenTarget > 30f && !AnyoneCanSeeMe())
		{
			sinceSeenTarget = 0f;
			TeleportCloseToTarget();
			if (Random.value < 0.1f)
			{
				currentTarget = null;
			}
			return;
		}
		if (character.data.isClimbing)
		{
			ClimbTowards(currentTarget.Head, 1f);
			if (currentTarget.Center.y < character.Center.y)
			{
				RaycastHit val = HelperFunctions.LineCheck(character.Center, currentTarget.Center, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
				if (!Object.op_Implicit((Object)(object)val.transform))
				{
					character.refs.climbing.StopClimbing();
				}
			}
			return;
		}
		if (Object.op_Implicit((Object)(object)character.data.grabbedPlayer))
		{
			HoldPlayer();
			return;
		}
		LookAt(currentTarget.Head);
		float num = Vector3.Distance(character.Center, currentTarget.Center);
		if (num > 5f || targetHasSeenMeCounter > 1f)
		{
			WalkTowards(currentTarget.Head, 1f);
		}
		if (targetHasSeenMeCounter > 1f)
		{
			character.input.sprintIsPressed = num < 15f;
			if (Vector3.Distance(character.Center, currentTarget.Center) < 3f && character.data.sinceClimb > 1f && character.data.isGrounded)
			{
				character.input.useSecondaryIsPressed = true;
			}
		}
	}

	private void StandStill()
	{
	}

	private void ResetInput()
	{
		character.input.ResetInput();
	}

	private void HoldPlayer()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		currentTarget.data.sinceGrounded = 0f;
		character.input.useSecondaryIsPressed = true;
		Vector3 lookDirection = character.data.lookDirection;
		lookDirection.y = 0.6f;
		lookDirection.Normalize();
		character.data.lookValues = Vector2.op_Implicit(HelperFunctions.DirectionToLook(lookDirection));
		if (!isThrowing)
		{
			view.RPC("RPCA_Throw", (RpcTarget)0, Array.Empty<object>());
		}
	}

	[PunRPC]
	public void RPCA_Throw()
	{
		((MonoBehaviour)this).StartCoroutine(IThrow());
	}

	private IEnumerator IThrow()
	{
		isThrowing = true;
		if (view.IsMine)
		{
			RotateToMostEvilThrowDirection();
		}
		if (currentTarget.IsLocal)
		{
			GamefeelHandler.instance.AddPerlinShake(15f, 0.5f);
		}
		GamefeelHandler.instance.AddPerlinShake(3f, 3f);
		float c = 0f;
		while (c < 3.2f)
		{
			currentTarget.data.lookValues = Vector2.op_Implicit(HelperFunctions.DirectionToLook(character.Head - currentTarget.Head));
			c += Time.deltaTime;
			yield return null;
		}
		Vector3 val = -character.data.lookDirection;
		val.y = 0f;
		val.Normalize();
		val.y = 0.3f;
		character.refs.grabbing.Throw(val * 1500f, 3f);
		currentTarget.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Injury, 0.3f, fromRPC: true);
		isThrowing = false;
		chillForSeconds = 2f;
		targetForcedUntil = Time.time;
	}

	private void RotateToMostEvilThrowDirection()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		Vector3[] circularDirections = HelperFunctions.GetCircularDirections(10);
		float num = 10f;
		float num2 = 1000f;
		Vector3 center = character.Center;
		Vector3 val = character.data.lookDirection_Flat;
		float num3 = 0f;
		Vector3[] array = circularDirections;
		foreach (Vector3 val2 in array)
		{
			Vector3 val3 = center + val2 * num;
			RaycastHit val4 = HelperFunctions.LineCheck(center, val3, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
			if (!Object.op_Implicit((Object)(object)val4.transform))
			{
				RaycastHit val5 = HelperFunctions.LineCheck(val3, center + val3 + Vector3.down * num2, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
				if (Object.op_Implicit((Object)(object)val5.transform) && val5.distance > num3)
				{
					val = val2;
					num3 = val5.distance;
				}
			}
		}
		character.data.lookValues = Vector2.op_Implicit(HelperFunctions.DirectionToLook(-val));
	}

	private void ClimbTowards(Vector3 targetPos, float mult)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		LookAt(targetPos);
		float num = Mathf.Clamp(character.GetBodypart(BodypartType.Torso).transform.InverseTransformPoint(targetPos).x * 0.25f, -1f, 1f);
		character.input.movementInput = new Vector2(num, mult);
		character.data.currentStamina = 1f;
	}

	private void WalkTowards(Vector3 targetPos, float mult)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		LookAt(targetPos);
		float num = HelperFunctions.FlatDistance(character.Center, targetPos);
		if (Vector3.Distance(character.Center, targetPos) < 5f)
		{
			if (num < 2.5f)
			{
				mult *= 0f;
			}
			else if (num < 1.5f)
			{
				mult *= -1f;
			}
		}
		character.input.movementInput = new Vector2(0f, mult);
		character.refs.climbing.TryClimb();
		RaycastHit val = HelperFunctions.LineCheck(character.Center, character.Center + Vector3.down * 3f, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
		if ((Object)(object)val.transform == (Object)null)
		{
			character.input.jumpWasPressed = true;
		}
	}

	private void LookAt(Vector3 lookAtPos)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		character.data.lookValues = Vector2.op_Implicit(HelperFunctions.DirectionToLook(lookAtPos - character.Head));
	}

	private int ViableTargets()
	{
		List<Character> allCharacters = Character.AllCharacters;
		int num = 0;
		foreach (Character item in allCharacters)
		{
			if (!item.isBot && !item.data.dead && !item.data.fullyPassedOut)
			{
				num++;
			}
		}
		return num;
	}

	private void LookForTarget()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (ViableTargets() < 2 || sinceLookForTarget < 30f)
		{
			return;
		}
		sinceLookForTarget = 0f;
		if (!(Random.value > 0.1f))
		{
			Character highestCharacter = GetHighestCharacter(null);
			Character highestCharacter2 = GetHighestCharacter(highestCharacter);
			if (highestCharacter.Center.y > highestCharacter2.Center.y + attackHeightDelta && highestCharacter.Center.y < maxAggroHeight)
			{
				SetCurrentTarget(highestCharacter);
			}
		}
	}

	private Character GetHighestCharacter(Character ignoredCharacter)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		List<Character> allCharacters = Character.AllCharacters;
		Character character = null;
		foreach (Character item in allCharacters)
		{
			if (!item.isBot && !item.data.dead && !item.data.fullyPassedOut && !((Object)(object)item == (Object)(object)ignoredCharacter) && ((Object)(object)character == (Object)null || item.Center.y > character.Center.y))
			{
				character = item;
			}
		}
		return character;
	}
}
