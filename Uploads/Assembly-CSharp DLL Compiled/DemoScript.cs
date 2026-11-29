using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DemoScript : MonoBehaviour
{
	private enum RotationAxes
	{
		MouseXAndY,
		MouseX,
		MouseY
	}

	public List<GameObject> Mirrors;

	public GameObject LightBulb;

	public Toggle RecursionToggle;

	private float rotationModifier = -1f;

	private float moveModifier = 1f;

	private Material lightBulbMaterial;

	private RotationAxes axes;

	private float sensitivityX = 15f;

	private float sensitivityY = 15f;

	private float minimumX = -360f;

	private float maximumX = 360f;

	private float minimumY = -60f;

	private float maximumY = 60f;

	private float rotationX;

	private float rotationY;

	private Quaternion originalRotation;

	private void Start()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		originalRotation = ((Component)this).transform.localRotation;
		Renderer component = LightBulb.GetComponent<Renderer>();
		if (Application.isPlaying)
		{
			component.sharedMaterial = component.material;
		}
		lightBulbMaterial = component.sharedMaterial;
	}

	private void Update()
	{
		RotateMirror();
		MoveLightBulb();
		UpdateMouseLook();
		UpdateMovement();
	}

	public void MirrorRecursionToggled()
	{
		ChangeMirrorRecursion();
	}

	public void ChangeMirrorRecursion()
	{
		foreach (GameObject mirror in Mirrors)
		{
			mirror.GetComponent<MirrorScript>().MirrorRecursion = RecursionToggle.isOn;
		}
	}

	private void UpdateMovement()
	{
		float num = 4f * Time.deltaTime;
		if (Input.GetKey((KeyCode)119))
		{
			((Component)this).transform.Translate(0f, 0f, num);
		}
		else if (Input.GetKey((KeyCode)115))
		{
			((Component)this).transform.Translate(0f, 0f, 0f - num);
		}
		if (Input.GetKey((KeyCode)97))
		{
			((Component)this).transform.Translate(0f - num, 0f, 0f);
		}
		else if (Input.GetKey((KeyCode)100))
		{
			((Component)this).transform.Translate(num, 0f, 0f);
		}
		if (Input.GetKeyDown((KeyCode)109))
		{
			RecursionToggle.isOn = !RecursionToggle.isOn;
		}
	}

	private void RotateMirror()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = Mirrors[0];
		Quaternion rotation = val.transform.rotation;
		float y = rotation.eulerAngles.y;
		if (y > 65f && y < 100f)
		{
			rotationModifier = 0f - rotationModifier;
			y -= 65f;
			val.transform.Rotate(0f, 0f - y, 0f);
		}
		else if (y > 100f && y < 295f)
		{
			rotationModifier = 0f - rotationModifier;
			y = 295f - y;
			val.transform.Rotate(0f, y, 0f);
		}
		else
		{
			val.transform.Rotate(0f, rotationModifier * Time.deltaTime * 20f, 0f);
		}
	}

	private void MoveLightBulb()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		float x = LightBulb.transform.position.x;
		if (x > 5f)
		{
			moveModifier = 0f - moveModifier;
			x = 5f;
		}
		else if (x < -5f)
		{
			moveModifier = 0f - moveModifier;
			x = -5f;
		}
		else
		{
			x += Time.deltaTime * moveModifier;
		}
		Light component = LightBulb.GetComponent<Light>();
		LightBulb.transform.position = new Vector3(x, LightBulb.transform.position.y, LightBulb.transform.position.z);
		float num = Mathf.Min(1f, component.intensity);
		lightBulbMaterial.SetColor("_EmissionColor", new Color(num, num, num));
	}

	private void UpdateMouseLook()
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		if (axes == RotationAxes.MouseXAndY)
		{
			rotationX += Input.GetAxis("Mouse X") * sensitivityX;
			rotationY += Input.GetAxis("Mouse Y") * sensitivityY;
			rotationX = ClampAngle(rotationX, minimumX, maximumX);
			rotationY = ClampAngle(rotationY, minimumY, maximumY);
			Quaternion val = Quaternion.AngleAxis(rotationX, Vector3.up);
			Quaternion val2 = Quaternion.AngleAxis(rotationY, -Vector3.right);
			((Component)this).transform.localRotation = originalRotation * val * val2;
		}
		else if (axes == RotationAxes.MouseX)
		{
			rotationX += Input.GetAxis("Mouse X") * sensitivityX;
			rotationX = ClampAngle(rotationX, minimumX, maximumX);
			Quaternion val3 = Quaternion.AngleAxis(rotationX, Vector3.up);
			((Component)this).transform.localRotation = originalRotation * val3;
		}
		else
		{
			rotationY += Input.GetAxis("Mouse Y") * sensitivityY;
			rotationY = ClampAngle(rotationY, minimumY, maximumY);
			Quaternion val4 = Quaternion.AngleAxis(0f - rotationY, Vector3.right);
			((Component)this).transform.localRotation = originalRotation * val4;
		}
	}

	public static float ClampAngle(float angle, float min, float max)
	{
		if (angle < -360f)
		{
			angle += 360f;
		}
		if (angle > 360f)
		{
			angle -= 360f;
		}
		return Mathf.Clamp(angle, min, max);
	}
}
