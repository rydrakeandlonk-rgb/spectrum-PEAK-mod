using System.Collections.Generic;
using UnityEngine;

public class StatusEmitter : MonoBehaviour
{
	public CharacterAfflictions.STATUSTYPE statusType;

	public float amount;

	public float radius = 1f;

	public float outerFade;

	public float innerFade;

	public float minAmount = 0.2f;

	private float timeSinceLastTick;

	private float tickTime = 0.5f;

	public bool inZoneWarning;

	public float extraWarningTime = 1f;

	private bool inZone;

	public float randomStart;

	public float debug;

	public bool preventOverlap;

	public static Dictionary<string, StatusEmitter> overlapPreventedStatusEmitters = new Dictionary<string, StatusEmitter>();

	public string overlapIdentifier;

	public bool isOverlapPriority;

	public bool emitterDisabledByWind;

	private bool _tfIsCached;

	private Transform _tfCached;

	public Transform transform
	{
		get
		{
			if (!_tfIsCached)
			{
				_tfCached = ((Component)this).transform;
				_tfIsCached = true;
			}
			return _tfCached;
		}
	}

	protected virtual bool InRange()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)Character.localCharacter == (Object)null)
		{
			return false;
		}
		return Vector3.Distance(Character.localCharacter.Center, transform.position) < radius + outerFade;
	}

	private void Start()
	{
		timeSinceLastTick = Random.value * randomStart;
	}

	public void Update()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		float num = (((Object)(object)Character.localCharacter != (Object)null) ? Vector3.Distance(Character.localCharacter.Center, transform.position) : (radius + outerFade));
		bool flag = num < radius + outerFade;
		if (flag && preventOverlap && preventOverlap)
		{
			isOverlapPriority = TryMakePriorityOverlappedEmitter();
		}
		if (inZoneWarning && inZone && (!flag || emitterDisabledByWind))
		{
			inZone = false;
			if (!preventOverlap || isOverlapPriority)
			{
				GUIManager.instance.sporesWarning.EndFX();
			}
		}
		if ((inZoneWarning & flag) && !inZone && !emitterDisabledByWind)
		{
			if (!preventOverlap || isOverlapPriority)
			{
				GUIManager.instance.sporesWarning.StartFX();
			}
			inZone = true;
			timeSinceLastTick = 0f - extraWarningTime;
		}
		else
		{
			if (emitterDisabledByWind)
			{
				return;
			}
			if (flag)
			{
				if (preventOverlap && !isOverlapPriority)
				{
					timeSinceLastTick = 0f;
					return;
				}
				timeSinceLastTick += Time.deltaTime;
				if (timeSinceLastTick < tickTime)
				{
					return;
				}
				float num2 = amount;
				if (outerFade > 0.01f)
				{
					num2 *= Mathf.InverseLerp(radius + outerFade, num, num);
				}
				float num3 = 0f;
				if (innerFade > 0.01f)
				{
					num3 = (num - (radius - innerFade)) / innerFade;
				}
				num3 = (debug = Mathf.Clamp(1f - num3, minAmount, 1f));
				if (num2 > 0f)
				{
					Character.localCharacter.refs.afflictions.AddStatus(statusType, amount * tickTime * num3);
				}
				if (num2 < 0f)
				{
					Character.localCharacter.refs.afflictions.SubtractStatus(statusType, Mathf.Abs(amount * tickTime));
				}
			}
			timeSinceLastTick = 0f;
		}
	}

	private void OnDrawGizmosSelected()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = new Color(1f, 0f, 1f, 0.4f);
		Gizmos.DrawWireSphere(transform.position, radius);
		Gizmos.color = new Color(1f, 0f, 0f, 0.2f);
		Gizmos.DrawWireSphere(transform.position, radius + outerFade);
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(transform.position, radius - innerFade);
	}

	private bool TryMakePriorityOverlappedEmitter()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (!overlapPreventedStatusEmitters.TryGetValue(overlapIdentifier, out var value) || (Object)(object)value == (Object)null)
		{
			overlapPreventedStatusEmitters[overlapIdentifier] = this;
			return true;
		}
		if ((Object)(object)value == (Object)(object)this)
		{
			return true;
		}
		Vector3 center = Character.localCharacter.Center;
		Vector3 val = value.transform.position - center;
		float sqrMagnitude = val.sqrMagnitude;
		val = transform.position - center;
		if (val.sqrMagnitude < sqrMagnitude)
		{
			overlapPreventedStatusEmitters[overlapIdentifier] = this;
			return true;
		}
		return false;
	}
}
