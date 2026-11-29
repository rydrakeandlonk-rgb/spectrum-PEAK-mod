using UnityEngine;

public class Action_Die : ItemAction
{
	public override void RunAction()
	{
		if (Object.op_Implicit((Object)(object)character))
		{
			((MonoBehaviour)character).Invoke("DieInstantly", 0.02f);
		}
	}
}
