using UnityEngine;

public class LavaRiverSFXPos : MonoBehaviour
{
	private void Update()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)MainCamera.instance))
		{
			((Component)this).transform.position = new Vector3(((Component)MainCamera.instance).transform.position.x, ((Component)this).transform.position.y, ((Component)MainCamera.instance).transform.position.z);
			if (((Component)this).transform.position.z < 1050f)
			{
				((Component)this).transform.position = new Vector3(((Component)this).transform.position.x, ((Component)this).transform.position.y, 1050f);
			}
		}
	}
}
