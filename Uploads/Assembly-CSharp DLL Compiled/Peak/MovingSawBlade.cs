using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;
using Zorro.Core;

namespace Peak;

public class MovingSawBlade : MonoBehaviour
{
	public float timeout = 1f;

	private float _lastHitTime = -1f;

	private float lastPlayedSound = -1f;

	public SplineContainer path;

	public SplineAnimate Animate;

	public GameObject sawBlade;

	public GameObject sawBladeVisual;

	public float sawOscillateSpeed;

	public float traceSpeed;

	public SFX_Instance hitSound;

	public float pathLength;

	private float t;

	public float constantInjury = 0.025f;

	public float initialInjury;

	public float initialInjuryCooldown;

	public float buffer;

	private float pos1;

	private float pos2;

	private Vector3 thisPos;

	private float randomOffset;

	private float NetworkTime => RunManager.Instance.TimeSinceRunStarted;

	private void Start()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		randomOffset = ((Component)this).transform.position.x + ((Component)this).transform.position.z + ((Component)this).transform.position.y;
		pathLength = traceSpeed / path.CalculateLength();
		thisPos = ((Component)this).transform.localPosition;
		pos1 = path.Spline[0].Position.z + thisPos.z;
		pos2 = path.Spline[1].Position.z + thisPos.z;
	}

	private float time()
	{
		return Mathf.Sin(t * pathLength) / 2f + 0.5f;
	}

	private void Update()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		t = NetworkTime + randomOffset;
		SetSawPos(time());
		float num = Mathf.Sin(t * sawOscillateSpeed) * 5f;
		sawBladeVisual.transform.localEulerAngles = new Vector3(-90f + num, 0f, 90f);
	}

	private void SetSawPos(float track)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		track = track * (1f - buffer) + buffer / 2f;
		((Component)this).transform.localPosition = new Vector3(((Component)this).transform.localPosition.x, Mathf.Lerp(pos1, pos2, track), ((Component)this).transform.localPosition.z);
	}

	private void OnDrawGizmos()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.red;
		for (float num = 0f; num < 20f; num++)
		{
			Gizmos.DrawRay(float3.op_Implicit(path.EvaluatePosition(num / 20f)), float3.op_Implicit(path.EvaluateUpVector(num / 20f)));
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (other.enabled && CharacterRagdoll.TryGetCharacterFromCollider(other, out var character) && !character.statusesLocked && !(_lastHitTime + timeout > Time.time))
		{
			if (lastPlayedSound + timeout < Time.time)
			{
				PlaySound();
				lastPlayedSound = Time.time;
			}
			if (!((Object)(object)character != (Object)(object)Character.localCharacter))
			{
				float amount = ((_lastHitTime + initialInjuryCooldown > Time.time) ? constantInjury : initialInjury);
				_lastHitTime = Time.time;
				character.refs.afflictions.AdjustStatus(CharacterAfflictions.STATUSTYPE.Injury, amount);
				Singleton<AchievementManager>.Instance.LocalCharacterHitByTrap();
			}
		}
	}

	private void PlaySound()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		hitSound.Play(((Component)this).transform.position);
	}
}
