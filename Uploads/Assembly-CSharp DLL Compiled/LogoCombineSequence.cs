using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[ExecuteInEditMode]
public class LogoCombineSequence : MonoBehaviour
{
	public float streakAmount;

	public float stretchAmount;

	public float chromaticAmplitude;

	public float lensScale;

	public float lensIntensity;

	public float bloomIntensity;

	public Material material;

	public Volume volume;

	private ChromaticAberration chromaticAberration;

	private Bloom bloom;

	private LensDistortion lensDistortion;

	private void Start()
	{
		if (volume.profile.TryGet<ChromaticAberration>(ref chromaticAberration))
		{
			((VolumeParameter<float>)(object)chromaticAberration.intensity).value = 0f;
		}
		if (volume.profile.TryGet<Bloom>(ref bloom))
		{
			((VolumeParameter<float>)(object)bloom.intensity).value = 0f;
		}
		if (volume.profile.TryGet<LensDistortion>(ref lensDistortion))
		{
			((VolumeParameter<float>)(object)lensDistortion.intensity).value = 0f;
		}
	}

	private void Update()
	{
		if ((Object)(object)chromaticAberration != (Object)null)
		{
			((VolumeParameter<float>)(object)chromaticAberration.intensity).value = chromaticAmplitude;
		}
		if ((Object)(object)bloom != (Object)null)
		{
			((VolumeParameter<float>)(object)bloom.intensity).value = bloomIntensity;
		}
		if ((Object)(object)lensDistortion != (Object)null)
		{
			((VolumeParameter<float>)(object)lensDistortion.intensity).value = lensIntensity;
			((VolumeParameter<float>)(object)lensDistortion.scale).value = lensScale;
		}
		material.SetFloat("_StreakAmount", streakAmount);
		material.SetFloat("_StretchAmount", stretchAmount);
	}

	private void OnValidate()
	{
		if ((Object)(object)bloom != (Object)null)
		{
			((VolumeParameter<float>)(object)bloom.intensity).value = bloomIntensity;
		}
		if ((Object)(object)chromaticAberration != (Object)null)
		{
			((VolumeParameter<float>)(object)chromaticAberration.intensity).value = chromaticAmplitude;
		}
		if ((Object)(object)lensDistortion != (Object)null)
		{
			((VolumeParameter<float>)(object)lensDistortion.intensity).value = lensIntensity;
			((VolumeParameter<float>)(object)lensDistortion.scale).value = lensScale;
		}
		material.SetFloat("_StreakAmount", streakAmount);
		material.SetFloat("_StretchAmount", stretchAmount);
	}
}
