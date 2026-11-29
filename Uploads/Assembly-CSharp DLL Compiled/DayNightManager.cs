using System;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;
using Zorro.Core.CLI;

public class DayNightManager : MonoBehaviour
{
	public enum ShaderParams
	{
		AirDistortion,
		RimFresnel,
		LavaAlpha,
		BandFog,
		SunSize,
		HeightFogAmount,
		HeightFogHeight,
		HeightFogColor,
		HeightFogSoften,
		InSpace
	}

	[Serializable]
	public class ShaderParameters
	{
		public string paramName;

		public string paramValue;
	}

	public static DayNightManager instance;

	private static readonly int TIMEOFDAY = Shader.PropertyToID("_TimeOfDay");

	private static readonly int FOG = Shader.PropertyToID("EXTRAFOG");

	private static readonly int Name = Shader.PropertyToID("IsDay");

	private static readonly int IsDayReal = Shader.PropertyToID("IsDayReal");

	private static readonly int SkyTopColor = Shader.PropertyToID("SkyTopColor");

	private static readonly int SkyMidColor = Shader.PropertyToID("SkyMidColor");

	private static readonly int SkyBottomColor = Shader.PropertyToID("SkyBottomColor");

	[Range(0f, 48f)]
	public float timeOfDay;

	public float dayLengthInMinutes = 10f;

	public float startingTimeOfDay = 9f;

	public float dayStart = 5f;

	public float dayEnd = 21f;

	public int dayCount = 1;

	[HideInInspector]
	public float lensFlareStr;

	public LensFlareComponentSRP lensFlare;

	public AnimationCurve angleOffsetZ;

	public Vector3 highNoonRotation;

	public Transform earth;

	public Light sun;

	public Light moon;

	public DayNightProfile currentProfile;

	public DayNightProfile newProfile;

	private float profileBlend;

	[Header("Special Day")]
	[Range(0f, 1f)]
	public float specialDaySunBlend;

	public Color specialSunColor;

	public float specialDaySkyBlend;

	public Color specialTopColor;

	public Color specialMidColor;

	public Color specialBottomColor;

	private List<string> lastShaderFloats = new List<string>();

	private List<string> allShaderFloats = new List<string>();

	private bool isBlending;

	public float rotDir = 1f;

	public float snowstormWindFactor;

	public float rainstormWindFactor;

	private PhotonView photonView;

	public float dayNightRatio = 2f;

	public float syncTimer;

	private bool passedMidnight;

	public float HazeDebug;

	public float RimFresnelDebug;

	public float LavaAlphaDebug;

	public float BandFogDebug;

	public float SunSizeDebug;

	public float timeOfDayNormalized => timeOfDay % 24f / 24f;

	public float isDay => (timeOfDay >= dayStart && timeOfDay < dayEnd) ? 1 : 0;

