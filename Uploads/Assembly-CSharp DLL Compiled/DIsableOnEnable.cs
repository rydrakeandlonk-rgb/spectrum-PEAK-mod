using UnityEngine;

public class DIsableOnEnable : MonoBehaviour
{
	public GameObject objectToDisable;

	private void OnEnable()
	{
		objectToDisable.SetActive(false);
	}

	private void OnDisable()
	{
		objectToDisable.SetActive(true);
	}
}
