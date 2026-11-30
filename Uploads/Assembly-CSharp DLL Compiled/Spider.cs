using System;
using System.Collections;
using System.Runtime.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Photon.Pun;
using UnityEngine;
using Zorro.Core;
using pworld.Scripts.Extensions;

public class Spider : MonoBehaviour
{
	public enum SpiderState
	{
		Idle,
		Dropped,
		Grabbing,
		LetGo
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static TweenCallback _003C_003E9__68_0;

		internal void _003CRPCA_LetGo_003Eb__68_0()
		{
		}
	}

	private static readonly int Attack = Animator.StringToHash("Attack");

	private static readonly int Weaving = Animator.StringToHash("Weaving");

	public PhotonView photonView;

	public Transform startPoint;

	public Transform dragToPoint;

	public GameObject spider;

	public Transform spiderButt;

	public Animator anim;

	public Transform shadow;

	public Renderer spiderRenderer;

	private bool setShadow;

	public bool isCulled;

	public float spiderMoveSpeed;

	public float spiderWaitTime;

	public float maxLength = 20f;

	public float castRadius;

	public float castDistance = 100f;

	public float dragForce = 100f;

	public float keepUprightForce = 50f;

	private bool caughtLocalPlayer;

	public float escapeRadiusForAchievement;

	private float currentDistance;

	public SpiderState spiderState;

	public SFX_Instance[] webMovement;

	public Transform spiderTriggerTransform;

	private float sinceGrab;

	private float sincePoison;

	private Character targetPlayer;

	private Vector3 targetPos;

	private Rigidbody targetRig;

	public RopeRender ropeRender;

	public LineRenderer line;

	public ParticleSystem stunnedParticle;

	private Vector3 startingSpiderLocalPos;

	public float maxScoutHookTime = 2f;

	public float minRaycastDistance = 5f;

	public float bonkStunTime = 5f;

	public Transform firePoint;

	public float poisonDamage = 0.05f;

	public float poisonFrequency = 1f;

	public float webDamage = 0.25f;

	public float extraDrag = 0.5f;

	public float pullWaitTime = 1f;

	public float fallTime = 2f;

	public float cullDistanceXZ = 30f;

	private float _stunnedTime;

	public AnimationCurve distancePullStrengthCurve;

	public AnimationCurve letGoCurve;

	private bool attacked;

	private float lastScannedTime;

