using System;
using Peak.Afflictions;
using UnityEngine;

namespace Peak;

public class DoubleJumpAmulet : AmuletBase, IItemPocketBehavior
{
	private class DoubleJumpAmuletBehaviorInstance : ItemPocketBehaviorInstanceBase
	{
		public int petrifyPerDoubleJump;

		private bool afflictionAdded;

		public override void OnCreated()
		{
			GlobalEvents.OnCharacterJumped = (Action<Character, bool>)Delegate.Combine(GlobalEvents.OnCharacterJumped, new Action<Character, bool>(TestDoubleJump));
		}

		public override void OnDestroyed()
		{
			GlobalEvents.OnCharacterJumped = (Action<Character, bool>)Delegate.Remove(GlobalEvents.OnCharacterJumped, new Action<Character, bool>(TestDoubleJump));
		}

		private void TestDoubleJump(Character jumper, bool doubleJump)
		{
			if (behaviorEnabled && doubleJump && jumper.IsLocal && (Object)(object)character == (Object)(object)jumper)
			{
				jumper.refs.afflictions.AddPetrify(petrifyPerDoubleJump);
			}
		}

		public override void OnAddedToCharacter(Character newOwner)
		{
			if (Object.op_Implicit((Object)(object)newOwner))
			{
				AddAffliction(newOwner);
			}
		}

		public override void OnRemovedFromCharacter(Character oldOwner)
		{
			if (Object.op_Implicit((Object)(object)oldOwner))
			{
				RemoveAffliction(oldOwner);
				afflictionAdded = false;
			}
		}

		public override void OnUpdate()
		{
			if (Object.op_Implicit((Object)(object)character))
			{
				if (afflictionAdded && !behaviorEnabled)
				{
					RemoveAffliction(character);
				}
				else if (!afflictionAdded && behaviorEnabled)
				{
					AddAffliction(character);
				}
			}
		}

		private void AddAffliction(Character c)
		{
			c.refs.afflictions.AddAffliction(new Affliction_DoubleJumpAmulet());
			afflictionAdded = true;
		}

		private void RemoveAffliction(Character c)
		{
			if (c.refs.afflictions.HasAfflictionType(Affliction.AfflictionType.DoubleJumpAmulet, out var affliction))
			{
				affliction.RemoveStack();
			}
			afflictionAdded = false;
		}
	}

	public int petrifyPerJump = 2;

	private ItemPocketBehaviorInstanceBase behaviorInstance;

	public override void OnInstanceDataSet()
	{
	}

	public ItemPocketBehaviorInstanceBase CreateInstance()
	{
		return new DoubleJumpAmuletBehaviorInstance
		{
			petrifyPerDoubleJump = petrifyPerJump
		};
	}
}
