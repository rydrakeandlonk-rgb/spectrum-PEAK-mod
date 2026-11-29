using UnityEngine;

public class EnabledRandom : MonoBehaviour
{
	public int odds = 1;

	private void Start()
	{
		odds = Random.Range(0, 4);
		if (odds < 2)
		{
			((Component)this).gameObject.SetActive(false);
		}
	}
}