	public float dayNightBlend
	{
		get
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			return Mathf.Lerp(currentProfile.sunGradient.Evaluate(timeOfDayNormalized).a, newProfile.sunGradient.Evaluate(timeOfDayNormalized).a, profileBlend);
		}
	}

	public string getShaderValue(ShaderParams parameter)
	{
		return parameter switch
		{
			ShaderParams.AirDistortion => "_GlobalHazeAmount", 
			ShaderParams.RimFresnel => "RimFresnelIntensity", 
			ShaderParams.LavaAlpha => "LavaAlpha", 
			ShaderParams.BandFog => "BandFogAmount", 
			ShaderParams.SunSize => "SunSizeMult", 
			ShaderParams.HeightFogAmount => "HeightFogAmount", 
			ShaderParams.HeightFogHeight => "HeightFogHeight", 
			ShaderParams.HeightFogColor => "DeepFogColor", 
			ShaderParams.HeightFogSoften => "GloomSoften", 
			ShaderParams.InSpace => "InSpace", 
			_ => "", 
		};
	}

	public void clearAllShaderParams()
	{
		foreach (ShaderParams value in Enum.GetValues(typeof(ShaderParams)))
		{
			Shader.SetGlobalFloat(getShaderValue(value), 0f);
		}
	}

	private void Awake()
	{
		instance = this;
		newProfile = currentProfile;
		clearAllShaderParams();
	}

	public void BlendProfiles(DayNightProfile profile)
	{
		((MonoBehaviour)this).StartCoroutine(blendRoutine());
		List<string> list = new List<string>();
		if (newProfile.globalShaderFloats != null)
		{
			for (int i = 0; i < newProfile.globalShaderFloats.Length; i++)
			{
				allShaderFloats.Add(getShaderValue(newProfile.globalShaderFloats[i].parameter));
				list.Add(getShaderValue(newProfile.globalShaderFloats[i].parameter));
			}
		}
		if (newProfile.animatedGlobalShaderFloats != null)
		{
			for (int j = 0; j < newProfile.animatedGlobalShaderFloats.Length; j++)
			{
				allShaderFloats.Add(getShaderValue(newProfile.animatedGlobalShaderFloats[j].parameter));
				list.Add(getShaderValue(newProfile.animatedGlobalShaderFloats[j].parameter));
			}
		}
		List<string> list2 = new List<string>();
		for (int k = 0; k < lastShaderFloats.Count; k++)
		{
			if (!list.Contains(lastShaderFloats[k]))
			{
				list2.Add(lastShaderFloats[k]);
			}
		}
		lastShaderFloats = list2;
		IEnumerator blendRoutine()
		{
			isBlending = true;
			float counter = 0f;
			newProfile = profile;
			while (counter < 1f)
			{
				for (int l = 0; l < lastShaderFloats.Count; l++)
				{
					Shader.SetGlobalFloat(lastShaderFloats[l], 1f - counter);
				}
				if (newProfile.globalShaderFloats != null)
				{
					for (int m = 0; m < newProfile.globalShaderFloats.Length; m++)
					{
						Shader.SetGlobalFloat(getShaderValue(newProfile.globalShaderFloats[m].parameter), Mathf.Lerp(0f, newProfile.globalShaderFloats[m].paramValue, counter));
					}
				}
				if (newProfile.animatedGlobalShaderFloats != null)
				{
					for (int n = 0; n < newProfile.animatedGlobalShaderFloats.Length; n++)
					{
						Shader.SetGlobalFloat(getShaderValue(newProfile.animatedGlobalShaderFloats[n].parameter), Mathf.Lerp(0f, newProfile.animatedGlobalShaderFloats[n].paramValue.Evaluate(timeOfDayNormalized), counter));
					}
				}
				counter += Time.deltaTime * 0.5f;
				profileBlend = counter;
				if (newProfile.globalStaticShaderFloats != null)
				{
					for (int num = 0; num < newProfile.globalStaticShaderFloats.Length; num++)
					{
						allShaderFloats.Add(getShaderValue(newProfile.globalStaticShaderFloats[num].parameter));
						Shader.SetGlobalFloat(getShaderValue(newProfile.globalStaticShaderFloats[num].parameter), newProfile.globalStaticShaderFloats[num].paramValue);
					}
				}
				if (newProfile.globalStaticShaderColors != null)
				{
					for (int num2 = 0; num2 < newProfile.globalStaticShaderColors.Length; num2++)
					{
						Shader.SetGlobalColor(getShaderValue(newProfile.globalStaticShaderColors[num2].parameter), newProfile.globalStaticShaderColors[num2].paramValue);
					}
				}
				yield return null;
			}
			currentProfile = newProfile;
			profileBlend = 0f;
			lastShaderFloats.Clear();
			if (newProfile.globalShaderFloats != null)
			{
				for (int num3 = 0; num3 < newProfile.globalShaderFloats.Length; num3++)
				{
					lastShaderFloats.Add(getShaderValue(newProfile.globalShaderFloats[num3].parameter));
				}
			}
			if (newProfile.animatedGlobalShaderFloats != null)
			{
				for (int num4 = 0; num4 < newProfile.animatedGlobalShaderFloats.Length; num4++)
				{
					lastShaderFloats.Add(getShaderValue(newProfile.animatedGlobalShaderFloats[num4].parameter));
				}
			}
			isBlending = false;
		}
	}

	private void Start()
	{
		timeOfDay = startingTimeOfDay;
		UpdateCycle();
		photonView = ((Component)this).GetComponent<PhotonView>();
		float num = (dayEnd - dayStart) / 24f;
		float num2 = 1f - num;
		dayNightRatio = num / num2;
	}

	[ConsoleCommand]
	public static void SetTimeOfDay(float timeToSet)
	{
		instance.setTimeOfDay(timeToSet);
	}

	public void setTimeOfDay(float timeToSet)
	{
		if (timeToSet > 48f)
		{
			timeOfDay = 48f;
		}
		timeOfDay = timeToSet;
	}

	private void Update()
	{
		HazeDebug = Shader.GetGlobalFloat(getShaderValue(ShaderParams.AirDistortion));
		RimFresnelDebug = Shader.GetGlobalFloat(getShaderValue(ShaderParams.RimFresnel));
		LavaAlphaDebug = Shader.GetGlobalFloat(getShaderValue(ShaderParams.LavaAlpha));
		BandFogDebug = Shader.GetGlobalFloat(getShaderValue(ShaderParams.BandFog));
		SunSizeDebug = Shader.GetGlobalFloat(getShaderValue(ShaderParams.SunSize));
		timeOfDay += 1f / (dayLengthInMinutes * 60f) * Time.deltaTime * 24f;
		if (timeOfDay > 24f)
		{
			timeOfDay -= 24f;
			passedMidnight = true;
		}
		if (passedMidnight && timeOfDay >= 5.5f)
		{
			dayCount++;
			passedMidnight = false;
		}
		if (PhotonNetwork.IsMasterClient && Object.op_Implicit((Object)(object)GameUtils.instance) && !GameUtils.instance.m_inAirport)
		{
			syncTimer += Time.deltaTime;
			if (syncTimer > 5f)
			{
				photonView.RPC("RPCA_SyncTime", (RpcTarget)0, new object[2] { dayCount, timeOfDay });
				syncTimer = 0f;
			}
		}
		UpdateCycle();
	}

	public string DayCountString()
	{
		return LocalizedText.GetText("DAY").Replace("#", IntToNumberWord(instance.dayCount) ?? "");
	}

	public string TimeOfDayString()
	{
		if (timeOfDay >= 23.5f)
		{
			return "night";
		}
		if (timeOfDay >= 17.5f)
		{
			return "evening";
		}
		if (timeOfDay >= 11.5f)
		{
			return "afternoon";
		}
		if (timeOfDay >= 5.5f)
		{
			return "morning";
		}
		return "night";
	}

	private static string IntToNumberWord(int x)
	{
		return x switch
		{
			1 => LocalizedText.GetText("One"), 
			2 => LocalizedText.GetText("Two"), 
			3 => LocalizedText.GetText("Three"), 
			4 => LocalizedText.GetText("Four"), 
			5 => LocalizedText.GetText("Five"), 
			6 => LocalizedText.GetText("Six"), 
			7 => LocalizedText.GetText("Seven"), 
			8 => LocalizedText.GetText("Eight"), 
			9 => LocalizedText.GetText("Nine"), 
			10 => LocalizedText.GetText("Ten"), 
			_ => x.ToString() ?? "", 
		};
	}

	public string FloatToTimeString(float time)
	{
		time = Mathf.Clamp(time, 0f, 24f);
		int num = Mathf.FloorToInt(time);
		int num2 = Mathf.FloorToInt((time - (float)num) * 60f);
		string arg = ((num < 12) ? "AM" : "PM");
		int num3 = ((num % 12 == 0) ? 12 : (num % 12));
		return $"{num3:D2}:{num2:D2} {arg}";
	}

	[PunRPC]
	public void RPCA_SyncTime(int day, float time)
	{
		dayCount = day;
		timeOfDay = time;
	}

	private void OnValidate()
	{
		UpdateCycle();
	}

	public void UpdateCycle()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		_ = Application.isPlaying;
		float num = timeOfDayNormalized;
		Vector3 val = highNoonRotation + new Vector3(0f, 0f, angleOffsetZ.Evaluate(num));
		float num2 = num;
		if (isDay < 0.5f)
		{
			if (num2 > dayEnd / 24f)
			{
				num2 = dayEnd / 24f - (num2 - dayEnd / 24f) * dayNightRatio;
			}
			else if (num2 < dayStart / 24f)
			{
				num2 = dayStart / 24f + (dayStart / 24f - num2) * dayNightRatio;
			}
		}
		Vector3 val2 = new Vector3((num2 * rotDir - 0.5f) * 360f, 0f, 0f);
		((Component)earth).transform.rotation = Quaternion.Euler(val) * Quaternion.Euler(val2);
		Color val3 = Color.Lerp(Color.Lerp(currentProfile.sunGradient.Evaluate(num), newProfile.sunGradient.Evaluate(num), profileBlend), specialSunColor, specialDaySunBlend);
		Color val4 = Color.Lerp(Color.Lerp(currentProfile.skyTopGradient.Evaluate(num), newProfile.skyTopGradient.Evaluate(num), profileBlend), specialTopColor, specialDaySkyBlend);
		Color val5 = Color.Lerp(Color.Lerp(currentProfile.skyMidGradient.Evaluate(num), newProfile.skyMidGradient.Evaluate(num), profileBlend), specialMidColor, specialDaySkyBlend);
		Color val6 = Color.Lerp(Color.Lerp(currentProfile.skyBottomGradient.Evaluate(num), newProfile.skyBottomGradient.Evaluate(num), profileBlend), specialBottomColor, specialDaySkyBlend);
		Shader.SetGlobalColor(SkyTopColor, val4);
		Shader.SetGlobalColor(SkyMidColor, val5);
		Shader.SetGlobalColor(SkyBottomColor, val6);
		Shader.SetGlobalFloat(TIMEOFDAY, num);
		Shader.SetGlobalFloat(Name, isDay);
		Shader.SetGlobalFloat(FOG, Mathf.Lerp(currentProfile.fogGradient.Evaluate(num).r, newProfile.fogGradient.Evaluate(num).r, profileBlend));
		sun.color = val3;
		moon.color = val3;
		if (!isBlending && currentProfile.animatedGlobalShaderFloats != null)
		{
			for (int i = 0; i < currentProfile.animatedGlobalShaderFloats.Length; i++)
			{
				Shader.SetGlobalFloat(getShaderValue(currentProfile.animatedGlobalShaderFloats[i].parameter), currentProfile.animatedGlobalShaderFloats[i].paramValue.Evaluate(num));
			}
		}
		float num3 = 0f - (snowstormWindFactor * 1.75f + rainstormWindFactor * 1.25f);
		float num4 = Mathf.Lerp(currentProfile.sunIntensity, newProfile.sunIntensity, profileBlend);
		sun.intensity = Mathf.Max(0.015f, (val3.a * 2f - 1f) * 0.5f * num4 + num3);
		float num5 = Mathf.Lerp(currentProfile.sunIntensity, newProfile.sunIntensity, profileBlend);
		moon.intensity = Mathf.Max(0.015f, (1f - val3.a * 2f) * 0.5f * num5 + num3);
		lensFlare.intensity = (val3.a - 0.5f) * 2f * lensFlareStr + num3;
		if (specialDaySunBlend < 0.5f)
		{
			if (val3.a < 0.5f)
			{
				((Behaviour)sun).enabled = false;
				((Behaviour)moon).enabled = true;
				Shader.SetGlobalInt(IsDayReal, 0);
			}
			else
			{
				((Behaviour)moon).enabled = false;
				((Behaviour)sun).enabled = true;
				Shader.SetGlobalInt(IsDayReal, 1);
			}
		}
		else
		{
			((Behaviour)moon).enabled = false;
			((Behaviour)sun).enabled = false;
		}
		sun.shadowStrength = math.saturate(num4);
	}

	private void OnDisable()
	{
		for (int i = 0; i < allShaderFloats.Count; i++)
		{
			Shader.SetGlobalFloat(allShaderFloats[i], 0f);
		}
	}

	private void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.green;
		Gizmos.DrawLine(((Component)earth).transform.position, ((Component)sun).transform.position);
	}
}
