using UnityEngine;

public class DisableIfWindActive : MonoBehaviour
{
	public GameObject gameObjectToDisable;

	public bool disablePermanently;

	private void FixedUpdate()
	{
		if (Object.op_Implicit((Object)(object)RootsWind.instance) && Object.op_Implicit((Object)(object)gameObjectToDisable))
		{
			if (RootsWind.instance.windZone.windActive)
			{
				gameObjectToDisable.SetActive(false);
			}
			else if (!disablePermanently)
			{
				gameObjectToDisable.SetActive(true);
			}
		}
	}
}
