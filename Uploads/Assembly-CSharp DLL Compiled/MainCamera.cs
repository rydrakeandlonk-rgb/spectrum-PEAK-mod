using Peak.Settings;
using UnityEngine;

public class MainCamera : MonoBehaviour
{
	public static MainCamera instance;

	internal Camera cam;

	internal CameraOverride camOverride;

	private int sinceOverride = 10;

	public static float HorizontalFieldOfView => Camera.VerticalToHorizontalFieldOfView(instance.cam.fieldOfView, instance.cam.aspect);

	private void Awake()
	{
		cam = ((Component)this).GetComponent<Camera>();
		instance = this;
		AudioMixerUnifier audioMixerUnifier = default;
		if (!((Component)this).TryGetComponent<AudioMixerUnifier>(ref audioMixerUnifier))
		{
			Debug.Log((object)("Attaching mixer unifier to " + ((Object)this).name));
			((Component)this).gameObject.AddComponent<AudioMixerUnifier>();
		}
	}

	public void SetCameraOverride(CameraOverride setOverride)
	{
		camOverride = setOverride;
		sinceOverride = 0;
	}

	public static bool PointWouldBeInFieldOfView(Transform cameraTf, Vector3 point, float fovInset = 1f)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return PointWouldBeInFieldOfView(cameraTf.position, cameraTf.rotation, point, fovInset);
	}

	public static bool PointWouldBeInFieldOfView(Vector3 cameraPos, Quaternion cameraRot, Vector3 point, float fovInset = 1f)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = point - cameraPos;
		Vector3 normalized = val.normalized;
		Vector3 val2 = cameraRot.Inverse() * normalized;
		Camera val3 = instance.cam;
		float num = Camera.VerticalToHorizontalFieldOfView(val3.fieldOfView, val3.aspect);
		float num2 = 57.29578f * Mathf.Asin(val2.y);
		float num3 = 57.29578f * Mathf.Atan2(val2.x, val2.z);
		if (Vector3.Dot(normalized, cameraRot * Vector3.forward) > 0f && Mathf.Abs(num2) < fovInset * val3.fieldOfView / 2f)
		{
			return Mathf.Abs(num3) < fovInset * num / 2f;
		}
		return false;
	}

	public static bool PointInFieldOfView(Vector3 point)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return PointWouldBeInFieldOfView(((Component)instance.cam).transform, point);
	}

	private void Update()
	{
		AudioListener.volume = Mathf.Lerp(AudioListener.volume, 1f, 0.1f * Time.deltaTime);
	}
}
