using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
using UnityEngine.Serialization;

namespace Peak;

public class GloomSafeZone : MonoBehaviourPunCallbacks
{
	public float statusProtectionRadius;

	[FormerlySerializedAs("radius")]
	public float visualRadius;

	public float falloff;

	protected bool _isLit;

	public bool isCandle;

	public static List<GloomSafeZone> ALL_GLOOM_SAFE_ZONES = new List<GloomSafeZone>();

	private static float farDistance = 12f;

	private static float closeDistance = 4f;

	public bool isLit
	{
		get
		{
			return _isLit;
		}
		set
		{
			_isLit = value;
			SetLit(value);
		}
	}

	public override void OnEnable()
	{
		((MonoBehaviourPunCallbacks)this).OnEnable();
		ALL_GLOOM_SAFE_ZONES.Add(this);
	}

	public override void OnDisable()
	{
		((MonoBehaviourPunCallbacks)this).OnDisable();
		ALL_GLOOM_SAFE_ZONES.Remove(this);
	}

	public virtual bool CharacterProtectedFromStatus(Character c)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (!isLit)
		{
			return false;
		}
		return PointInProtectionRadius(c.Center);
	}

	public bool PointInProtectionRadius(Vector3 point)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (!isLit)
		{
			return false;
		}
		return Vector3.Distance(((Component)this).transform.position, point) <= statusProtectionRadius;
	}

	protected virtual void SetLit(bool lit)
	{
	}

	private void OnDrawGizmosSelected()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.DrawWireSphere(((Component)this).transform.position, statusProtectionRadius);
	}

	public static bool CharacterProtectedFromStatus(Character character, out GloomSafeZone protectedZone, out float distanceFromZone)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		protectedZone = null;
		if (TryGetClosestSafeZone(character.Center, out var closestZone, out distanceFromZone, forSafety: true) && closestZone.CharacterProtectedFromStatus(character))
		{
			protectedZone = closestZone;
			return true;
		}
		return false;
	}

	public static bool TryGetClosestSafeZone(Vector3 position, out GloomSafeZone closestZone, out float closestDistance, bool forSafety)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		closestZone = null;
		closestDistance = float.MaxValue;
		for (int i = 0; i < ALL_GLOOM_SAFE_ZONES.Count; i++)
		{
			if ((forSafety || !ALL_GLOOM_SAFE_ZONES[i].isCandle) && ALL_GLOOM_SAFE_ZONES[i].isLit)
			{
				float num = Vector3.Distance(((Component)ALL_GLOOM_SAFE_ZONES[i]).transform.position, position);
				if (num < closestDistance)
				{
					closestDistance = num;
					closestZone = ALL_GLOOM_SAFE_ZONES[i];
				}
			}
		}
		return (Object)(object)closestZone != (Object)null;
	}

	public static float GetZoneVisibility()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		float num = 0f;
		for (int i = 0; i < ALL_GLOOM_SAFE_ZONES.Count; i++)
		{
			if (ALL_GLOOM_SAFE_ZONES[i].isLit)
			{
				num += Mathf.Lerp(1f, 0f, Mathf.InverseLerp(closeDistance, farDistance, Vector3.Distance(((Component)ALL_GLOOM_SAFE_ZONES[i]).transform.position, Character.localCharacter.Center)));
			}
		}
		return Mathf.Clamp01(num) * 4.5f;
	}
}
