using UnityEngine;

public class WindHeightEffect : MonoBehaviour
{
	public float from;

	public float to;

	public float fromHeight;

	public float toHeight;

	private WindChillZone zone;

	private void Start()
	{
		zone = ((Component)this).GetComponent<WindChillZone>();
	}

	private void Update()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)Character.observedCharacter == (Object)null))
		{
			zone.lightVolumeSampleThreshold_lower = Mathf.Lerp(from, to, Mathf.InverseLerp(fromHeight, toHeight, Character.observedCharacter.Center.y));
		}
	}
}
