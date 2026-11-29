using System;
using Zorro.Core.Serizalization;

namespace Peak.Afflictions;

[Serializable]
public class Affliction_Numb : Affliction
{
	public override AfflictionType GetAfflictionType()
	{
		return AfflictionType.Numb;
	}

	public override void Stack(Affliction incomingAffliction)
	{
		totalTime = incomingAffliction.totalTime;
		timeElapsed = 0f;
	}

	public override void OnApplied()
	{
		if (character.IsLocal)
		{
			GUIManager.instance.StartNumb();
		}
	}

	public override void OnRemoved()
	{
		if (character.IsLocal)
		{
			GUIManager.instance.StopNumb();
		}
	}

	public override void Serialize(BinarySerializer serializer)
	{
		serializer.WriteFloat(totalTime);
	}

	public override void Deserialize(BinaryDeserializer serializer)
	{
		totalTime = serializer.ReadFloat();
	}
}
