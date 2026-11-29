using System.Collections;
using DG.Tweening;
using Photon.Pun;
using UnityEngine;
using Zorro.Core;

public class Antlion : MonoBehaviour
{
	private GameObject head;

	private Material slideMat;

	private GameObject slideObj;

	private CollisionModifier collisionModifier;

	private ClimbModifierSurface climbModifierSurface;

	private float str;

	private float activeFor;

	private Animator anim;

	private PhotonView view;

	private bool bitLocalPlayer;

	public float escapeRadiusForAchievement;

	private Character closestTarget;

	private float attackCounter;

	private bool attacking;

	public GameObject luggage;

	private bool firstActivation;

	private void Start()
	{
		if (RunSettings.GetValue(RunSettings.SETTINGTYPE.Hazard_Antlion) == 0)
		{
			((Behaviour)this).enabled = false;
			return;
		}
		view = ((Component)this).GetComponent<PhotonView>();
		anim = ((Component)this).GetComponentInChildren<Animator>(true);
		collisionModifier = ((Component)this).GetComponentInChildren<CollisionModifier>();
		climbModifierSurface = ((Component)this).GetComponentInChildren<ClimbModifierSurface>();
		climbModifierSurface.alwaysClimbableRange = 16f;
		collisionModifier.standableRange = 16f;
		head = ((Component)((Component)this).transform.Find("Head")).gameObject;
		slideObj = ((Component)((Component)this).transform.Find("Hill/Slide")).gameObject;
		slideMat = ((Renderer)slideObj.GetComponent<MeshRenderer>()).material;
		slideMat.SetFloat("_Str", str);
	}

	private void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireSphere(((Component)this).transform.position, escapeRadiusForAchievement);
	}

	private void Update()
	{
		TestAchievement();
		if (!attacking)
		{
			attackCounter += Time.deltaTime;
		}
		GetClosestTarget();
		if ((Object)(object)closestTarget != (Object)null)
		{
			DoActive();
			activeFor += Time.deltaTime;
		}
		else
		{
			DoInactive();
			activeFor = 0f;
		}
	}

	private void DoActive()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (str > 0.95f)
		{
			collisionModifier.hasStandableRange = true;
			climbModifierSurface.hasAlwaysClimbableRange = true;
		}
		if (Vector3.Distance(((Component)this).transform.position, closestTarget.Center) < 5f && attackCounter > 0.15f && view.IsMine)
		{
			attackCounter = 0f;
			view.RPC("RPCA_Attack", (RpcTarget)0, new object[1] { closestTarget.refs.view.ViewID });
		}
		ActiveVisuals();
	}

	[PunRPC]
	public void RPCA_Attack(int targetID)
	{
		Attack(((Component)PhotonView.Find(targetID)).GetComponent<Character>());
	}

	private void Attack(Character target)
	{
		((MonoBehaviour)this).StartCoroutine(IAttack());
		IEnumerator IAttack()
		{
			attacking = true;
			anim.SetBool("Attack", true);
			yield return (object)new WaitForSeconds(0.12f);
			anim.SetBool("Attack", false);
			target.refs.movement.ApplyExtraDrag(0f, ignoreRagdoll: true);
			target.Fall(0.1f);
			Character character = target;
			Vector3 val = target.Center - ((Component)this).transform.position;
			character.AddForce((val.normalized + Vector3.up) * 500f, 0.5f);
			target.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Injury, 0.2f, fromRPC: true);
			if (target.IsLocal)
			{
				bitLocalPlayer = true;
			}
			attacking = false;
		}
	}

	private void SinkLuggage()
	{
		ShortcutExtensions.DOLocalMoveY(luggage.transform, -2f, 1f, false);
	}

	private void GetClosestTarget()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		float num = 12f;
		if ((Object)(object)closestTarget != (Object)null)
		{
			num = 16f;
		}
		float num2 = num;
		Character character = null;
		foreach (Character allCharacter in Character.AllCharacters)
		{
			float num3 = Vector3.Distance(((Component)this).transform.position, allCharacter.Center);
			if (num3 < num)
			{
				allCharacter.ClampSinceGrounded(1f + Mathf.Clamp01(activeFor / 3f));
			}
			if (num3 < num2)
			{
				num2 = num3;
				character = allCharacter;
			}
		}
		if ((Object)(object)character != (Object)(object)closestTarget && view.IsMine)
		{
			view.RPC("RPCA_SetClosestTarget", (RpcTarget)0, new object[1] { ((Object)(object)character != (Object)null) ? character.refs.view.ViewID : (-1) });
		}
	}

	[PunRPC]
	private void RPCA_SetClosestTarget(int targetID)
	{
		if (targetID == -1)
		{
			closestTarget = null;
		}
		else
		{
			closestTarget = ((Component)PhotonView.Find(targetID)).GetComponent<Character>();
		}
	}

	private void DoInactive()
	{
		collisionModifier.hasStandableRange = false;
		climbModifierSurface.hasAlwaysClimbableRange = false;
		InactiveVisuals();
	}

	private void ActiveVisuals()
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		if (!firstActivation)
		{
			firstActivation = true;
			SinkLuggage();
		}
		if (((Component)anim).gameObject.activeInHierarchy)
		{
			anim.SetBool("Active", true);
		}
		if (!slideObj.activeSelf)
		{
			slideObj.SetActive(true);
			head.SetActive(true);
		}
		if (Object.op_Implicit((Object)(object)closestTarget))
		{
			head.transform.rotation = Quaternion.Lerp(head.transform.rotation, Quaternion.LookRotation(closestTarget.Center - head.transform.position), Time.deltaTime * 2f);
		}
		str = Mathf.MoveTowards(str, 1f, Time.deltaTime);
		slideMat.SetFloat("_Str", str);
	}

	private void InactiveVisuals()
	{
		if (((Component)anim).gameObject.activeInHierarchy)
		{
			anim.SetBool("Active", false);
		}
		str = Mathf.MoveTowards(str, 0f, Time.deltaTime);
		if (slideObj.activeSelf)
		{
			if (str < 0.01f)
			{
				slideObj.SetActive(false);
				head.SetActive(false);
			}
			slideMat.SetFloat("_Str", str);
		}
	}

	private void TestAchievement()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)Character.localCharacter) && bitLocalPlayer)
		{
			if (Character.localCharacter.data.dead)
			{
				bitLocalPlayer = false;
			}
			else if (Character.localCharacter.data.fullyConscious && Vector3.Distance(((Component)this).transform.position, Character.localCharacter.Center) > escapeRadiusForAchievement)
			{
				Singleton<AchievementManager>.Instance.ThrowAchievement(ACHIEVEMENTTYPE.MegaentomologyBadge);
				bitLocalPlayer = false;
			}
		}
	}
}
