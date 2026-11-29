using UnityEngine;

public class CameraOverride : MonoBehaviour
{
	public float fov = 35f;

	public void DoOverride()
	{
		MainCamera.instance.SetCameraOverride(this);
	}
}
