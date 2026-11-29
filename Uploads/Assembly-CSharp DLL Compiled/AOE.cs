using System.Collections.Generic;
using Peak.Afflictions;
using Photon.Pun;
using UnityEngine;
using Zorro.Core;

public class AOE : MonoBehaviour
{
	public HelperFunctions.LayerType mask;

	public bool auto = true;

	public bool onEnable;

	public float range = 5f;

	public float fallTime = 0.5f;

	public float knockback = 25f;

	public float additionalVerticalKnockback;

	public bool capFallDamage;

	public float fallDamageCap = 1f;

	public float fallDamageCapTime = 5f;

	public float minFactor = 0.2f;

	public float factorPow = 1f;

	public bool requireLineOfSigh;

	public bool canLaunchItems;

	public float itemKnockbackMultiplier = 1f;

	public float statusAmount;

	public CharacterAfflictions.STATUSTYPE statusType;

	public CharacterAfflictions.STATUSTYPE[] addtlStatus;

	public List<float> addlStatusAmountOverrides;

	public string illegalStatus = "";

	public bool useSingleDirection;

	public bool worksOnCarriedScout;

	public Transform singleDirectionForwardTF;

	public bool hasAffliction;

	[SerializeReference]
	public Affliction affliction;

	public bool procCollisionEvents;

	public bool cooksItems;

	public bool ignoreFactor;

	private bool hasStatus => Mathf.Abs(statusAmount) > 0f;

	private void OnDrawGizmosSelected()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.DrawWireSphere(((Component)this).transform.position, range);
	}

	private void Start()
	{
		if (auto)
		{
			Explode();
		}
	}

	private void OnEnable()
	{
		if (onEnable)
		{
			Explode();
		}
	}

	public void Explode()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		if (range == 0f)
		{
			return;
		}
		Collider[] array = Physics.OverlapSphere(((Component)this).transform.position, range, LayerMask.op_Implicit(HelperFunctions.GetMask(mask)));
		List<Character> list = new List<Character>();
		EventOnItemCollision eventOnItemCollision = default;
		for (int i = 0; i < array.Length; i++)
		{
			CharacterRagdoll.TryGetCharacterFromCollider(array[i], out var character);
			RaycastHit val;
			Vector3 val2;
			if ((Object)(object)character != (Object)null && !list.Contains(character))
			{
				float num = Vector3.Distance(((Component)this).transform.position, character.Center);
				if (num > range)
				{
					continue;
				}
				float factor = GetFactor(num);
				if (factor < minFactor)
				{
					continue;
				}
				if (requireLineOfSigh)
				{
					val = HelperFunctions.LineCheck(((Component)this).transform.position, character.Center, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
					if (Object.op_Implicit((Object)(object)val.transform))
					{
						continue;
					}
				}
				list.Add(character);
				Vector3 zero = Vector3.zero;
				if (useSingleDirection)
				{
					zero = singleDirectionForwardTF.forward;
				}
				else
				{
					val2 = character.Center - ((Component)this).transform.position;
					zero = val2.normalized;
				}
				if (Mathf.Abs(statusAmount) > 0f)
				{
					if (illegalStatus != "")
					{
						if (illegalStatus.ToUpperInvariant().Equals("BLIND"))
						{
							Affliction_Blind affliction_Blind = new Affliction_Blind
							{
								totalTime = statusAmount * factor
							};
							character.refs.afflictions.AddAffliction(affliction_Blind);
						}
						else
						{
							character.AddIllegalStatus(illegalStatus, statusAmount * factor);
						}
					}
					else
					{
						character.refs.afflictions.AdjustStatus(statusType, statusAmount * factor);
						if (worksOnCarriedScout && (Object)(object)character.data.carriedPlayer != (Object)null)
						{
							character.data.carriedPlayer.refs.afflictions.AdjustStatus(statusType, statusAmount * factor);
						}
					}
					if (addtlStatus.Length != 0)
					{
						for (int j = 0; j < addtlStatus.Length; j++)
						{
							float num2 = statusAmount;
							if (j < addlStatusAmountOverrides.Count)
							{
								num2 = addlStatusAmountOverrides[j];
							}
							character.refs.afflictions.AdjustStatus(addtlStatus[j], num2 * factor);
							if (worksOnCarriedScout && (Object)(object)character.data.carriedPlayer != (Object)null)
							{
								character.data.carriedPlayer.refs.afflictions.AdjustStatus(statusType, statusAmount * factor);
							}
						}
					}
					if (character.IsLocal && ((Component)this).gameObject.CompareTag("Trap") && !character.statusesLocked)
					{
						Singleton<AchievementManager>.Instance.LocalCharacterHitByTrap();
					}
				}
				if (capFallDamage && character.IsLocal)
				{
					character.refs.movement.CapFallDamage(fallDamageCap, fallDamageCapTime);
				}
				if (hasAffliction)
				{
					character.refs.afflictions.AddAffliction(affliction);
				}
				Vector3 val3 = zero * knockback * factor;
				float magnitude = val3.magnitude;
				Vector3 val4 = Vector3.up * additionalVerticalKnockback;
				val2 = val3 + val4;
				val3 = val2.normalized * magnitude;
				character.AddForce(val3, 0.7f, 1.3f);
				if (fallTime > 0f && ((MonoBehaviourPun)character).photonView.IsMine)
				{
					character.Fall(factor * fallTime);
				}
			}
			else
			{
				if (!canLaunchItems)
				{
					continue;
				}
				Item componentInParent = ((Component)array[i]).GetComponentInParent<Item>();
				if (!((Object)(object)componentInParent != (Object)null) || !((MonoBehaviourPun)componentInParent).photonView.IsMine || componentInParent.itemState != ItemState.Ground)
				{
					continue;
				}
				float num3 = Vector3.Distance(((Component)this).transform.position, componentInParent.Center());
				if (num3 > range)
				{
					continue;
				}
				float factor2 = GetFactor(num3);
				if (factor2 < minFactor)
				{
					continue;
				}
				if (requireLineOfSigh)
				{
					val = HelperFunctions.LineCheck(((Component)this).transform.position, componentInParent.Center(), HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
					if (Object.op_Implicit((Object)(object)val.transform))
					{
						continue;
					}
				}
				if (procCollisionEvents && ((Component)componentInParent).TryGetComponent<EventOnItemCollision>(ref eventOnItemCollision))
				{
					eventOnItemCollision.TriggerEvent();
				}
				if (cooksItems)
				{
					componentInParent.cooking.FinishCooking();
				}
				val2 = componentInParent.Center() - ((Component)this).transform.position;
				Vector3 val5 = val2.normalized * knockback + Vector3.up * additionalVerticalKnockback;
				componentInParent.rig.AddForce(val5 * factor2 * itemKnockbackMultiplier, (ForceMode)1);
			}
		}
	}

	private float GetFactor(float dist)
	{
		if (ignoreFactor)
		{
			return 1f;
		}
		return Mathf.Pow(1f - dist / range, factorPow);
	}
}
