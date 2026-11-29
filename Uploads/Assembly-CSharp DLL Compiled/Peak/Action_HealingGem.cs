using Peak.Afflictions;
using UnityEngine;

namespace Peak;

public class Action_HealingGem : ItemAction, IExtraFeedBehavior
{
	[SerializeReference]
	public Affliction_HealAll healingAffliction;

	[SerializeReference]
	public Affliction invincibilityAffliction;

	public float healingToPetrifyRatio;

	public float minPetrify;

	public float maxPetrify;

	public override void RunAction()
	{
		if ((Object)(object)item.trueHolderCharacter == (Object)(object)character)
		{
			FeederAction(character, character);
		}
		character.refs.afflictions.AddAffliction(healingAffliction);
		character.refs.afflictions.AddAffliction(invincibilityAffliction);
	}

	public void FeedeeAction(Character fedCharacter, Character feeder)
	{
	}

	public void FeederAction(Character feeder, Character fedCharacter)
	{
		float num = Affliction_HealAll.GetTotalPotentialHeal(fedCharacter, healingAffliction.maxHealing) * healingToPetrifyRatio;
		num = Mathf.Clamp(num, minPetrify, maxPetrify);
		feeder.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Petrify, num);
	}
}
