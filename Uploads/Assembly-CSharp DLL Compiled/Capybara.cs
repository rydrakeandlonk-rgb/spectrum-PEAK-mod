using System;
using UnityEngine;
using Zorro.Core;

public class Capybara : MonoBehaviour
{
	public float serenadeDistance;

	private void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireSphere(((Component)this).transform.position, serenadeDistance);
	}

	private void OnEnable()
	{
		GlobalEvents.OnBugleTooted = (Action<Item>)Delegate.Combine(GlobalEvents.OnBugleTooted, new Action<Item>(TestBugleTooted));
	}

	private void OnDisable()
	{
		GlobalEvents.OnBugleTooted = (Action<Item>)Delegate.Remove(GlobalEvents.OnBugleTooted, new Action<Item>(TestBugleTooted));
	}

	private void TestBugleTooted(Item bugle)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (Vector3.Distance(((Component)this).transform.position, bugle.transform.position) < serenadeDistance && Object.op_Implicit((Object)(object)bugle.holderCharacter) && bugle.holderCharacter.IsLocal)
		{
			Singleton<AchievementManager>.Instance.ThrowAchievement(ACHIEVEMENTTYPE.AnimalSerenadingBadge);
		}
	}
}
