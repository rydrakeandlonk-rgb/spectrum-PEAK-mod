using UnityEngine;

public class ItemParticles : MonoBehaviour
{
	public ParticleSystem smoke;

	public void EnableSmoke(bool active)
	{
		if (Object.op_Implicit((Object)(object)smoke))
		{
			if (active)
			{
				smoke.Play();
			}
			else
			{
				smoke.Stop();
			}
		}
	}
}
