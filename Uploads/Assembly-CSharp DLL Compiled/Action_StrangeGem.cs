using Peak;
using UnityEngine;

public class Action_StrangeGem : ItemAction
{
	public override void RunAction()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		AmuletBase amuletBase = default;
		if (((Component)this).TryGetComponent<AmuletBase>(ref amuletBase))
		{
			GlobalEvents.TriggerGemActivated(amuletBase.ToggleGem(), amuletBase.UIColor);
		}
	}
}
