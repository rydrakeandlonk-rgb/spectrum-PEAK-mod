using Photon.Pun;
using UnityEngine;
using Zorro.Core;

public class Action_ModifyStatus : ItemAction
{
	public CharacterAfflictions.STATUSTYPE statusType;

	public float changeAmount;

	public bool ifSkeleton;

	public override void RunAction()
	{
		if (ifSkeleton && !character.data.isSkeleton)
		{
			return;
		}
		bool passedOut = character.data.passedOut;
		if (changeAmount < 0f)
		{
			if (statusType == CharacterAfflictions.STATUSTYPE.Poison)
			{
				character.refs.afflictions.ClearPoisonAfflictions();
				int num = Mathf.RoundToInt(Mathf.Min(character.refs.afflictions.GetCurrentStatus(CharacterAfflictions.STATUSTYPE.Poison), Mathf.Abs(changeAmount)) * 100f);
				if (item.TryGetFeeder(out var feeder))
				{
					GameUtils.instance.IncrementFriendPoisonHealing(num, ((MonoBehaviourPun)feeder).photonView.Owner);
				}
				else
				{
					Singleton<AchievementManager>.Instance.IncrementSteamStat(STEAMSTATTYPE.PoisonHealed, num);
				}
			}
			if (statusType == CharacterAfflictions.STATUSTYPE.Injury && item.TryGetFeeder(out var feeder2))
			{
				int amt = Mathf.RoundToInt(Mathf.Min(character.refs.afflictions.GetCurrentStatus(CharacterAfflictions.STATUSTYPE.Injury), Mathf.Abs(changeAmount)) * 100f);
				GameUtils.instance.IncrementFriendHealing(amt, ((MonoBehaviourPun)feeder2).photonView.Owner);
			}
			character.refs.afflictions.SubtractStatus(statusType, Mathf.Abs(changeAmount));
		}
		else
		{
			character.refs.afflictions.AddStatus(statusType, Mathf.Abs(changeAmount));
		}
		float statusSum = character.refs.afflictions.statusSum;
		if (passedOut && statusSum <= 1f && item.TryGetFeeder(out var feeder3))
		{
			GameUtils.instance.ThrowEmergencyPreparednessAchievement(((MonoBehaviourPun)feeder3).photonView.Owner);
		}
	}
}
