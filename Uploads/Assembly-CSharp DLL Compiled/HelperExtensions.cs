using UnityEngine;

public static class HelperExtensions
{
	public static LayerMask ToLayerMask(this HelperFunctions.LayerType me)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return HelperFunctions.GetMask(me);
	}
}
