using UnityEngine;

public class RemoveMusic : MonoBehaviour
{
	public GameObject[] musics;

	private void Start()
	{
		musics = GameObject.FindGameObjectsWithTag("Music");
	}

	private void Update()
	{
		for (int i = 0; i < musics.Length; i++)
		{
			if ((Object)(object)musics[i] != (Object)null)
			{
				AudioSource component = musics[i].GetComponent<AudioSource>();
				component.volume /= 1.01f;
			}
		}
	}
}
