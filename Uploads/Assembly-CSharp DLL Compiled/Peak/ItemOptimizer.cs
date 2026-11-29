using UnityEngine;

namespace Peak;

public class ItemOptimizer : MonoBehaviour
{
	public Item item;

	private void OnEnable()
	{
		if ((Object)(object)item == (Object)null)
		{
			((Behaviour)this).enabled = false;
		}
		else
		{
			ItemOptimizationManager.RegisterItem(item);
		}
	}

	private void OnDisable()
	{
		ItemOptimizationManager.DeregisterItem(item);
	}
}
