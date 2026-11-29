using System;
using System.Collections;
using Photon.Pun;
using Unity.Mathematics;
using UnityEngine;
using Zorro.Core;

namespace Peak;

public class GhostBall : MonoBehaviourPunCallbacks, IPunObservable
{
	private Animator anim;

	public float rollForce;

	public float explodingRollForce;

	public float outOfFogRollForce;

	public float repelForce;

	public float repelZoneBuffer;

	public AnimationCurve repelForceCurve;

	public AnimationCurve riseUpCurve;

	public AnimationCurve chaseSpeedCurve;

	public float angleCorrectionSpeedDegrees;

	private Character _target;

	public Transform lookOrigin;

	public float timeBeforeExplosion;

	public float timeBeforeNoGoingBackImGonnaExplode;

	private float explosionTick;

	public GameObject explosionPrefab;

	public float spawnHeight;

	private float timeFinishedSpawning;

	public ParticleSystem aura;

	private Rigidbody rig;

	public Transform body;

	private Vector3 vectorToTarget;

	public float maxHeight = float.MaxValue;

	public float chaseHeight = float.MinValue;

	public float lifetime;

	private int targetID = -1;

	private float tickUntilDespawn;

	private float burnHealth = 3f;

	public float outOfRangeLifetimeDecayMultiplier = 6f;

	private bool hasTarget;

	public static Character DebugTargetDisplay;

	public ParticleSystem flame;

	public ParticleSystem flameDie;

	private float burnTick;

	private bool burning;

	private bool exploding;

	private bool _readyToExplode;

	private float noTargetExplosionTick;

	private int AN_READY = Animator.StringToHash("ReadyToExplode");

	private int AN_FADE = Animator.StringToHash("FadeOut");

	private int AN_EXPLODE = Animator.StringToHash("Exploded");

	private int AN_SAD = Animator.StringToHash("Sad");

	private int AN_BURNING = Animator.StringToHash("Burning");

	public float startExplosionRadius;

	public float escapeExplosionRadius;

	private Vector3 lookTarget;

	private bool _playedBurnDeath;

	private Character target
	{
		get
		{
			return _target;
		}
		set
		{
			_target = value;
			DebugSetTarget(_target);
			if ((Object)(object)value == (Object)null)
			{
				targetID = -1;
			}
			else
			{
				targetID = ((MonoBehaviourPun)value).photonView.ViewID;
			}
		}
	}

