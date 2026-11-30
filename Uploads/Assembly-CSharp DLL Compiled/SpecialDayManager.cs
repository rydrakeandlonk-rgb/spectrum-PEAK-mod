using UnityEngine;

public class SpecialDayManager : MonoBehaviour
{
	public static SpecialDayManager instance;

	public SpecialDayZone[] zones;

	public float debug;

	private float startFog;

	public SpecialDayZone defaultZone;

	public float debugblend;

	private float lastBlendFactor;

	private void Awake()
	{
		instance = this;
	}

	private void Start()
	{
		zones = Object.FindObjectsByType<SpecialDayZone>((FindObjectsInactive)1, (FindObjectsSortMode)0);
		startFog = AmbienceManager.instance.maxFog;
	}

	private void Update()
	{
		lastBlendFactor = 0f;
		if (!Object.op_Implicit((Object)(object)Character.observedCharacter))
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < zones.Length; i++)
		{
			if (zones[i].ObservedCharWithinBounds())
			{
				flag = true;
				UpdateSpecialDayZone(zones[i]);
			}
			else if ((Object)(object)zones[i].specialLight != (Object)null)
			{
				((Behaviour)zones[i].specialLight).enabled = false;
			}
			if (!flag)
			{
				UpdateSpecialDayZone(defaultZone, 0f);
			}
		}
	}

	public void UpdateSpecialDayZone(SpecialDayZone zone, float forceBlendFactor = -1f)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		Color specialSunColor = DayNightManager.instance.specialSunColor;
		Color specialTopColor = DayNightManager.instance.specialTopColor;
		Color specialMidColor = DayNightManager.instance.specialMidColor;
		Color specialBottomColor = DayNightManager.instance.specialBottomColor;
		float maxFog = AmbienceManager.instance.maxFog;
		float num = 0f;
		if (forceBlendFactor == -1f)
		{
			if (zone.globalZone)
			{
				num = 1f;
			}
			else
			{
				float num2 = 0f;
				num2 = Vector3.Distance(Character.observedCharacter.Center, zone.bounds.ClosestPoint(Character.observedCharacter.Center));
				num2 /= zone.blendSize;
				num = Mathf.Clamp01(debugblend = 1f - num2 * 2f);
			}
		}
		else
		{
			num = forceBlendFactor;
		}
		if (zone.overrideSun)
		{
			float num3 = Mathf.Lerp(zone.nightLightIntensity, zone.daylLightIntensity, DayNightManager.instance.dayNightBlend);
			DayNightManager.instance.specialSunColor = Color.Lerp(specialSunColor, zone.specialSunColor * num3, num);
		}
		if (zone.useCustomSun)
		{
			DayNightManager.instance.specialDaySunBlend = Mathf.Max(lastBlendFactor, num);
			if ((Object)(object)zone.specialLight != (Object)null)
			{
				((Behaviour)zone.specialLight).enabled = true;
				Color val = Color.Lerp(specialSunColor, zone.specialSunColor, num);
				val *= num;
				zone.specialLight.color = val;
				DayNightManager dayNightManager = DayNightManager.instance;
				dayNightManager.specialSunColor *= 1f - num;
			}
		}
		Shader.SetGlobalFloat("SpecialDayBlend", Mathf.Lerp(0f, 1f, num));
		if (zone.useCustomColorVals)
		{
			DayNightManager.instance.specialDaySkyBlend = Mathf.Max(lastBlendFactor, num);
			DayNightManager.instance.specialTopColor = Color.Lerp(specialTopColor, zone.specialTopColor, num);
			DayNightManager.instance.specialMidColor = Color.Lerp(specialMidColor, zone.specialMidColor, num);
			DayNightManager.instance.specialBottomColor = Color.Lerp(specialBottomColor, zone.specialBottomColor, num);
		}
		if (zone.overrideFog)
		{
			float num4 = Mathf.Lerp(maxFog, zone.fogDensity, num);
			num4 = Mathf.Lerp(startFog, num4, Mathf.Max(lastBlendFactor, num));
			AmbienceManager.instance.maxFog = num4;
		}
		DayNightManager.instance.lensFlareStr = ((!zone.hideLensFlare) ? 1 : 0);
		if (zone.globalShaderVals.Length != 0)
		{
			float num5 = 0f;
			for (int i = 0; i < zone.globalShaderVals.Length; i++)
			{
				float num6 = Mathf.Lerp(num5, zone.globalShaderVals[i].value, num);
				num6 *= Mathf.Max(lastBlendFactor, num);
				Shader.SetGlobalFloat(DayNightManager.instance.getShaderValue(zone.globalShaderVals[i].parameter), num6);
				num5 = num6;
			}
		}
		lastBlendFactor = num;
	}

	public void AddZone(SpecialDayZone zone)
	{
		SpecialDayZone[] array = new SpecialDayZone[zones.Length + 1];
		for (int i = 0; i < zones.Length; i++)
		{
			array[i] = zones[i];
		}
		array[zones.Length] = zone;
		zones = array;
	}

	private void OnDisable()
	{
		Shader.SetGlobalFloat("SpecialDayBlend", 0f);
		for (int i = 0; i < zones.Length; i++)
		{
			if (zones[i].globalShaderVals.Length != 0)
			{
				for (int j = 0; j < zones[i].globalShaderVals.Length; j++)
				{
					Shader.SetGlobalFloat(DayNightManager.instance.getShaderValue(zones[i].globalShaderVals[j].parameter), 0f);
				}
			}
		}
	}
}
