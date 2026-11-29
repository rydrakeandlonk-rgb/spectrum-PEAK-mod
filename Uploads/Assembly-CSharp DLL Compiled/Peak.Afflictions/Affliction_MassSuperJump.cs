using UnityEngine;
using Zorro.Core.Serizalization;

namespace Peak.Afflictions;

public class Affliction_MassSuperJump : Affliction
{
	public float radius;

	public float forceAmt;

	public float forceTime;

	public int lowGravAmount;

	public float lowGravTime;

	private float refreshTick;

	public override AfflictionType GetAfflictionType()
	{
		return AfflictionType.MassSuperJump;
	}

	public override void OnApplied()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		Action_SuperJumpAmulet action_SuperJumpAmulet = default;
		if (Object.op_Implicit((Object)(object)character.data.currentItem) && ((Component)character.data.currentItem).TryGetComponent<Action_SuperJumpAmulet>(ref action_SuperJumpAmulet))
		{
			Object.Destroy((Object)(object)Object.Instantiate<GameObject>(action_SuperJumpAmulet.vfxPrefab, ((Component)character.GetBodypartRig(BodypartType.Hip)).transform.position, Quaternion.identity), 2f);
		}
		if (character.IsLocal)
		{
			character.refs.movement.DoSuperJump(forceAmt, forceTime, lowGravAmount, lowGravTime);
		}
		else if (!Character.localCharacter.data.dead && Vector3.Distance(character.Center, Character.localCharacter.Center) <= radius)
		{
			Character.localCharacter.refs.movement.DoSuperJump(forceAmt, forceTime, lowGravAmount, lowGravTime);
		}
	}

	public override void Stack(Affliction incomingAffliction)
	{
	}

	public override void Serialize(BinarySerializer serializer)
	{
		serializer.WriteFloat(radius);
		serializer.WriteFloat(forceAmt);
		serializer.WriteFloat(forceTime);
		serializer.WriteInt(lowGravAmount);
		serializer.WriteFloat(lowGravTime);
	}

	public override void Deserialize(BinaryDeserializer serializer)
	{
		radius = serializer.ReadFloat();
		forceAmt = serializer.ReadFloat();
		forceTime = serializer.ReadFloat();
		lowGravAmount = serializer.ReadInt();
		lowGravTime = serializer.ReadFloat();
	}
}
