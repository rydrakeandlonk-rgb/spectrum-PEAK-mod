using Zorro.Core;

public class Action_IncrementSteamStat : ItemAction
{
	public STEAMSTATTYPE statType;

	public int incrementAmount;

	public override void RunAction()
	{
		Singleton<AchievementManager>.Instance.IncrementSteamStat(statType, incrementAmount);
	}
}
