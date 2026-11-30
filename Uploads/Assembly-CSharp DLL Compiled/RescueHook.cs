using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Photon.Pun;
using UnityEngine;
using Zorro.Core;

public class RescueHook : ItemComponent
{
	public Transform dragPoint;

	public GameObject claw;

	public Transform clawButt;

	public float maxLength = 40f;

	public float dragForce = 100f;

	public float liftDragForce = 100f;

	public float extraDragSelf = 0.95f;

	public float extraDragOther = 0.95f;

	public float launchForce = 10f;

	public float liftForce = 1000f;

	private Action_ReduceUses actionReduceUses;

	private float currentDistance;

	private bool fly;

	private bool hitNothing;

	private bool isPulling;

	private float sinceFire;

	private Character targetPlayer;

	private Vector3 targetPos;

	private Vector3 startingPos;

	private Vector3 rescuedCharacterStartingPos;

	private bool threwAchievement;

	private Rigidbody targetRig;

	public RopeRender ropeRender;

	public LineRenderer line;

	private Vector3 startingClawLocalPos;

	public float maxWallHookTime = 1f;

	public float maxScoutHookTime = 2f;

	public float maxLiftDistance = 10f;

	public float stopPullDistance = 5f;

	public float stopPullFriendDistance = 5f;

	public float minRaycastDistance = 5f;

	public SFX_Instance[] rescueShot;

	public SFX_Instance[] rescueHit;

	public AnimationCurve pulLStrengthCurve;

	public Transform firePoint;

	public float range = 30f;

	public float rangeDownward = 40f;

	public float curRange;

	private bool SOMETHING_BROKE;

	public float afterLetGoDragSeconds = 1f;

	private float afterLetGoDragTime;

	public float selfFallSeconds = 0.5f;

	public Character playerHoldingItem => item.holderCharacter;

