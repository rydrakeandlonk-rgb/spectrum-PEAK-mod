using System;
using UnityEngine;
using Zorro.Core;

public class CactusBall : StickyItemComponent
{
	private int framesSinceSpawned;

	private void Start()
	{
		CollisionModifier component = ((Component)physicalCollider).GetComponent<CollisionModifier>();
		component.onCollide = (Action<Character, CollisionModifier, Collision, Bodypart>)Delegate.Combine(component.onCollide, new Action<Character, CollisionModifier, Collision, Bodypart>(OnCollide));
	}

	private void OnCollide(Character character, CollisionModifier modifier, Collision collision, Bodypart bodypart)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		if (character.IsLocal && RunSettings.GetValue(RunSettings.SETTINGTYPE.Hazard_Thorns) != 0 && !stuck && !character.data.isInvincible && !character.data.isSkeleton && item.itemState == ItemState.Ground && (!((Object)(object)item.lastThrownCharacter == (Object)(object)character) || !(Time.time - item.lastThrownTime < 0.5f)))
		{
			StickToCharacterLocal(character, bodypart, ((Component)this).transform.position - bodypart.transform.position);
		}
	}

	internal override void StickToCharacterLocal(Character character, Bodypart bodypart, Vector3 worldOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		base.StickToCharacterLocal(character, bodypart, worldOffset);
		TestNeedlepointAchievement(character);
	}

	public void TestNeedlepointAchievement(Character character)
	{
		if (!character.IsLocal)
		{
			return;
		}
		int num = 0;
		foreach (StickyItemComponent aLL_STUCK_ITEM in StickyItemComponent.ALL_STUCK_ITEMS)
		{
			if (aLL_STUCK_ITEM.stuckToCharacter.IsLocal && aLL_STUCK_ITEM is CactusBall)
			{
				num++;
			}
		}
		if (num >= 5)
		{
			Singleton<AchievementManager>.Instance.ThrowAchievement(ACHIEVEMENTTYPE.NeedlepointBadge);
		}
	}
}
