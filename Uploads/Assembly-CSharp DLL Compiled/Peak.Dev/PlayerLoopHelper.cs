using System.Collections.Generic;
using UnityEngine.LowLevel;

namespace Peak.Dev;

public static class PlayerLoopHelper
{
	public static PlayerLoopSystem InsertSystemAfter<T>(this in PlayerLoopSystem self, in PlayerLoopSystem insertedSystem) where T : struct
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		PlayerLoopSystem result = new PlayerLoopSystem
		{
			loopConditionFunction = self.loopConditionFunction,
			type = self.type,
			updateDelegate = self.updateDelegate,
			updateFunction = self.updateFunction
		};
		List<PlayerLoopSystem> list = new List<PlayerLoopSystem>();
		if (self.subSystemList != null)
		{
			for (int i = 0; i < self.subSystemList.Length; i++)
			{
				list.Add(self.subSystemList[i]);
				if (self.subSystemList[i].type == typeof(T))
				{
					list.Add(insertedSystem);
				}
			}
		}
		result.subSystemList = list.ToArray();
		return result;
	}
}
