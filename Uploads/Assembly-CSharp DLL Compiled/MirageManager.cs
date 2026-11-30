using UnityEngine;

public class MirageManager : MonoBehaviour
{
	public static MirageManager instance;

	public Camera cam;

	private RenderTexture renderTexture;

	public int rtDownscale = 2;

	public void sampleCamera()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		((Component)cam).transform.position = ((Component)MainCamera.instance.cam).transform.position;
		((Component)cam).transform.rotation = ((Component)MainCamera.instance.cam).transform.rotation;
		cam.fieldOfView = MainCamera.instance.cam.fieldOfView;
		cam.Render();
	}

	private void Awake()
	{
		renderTexture = cam.targetTexture;
		((Texture)renderTexture).width = Screen.width / rtDownscale;
		((Texture)renderTexture).height = Screen.height / rtDownscale;
		instance = this;
	}

	private void setParticleData()
	{
	}

	private void Update()
	{
	}
}
