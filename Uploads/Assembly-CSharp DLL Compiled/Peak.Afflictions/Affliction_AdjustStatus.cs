using System;
using Photon.Pun;
using Zorro.Core.Serizalization;

namespace Peak.Afflictions;

[Serializable]
public class Affliction_AdjustStatus : Affliction
{
	public CharacterAfflictions.STATUSTYPE statusType;

	public float statusAmount;

	public override bool worksOnBot => true;

	public Affliction_AdjustStatus()
	{
	}

	public Affliction_AdjustStatus(CharacterAfflictions.STATUSTYPE statusType, float statusAmount, float totalTime)
		: base(totalTime)
	{
		this.statusType = statusType;
		this.statusAmount = statusAmount;
	}

	public override AfflictionType GetAfflictionType()
	{
		return AfflictionType.AdjustStatus;
	}

	public override void Stack(Affliction incomingAffliction)
	{
		OnApplied();
	}

	public override void OnApplied()
	{
		if (((MonoBehaviourPun)character).photonView.IsMine)
		{
			character.refs.afflictions.AdjustStatus(statusType, statusAmount);
		}
	}

	public override void Serialize(BinarySerializer serializer)
	{
		serializer.WriteInt((int)statusType);
		serializer.WriteFloat(statusAmount);
		serializer.WriteFloat(totalTime);
	}

	public override void Deserialize(BinaryDeserializer serializer)
	{
		statusType = (CharacterAfflictions.STATUSTYPE)serializer.ReadInt();
		statusAmount = serializer.ReadFloat();
		totalTime = serializer.ReadFloat();
	}
}
