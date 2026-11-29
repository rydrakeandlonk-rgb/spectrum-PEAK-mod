using UnityEngine;

namespace Peak;

public class Action_LightRocketPack : ItemAction
{
	public Rocketpack rocketpack;

	public override void RunAction()
	{
		if (Object.op_Implicit((Object)(object)rocketpack))
		{
			rocketpack.Light();
		}
	}
}
