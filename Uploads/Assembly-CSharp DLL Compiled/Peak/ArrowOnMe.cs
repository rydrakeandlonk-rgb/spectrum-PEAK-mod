using Zorro.Core;

namespace Peak;

public class ArrowOnMe : ThornOnMe
{
	public override bool ICanAlwaysRemove => true;

	public override void OnPulledOut(bool removedByPlayer)
	{
		base.OnPulledOut(removedByPlayer);
		if (character.IsLocal & removedByPlayer)
		{
			Singleton<AchievementManager>.Instance.AddToRunBasedInt(RUNBASEDVALUETYPE.ArrowsRemoved, 1);
		}
	}
}
