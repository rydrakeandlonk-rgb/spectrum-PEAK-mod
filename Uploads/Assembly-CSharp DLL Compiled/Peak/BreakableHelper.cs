using UnityEngine;

namespace Peak;

public class BreakableHelper : MonoBehaviour
{
	public Breakable breakable;

	private void FixedUpdate()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (!breakable.rig.isKinematic)
		{
			breakable.lastVelocity = breakable.rig.linearVelocity;
		}
	}
}
