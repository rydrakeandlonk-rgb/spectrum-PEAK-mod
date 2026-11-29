using UnityEngine;

namespace Peak;

public class HealingAmulet : AmuletBase, IItemPocketBehavior
{
	private class HealingAmuletBehaviorInstance : ItemPocketBehaviorInstanceBase
	{
		private float tick;

		public float radius;

		private CharacterAfflictions.STATUSTYPE[] statusesToHeal = new CharacterAfflictions.STATUSTYPE[6]
		{
			CharacterAfflictions.STATUSTYPE.Injury,
			CharacterAfflictions.STATUSTYPE.Poison,
			CharacterAfflictions.STATUSTYPE.Spores,
			CharacterAfflictions.STATUSTYPE.Cold,
			CharacterAfflictions.STATUSTYPE.Drowsy,
			CharacterAfflictions.STATUSTYPE.Hot
		};

		public override void OnAddedToCharacter(Character newOwner)
		{
			tick = 0f;
		}

		public override void OnUpdate()
		{
			if (behaviorEnabled && Object.op_Implicit((Object)(object)character))
			{
				tick -= Time.deltaTime;
				if (tick <= 0f)
				{
					TryHealStatus();
					tick = 0.5f;
				}
			}
		}

		private void TryHealStatus()
		{
			CharacterAfflictions.STATUSTYPE[] array = statusesToHeal;
			foreach (CharacterAfflictions.STATUSTYPE statusType in array)
			{
				if (character.refs.afflictions.GetCurrentStatus(statusType) >= 0.025f)
				{
					character.refs.afflictions.AdjustStatus(statusType, -0.025f);
					character.refs.afflictions.AddPetrify(1);
					break;
				}
			}
		}
	}

	public ItemPocketBehaviorInstanceBase CreateInstance()
	{
		return new HealingAmuletBehaviorInstance();
	}
}
