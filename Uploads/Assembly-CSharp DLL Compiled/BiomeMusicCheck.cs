using UnityEngine;

public class BiomeMusicCheck : MonoBehaviour
{
	public GameObject tornado;

	public GameObject regularMusic;

	public GameObject mesaMusic;

	private void Update()
	{
		if (Object.op_Implicit((Object)(object)tornado))
		{
			if (tornado.active)
			{
				regularMusic.SetActive(false);
				mesaMusic.SetActive(true);
			}
			else
			{
				regularMusic.SetActive(true);
				mesaMusic.SetActive(false);
			}
		}
		else
		{
			regularMusic.SetActive(true);
			mesaMusic.SetActive(false);
		}
	}
}
