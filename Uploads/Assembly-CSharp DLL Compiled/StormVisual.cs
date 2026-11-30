using UnityEngine;
using UnityEngine.Serialization;
using Zorro.Settings;

public class StormVisual : MonoBehaviour
{
	public enum StormType
	{
		Rain,
		Snow,
		Wind
	}

	private static readonly int GlobalWind = Shader.PropertyToID("GlobalWind");

	private static readonly int Alpha = Shader.PropertyToID("_Alpha");

	public ParticleSystem[] part;

	public MeshRenderer quadRend;

	private Material quadMat;

	private FogConfig fogConfig;

	public AudioLoop stormSFX;

	[FormerlySerializedAs("playerInWindZone")]
	public bool observedPlayerInWindZone;

	private WindChillZone zone;

	public bool useWindChillZoneIntensity;

	public float windchillZoneMult;

	private float windIntensity;

	public ParticleSystemForceField particleForceField;

	public float windParticleMult = 50f;

	public bool usePhotosensitiveMode;

	public StormType stormType;

	private PhotosensitiveSetting setting;

	public float windFactor;

	private void Start()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		zone = ((Component)this).GetComponentInParent<WindChillZone>();
		fogConfig = ((Component)this).GetComponentInParent<FogConfig>();
		setting = GameHandler.Instance.SettingsHandler.GetSetting<PhotosensitiveSetting>();
		if ((int)((EnumSetting<OffOnMode>)(object)setting).Value == 1 && usePhotosensitiveMode)
		{
			for (int i = 0; i < part.Length; i++)
			{
				((Renderer)((Component)part[i]).GetComponent<ParticleSystemRenderer>()).enabled = false;
				fogConfig.windSpeed = new Vector2(0f, 0.5f);
			}
		}
		if (Object.op_Implicit((Object)(object)quadRend))
		{
			quadMat = ((Renderer)quadRend).material;
		}
	}

	private void LateUpdate()
	{
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		observedPlayerInWindZone = zone.windActive && zone.observedCharacterInsideBounds;
		if (observedPlayerInWindZone)
		{
			if (useWindChillZoneIntensity)
			{
				windIntensity = Mathf.Clamp01(zone.windIntensity * windchillZoneMult);
				windFactor = Mathf.Lerp(windFactor, windIntensity, Time.deltaTime / 2f);
				for (int i = 0; i < part.Length; i++)
				{
					if (!part[i].isPlaying && zone.windIntensity > 0.1f)
					{
						part[i].Play();
					}
				}
				Shader.SetGlobalFloat(GlobalWind, windIntensity);
			}
			else
			{
				for (int j = 0; j < part.Length; j++)
				{
					if (!part[j].isPlaying)
					{
						part[j].Play();
					}
				}
				windFactor = Mathf.Lerp(windFactor, Mathf.Clamp01(zone.hasBeenActiveFor * 0.2f), Time.deltaTime);
			}
		}
		else
		{
			if (useWindChillZoneIntensity)
			{
				for (int k = 0; k < part.Length; k++)
				{
					if (part[k].isPlaying && zone.windIntensity < 0.1f)
					{
						part[k].Stop();
					}
				}
			}
			else
			{
				for (int l = 0; l < part.Length; l++)
				{
					if (part[l].isPlaying)
					{
						part[l].Stop();
					}
				}
			}
			windIntensity = Mathf.Lerp(windIntensity, 0f, Time.deltaTime);
			Shader.SetGlobalFloat(GlobalWind, windIntensity);
			windFactor = Mathf.Lerp(windFactor, 0f, Time.deltaTime);
		}
		if (stormType == StormType.Rain)
		{
			DayNightManager.instance.rainstormWindFactor = windFactor;
		}
		else if (stormType == StormType.Snow)
		{
			DayNightManager.instance.snowstormWindFactor = windFactor;
		}
		else if (stormType == StormType.Wind)
		{
			DayNightManager.instance.rainstormWindFactor = windFactor;
			particleForceField.directionX = MinMaxCurve.op_Implicit(zone.currentWindDirection.x * windIntensity * windParticleMult);
			particleForceField.directionZ = MinMaxCurve.op_Implicit(zone.currentWindDirection.z * windIntensity * windParticleMult);
		}
		if (zone.observedCharacterInsideBounds)
		{
			if (zone.currentWindDirection != Vector3.zero)
			{
				((Component)this).transform.SetPositionAndRotation(Character.observedCharacter.Center, Quaternion.LookRotation(zone.currentWindDirection));
			}
			else
			{
				((Component)this).transform.position = Character.observedCharacter.Center;
			}
			if (((Component)this).gameObject.CompareTag("Storm"))
			{
				Character.observedCharacter.refs.animations.stormAudio.stormVisual = this;
			}
			if (((Component)this).gameObject.CompareTag("Rain"))
			{
				Character.observedCharacter.refs.animations.stormAudio.rainVisual = this;
			}
			if (Object.op_Implicit((Object)(object)fogConfig) && zone.windActive)
			{
				fogConfig.SetFog();
			}
			if (Object.op_Implicit((Object)(object)quadMat))
			{
				((Renderer)quadRend).enabled = true;
				quadMat.SetFloat(Alpha, windFactor);
			}
		}
		else if (Object.op_Implicit((Object)(object)quadRend))
		{
			((Renderer)quadRend).enabled = false;
		}
	}

	private void OnDisable()
	{
		Shader.SetGlobalFloat(GlobalWind, 0f);
	}
}
