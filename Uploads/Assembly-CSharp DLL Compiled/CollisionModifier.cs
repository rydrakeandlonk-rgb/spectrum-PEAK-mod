using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollisionModifier : MonoBehaviour
{
	private List<Character> characterList = new List<Character>();

	private ICollisionModifierEvent[] collisionEvents;

	public bool applyEffects = true;

	public bool applyPetrify;

	public CharacterAfflictions.STATUSTYPE statusType;

	public float damage = 0.15f;

	public float cooldown = 1f;

	public float knockback = 20f;

	public bool knockbackOnlyWhenStanding;

	public float ragdolledKnockback = 100f;

	public float knockbackTowardsFwdVector;

	public List<CollisionMod> additionalMods = new List<CollisionMod>();

	public Action<Character, CollisionModifier, Collision, Bodypart> onCollide;

	public bool useBounceCoroutine;

	public bool standable = true;

	public Animator bounceAnimator;

	public float superBouncePow = 2f;

	public float sinceGroundedOffset = -0.5f;

	public float bounceDotMinimum = -1f;

	public float staminaBackOnBounce = 0.1f;

	public SFX_Instance bounceSFX;

	public bool preventFallDamageIfKnockback = true;

	private float maxBounce = 7.5f;

	private Coroutine bounceAnimatorRoutine;

	internal bool hasStandableRange;

	internal float standableRange;

	private void Awake()
	{
		collisionEvents = ((Component)this).GetComponents<ICollisionModifierEvent>();
		if ((Object)(object)bounceAnimator != (Object)null)
		{
			((Behaviour)bounceAnimator).enabled = false;
		}
	}

	public void Collide(Character character, ContactPoint contactPoint, Collision collision, Bodypart bodypart)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		onCollide?.Invoke(character, this, collision, bodypart);
		if (!applyEffects || characterList.Contains(character))
		{
			return;
		}
		Vector3 val;
		foreach (CollisionMod additionalMod in additionalMods)
		{
			character.refs.afflictions.AddStatus(additionalMod.statusType, additionalMod.amount);
			Character character2 = character;
			val = character.Center - contactPoint.point;
			character2.AddForce(val.normalized * additionalMod.knockback);
		}
		if (applyPetrify)
		{
			if (RunSettings.GetValue(RunSettings.SETTINGTYPE.Hazard_PetrifyingStones) != 0)
			{
				character.refs.afflictions.AddPetrify(Mathf.RoundToInt(damage));
			}
		}
		else if (damage != 0f)
		{
			character.refs.afflictions.AddStatus(statusType, damage);
		}
		if (knockback > 0f && Vector3.Dot(contactPoint.normal, ((Component)this).transform.forward) > bounceDotMinimum && character.data.lastBouncedTime + 0.2f < Time.time && (!knockbackOnlyWhenStanding || (!character.data.isClimbingAnything && character.data.fullyConscious)))
		{
			float num = 1f;
			num *= Mathf.Clamp(Mathf.Pow(Mathf.Clamp(character.data.sinceGrounded + sinceGroundedOffset, 1f, 5f), superBouncePow), 1f, maxBounce);
			Parasol parasol = default;
			if (Object.op_Implicit((Object)(object)character.data.currentItem) && ((Component)character.data.currentItem).TryGetComponent<Parasol>(ref parasol) && parasol.isOpen)
			{
				num = 1f;
			}
			if (character.data.fallSeconds > 0f || character.refs.afflictions.shouldPassOut)
			{
				num = 1f;
			}
			character.AddStamina(staminaBackOnBounce);
			if (preventFallDamageIfKnockback)
			{
				character.data.sinceJump = 0f;
				character.data.lastBouncedTime = Time.time;
			}
			float num2 = Mathf.InverseLerp(1f, maxBounce, num);
			if (useBounceCoroutine)
			{
				val = character.Center - contactPoint.point;
				((MonoBehaviour)this).StartCoroutine(BounceRoutine(Vector3.Lerp(val.normalized, ((Component)this).transform.forward, Mathf.Lerp(knockbackTowardsFwdVector, 1f, num2)) * num));
			}
			else
			{
				float num3 = knockback;
				if (character.data.fallSeconds > 0f || character.refs.afflictions.shouldPassOut)
				{
					num3 = ragdolledKnockback;
				}
				Character character3 = character;
				val = character.Center - contactPoint.point;
				character3.AddForce(Vector3.Lerp(val.normalized, ((Component)this).transform.forward, Mathf.Lerp(knockbackTowardsFwdVector, 1f, num2)) * num * num3);
			}
			if (Object.op_Implicit((Object)(object)bounceAnimator))
			{
				if (bounceAnimatorRoutine != null)
				{
					((MonoBehaviour)this).StopCoroutine(bounceAnimatorRoutine);
				}
				((Behaviour)bounceAnimator).enabled = true;
				bounceAnimator.SetTrigger("Bounce");
				bounceAnimatorRoutine = ((MonoBehaviour)this).StartCoroutine(DisableBounceAnimator());
			}
			SFX_Player.instance.PlaySFX(bounceSFX, contactPoint.point);
			TriggerCharacterBouncedEvents(character);
		}
		((MonoBehaviour)this).StartCoroutine(IHoldPlayer());
		IEnumerator BounceRoutine(Vector3 kb)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			float t = 0f;
			while (t < 1f)
			{
				float num4 = knockback;
				if (character.data.fallSeconds > 0f || character.refs.afflictions.shouldPassOut)
				{
					num4 = ragdolledKnockback;
				}
				character.AddForce(kb * num4 * (1f - t) * Time.fixedDeltaTime);
				character.data.sinceGrounded = Mathf.Clamp(character.data.sinceGrounded, 0f, 0.5f);
				t += Time.fixedDeltaTime;
				yield return (object)new WaitForFixedUpdate();
			}
		}
		IEnumerator IHoldPlayer()
		{
			characterList.Add(character);
			yield return (object)new WaitForSeconds(cooldown);
			characterList.Remove(character);
		}
	}

	private IEnumerator DisableBounceAnimator()
	{
		yield return (object)new WaitForSeconds(1f);
		((Behaviour)bounceAnimator).enabled = false;
	}

	private void TriggerCharacterBouncedEvents(Character bouncedCharacter)
	{
		ICollisionModifierEvent[] array = collisionEvents;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].OnBouncedCharacter(bouncedCharacter);
		}
	}

	internal bool CanStand(Character character)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (hasStandableRange && Vector3.Distance(((Component)this).transform.position, character.Center) < standableRange)
		{
			return false;
		}
		return true;
	}
}