	public void Awake()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		line.positionCount = 40;
		startingSpiderLocalPos = spider.transform.localPosition;
		StopDisplayRope();
	}

	public void Start()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		SpiderManager.instance.Register(this);
		float y = startPoint.eulerAngles.y;
		startPoint.rotation = Quaternion.identity;
		ExtTransform.SetYEuler(startPoint, y);
	}

	public void OnDestroy()
	{
		if ((Object)(object)SpiderManager.instance != (Object)null)
		{
			SpiderManager.instance.Unregister(this);
		}
	}

	public void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.red;
		if (lastScannedTime + 0.01f > Time.time)
		{
			Gizmos.DrawSphere(((Component)this).transform.position - Vector3.up * minRaycastDistance, castRadius);
			Gizmos.DrawSphere(((Component)this).transform.position - Vector3.up * castDistance, castRadius);
		}
		else
		{
			Gizmos.DrawWireSphere(((Component)this).transform.position - Vector3.up * minRaycastDistance, castRadius);
			Gizmos.DrawWireSphere(((Component)this).transform.position - Vector3.up * castDistance, castRadius);
		}
	}

	public void LateUpdate()
	{
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		if (spiderState == SpiderState.Grabbing && Object.op_Implicit((Object)(object)targetPlayer) && !targetPlayer.data.dead)
		{
			spider.transform.position = targetPlayer.Head + Vector3.up;
			Vector3 val = ((Component)this).transform.position - spider.transform.position;
			Vector3 normalized = val.normalized;
			Vector3 forward = targetPlayer.refs.head.transform.forward;
			val = Vector3.ProjectOnPlane(forward, normalized);
			forward = val.normalized;
			spider.transform.rotation = Quaternion.Lerp(spider.transform.rotation, Quaternion.LookRotation(forward, normalized), Time.deltaTime * 5f);
		}
		if (_stunnedTime > 0f)
		{
			_stunnedTime -= Time.deltaTime;
		}
		ropeRender.DisplayRope(startPoint.position, ((Component)spiderButt).transform.position, Mathf.Clamp01(sinceGrab), line);
		TestAchievement();
	}

	private void UpdateAttack(bool isLocal)
	{
		sincePoison += Time.fixedDeltaTime;
		if (sincePoison >= poisonFrequency - 0.25f && !attacked)
		{
			anim.SetTrigger(Attack);
			attacked = true;
		}
		if (sincePoison > poisonFrequency)
		{
			sincePoison = 0f;
			attacked = false;
			if (isLocal)
			{
				targetPlayer.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Poison, poisonDamage);
			}
		}
	}

	private void FixedUpdate()
	{
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		if (spiderState == SpiderState.Grabbing)
		{
			sinceGrab += Time.fixedDeltaTime;
			anim.SetBool(Weaving, sinceGrab < pullWaitTime);
			if (Object.op_Implicit((Object)(object)targetPlayer))
			{
				if (targetPlayer.data.isCarried)
				{
					photonView.RPC("RPCA_LetGo", (RpcTarget)0, Array.Empty<object>());
					return;
				}
				targetPos = targetRig.position;
				if (targetPlayer.IsLocal && sinceGrab > pullWaitTime && !targetPlayer.data.dead)
				{
					UpdateAttack(isLocal: true);
				}
				if (!targetPlayer.IsLocal)
				{
					UpdateAttack(isLocal: false);
				}
				if (targetPlayer.data.dead)
				{
					photonView.RPC("RPCA_LetGo", (RpcTarget)0, Array.Empty<object>());
					return;
				}
			}
			if (Object.op_Implicit((Object)(object)targetPlayer) && ((MonoBehaviourPun)targetPlayer).photonView.IsMine)
			{
				Vector3 val;
				if (sinceGrab > pullWaitTime)
				{
					val = dragToPoint.position - (targetPlayer.Head + Vector3.up);
					Vector3 normalized = val.normalized;
					float num = distancePullStrengthCurve.Evaluate(Vector3.Distance(dragToPoint.position, targetPlayer.Head + Vector3.up));
					targetPlayer.refs.movement.ApplyExtraDrag(extraDrag, ignoreRagdoll: true);
					targetPlayer.AddForceToBodyPart(targetRig, normalized * (dragForce * 0.2f * num), normalized * (dragForce * num));
					targetPlayer.data.sinceGrounded = Mathf.Clamp(targetPlayer.data.sinceGrounded, 0f, 1f);
				}
				else
				{
					val = dragToPoint.position - (targetPlayer.Head + Vector3.up);
					Vector3 normalized2 = val.normalized;
					targetPlayer.refs.movement.ApplyExtraDrag(extraDrag, ignoreRagdoll: true);
					targetPlayer.AddForceToBodyPart(targetRig, normalized2 * (keepUprightForce * 0.2f), normalized2 * keepUprightForce);
					targetPlayer.data.sinceGrounded = Mathf.Clamp(targetPlayer.data.sinceGrounded, 0f, 1f);
				}
				if (targetPlayer.refs.afflictions.GetCurrentStatus(CharacterAfflictions.STATUSTYPE.Web) < 0.025f)
				{
					photonView.RPC("RPCA_LetGo", (RpcTarget)0, Array.Empty<object>());
				}
			}
			currentDistance = Vector3.Distance(startPoint.position, targetPos);
		}
		else
		{
			anim.SetBool(Weaving, false);
		}
	}

	private void StopDisplayRope()
	{
	}

	public void Scan()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		UpdateCulled();
		if (spiderState != SpiderState.Idle || isCulled || !(_stunnedTime <= 0f))
		{
			return;
		}
		RaycastHit hit = GetHit();
		if (Object.op_Implicit((Object)(object)hit.transform))
		{
			if (!setShadow)
			{
				((Component)shadow).transform.position = new Vector3(((Component)shadow).transform.position.x, hit.point.y, ((Component)shadow).transform.position.z);
				setShadow = true;
			}
			if (CharacterRagdoll.TryGetCharacterFromCollider(hit.collider, out var character) && startPoint.position.y > hit.point.y + 1f && character.IsLocal)
			{
				photonView.RPC("RPCA_DropSpider", (RpcTarget)0, new object[2]
				{
					((MonoBehaviourPun)character).photonView,
					Vector3.Distance(startPoint.position, hit.point)
				});
			}
		}
		lastScannedTime = Time.time;
	}

	private void UpdateCulled()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = new Vector2(spiderTriggerTransform.position.x, spiderTriggerTransform.position.z);
		bool culled = true;
		foreach (Character allCharacter in Character.AllCharacters)
		{
			if (!((Object)(object)allCharacter == (Object)null) && Vector2.Distance(new Vector2(allCharacter.Center.x, allCharacter.Center.z), val) < cullDistanceXZ)
			{
				culled = false;
			}
		}
		SetCulled(culled);
	}

	private void SetCulled(bool culled)
	{
		isCulled = culled;
		((Component)this).gameObject.SetActive(!culled);
	}

	private RaycastHit GetHit()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		RaycastHit result = default;
		if (Physics.SphereCast(startPoint.position, castRadius, -Vector3.up, ref result, castDistance, LayerMask.op_Implicit(HelperFunctions.GetMask(HelperFunctions.LayerType.AllPhysicalExceptDefault))) && Vector3.Distance(startPoint.position, result.point) < minRaycastDistance)
		{
			result = default;
		}
		return result;
	}

	[PunRPC]
	public void RPCA_DropSpider(PhotonView characterView, float distance)
	{
		((MonoBehaviour)this).StartCoroutine(DropRoutine());
		IEnumerator DropRoutine()
		{
			if (spiderState != SpiderState.Dropped)
			{
				for (int i = 0; i < webMovement.Length; i++)
				{
					webMovement[i].Play(spider.transform.position);
				}
			}
			spiderState = SpiderState.Dropped;
			Vector3 val = new Vector3(spider.transform.position.x, ((Component)characterView).GetComponent<Character>().Center.y, spider.transform.position.z);
			float moveTime = spiderMoveSpeed * Mathf.Sqrt(distance);
			TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOMove(spider.transform, val, moveTime, false), (Ease)18);
			float t = 0f;
			while (t < moveTime && spiderState == SpiderState.Dropped)
			{
				t += Time.deltaTime;
				yield return null;
			}
			t = 0f;
			while (t < spiderWaitTime && spiderState == SpiderState.Dropped)
			{
				t += Time.deltaTime;
				yield return null;
			}
			while (spiderState == SpiderState.Grabbing)
			{
				yield return null;
			}
			TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOLocalMove(spider.transform, startingSpiderLocalPos, 2f, false), (Ease)10);
			yield return (object)new WaitForSeconds(3f);
			if (spiderState != SpiderState.Idle)
			{
				for (int j = 0; j < webMovement.Length; j++)
				{
					webMovement[j].Play(spider.transform.position);
				}
			}
			spiderState = SpiderState.Idle;
		}
	}

	public void GrabCharacter(PhotonView characterView)
	{
		if (spiderState == SpiderState.Dropped && _stunnedTime <= 0f)
		{
			photonView.RPC("RPCA_GrabCharacter", (RpcTarget)0, new object[1] { characterView });
		}
	}

	public void Bonk()
	{
		photonView.RPC("BonkRPC", (RpcTarget)0, Array.Empty<object>());
	}

	[PunRPC]
	private void BonkRPC()
	{
		anim.SetTrigger("Bonk");
		if (Object.op_Implicit((Object)(object)targetPlayer))
		{
			targetPlayer.refs.afflictions.SubtractStatus(CharacterAfflictions.STATUSTYPE.Web, 1f, fromRPC: true);
		}
		stunnedParticle.Stop();
		stunnedParticle.Play();
		_stunnedTime = bonkStunTime;
	}

	[PunRPC]
	public void RPCA_GrabCharacter(PhotonView characterView)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		Character character = (targetPlayer = ((Component)characterView).GetComponent<Character>());
		targetRig = character.GetBodypart(BodypartType.Torso).Rig;
		sinceGrab = 0f;
		if (((MonoBehaviourPun)targetPlayer).photonView.IsMine || photonView.IsMine)
		{
			GamefeelHandler.instance.perlin.AddShake(((Component)this).transform.position, 5f, 0.2f, 15f, 40f);
		}
		spiderState = SpiderState.Grabbing;
		character.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Web, webDamage, fromRPC: true);
		targetPlayer.Fall(fallTime);
		if (targetPlayer.IsLocal)
		{
			caughtLocalPlayer = true;
		}
		targetPlayer.BreakCharacterCarrying();
	}

	[PunRPC]
	private void RPCA_LetGo()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected Obj, but got Unknown
		if (targetPlayer != null)
		{
			targetPlayer.data.sinceGrounded = 0f;
			targetPlayer.refs.afflictions.SubtractStatus(CharacterAfflictions.STATUSTYPE.Web, 1f, fromRPC: true);
		}
		targetRig = null;
		targetPlayer = null;
		spiderState = SpiderState.LetGo;
		TweenerCore<Quaternion, Vector3, QuaternionOptions> val = TweenSettingsExtensions.SetEase<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(ShortcutExtensions.DORotate(spider.transform, new Vector3(0f, 0f, 0f), 3f, (RotateMode)0), (Ease)27);
		TweenCallback val2 = _003C_003Ec._003C_003E9__68_0;
		if (val2 == null)
		{
			TweenCallback val3 = () =>
			{
			};
			_003C_003Ec._003C_003E9__68_0 = val3;
			val2 = val3;
		}
		TweenSettingsExtensions.OnUpdate<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(val, val2);
	}

	public bool WillAttach(out RaycastHit hit)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		hit = default;
		if (!Physics.Raycast(((Component)MainCamera.instance).transform.position, ((Component)MainCamera.instance).transform.forward, ref hit, maxLength, LayerMask.op_Implicit(HelperFunctions.LayerType.TerrainMap.ToLayerMask()), (QueryTriggerInteraction)0))
		{
			return false;
		}
		return true;
	}

	private void TestAchievement()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)Character.localCharacter) && caughtLocalPlayer)
		{
			if (Character.localCharacter.data.dead)
			{
				caughtLocalPlayer = false;
			}
			else if (Character.localCharacter.data.isGrounded && Character.localCharacter.refs.afflictions.statusSum < 1f && Vector3.Distance(spiderTriggerTransform.position, Character.localCharacter.Center) > escapeRadiusForAchievement && Character.localCharacter.refs.afflictions.GetCurrentStatus(CharacterAfflictions.STATUSTYPE.Web) < 0.025f)
			{
				Singleton<AchievementManager>.Instance.ThrowAchievement(ACHIEVEMENTTYPE.WebSecurityBadge);
				caughtLocalPlayer = false;
			}
		}
	}
}
