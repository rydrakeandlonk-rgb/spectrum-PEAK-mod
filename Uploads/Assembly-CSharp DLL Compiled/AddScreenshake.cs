using System.Collections;
using UnityEngine;

public class AddScreenshake : MonoBehaviour
{
	public float amount = 5f;

	public float duration = 0.3f;

	public float scale = 12f;

	public bool auto;

	public bool positional;

	public float range = 15f;

	private IEnumerator Start()
	{
		while ((Object)(object)GamefeelHandler.instance == (Object)null)
		{
			yield return null;
		}
		while (GamefeelHandler.instance.setting == null)
		{
			yield return null;
		}
		if (auto)
		{
			Shake();
		}
	}

	public void Shake()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (positional)
		{
			GamefeelHandler.instance.AddPerlinShakeProximity(((Component)this).transform.position, amount, duration, scale, range);
		}
		else
		{
			GamefeelHandler.instance.AddPerlinShake(amount, duration, scale);
		}
	}
}
