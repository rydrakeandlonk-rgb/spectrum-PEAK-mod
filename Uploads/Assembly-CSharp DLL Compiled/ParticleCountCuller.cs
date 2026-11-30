using UnityEngine;

public class ParticleCountCuller : MonoBehaviour
{
	private ParticleSystem ps;

	public float minDistance = 20f;

	public float maxDistance = 80f;

	[Range(0f, 1f)]
	public float attenuationVal;

	private float startVal;

	private void Start()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ps = ((Component)this).GetComponent<ParticleSystem>();
		EmissionModule emission = ps.emission;
		startVal = emission.rateOverTimeMultiplier;
	}

	private void Update()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		float num = Mathf.Clamp01((Vector3.Distance(((Component)this).transform.position, Character.observedCharacter.Head) - minDistance) / maxDistance);
		attenuationVal = Mathf.Lerp(1f, 0.2f, num);
		EmissionModule emission = ps.emission;
		emission.rateOverTimeMultiplier = attenuationVal * startVal;
	}
}
