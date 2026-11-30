using UnityEngine;

public class StormAudio : MonoBehaviour
{
	public AmbienceAudio aM;

	public AudioLoop loopStorm;

	public AudioLoop loopWind;

	public AudioLowPassFilter lPStorm;

	public AudioLoop loopRainHeavy;

	public AudioLoop loopRainSoft;

	public StormVisual stormVisual;

	public StormVisual rainVisual;

	public StormVisual windVisual;

	public float stormVolume = 0.25f;

	public float windVolume = 0.35f;

	public float rainVolume = 0.25f;

	private void Start()
	{
		GameObject val = GameObject.FindGameObjectWithTag("Storm");
		GameObject val2 = GameObject.FindGameObjectWithTag("Rain");
		GameObject val3 = GameObject.FindGameObjectWithTag("Wind");
		if (Object.op_Implicit((Object)(object)val))
		{
			stormVisual = val.GetComponent<StormVisual>();
		}
		if (Object.op_Implicit((Object)(object)val2))
		{
			rainVisual = val2.GetComponent<StormVisual>();
		}
		if (Object.op_Implicit((Object)(object)val3))
		{
			windVisual = val3.GetComponent<StormVisual>();
		}
	}

	private void Update()
	{
		if (Object.op_Implicit((Object)(object)stormVisual))
		{
			StormPlay(stormVisual, loopStorm, lPStorm, stormVolume);
		}
		if (Object.op_Implicit((Object)(object)windVisual))
		{
			StormPlay(windVisual, loopWind, lPStorm, rainVolume);
		}
		RainPlay();
	}

	private void RainPlay()
	{
		loopRainHeavy.volume = Mathf.Lerp(loopRainHeavy.volume, 0f, Time.deltaTime * 0.25f);
		loopRainSoft.volume = Mathf.Lerp(loopRainSoft.volume, 0f, Time.deltaTime * 0.05f);
		if (!Object.op_Implicit((Object)(object)rainVisual))
		{
			return;
		}
		if (!rainVisual.observedPlayerInWindZone)
		{
			loopRainHeavy.volume = Mathf.Lerp(loopRainHeavy.volume, 0f, Time.deltaTime * 0.25f);
			loopRainSoft.volume = Mathf.Lerp(loopRainSoft.volume, 0f, Time.deltaTime * 0.05f);
		}
		if (rainVisual.observedPlayerInWindZone && Object.op_Implicit((Object)(object)aM))
		{
			if (aM.obstruction < 0.6f)
			{
				loopRainHeavy.volume = Mathf.Lerp(loopRainHeavy.volume, 0.25f, Time.deltaTime * 2f);
				loopRainSoft.volume = Mathf.Lerp(loopRainSoft.volume, 0.005f, Time.deltaTime * 2f);
			}
			if (aM.obstruction >= 0.6f)
			{
				loopRainHeavy.volume = Mathf.Lerp(loopRainHeavy.volume, 0.15f, Time.deltaTime * 2f);
				loopRainSoft.volume = Mathf.Lerp(loopRainSoft.volume, rainVolume, Time.deltaTime * 2f);
			}
		}
	}

	private void StormPlay(StormVisual sV, AudioLoop aL, AudioLowPassFilter lFilter, float volume)
	{
		if (!Object.op_Implicit((Object)(object)sV) || !Object.op_Implicit((Object)(object)aL) || !Object.op_Implicit((Object)(object)lFilter))
		{
			return;
		}
		if (!sV.observedPlayerInWindZone)
		{
			aL.volume = Mathf.Lerp(aL.volume, 0f, Time.deltaTime * 0.25f);
			aL.pitch = Mathf.Lerp(aL.pitch, 0.25f, Time.deltaTime * 0.25f);
			lFilter.cutoffFrequency = Mathf.Lerp(lFilter.cutoffFrequency, 8000f, Time.deltaTime * 1f);
			return;
		}
		aL.pitch = Mathf.Lerp(aL.pitch, 1f, Time.deltaTime * 0.5f);
		if (aM.obstruction >= 0.6f)
		{
			lFilter.cutoffFrequency = Mathf.Lerp(lFilter.cutoffFrequency, 500f, Time.deltaTime * 0.25f);
			aL.volume = Mathf.Lerp(aL.volume, 0.05f, Time.deltaTime * 0.5f);
		}
		else
		{
			lFilter.cutoffFrequency = Mathf.Lerp(lFilter.cutoffFrequency, 8000f, Time.deltaTime * 1f);
			aL.volume = Mathf.Lerp(aL.volume, volume, Time.deltaTime * 0.5f);
		}
	}
}
