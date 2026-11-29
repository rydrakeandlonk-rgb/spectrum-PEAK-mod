using UnityEngine;
using Zorro.Core.Serizalization;

namespace Peak.Afflictions;

public class Affliction_DoubleJumpAmulet : Affliction
{
	public ushort stacks;

	public override AfflictionType GetAfflictionType()
	{
		return AfflictionType.DoubleJumpAmulet;
	}

	public Affliction_DoubleJumpAmulet()
	{
		stacks = 1;
		totalTime = float.PositiveInfinity;
	}

	public override void Stack(Affliction incomingAffliction)
	{
		if (stacks != ushort.MaxValue)
		{
			stacks++;
			character.refs.afflictions.UpdateExtraJumps();
		}
	}

	public override void RemoveStack()
	{
		stacks = (ushort)Mathf.Max(stacks - 1, 0);
		if (stacks == 0)
		{
			character.refs.afflictions.RemoveAffliction(this);
		}
	}

	public override void Serialize(BinarySerializer serializer)
	{
		serializer.WriteUshort(stacks);
	}

	public override void Deserialize(BinaryDeserializer serializer)
	{
		stacks = serializer.ReadUShort();
	}

	public override void OnApplied()
	{
		character.refs.afflictions.UpdateExtraJumps();
	}

	public override void OnRemoved()
	{
		character.refs.afflictions.UpdateExtraJumps();
	}
}
