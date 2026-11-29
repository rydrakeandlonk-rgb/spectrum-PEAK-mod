using UnityEngine;

public class Action_Consume : ItemAction
{
	public override void RunAction()
	{
		if (Object.op_Implicit((Object)(object)character))
		{
			((MonoBehaviour)item).StartCoroutine(item.ConsumeDelayed());
		}
	}
}
