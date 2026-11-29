using UnityEngine;

public class EnableMusic : MonoBehaviour
{
	public bool enable;

	public GameObject music;

	private void Update()
	{
		if (enable)
		{
			music.SetActive(true);
		}
	}
}
