using UnityEngine;

[ExecuteInEditMode]
public class AmbienceManager : MonoBehaviour
{
	private static readonly int Maxfog = Shader.PropertyToID("MAXFOG");

	private static readonly int Usefog = Shader.PropertyToID("USEFOG");

	public Color ambienceColor;

	public Gradient ambienceGradient;

	public Color fogColor;

	public float brightness = 1f;

	public Material skyboxMaterial;

	public DayNightManager dayNight;

	public float maxFog = 500f;

	public bool useFog = true;

	public static AmbienceManager instance;

	private void Awake()
	{
		instance = this;
	}

	private void OnValidate()
	{
		if (!Application.isPlaying)
		{
			Start();
		}
	}

	private void UpdateFog()
	{
		if (Application.isPlaying)
		{
			useFog = true;
		}
		Shader.SetGlobalFloat(Usefog, (float)(useFog ? 1 : 0));
		Shader.SetGlobalFloat(Maxfog, maxFog);
	}

	private void Start()
	{
		UpdateFog();
	}

	private void Update()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		UpdateFog();
		RenderSettings.skybox = skyboxMaterial;
		RenderSettings.fogColor = fogColor;
		if (Object.op_Implicit((Object)(object)dayNight))
		{
			Color val = ambienceGradient.Evaluate(dayNight.timeOfDayNormalized);
			RenderSettings.ambientLight = val * brightness * val.a;
		}
	}

	public void ToggleFog()
	{
		useFog = !useFog;
		Shader.SetGlobalFloat(Usefog, (float)(useFog ? 1 : 0));
	}
}
