using UnityEngine;

[ExecuteInEditMode]
public class FogConfig : MonoBehaviour
{
	public static FogConfig currentFog;

	public float windSkyBrightnessValue = 0.2f;

	public float windTextureInfluence = 0.2f;

	public Color windTint = Color.white;

	public Texture windTexture;

	public float windSphereScale = 5f;

	public Vector2 windSpeed;

	public float windFogDensity = 50f;

	public float WindFogTextureDensity = 15f;

	public float windMixInfluence;

	public float maxVal = 1f;

	public bool straightDown;

	private float sinceSet = 10f;

	public WindChillZone zone;

	public bool useWindChillZoneIntensity;

	private void Start()
	{
		Shader.SetGlobalFloat("_WeatherBlend", 0f);
	}

	private void Update()
	{
		sinceSet += Time.deltaTime;
		if ((Object)(object)currentFog == (Object)(object)this && sinceSet > 0.1f && sinceSet < 10f)
		{
			float globalFloat = Shader.GetGlobalFloat("_WeatherBlend");
			if (globalFloat > 0f)
			{
				globalFloat = Mathf.MoveTowards(globalFloat, 0f, Time.deltaTime * 0.3f);
				Shader.SetGlobalFloat("_WeatherBlend", globalFloat);
			}
		}
	}

	public void SetFog()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		currentFog = this;
		sinceSet = 0f;
		Shader.SetGlobalTexture("_WindTexture", windTexture);
		float globalFloat = Shader.GetGlobalFloat("_WeatherBlend");
		globalFloat = ((!useWindChillZoneIntensity) ? Mathf.MoveTowards(globalFloat, maxVal, Time.deltaTime * 0.3f) : zone.windIntensity);
		Shader.SetGlobalFloat("_WeatherBlend", globalFloat);
		Shader.SetGlobalColor("WindTint", windTint);
		Shader.SetGlobalFloat("WindSkyBrightnessValue", windSkyBrightnessValue);
		Shader.SetGlobalFloat("WindTextureInfluence", windTextureInfluence);
		Shader.SetGlobalFloat("WindFogDensity", windFogDensity);
		Shader.SetGlobalFloat("WindFogTextureDensity", WindFogTextureDensity);
		Shader.SetGlobalFloat("WindMixInfluence", windMixInfluence);
		Shader.SetGlobalVector("WindSpeed", new Vector4(windSpeed.x, windSpeed.y, 0f, 0f));
		Vector3 forward = ((Component)this).transform.forward;
		Vector3 val = -Vector3.Cross(Vector3.up, forward);
		float num = Vector3.Angle(Vector3.up, forward);
		if (straightDown)
		{
			val = Vector3.forward;
			num = 180f;
		}
		Shader.SetGlobalVector("WindRotationAxis", new Vector4(val.x, val.y, val.z, 0f));
		Shader.SetGlobalFloat("WindRotationAngle", num);
		Shader.SetGlobalFloat("WindSphereScale", windSphereScale);
	}

	public FogConfig()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
	}
}
