using UnityEngine;
using Zorro.Core;

public class AnimationJuice : MonoBehaviour
{
	public Transform overrideGameFeelTransform;

	public ParticleSystem[] particles;

	public void Screenshake(float amount)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = ((Component)this).transform.position;
		if (Object.op_Implicit((Object)(object)overrideGameFeelTransform))
		{
			position = overrideGameFeelTransform.position;
		}
		if (Object.op_Implicit((Object)(object)GamefeelHandler.instance))
		{
			GamefeelHandler.instance.AddPerlinShakeProximity(position, amount, 0.3f, 15f, 5f);
		}
	}

	public void PlayParticle(int index)
	{
		if (ArrayExtensions.WithinRange<ParticleSystem>(particles, index))
		{
			ParticleSystem val = particles[index];
			if ((Object)(object)val != (Object)null)
			{
				val.Play();
			}
		}
	}
}
