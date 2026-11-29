using UnityEngine;
using Zorro.Core;

namespace Peak;

public class SpikeRoller : MonoBehaviour
{
	public Rigidbody rb;

	public Transform[] roller;

	public float spinnerSpeed = 100f;

	public float rollerSpeed = 100f;

	[SerializeField]
	private float liftRange = 0.5f;

	[SerializeField]
	private float liftForce = 2f;

	public float timeout = 0.25f;

	private float _lastHitTime = -1f;

	public float injury = 0.05f;

	public Transform DebugPushVector;

	[Range(0f, 1f)]
	public float DebugRagdoll;

	private float _finalRollerSpeed;

	private float time => RunManager.Instance.TimeSinceRunStarted;

	private void Start()
	{
		_finalRollerSpeed = (0f - Mathf.Sign(spinnerSpeed)) * Mathf.Abs(rollerSpeed) * (Mathf.Abs(spinnerSpeed) / 15f);
	}

	private void Update()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		UpdateSpin();
		if (Application.isEditor)
		{
			Vector3 forward = ComputePushVector(DebugPushVector.position, DebugRagdoll);
			DebugPushVector.forward = forward;
		}
	}

	private void UpdateSpin()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		rb.MoveRotation(Quaternion.Euler(0f, time * spinnerSpeed % 360f, 0f));
		for (int i = 0; i < roller.Length; i++)
		{
			((Component)roller[i]).transform.localEulerAngles = new Vector3(time * _finalRollerSpeed % 360f, 0f, 0f);
		}
	}

	private void OnCollisionEnter(Collision other)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (!(_lastHitTime + timeout > Time.time) && other.collider.enabled && CharacterRagdoll.TryGetCharacterFromCollider(other.collider, out var character) && !character.statusesLocked)
		{
			Vector3 point = other.contacts[0].point;
			Vector3 force = ComputePushVector(point, character.data.currentRagdollControll);
			character.AddForceAtPosition(force, other.contacts[0].point, 1f);
			if (!((Object)(object)character != (Object)(object)Character.localCharacter))
			{
				_lastHitTime = Time.time;
				character.refs.afflictions.AdjustStatus(CharacterAfflictions.STATUSTYPE.Injury, injury);
				Singleton<AchievementManager>.Instance.LocalCharacterHitByTrap();
			}
		}
	}

	private Vector3 ComputePushVector(Vector3 hitPoint, float ragdollControl)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		float num = Mathf.Clamp01(1f - ragdollControl);
		Vector3 val = hitPoint - ((Component)this).transform.position;
		val.y = 0f;
		val.Normalize();
		val *= (1f + num) * liftForce;
		float num2 = 1.5f * liftForce * num;
		Vector3 val2 = Vector3.Cross(Vector3.up, val);
		Vector3 val3 = num2 * val2.normalized;
		Vector3 val4 = 1.5f * liftForce * num * Vector3.up;
		return val + val3 + val4;
	}
}
