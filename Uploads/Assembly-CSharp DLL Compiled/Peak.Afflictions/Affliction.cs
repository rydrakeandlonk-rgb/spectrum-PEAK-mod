using System;
using Unity.Collections;
using UnityEngine;
using Zorro.Core.Serizalization;

namespace Peak.Afflictions;

[Serializable]
public abstract class Affliction
{
	public enum AfflictionType
	{
		PoisonOverTime,
		InfiniteStamina,
		FasterBoi,
		Exhausted,
		Glowing,
		ColdOverTime,
		Chaos,
		AdjustStatus,
		ClearAllStatus,
		PreventPoisonHealing,
		AddBonusStamina,
		DrowsyOverTime,
		AdjustStatusOverTime,
		Sunscreen,
		BingBongShield,
		ZombieBite,
		Invincibility,
		LowGravity,
		Blind,
		Numb,
		ClimbingChalk,
		NoHunger,
		HealAll,
		DoubleJumpAmulet,
		RadiateInfiniteStam,
		MassSuperJump
	}

	public float timeElapsed;

	public float totalTime;

	protected float bonusTime;

	[HideInInspector]
	public Character character;

	public virtual bool worksOnBot => false;

	public Affliction()
	{
	}

	public Affliction(float totalTime)
	{
		this.totalTime = totalTime;
	}

	public static Affliction CreateBlankAffliction(AfflictionType afflictionType)
	{
		return afflictionType switch
		{
			AfflictionType.PoisonOverTime => (Affliction)new Affliction_PoisonOverTime(), 
			AfflictionType.InfiniteStamina => new Affliction_InfiniteStamina(), 
			AfflictionType.FasterBoi => new Affliction_FasterBoi(), 
			AfflictionType.Exhausted => new Affliction_Exhaustion(), 
			AfflictionType.Glowing => new Affliction_Glowing(), 
			AfflictionType.AdjustStatusOverTime => new Affliction_AdjustStatusOverTime(), 
			AfflictionType.Chaos => new Affliction_Chaos(), 
			AfflictionType.AdjustStatus => new Affliction_AdjustStatus(), 
			AfflictionType.ClearAllStatus => new Affliction_ClearAllStatus(), 
			AfflictionType.PreventPoisonHealing => new Affliction_PreventPoisonHealing(), 
			AfflictionType.AddBonusStamina => new Affliction_AddBonusStamina(), 
			AfflictionType.ColdOverTime => new Affliction_AdjustColdOverTime(), 
			AfflictionType.DrowsyOverTime => new Affliction_AdjustDrowsyOverTime(), 
			AfflictionType.Sunscreen => new Affliction_Sunscreen(), 
			AfflictionType.BingBongShield => new Affliction_BingBongShield(), 
			AfflictionType.ZombieBite => new Affliction_ZombieBite(), 
			AfflictionType.Invincibility => new Affliction_Invincibility(), 
			AfflictionType.LowGravity => new Affliction_LowGravity(), 
			AfflictionType.Blind => new Affliction_Blind(), 
			AfflictionType.Numb => new Affliction_Numb(), 
			AfflictionType.ClimbingChalk => new Affliction_ClimbingChalk(), 
			AfflictionType.NoHunger => new Affliction_NoHunger(), 
			AfflictionType.DoubleJumpAmulet => new Affliction_DoubleJumpAmulet(), 
			AfflictionType.HealAll => new Affliction_HealAll(), 
			AfflictionType.RadiateInfiniteStam => new Affliction_RadiateInfiniteStam(), 
			AfflictionType.MassSuperJump => new Affliction_MassSuperJump(), 
			_ => null, 
		};
	}

	public abstract AfflictionType GetAfflictionType();

	public virtual void OnApplied()
	{
	}

	public virtual void OnRemoved()
	{
	}

	public virtual void RemoveStack()
	{
	}

	public virtual void OnStacked()
	{
	}

	public abstract void Stack(Affliction incomingAffliction);

	public virtual bool Tick()
	{
		if (bonusTime > 0f)
		{
			bonusTime -= Time.deltaTime;
		}
		else
		{
			timeElapsed += Time.deltaTime;
		}
		if (timeElapsed >= totalTime)
		{
			return true;
		}
		UpdateEffect();
		return false;
	}

	protected virtual void UpdateEffect()
	{
	}

	internal virtual void UpdateEffectNetworked()
	{
	}

	public abstract void Serialize(BinarySerializer serializer);

	public abstract void Deserialize(BinaryDeserializer serializer);

	public Affliction Copy()
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected Obj, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		BinarySerializer val = new BinarySerializer(100, (Allocator)2);
		Affliction affliction = CreateBlankAffliction(GetAfflictionType());
		Serialize(val);
		BinaryDeserializer val2 = new BinaryDeserializer(val);
		affliction.Deserialize(val2);
		val.Dispose();
		val2.Dispose();
		return affliction;
	}
}
