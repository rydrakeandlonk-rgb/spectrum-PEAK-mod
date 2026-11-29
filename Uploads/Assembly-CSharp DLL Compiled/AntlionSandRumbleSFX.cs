using UnityEngine;

public class AntlionSandRumbleSFX : MonoBehaviour
{
	public GameObject refObj;

	public float vol = 0.3f;

	private AudioSource source;

	private void Start()
	{
		source = ((Component)this).GetComponent<AudioSource>();
	}

	private void Update()
	{
		if (Object.op_Implicit((Object)(object)refObj))
		{
			if (refObj.active)
			{
				source.volume = Mathf.Lerp(source.volume, vol, 5f * Time.deltaTime);
			}
			else
			{
				source.volume = Mathf.Lerp(source.volume, 0f, 5f * Time.deltaTime);
			}
		}
	}
}