	private bool risingFromSpawn
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ((Component)this).transform.position.y < chaseHeight;
		}
	}

	private float currentChaseSpeedMult => chaseSpeedCurve.Evaluate(Time.time - timeFinishedSpawning);

	private bool readyToExplode
	{
		get
		{
			return _readyToExplode;
		}
		set
		{
			_ = _readyToExplode;
			_readyToExplode = value;
		}
	}

	private bool noGoingBackImGonnaExplode => explosionTick >= timeBeforeNoGoingBackImGonnaExplode;

	private void Awake()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		rig = ((Component)this).GetComponent<Rigidbody>();
		maxHeight = ((Component)this).transform.position.y;
		lookTarget = ((Component)this).transform.forward;
		anim = ((Component)this).GetComponent<Animator>();
		spawnHeight = ((Component)this).transform.position.y;
	}

	private bool TargetValid(Character c)
	{
		if ((Object)(object)c == (Object)null)
		{
			return false;
		}
		return c.data.fullyConscious;
	}

	private void UpdateTarget()
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			if (!TargetValid(target))
			{
				target = null;
			}
			foreach (Character allCharacter in Character.AllCharacters)
			{
				if (TargetValid(allCharacter) && ((Object)(object)target == (Object)null || !TargetValid(target) || Vector3.Distance(allCharacter.Center, ((Component)this).transform.position) < Vector3.Distance(target.Center, ((Component)this).transform.position)))
				{
					target = allCharacter;
				}
			}
		}
		if (Object.op_Implicit((Object)(object)target))
		{
			vectorToTarget = target.Center - ((Component)this).transform.position;
		}
		else
		{
			vectorToTarget = Vector3.zero;
		}
	}

	private void UpdateMovement()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		float num = 1f;
		if (risingFromSpawn)
		{
			float num2 = 0f;
			float num3 = ((Component)this).transform.position.y - spawnHeight;
			float num4 = chaseHeight - spawnHeight;
			if (num3 > 0f && num4 > 0f)
			{
				num2 = num3 / num4;
			}
			float num5 = riseUpCurve.Evaluate(num2);
			rig.AddForce(Vector3.up * rollForce * num5 * Time.deltaTime);
			num = 1f - num5;
		}
		else if (timeFinishedSpawning == 0f)
		{
			timeFinishedSpawning = Time.time;
		}
		if (!(vectorToTarget != Vector3.zero) || !(vectorToTarget.magnitude > 0.5f))
		{
			return;
		}
		if (!risingFromSpawn)
		{
			num = currentChaseSpeedMult;
		}
		float num6 = rollForce;
		if (readyToExplode)
		{
			num6 = explodingRollForce;
		}
		else if (((Component)body).transform.position.y > maxHeight)
		{
			num6 = outOfFogRollForce;
		}
		rig.AddForce(vectorToTarget.normalized * num6 * num * Time.deltaTime);
		if (!risingFromSpawn)
		{
			rig.linearVelocity = Vector3.RotateTowards(rig.linearVelocity, vectorToTarget, angleCorrectionSpeedDegrees * (MathF.PI / 180f) * Time.deltaTime, 0f);
		}
		if (Object.op_Implicit((Object)(object)target) && GloomSafeZone.CharacterProtectedFromStatus(target, out var protectedZone, out var _))
		{
			Vector3 val = ((Component)this).transform.position - ((Component)protectedZone).transform.position;
			float num7 = protectedZone.statusProtectionRadius * 1.6f;
			if (num7 > 0f && val.magnitude < num7)
			{
				burnTick = 0.5f;
				Vector3 val2 = val;
				rig.AddForce(val2.normalized * repelForce * num * Time.deltaTime);
			}
		}
	}

	private void Update()
	{
		hasTarget = (Object)(object)target != (Object)null;
		if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			UpdateLifetime();
			UpdateExplosion_Host();
		}
		UpdateLook();
		UpdateAnimations();
	}

	private void UpdateExplosion_Host()
	{
		if (!noGoingBackImGonnaExplode)
		{
			if (!readyToExplode)
			{
				if (!burning)
				{
					foreach (Character allCharacter in Character.AllCharacters)
					{
						if (CharacterInField(allCharacter))
						{
							readyToExplode = true;
						}
					}
				}
			}
			else
			{
				bool flag = true;
				foreach (Character allCharacter2 in Character.AllCharacters)
				{
					if (!CharacterEscapedField(allCharacter2))
					{
						flag = false;
					}
				}
				if (flag || burning)
				{
					readyToExplode = false;
				}
			}
		}
		if (readyToExplode && !exploding)
		{
			explosionTick += Time.deltaTime;
			if (explosionTick >= timeBeforeExplosion)
			{
				exploding = true;
			}
		}
		else
		{
			explosionTick = 0f;
		}
	}

	private void UpdateAnimations()
	{
		anim.SetBool(AN_READY, readyToExplode);
		anim.SetBool(AN_FADE, tickUntilDespawn + 1.5f >= lifetime || burnHealth <= 0f);
		anim.SetBool(AN_EXPLODE, exploding);
		anim.SetBool(AN_SAD, !hasTarget);
		anim.SetBool(AN_BURNING, burning || _playedBurnDeath);
	}

	public bool CharacterInField(Character c)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		return Vector3.Distance(c.Center, ((Component)this).transform.position) <= startExplosionRadius * ((Component)this).transform.lossyScale.x;
	}

	public bool CharacterEscapedField(Character c)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		return Vector3.Distance(c.Center, ((Component)this).transform.position) > escapeExplosionRadius * ((Component)this).transform.lossyScale.x;
	}

	private void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(((Component)this).transform.position, startExplosionRadius * ((Component)this).transform.lossyScale.x);
		Gizmos.color = Color.green;
		Gizmos.DrawWireSphere(((Component)this).transform.position, escapeExplosionRadius * ((Component)this).transform.lossyScale.x);
	}

	private void UpdateLifetime()
	{
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		if (risingFromSpawn)
		{
			return;
		}
		if (burnTick > 0f)
		{
			burnTick -= Time.deltaTime;
			burnHealth -= Time.deltaTime;
			burning = true;
		}
		else
		{
			burning = false;
		}
		if (exploding || noGoingBackImGonnaExplode || readyToExplode)
		{
			tickUntilDespawn = Mathf.Max(tickUntilDespawn, 5f);
			return;
		}
		if (!hasTarget)
		{
			tickUntilDespawn += Time.deltaTime * outOfRangeLifetimeDecayMultiplier;
		}
		else
		{
			tickUntilDespawn += Time.deltaTime;
		}
		if (!flame.isPlaying && burning && burnHealth > 0f)
		{
			flame.Play();
		}
		else if (flame.isPlaying && (!burning || burnHealth <= 0f))
		{
			flame.Stop(true, (ParticleSystemStopBehavior)1);
		}
		if (tickUntilDespawn >= lifetime || burnHealth <= 0f)
		{
			if (burnHealth <= 0f && !_playedBurnDeath)
			{
				flameDie.Play();
				((MonoBehaviourPun)this).photonView.RPC("RPC_TryGrantGhostAchievement", (RpcTarget)0, new object[1] { ((Component)this).transform.position });
			}
			((MonoBehaviour)this).StartCoroutine(DestroyInASec());
		}
	}

	private void FixedUpdate()
	{
		UpdateTarget();
		hasTarget = (Object)(object)target != (Object)null;
		if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			UpdateMovement();
		}
	}

	private void UpdateLook()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (hasTarget && !readyToExplode)
		{
			Vector3 val = target.Center - lookOrigin.position;
			lookTarget = Vector3.Slerp(lookTarget, val, Time.deltaTime * 10f);
			((Component)body).transform.LookAt(((Component)this).transform.position + lookTarget, Vector3.up);
		}
	}

	public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
		if (stream.IsWriting)
		{
			stream.SendNext((object)maxHeight);
			stream.SendNext((object)chaseHeight);
			stream.SendNext((object)targetID);
			stream.SendNext((object)readyToExplode);
			stream.SendNext((object)exploding);
			stream.SendNext((object)tickUntilDespawn);
			stream.SendNext((object)burning);
			stream.SendNext((object)burnHealth);
			return;
		}
		maxHeight = (float)stream.ReceiveNext();
		chaseHeight = (float)stream.ReceiveNext();
		int num = (int)stream.ReceiveNext();
		if (num != targetID)
		{
			OnTargetIDChanged(num);
		}
		readyToExplode = (bool)stream.ReceiveNext();
		exploding = (bool)stream.ReceiveNext();
		tickUntilDespawn = (float)stream.ReceiveNext();
		burning = (bool)stream.ReceiveNext();
		burnHealth = (float)stream.ReceiveNext();
	}

	public void OnTargetIDChanged(int newID)
	{
		PhotonView val = PhotonView.Find(newID);
		if (Object.op_Implicit((Object)(object)val))
		{
			target = ((Component)val).GetComponent<Character>();
		}
	}

	public void Explode()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Object.Instantiate<GameObject>(explosionPrefab, ((Component)this).transform.position, quaternion.op_Implicit(quaternion.identity));
		if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			((MonoBehaviour)this).StartCoroutine(DestroyInASec());
		}
	}

	private IEnumerator DestroyInASec()
	{
		yield return (object)new WaitForSeconds(2f);
		PhotonNetwork.Destroy(((Component)this).gameObject);
	}

	private void OnDestroy()
	{
		DebugSetTarget(null);
	}

	[PunRPC]
	private void RPC_TryGrantGhostAchievement(Vector3 position)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		_playedBurnDeath = true;
		if (Vector3.Distance(Character.localCharacter.Center, position) < 20f)
		{
			Singleton<AchievementManager>.Instance.ThrowAchievement(ACHIEVEMENTTYPE.ExorcistBadge);
		}
	}

	public void PlayAura()
	{
		aura.Play();
	}

	public void StopAura()
	{
		aura.Stop();
	}

	private void DebugSetTarget(Character targetCharacter)
	{
		DebugTargetDisplay = targetCharacter;
	}
}
