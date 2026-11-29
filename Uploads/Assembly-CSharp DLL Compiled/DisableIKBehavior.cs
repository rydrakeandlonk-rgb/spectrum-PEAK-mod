using UnityEngine;

public class DisableIKBehavior : StateMachineBehaviour
{
	private Character character;

	public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if ((Object)(object)character == (Object)null)
		{
			character = ((Component)animator).GetComponentInParent<Character>();
		}
		character.data.overrideIKForSeconds = 0.1f;
	}
}
