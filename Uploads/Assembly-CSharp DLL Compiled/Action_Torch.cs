using UnityEngine;

public class Action_Torch : OnItemStateChangedAction
{
	public ParticleSystem[] particles;

	public Light torchLight;

	public AnimationCurve lightCurve;

	public float lightSpeed = 1f;

	public float lightIntensity = 10f;

	public override void RunAction(ItemState state)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (state == ItemState.Held)
		{
			for (int i = 0; i < particles.Length; i++)
			{
				MainModule main = particles[i].main;
				main.customSimulationSpace = character.refs.animationPositionTransform;
			}
		}
	}

	private void Update()
	{
		torchLight.intensity = lightCurve.Evaluate(Time.time * lightSpeed) * lightIntensity;
	}
}
