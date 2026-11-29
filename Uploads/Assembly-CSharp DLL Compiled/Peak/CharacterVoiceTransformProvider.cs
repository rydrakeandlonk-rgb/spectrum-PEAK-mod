using UnityEngine;

namespace Peak;

public class CharacterVoiceTransformProvider : MonoBehaviour
{
	[SerializeField]
	private Character character;

	private Transform _tfOverride;

	private Vector3 _lastTarget;

	public float TimeOverrideLastSet { get; private set; }

	public float TimeOverrideLastCleared { get; private set; }

	private float TimeSinceOverrideChanged => Time.time - Mathf.Max(TimeOverrideLastSet, TimeOverrideLastCleared);

	public bool HasOverride => (Object)(object)_tfOverride != (Object)null;

	public void SetOverride(Transform target, bool jumpImmediately = false)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		_tfOverride = target;
		if (HasOverride)
		{
			TimeOverrideLastSet = Time.time;
			if (jumpImmediately)
			{
				_lastTarget = target.position;
			}
		}
		else
		{
			TimeOverrideLastCleared = Time.time;
		}
	}

	private Vector3 GetTarget()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (HasOverride)
		{
			return _tfOverride.position;
		}
		if (Object.op_Implicit((Object)(object)character.Ghost))
		{
			return ((Component)character.Ghost).transform.position;
		}
		return character.refs.head.transform.position;
	}

	public Vector3 GetVoicePosition(bool updateTarget = false)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		Vector3 target = GetTarget();
		Vector3 result = ((TimeSinceOverrideChanged < 5f) ? Vector3.MoveTowards(_lastTarget, target, Time.deltaTime * 20f) : target);
		if (updateTarget)
		{
			_lastTarget = target;
		}
		return result;
	}
}