	public override void Awake()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		actionReduceUses = ((Component)this).GetComponent<Action_ReduceUses>();
		base.Awake();
		Item item = base.item;
		item.OnPrimaryFinishedCast = (Action)Delegate.Combine(item.OnPrimaryFinishedCast, new Action(OnPrimaryFinishedCast));
		line.positionCount = 40;
		startingClawLocalPos = claw.transform.localPosition;
		StopDisplayRope();
	}

	public void Update()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)item.holderCharacter) && item.holderCharacter.IsLocal)
		{
			RaycastHit hit = GetHit(out var _);
			item.overrideUsability = Optionable<bool>.Some(Object.op_Implicit((Object)(object)hit.transform));
		}
	}

	public void LateUpdate()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		if (isPulling)
		{
			if (Object.op_Implicit((Object)(object)targetPlayer))
			{
				claw.transform.position = targetPlayer.Center;
			}
			else
			{
				claw.transform.position = targetPos;
			}
			Transform transform = claw.transform;
			Vector3 val = claw.transform.position - ((Component)this).transform.position;
			transform.forward = val.normalized;
			ropeRender.DisplayRope(dragPoint.position, ((Component)clawButt).transform.position, sinceFire, line);
		}
	}

	private void FixedUpdate()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		sinceFire += Time.fixedDeltaTime;
		if (isPulling)
		{
			if (Object.op_Implicit((Object)(object)targetPlayer))
			{
				targetPos = targetRig.position;
			}
			if (sinceFire > 0.25f)
			{
				Vector3 val;
				if (Object.op_Implicit((Object)(object)targetPlayer))
				{
					targetPlayer.refs.movement.ApplyExtraDrag(extraDragOther, ignoreRagdoll: true);
					targetPlayer.data.sinceGrounded = Mathf.Clamp(targetPlayer.data.sinceGrounded, 0f, 1f);
					if (((MonoBehaviourPun)this).photonView.IsMine)
					{
						val = ((Component)this).transform.position - targetPlayer.Center;
						Vector3 normalized = val.normalized;
						Vector3 val2 = Mathf.Clamp((((Component)this).transform.position - targetPlayer.Center).y, 0f, maxLiftDistance) * Vector3.up * liftDragForce;
						Vector3 val3 = dragForce * normalized;
						val3 *= pulLStrengthCurve.Evaluate(Vector3.Distance(((Component)this).transform.position, targetPlayer.Center));
						targetPlayer.AddForceToBodyPart(targetRig, (val3 + val2) * 0.2f, val3 + val2);
					}
					if (!threwAchievement && ((MonoBehaviourPun)this).photonView.IsMine)
					{
						float num = Vector3.Distance(rescuedCharacterStartingPos, targetPlayer.Center) * CharacterStats.unitsToMeters;
						if (!targetPlayer.data.fullyConscious && num > 30f)
						{
							threwAchievement = true;
							Singleton<AchievementManager>.Instance.ThrowAchievement(ACHIEVEMENTTYPE.DisasterResponseBadge);
						}
					}
					if ((Vector3.Distance(dragPoint.position, targetRig.position) < stopPullFriendDistance || sinceFire > maxScoutHookTime) && ((MonoBehaviourPun)this).photonView.IsMine)
					{
						((MonoBehaviourPun)this).photonView.RPC("RPCA_LetGo", (RpcTarget)0, Array.Empty<object>());
					}
				}
				else
				{
					playerHoldingItem.refs.movement.ApplyExtraDrag(extraDragSelf, ignoreRagdoll: true);
					if (!hitNothing)
					{
						float num2 = 1f;
						num2 *= pulLStrengthCurve.Evaluate(Vector3.Distance(targetPos, playerHoldingItem.Center));
						if (startingPos.y < targetPos.y && playerHoldingItem.Center.y > targetPos.y)
						{
							val = targetPos - playerHoldingItem.Center;
							Vector3 val4 = val.normalized * launchForce * num2;
							Vector3 val5 = Vector3.up * liftForce;
							val4.y = 0f;
							playerHoldingItem.AddForce(val4 + val5);
							fly = false;
						}
						else
						{
							val = targetPos - playerHoldingItem.Center;
							Vector3 val6 = val.normalized * launchForce * num2;
							Vector3 val7 = Vector3.up * liftForce;
							fly = true;
							playerHoldingItem.AddForce(val6 + val7);
							playerHoldingItem.data.sinceGrounded = 0f;
						}
					}
					Vector3 center = playerHoldingItem.Center;
					if (playerHoldingItem.Center.y > targetPos.y)
					{
						center.y = targetPos.y;
					}
					if (Vector3.Distance(playerHoldingItem.Center, targetPos) < stopPullDistance || sinceFire > maxWallHookTime)
					{
						RPCA_LetGo();
					}
				}
			}
			currentDistance = Vector3.Distance(dragPoint.position, targetPos);
		}
		else
		{
			fly = false;
			StopDisplayRope();
		}
	}

	private void OnDestroy()
	{
		if (Object.op_Implicit((Object)(object)playerHoldingItem) && isPulling)
		{
			playerHoldingItem.data.sinceGrounded = 0f;
		}
		Item item = base.item;
		item.OnPrimaryFinishedCast = (Action)Delegate.Remove(item.OnPrimaryFinishedCast, new Action(OnPrimaryFinishedCast));
	}

	private void StopDisplayRope()
	{
		((Renderer)line).enabled = false;
	}

	private void Fire()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		sinceFire = 0f;
		for (int i = 0; i < rescueShot.Length; i++)
		{
			rescueShot[i].Play(((Component)this).transform.position);
		}
		RaycastHit hit = GetHit(out var endFire);
		if (SOMETHING_BROKE)
		{
			return;
		}
		if (Object.op_Implicit((Object)(object)hit.transform))
		{
			if (CharacterRagdoll.TryGetCharacterFromCollider(hit.collider, out var character))
			{
				((MonoBehaviourPun)this).photonView.RPC("RPCA_RescueCharacter", (RpcTarget)0, new object[1] { ((MonoBehaviourPun)character).photonView });
			}
			else
			{
				((MonoBehaviourPun)this).photonView.RPC("RPCA_RescueWall", (RpcTarget)0, new object[2] { false, hit.point });
			}
		}
		else
		{
			((MonoBehaviourPun)this).photonView.RPC("RPCA_RescueWall", (RpcTarget)0, new object[2] { true, endFire });
		}
	}

	public Ray GetMiddleScreenRay()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (!Object.op_Implicit((Object)(object)MainCamera.instance))
		{
			SOMETHING_BROKE = true;
			return default;
		}
		return MainCamera.instance.cam.ScreenPointToRay(new Vector3((float)Screen.width / 2f, (float)Screen.height / 2f, 0f));
	}

	private RaycastHit GetHit(out Vector3 endFire)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		Ray middleScreenRay = GetMiddleScreenRay();
		if (SOMETHING_BROKE)
		{
			endFire = Vector3.zero;
			return default;
		}
		curRange = range;
		if (Vector3.Dot(middleScreenRay.direction, Vector3.up) < 0f)
		{
			curRange = rangeDownward;
		}
		List<RaycastHit> list = Physics.RaycastAll(middleScreenRay, curRange, LayerMask.op_Implicit(HelperFunctions.GetMask(HelperFunctions.LayerType.AllPhysicalExceptDefault))).ToList();
		endFire = middleScreenRay.origin + middleScreenRay.direction * curRange;
		RaycastHit result = default;
		item.raycastingCharacter = false;
		foreach (RaycastHit item in list)
		{
			RaycastHit current = item;
			if ((Object)(object)current.rigidbody != (Object)null)
			{
				Item component = ((Component)current.rigidbody).GetComponent<Item>();
				if ((Object)(object)component != (Object)null && (Object)(object)component.holderCharacter == (Object)(object)base.item.holderCharacter)
				{
					continue;
				}
				if (CharacterRagdoll.TryGetCharacterFromCollider(current.collider, out var character))
				{
					if ((Object)(object)character == (Object)(object)base.item.holderCharacter)
					{
						continue;
					}
					base.item.raycastingCharacter = true;
				}
			}
			if (result.distance == 0f || current.distance < result.distance)
			{
				result = current;
			}
		}
		if (Vector3.Distance(middleScreenRay.origin, result.point) < minRaycastDistance)
		{
			result = default;
		}
		return result;
	}

	[PunRPC]
	public void RPCA_RescueItem(PhotonView objectView)
	{
	}

	[PunRPC]
	public void RPCA_RescueCharacter(PhotonView characterView)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		Character character = (targetPlayer = ((Component)characterView).GetComponent<Character>());
		if (((MonoBehaviourPun)this).photonView.IsMine && (Object)(object)targetPlayer.data.currentClimbHandle != (Object)null)
		{
			targetPlayer.refs.climbing.CancelHandle(grabWall: false);
		}
		targetRig = character.GetBodypart(BodypartType.Torso).Rig;
		sinceFire = 0f;
		if (((MonoBehaviourPun)targetPlayer).photonView.IsMine || ((MonoBehaviourPun)this).photonView.IsMine)
		{
			GamefeelHandler.instance.perlin.AddShake(((Component)this).transform.position, 5f, 0.2f, 15f, 40f);
		}
		isPulling = true;
		rescuedCharacterStartingPos = targetPlayer.Center;
		((MonoBehaviour)this).StartCoroutine(RescueRoutine());
		for (int i = 0; i < rescueHit.Length; i++)
		{
			rescueHit[i].Play(((Component)targetRig).transform.position);
		}
		IEnumerator RescueRoutine()
		{
			float t = 0f;
			while (t < 1f)
			{
				t += Time.deltaTime * 4f;
				Vector3 val = HelperFunctions.LookToDirection(Vector2.op_Implicit(targetPlayer.data.lookValues), Vector3.forward);
				Vector3 val2 = ((Component)this).transform.position - targetPlayer.Center;
				Vector3 normalized = val2.normalized;
				Vector3 dir = Vector3.Slerp(val, normalized, t);
				targetPlayer.data.lookValues = Vector2.op_Implicit(HelperFunctions.DirectionToLook(dir));
				t += Time.deltaTime;
				yield return null;
			}
			targetPlayer.Fall(1.75f);
		}
	}

	[PunRPC]
	private void RPCA_LetGo()
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		Character character = targetPlayer;
		float extraDrag = extraDragOther;
		if ((Object)(object)character == (Object)null)
		{
			character = item.holderCharacter;
			extraDrag = extraDragSelf;
		}
		character.refs.movement.ApplyExtraDrag(extraDrag, ignoreRagdoll: true);
		if (character.data.fullyConscious)
		{
			character.data.fallSeconds = 0f;
		}
		if (Object.op_Implicit((Object)(object)playerHoldingItem))
		{
			playerHoldingItem.data.sinceGrounded = 0f;
		}
		targetRig = null;
		targetPlayer = null;
		isPulling = false;
		afterLetGoDragTime = afterLetGoDragSeconds;
		claw.transform.localPosition = startingClawLocalPos;
		claw.transform.localRotation = Quaternion.identity;
		if (playerHoldingItem.IsLocal)
		{
			item.GetData<OptionableIntItemData>(DataEntryKey.ItemUses);
			OptionableIntItemData data = item.GetData<OptionableIntItemData>(DataEntryKey.ItemUses);
			if (data.HasData && data.Value == 0)
			{
				((MonoBehaviour)item).StartCoroutine(item.ConsumeDelayed());
			}
		}
	}

	[PunRPC]
	public void RPCA_RescueWall(bool hitNothing, Vector3 targetPos)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		this.targetPos = targetPos;
		startingPos = item.holderCharacter.Center;
		this.hitNothing = hitNothing;
		sinceFire = 0f;
		GamefeelHandler.instance.perlin.AddShake(((Component)this).transform.position, 5f, 0.2f, 15f, 40f);
		isPulling = true;
		holderCharacter.data.carrierCondor = null;
		playerHoldingItem.Fall(selfFallSeconds);
		if (((MonoBehaviourPun)this).photonView.IsMine && (Object)(object)item.holderCharacter.data.currentClimbHandle != (Object)null)
		{
			item.holderCharacter.refs.climbing.CancelHandle(grabWall: false);
		}
		for (int i = 0; i < rescueHit.Length; i++)
		{
			rescueHit[i].Play(targetPos);
		}
	}

	private void OnPrimaryFinishedCast()
	{
		item.GetData<OptionableIntItemData>(DataEntryKey.ItemUses);
		OptionableIntItemData data = item.GetData<OptionableIntItemData>(DataEntryKey.ItemUses);
		if (data.HasData && data.Value == 0)
		{
			((MonoBehaviour)item).StartCoroutine(item.ConsumeDelayed());
		}
		else
		{
			Fire();
		}
	}

	public override void OnInstanceDataSet()
	{
	}
}
