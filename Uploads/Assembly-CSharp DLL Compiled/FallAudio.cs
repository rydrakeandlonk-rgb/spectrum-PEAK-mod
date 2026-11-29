using UnityEngine;

public class FallAudio : MonoBehaviour
{
	public AudioSource au;

	private float yVel;

	private float prevY;

	private void Update()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		yVel = ((Component)this).transform.position.y - prevY;
		prevY = ((Component)this).transform.position.y;
		au.volume = Mathf.Lerp(au.volume, Mathf.Abs(yVel) / 10f, Time.deltaTime * 10f);
		if (au.volume > 0.5f)
		{
			au.volume = 0.5f;
		}
	}
}
