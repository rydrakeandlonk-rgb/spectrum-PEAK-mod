using UnityEngine;

public class CheckpointConstructable : Constructable
{
	public override GameObject FinishConstruction()
	{
		GameObject val = base.FinishConstruction();
		CheckpointFlag checkpointFlag = default;
		if (Object.op_Implicit((Object)(object)val) && val.TryGetComponent<CheckpointFlag>(ref checkpointFlag))
		{
			checkpointFlag.Initialize(item.holderCharacter);
		}
		return val;
	}
}
