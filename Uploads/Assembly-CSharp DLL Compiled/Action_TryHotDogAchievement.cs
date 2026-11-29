using System.Collections.Generic;
using UnityEngine;
using Zorro.Core;

public class Action_TryHotDogAchievement : ItemAction
{
	public static List<float> hotDogEatTimes = new List<float>();

	public override void RunAction()
	{
		hotDogEatTimes.Add(Time.time);
		while (hotDogEatTimes[0] + 5f < Time.time)
		{
			hotDogEatTimes.RemoveAt(0);
		}
		if (hotDogEatTimes.Count >= 3)
		{
			Singleton<AchievementManager>.Instance.ThrowAchievement(ACHIEVEMENTTYPE.CompetitiveEatingBadge);
		}
	}
}
