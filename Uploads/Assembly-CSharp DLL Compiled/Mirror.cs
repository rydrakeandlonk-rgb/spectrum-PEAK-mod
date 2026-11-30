using Unity.Mathematics;
using UnityEngine;

[DefaultExecutionOrder(99999)]
public class Mirror : MonoBehaviour
{
	public Camera mirrorCamera;

	public Transform mirrorTransform;

	private Character player;

	private Camera mainCam;

	public RenderTexture renderTexture;

	private BoxCollider box;

	public bool useCameraTransform;

	public bool useCameraRot;

	public float offsetScale;

	public float mirrorCamDistance;

	public float verticalOffset;

	public bool isInitialized;

	public float mirrorWidth;

	public float mirrorHeight;

	public float nearplaneOffset;

	private float depth;

	private void Start()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		Vector2 quadSize = getQuadSize();
		mirrorWidth = quadSize.x;
		mirrorHeight = quadSize.y;
	}

	private Vector2 getQuadSize()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		Vector2 result = default;
		Renderer component = ((Component)mirrorTransform).GetComponent<Renderer>();
		Bounds bounds = component.bounds;
		result.x = Mathf.Abs(bounds.size.z);
		bounds = component.bounds;
		result.y = bounds.size.y;
		return result;
	}

	private void LateUpdate()
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)player == (Object)null && (Object)(object)Character.localCharacter != (Object)null)
		{
			player = Character.localCharacter;
		}
		if ((Object)(object)player == (Object)null)
		{
			return;
		}
		if ((Object)(object)Camera.main != (Object)null && !isInitialized)
		{
			mainCam = Camera.main;
			Camera val = mirrorCamera;
			val.depth -= 1f;
			mirrorCamera.targetTexture = renderTexture;
			isInitialized = true;
		}
		_ = ((Component)mainCam).transform.position - mirrorTransform.position;
		if (!((Object)(object)mirrorCamera == (Object)null))
		{
			Vector3 up = mirrorTransform.up;
			Vector3 position = mirrorTransform.position;
			Vector3 val2 = ((Component)mainCam).transform.position - position;
			Vector3 val3 = Vector3.Reflect(val2, up);
			depth = val2.x;
			if (useCameraTransform)
			{
				((Component)mirrorCamera).transform.position = position + val3 + mirrorTransform.forward * verticalOffset;
			}
			Vector3 val4 = Vector3.Reflect(((Component)mainCam).transform.up, up);
			Quaternion rotation = Quaternion.LookRotation(Vector3.Reflect(((Component)mainCam).transform.forward, up), val4);
			if (useCameraRot)
			{
				((Component)mirrorCamera).transform.rotation = rotation;
			}
			float num = Mathf.Abs(((Component)mirrorCamera).transform.position.x - mirrorTransform.position.x);
			mirrorCamera.projectionMatrix = MirrorProjectionMatrix(mirrorCamera, mirrorCamera.farClipPlane, nearplaneOffset + num, mirrorTransform.position, mirrorTransform.up, mirrorWidth, mirrorHeight);
		}
	}

	private void OnPreRender()
	{
		GL.invertCulling = true;
	}

	private void OnPostRender()
	{
		GL.invertCulling = false;
	}

	public void OnPreCull()
	{
	}

	public static Matrix4x4 MirrorProjectionMatrix(Camera cam, float far, float near, Vector3 mirrorCenter, Vector3 mirrorForward, float mirrorWidth, float mirrorHeight)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		Transform transform = ((Component)cam).transform;
		Vector3 val = Vector3.Cross(mirrorForward, Vector3.up);
		Vector3 val2 = -val.normalized;
		Vector3 val3 = transform.InverseTransformPoint(mirrorCenter + -val2 * (mirrorWidth / 2f));
		Vector3 val4 = transform.InverseTransformPoint(mirrorCenter + val2 * (mirrorWidth / 2f));
		Vector3 val5 = transform.InverseTransformPoint(mirrorCenter + Vector3.up * (mirrorHeight / 2f));
		Vector3 val6 = transform.InverseTransformPoint(mirrorCenter + Vector3.down * (mirrorHeight / 2f));
		Vector3 normalized = val3.normalized;
		Vector3 normalized2 = val4.normalized;
		Vector3 normalized3 = val5.normalized;
		Vector3 normalized4 = val6.normalized;
		Plane val7 = new Plane(Vector3.forward, Vector3.forward * near);
		float num = default;
		float num2 = default;
		float num3 = default;
		float num4 = default;
		if (val7.Raycast(new Ray(Vector3.zero, normalized), ref num) && val7.Raycast(new Ray(Vector3.zero, normalized2), ref num2) && val7.Raycast(new Ray(Vector3.zero, normalized3), ref num3) && val7.Raycast(new Ray(Vector3.zero, normalized4), ref num4))
		{
			float x = (normalized * num).x;
			float x2 = (normalized2 * num2).x;
			float y = (normalized3 * num3).y;
			float y2 = (normalized4 * num4).y;
			return float4x4.op_Implicit(float4x4.PerspectiveOffCenter(x, x2, y2, y, near, far));
		}
		return Matrix4x4.identity;
	}

	public void Update()
	{
	}

	private static Matrix4x4 PerspectiveOffCenter(float left, float right, float bottom, float top, float near, float far)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		float num = 2f * near / (right - left);
		float num2 = 2f * near / (top - bottom);
		float num3 = (right + left) / (right - left);
		float num4 = (top + bottom) / (top - bottom);
		float num5 = (0f - (far + near)) / (far - near);
		float num6 = (0f - 2f * far * near) / (far - near);
		float num7 = -1f;
		Matrix4x4 result = default;
		result[0, 0] = num;
		result[0, 1] = 0f;
		result[0, 2] = num3;
		result[0, 3] = 0f;
		result[1, 0] = 0f;
		result[1, 1] = num2;
		result[1, 2] = num4;
		result[1, 3] = 0f;
		result[2, 0] = 0f;
		result[2, 1] = 0f;
		result[2, 2] = num5;
		result[2, 3] = num6;
		result[3, 0] = 0f;
		result[3, 1] = 0f;
		result[3, 2] = num7;
		result[3, 3] = 0f;
		return result;
	}
}
