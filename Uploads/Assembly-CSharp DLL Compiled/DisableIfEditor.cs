using UnityEngine;

public class DisableIfEditor : MonoBehaviour
{
	private void Start()
	{
		if (Application.isEditor)
		{
			((Component)this).gameObject.SetActive(false);
		}
	}
}
