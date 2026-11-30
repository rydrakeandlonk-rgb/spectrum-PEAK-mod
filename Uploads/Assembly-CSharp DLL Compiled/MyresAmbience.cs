using UnityEngine;

public class MyresAmbience : MonoBehaviour
{
	public Animator anim;

	public AudioSource fearMusic;

	private void Update()
	{
		if (Object.op_Implicit((Object)(object)anim))
		{
			if (anim.GetFloat("Myers Distance") > 60f)
			{
				fearMusic.volume = Mathf.Lerp(fearMusic.volume, 0f, 1f * Time.deltaTime);
			}
			if (anim.GetFloat("Myers Distance") < 50f)
			{
				fearMusic.volume = Mathf.Lerp(fearMusic.volume, 0.25f, 1f * Time.deltaTime);
			}
			if (anim.GetFloat("Myers Distance") < 25f)
			{
				fearMusic.volume = Mathf.Lerp(fearMusic.volume, 0.75f, 1f * Time.deltaTime);
			}
			if (anim.GetFloat("Myers Distance") == 0f)
			{
				fearMusic.volume = Mathf.Lerp(fearMusic.volume, 0f, 1f * Time.deltaTime);
			}
		}
	}
}
