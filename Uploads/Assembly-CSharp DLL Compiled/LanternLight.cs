using UnityEngine;

public class LanternLight : MonoBehaviour
{
	public Light light;

	public float flickerSpeed;

	public float flickerAmount;

	public AnimationCurve flickerCurve;

	private float startIntensity;

	private void Start()
	{
		startIntensity = light.intensity;
	}

	private void Update()
	{
		if (((Behaviour)light).enabled)
		{
			float num = flickerCurve.Evaluate(Time.deltaTime * flickerSpeed) * flickerCurve.Evaluate(Time.deltaTime * flickerSpeed * 0.38374f);
			light.intensity = startIntensity + num * flickerAmount;
		}
	}
}
