using UnityEngine;

public class MirrorCameraScript : MonoBehaviour
{
	public GameObject MirrorObject;

	public bool VRMode;

	private Renderer mirrorRenderer;

	private Material mirrorMaterial;

	private MirrorScript mirrorScript;

	private Camera cameraObject;

	private RenderTexture reflectionTexture;

	private Matrix4x4 reflectionMatrix;

	private int oldReflectionTextureSize;

	private static bool renderingMirror;

	private void Start()
	{
		mirrorScript = ((Component)this).GetComponentInParent<MirrorScript>();
		cameraObject = ((Component)this).GetComponent<Camera>();
		if (mirrorScript.AddFlareLayer)
		{
			((Component)cameraObject).gameObject.AddComponent<FlareLayer>();
		}
		mirrorRenderer = MirrorObject.GetComponent<Renderer>();
		if (Application.isPlaying)
		{
			Material[] sharedMaterials = mirrorRenderer.sharedMaterials;
			foreach (Material val in sharedMaterials)
			{
				if (((Object)val).name == "MirrorMaterial")
				{
					mirrorRenderer.sharedMaterial = val;
					break;
				}
			}
		}
		mirrorMaterial = mirrorRenderer.sharedMaterial;
		CreateRenderTexture();
	}

	private void CreateRenderTexture()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		if ((Object)(object)reflectionTexture == (Object)null || oldReflectionTextureSize != mirrorScript.TextureSize)
		{
			if (Object.op_Implicit((Object)(object)reflectionTexture))
			{
				Object.DestroyImmediate((Object)(object)reflectionTexture);
			}
			reflectionTexture = new RenderTexture(mirrorScript.TextureSize, mirrorScript.TextureSize, 16);
			((Texture)reflectionTexture).filterMode = (FilterMode)1;
			reflectionTexture.antiAliasing = 1;
			((Object)reflectionTexture).name = "MirrorRenderTexture_" + ((Object)this).GetInstanceID();
			((Object)reflectionTexture).hideFlags = (HideFlags)61;
			reflectionTexture.autoGenerateMips = false;
			((Texture)reflectionTexture).wrapMode = (TextureWrapMode)1;
			mirrorMaterial.SetTexture("_MainTex", (Texture)(object)reflectionTexture);
			oldReflectionTextureSize = mirrorScript.TextureSize;
		}
		if ((Object)(object)cameraObject.targetTexture != (Object)(object)reflectionTexture)
		{
			cameraObject.targetTexture = reflectionTexture;
		}
	}

	private void Update()
	{
		if (!VRMode || !((Object)(object)Camera.current == (Object)(object)Camera.main))
		{
			CreateRenderTexture();
		}
	}

	private void UpdateCameraProperties(Camera src, Camera dest)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		dest.clearFlags = src.clearFlags;
		dest.backgroundColor = src.backgroundColor;
		if ((int)src.clearFlags == 1)
		{
			Skybox component = ((Component)src).GetComponent<Skybox>();
			Skybox component2 = ((Component)dest).GetComponent<Skybox>();
			if (!Object.op_Implicit((Object)(object)component) || !Object.op_Implicit((Object)(object)component.material))
			{
				((Behaviour)component2).enabled = false;
			}
			else
			{
				((Behaviour)component2).enabled = true;
				component2.material = component.material;
			}
		}
		dest.orthographic = src.orthographic;
		dest.orthographicSize = src.orthographicSize;
		if (mirrorScript.AspectRatio > 0f)
		{
			dest.aspect = mirrorScript.AspectRatio;
		}
		else
		{
			dest.aspect = src.aspect;
		}
		dest.renderingPath = src.renderingPath;
	}

	internal void RenderMirror()
	{
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Invalid comparison between Unknown and I4
		Camera current;
		if (renderingMirror || !((Behaviour)this).enabled || (Object)(object)(current = Camera.current) == (Object)null || (Object)(object)mirrorRenderer == (Object)null || (Object)(object)mirrorMaterial == (Object)null || !mirrorRenderer.enabled)
		{
			return;
		}
		renderingMirror = true;
		int pixelLightCount = QualitySettings.pixelLightCount;
		if (QualitySettings.pixelLightCount != mirrorScript.MaximumPerPixelLights)
		{
			QualitySettings.pixelLightCount = mirrorScript.MaximumPerPixelLights;
		}
		try
		{
			UpdateCameraProperties(current, cameraObject);
			if (mirrorScript.MirrorRecursion)
			{
				mirrorMaterial.EnableKeyword("MIRROR_RECURSION");
				cameraObject.ResetWorldToCameraMatrix();
				cameraObject.ResetProjectionMatrix();
				cameraObject.projectionMatrix *= Matrix4x4.Scale(new Vector3(-1f, 1f, 1f));
				cameraObject.cullingMask = -17 & mirrorScript.ReflectLayers.value;
				GL.invertCulling = true;
				cameraObject.Render();
				GL.invertCulling = false;
				return;
			}
			mirrorMaterial.DisableKeyword("MIRROR_RECURSION");
			Vector3 pos = ((Component)this).transform.position;
			Vector3 normal = (mirrorScript.NormalIsForward ? ((Component)this).transform.forward : ((Component)this).transform.up);
			float num = 0f - Vector3.Dot(normal, pos) - mirrorScript.ClipPlaneOffset;
			Vector4 plane = new Vector4(normal.x, normal.y, normal.z, num);
			CalculateReflectionMatrix(ref plane);
			Vector3 position = ((Component)cameraObject).transform.position;
			float farClipPlane = cameraObject.farClipPlane;
			Vector3 position2 = reflectionMatrix.MultiplyPoint(position);
			Matrix4x4 worldToCameraMatrix = current.worldToCameraMatrix;
			if (VRMode)
			{
				if ((int)current.stereoActiveEye == 0)
				{
					ref Matrix4x4 reference = ref worldToCameraMatrix;
					reference[12] = reference[12] + 0.011f;
				}
				else if ((int)current.stereoActiveEye == 1)
				{
					ref Matrix4x4 reference = ref worldToCameraMatrix;
					reference[12] = reference[12] - 0.011f;
				}
			}
			worldToCameraMatrix *= reflectionMatrix;
			cameraObject.worldToCameraMatrix = worldToCameraMatrix;
			Vector4 val = CameraSpacePlane(ref worldToCameraMatrix, ref pos, ref normal, 1f);
			cameraObject.projectionMatrix = current.CalculateObliqueMatrix(val);
			GL.invertCulling = true;
			((Component)cameraObject).transform.position = position2;
			cameraObject.farClipPlane = mirrorScript.FarClipPlane;
			cameraObject.cullingMask = -17 & mirrorScript.ReflectLayers.value;
			cameraObject.Render();
			((Component)cameraObject).transform.position = position;
			cameraObject.farClipPlane = farClipPlane;
			GL.invertCulling = false;
		}
		finally
		{
			renderingMirror = false;
			if (QualitySettings.pixelLightCount != pixelLightCount)
			{
				QualitySettings.pixelLightCount = pixelLightCount;
			}
		}
	}

	private void OnDisable()
	{
		if (Object.op_Implicit((Object)(object)reflectionTexture))
		{
			Object.DestroyImmediate((Object)(object)reflectionTexture);
			reflectionTexture = null;
		}
	}

	private Vector4 CameraSpacePlane(ref Matrix4x4 worldToCameraMatrix, ref Vector3 pos, ref Vector3 normal, float sideSign)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = pos + normal * mirrorScript.ClipPlaneOffset;
		Vector3 val2 = worldToCameraMatrix.MultiplyPoint(val);
		Vector3 val3 = worldToCameraMatrix.MultiplyVector(normal);
		Vector3 val4 = val3.normalized * sideSign;
		return new Vector4(val4.x, val4.y, val4.z, 0f - Vector3.Dot(val2, val4));
	}

	private void CalculateReflectionMatrix(ref Vector4 plane)
	{
		reflectionMatrix.m00 = 1f - 2f * plane[0] * plane[0];
		reflectionMatrix.m01 = -2f * plane[0] * plane[1];
		reflectionMatrix.m02 = -2f * plane[0] * plane[2];
		reflectionMatrix.m03 = -2f * plane[3] * plane[0];
		reflectionMatrix.m10 = -2f * plane[1] * plane[0];
		reflectionMatrix.m11 = 1f - 2f * plane[1] * plane[1];
		reflectionMatrix.m12 = -2f * plane[1] * plane[2];
		reflectionMatrix.m13 = -2f * plane[3] * plane[1];
		reflectionMatrix.m20 = -2f * plane[2] * plane[0];
		reflectionMatrix.m21 = -2f * plane[2] * plane[1];
		reflectionMatrix.m22 = 1f - 2f * plane[2] * plane[2];
		reflectionMatrix.m23 = -2f * plane[3] * plane[2];
		reflectionMatrix.m30 = 0f;
		reflectionMatrix.m31 = 0f;
		reflectionMatrix.m32 = 0f;
		reflectionMatrix.m33 = 1f;
	}

	private static void CalculateObliqueMatrix(ref Matrix4x4 projection, ref Vector4 clipPlane)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		Vector4 val = projection.inverse * new Vector4(Sign(clipPlane.x), Sign(clipPlane.y), 1f, 1f);
		Vector4 val2 = clipPlane * (2f / Vector4.Dot(clipPlane, val));
		projection[2] = val2.x - projection[3];
		projection[6] = val2.y - projection[7];
		projection[10] = val2.z - projection[11];
		projection[14] = val2.w - projection[15];
	}

	private static float Sign(float a)
	{
		if (a > 0f)
		{
			return 1f;
		}
		if (a < 0f)
		{
			return -1f;
		}
		return 0f;
	}
}
