using UnityEngine;

public class Action_LaunchPlayer : ItemAction
{
	public float force;

	public override void RunAction()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		character.AddForce(((Component)MainCamera.instance).transform.forward * force);
	}
}
