using UnityEngine;
using Zorro.Core;

public class Action_ThrowAchievement : ItemAction
{
	public ACHIEVEMENTTYPE achievementType;

	public override void RunAction()
	{
		if (Object.op_Implicit((Object)(object)item.holderCharacter) && item.holderCharacter.IsLocal)
		{
			Singleton<AchievementManager>.Instance.ThrowAchievement(achievementType);
		}
	}
}
