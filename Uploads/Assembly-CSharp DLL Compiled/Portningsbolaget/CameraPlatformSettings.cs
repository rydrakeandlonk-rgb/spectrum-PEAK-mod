using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Portningsbolaget;

[RequireComponent(typeof(Camera))]
public class CameraPlatformSettings : MonoBehaviour
{
	[Serializable]
	public struct CameraSettings
	{
		public AntialiasingMode antialiasing;

		public bool postProcessing;

		public bool shadows;
	}

	public CameraSettings standalone;

	private void Awake()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Camera component = ((Component)this).GetComponent<Camera>();
		CameraSettings settings = GetSettings();
		UniversalAdditionalCameraData universalAdditionalCameraData = CameraExtensions.GetUniversalAdditionalCameraData(component);
		universalAdditionalCameraData.renderPostProcessing = settings.postProcessing;
		universalAdditionalCameraData.antialiasing = settings.antialiasing;
		universalAdditionalCameraData.renderShadows = settings.shadows;
	}

	private CameraSettings GetSettings()
	{
		return standalone;
	}
}
