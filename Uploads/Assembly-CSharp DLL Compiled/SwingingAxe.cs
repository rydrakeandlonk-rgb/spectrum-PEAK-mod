using System;
using UnityEngine;
using Zorro.Core;

public class SwingingAxe : MonoBehaviour
{
	public Rigidbody rb;

	public float swingSpeed = 2f;

	public float swingAngle = 30f;

	public float knockback = 30f;

	[SerializeField]
	private float bounceShakeAmount = 15f;

	[SerializeField]
	private float bounceShakeRange = 15f;

	[SerializeField]
	private ParticleSystem impactVfx;

	[SerializeField]
	private SFX_PlayOneShot impactSfx;

	public float swingSpeedMult;

	public float swingDir;

	private float _stoppedDuringSwing;

	private float fallTimeMult = 0.2f;

	public float bonkRange = 1f;

	private float timeout = 1f;

	private float _lastHitTime = -1f;

	public float cycleOffset;

	public float maxInjury = 0.25f;

	private bool _movementIsRestricted;

	private float _initialYaw;

	private Rotate _headRotator;

	private bool _isStuck;

	public Transform spikeHeadTF;

	public float spikeHeadRotateSpeed;

	public bool soundB;

	public SFX_Instance[] swingSounds;

	private Vector3 _startPos;

	private float pos;

	private const float debounce = 0.5f;

	private const float minSwingTimeOrDestroy = 1.75f;

	private float _timeLastBounced;

	private float time => RunManager.Instance.TimeSinceRunStarted;

	private void OnDrawGizmos()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.red;
		Gizmos.DrawSphere(((Component)this).transform.position, swingSpeedMult);
	}

	private void Start()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		Quaternion rotation = ((Component)this).transform.rotation;
		_initialYaw = rotation.eulerAngles.y;
		_startPos = rb.position;
		cycleOffset = ((Component)this).transform.position.x + ((Component)this).transform.position.y / ((Component)this).transform.position.z;
		_headRotator = ((Component)this).GetComponentInChildren<Rotate>();
	}

	private void Update()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (Time.time - _timeLastBounced > 0.5f && Time.time - _lastHitTime > 0.5f)
		{
			rb.isKinematic = false;
		}
		if (!rb.isKinematic)
		{
			rb.angularVelocity = Vector3.zero;
			rb.linearVelocity = Vector3.zero;
		}
		SetAxeRotation();
	}

	private void SetAxeRotation()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		float num = time * swingSpeed + cycleOffset * MathF.PI * 2f;
		pos = Mathf.Sin(num);
		swingDir = Mathf.Cos(num);
		swingSpeedMult = Mathf.Abs(swingDir);
		rb.MovePosition(_startPos);
		rb.MoveRotation(Quaternion.Euler(0f, _initialYaw, pos * swingAngle));
		((Component)spikeHeadTF).transform.localEulerAngles = new Vector3(0f, time * spikeHeadRotateSpeed % 360f, 0f);
		if (swingDir > 0f && !soundB)
		{
			soundB = true;
			for (int i = 0; i < swingSounds.Length; i++)
			{
				swingSounds[i].Play(spikeHeadTF.position);
			}
		}
		if (swingDir < 0f && soundB)
		{
			soundB = false;
			for (int j = 0; j < swingSounds.Length; j++)
			{
				swingSounds[j].Play(spikeHeadTF.position);
			}
		}
	}

	private void OnCollisionEnter(Collision other)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		if (other.collider.enabled && CharacterRagdoll.TryGetCharacterFromCollider(other.collider, out var hitCharacter) && !hitCharacter.statusesLocked)
		{
			BonkScout();
		}
		else if (Time.time - _timeLastBounced > 0.5f && HelperFunctions.IsLayerInLayerMask(HelperFunctions.LayerType.TerrainMap, ((Component)other.collider).gameObject.layer))
		{
			if (Time.time - _timeLastBounced < 1.75f)
			{
				Object.Destroy((Object)(object)((Component)this).gameObject);
				return;
			}
			rb.angularVelocity = Vector3.zero;
			rb.linearVelocity = Vector3.zero;
			rb.isKinematic = true;
			cycleOffset = Mathf.Repeat((Mathf.Atan2(pos, 0f - swingDir) - time * swingSpeed) / (MathF.PI * 2f), 1f);
			ContactPoint contact = other.GetContact(0);
			((Component)impactVfx).transform.position = contact.point + contact.normal * 0.25f;
			((Component)impactVfx).transform.forward = contact.normal;
			impactVfx.Play();
			impactSfx.Play();
			_timeLastBounced = Time.time;
			GamefeelHandler.instance.AddPerlinShakeProximity(contact.point, bounceShakeAmount, 0.2f, 15f, bounceShakeRange);
		}
		void BonkScout()
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			rb.angularVelocity = Vector3.zero;
			rb.linearVelocity = Vector3.zero;
			rb.isKinematic = true;
			if (!(_lastHitTime + timeout > Time.time) && !((Object)(object)hitCharacter != (Object)(object)Character.localCharacter))
			{
				_lastHitTime = Time.time;
				hitCharacter.AddForceAtPosition((((Component)this).transform.right * Mathf.Sign(swingDir) + Vector3.up) * swingSpeedMult * knockback, other.contacts[0].point, bonkRange);
				hitCharacter.Fall(swingSpeedMult * fallTimeMult);
				hitCharacter.refs.afflictions.AdjustStatus(CharacterAfflictions.STATUSTYPE.Injury, maxInjury * swingSpeedMult);
				Singleton<AchievementManager>.Instance.LocalCharacterHitByTrap();
			}
		}
	}
}
