using UnityEngine;

public class CameraOverride_Binoculars : CameraOverride
{
	public float minFov;

	public float maxFov;

	public float fovChangeRate;

	public float lerpedFOV;

	private void Start()
	{
		lerpedFOV = fov;
	}

	private void Update()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)Character.localCharacter == (Object)null))
		{
			((Component)this).transform.rotation = Quaternion.LookRotation(Character.localCharacter.data.lookDirection);
			fov = Mathf.Lerp(fov, lerpedFOV, Time.deltaTime * 5f);
		}
	}

	public void AdjustFOV(float value)
	{
		lerpedFOV += value;
		lerpedFOV = Mathf.Clamp(lerpedFOV, minFov, maxFov);
	}
}
