using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class SFX_Player : MonoBehaviour
{
	[Serializable]
	public class SFX_Source
	{
		public AudioSource source;

		public bool isPlaying;

		public SoundEffectHandle handle;

		public SFX_Player player;

		public void StopPlaying()
		{
			if (isPlaying)
			{
				if (handle.corutine != null)
				{
					((MonoBehaviour)player).StopCoroutine(handle.corutine);
				}
				player.OnStopped(handle);
				source.Stop();
				isPlaying = false;
				handle.source = null;
				handle = null;
			}
		}

		public void StartPlaying(SoundEffectHandle setHandle)
		{
			if (!isPlaying)
			{
				player.OnPlayed(setHandle);
				source.Play();
				isPlaying = true;
				handle = setHandle;
				handle.source = this;
			}
		}
	}

	public class SoundEffectHandle
	{
		public Coroutine corutine;

		public SFX_Source source;

		public void Init(Coroutine c)
		{
			corutine = c;
		}
	}

	public AudioMixerGroup defaultMixerGroup;

	private GameObject defaultSource;

	public List<SFX_Source> sources = new List<SFX_Source>();

	private List<SoundEffectHandle> currentlyPlayed = new List<SoundEffectHandle>();

	public static SFX_Player instance;

	private int nrOfSoundsPlayed;

	private void Start()
	{
		defaultSource = ((Component)((Component)this).GetComponentInChildren<AudioSource>()).gameObject;
		instance = this;
		for (int i = 0; i < 20; i++)
		{
			CreateNewSource();
		}
	}

	public SoundEffectHandle PlaySFX(SFX_Instance SFX, Vector3 position, Transform followTransform = null, SFX_Settings overrideSettings = null, float volumeMultiplier = 1f, bool loop = false)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)SFX == (Object)null)
		{
			return null;
		}
		if (SFX.clips.Length == 0)
		{
			return null;
		}
		if (!SFX.ReadyToPlay())
		{
			return null;
		}
		if (SFX.settings.spatialBlend > 0f && Vector3.Distance(((Component)MainCamera.instance).transform.position, position) > SFX.settings.range)
		{
			return null;
		}
		if (nrOfSoundsPlayed + 1 >= AudioSettings.GetConfiguration().numRealVoices)
		{
			StopOldest();
		}
		SFX.OnPlayed();
		SoundEffectHandle soundEffectHandle = new SoundEffectHandle();
		soundEffectHandle.Init(((MonoBehaviour)this).StartCoroutine(IPlaySFX(SFX, position, followTransform, overrideSettings, volumeMultiplier, loop, soundEffectHandle)));
		return soundEffectHandle;
	}

	private void StopOldest()
	{
		currentlyPlayed[0].source.StopPlaying();
	}

	private IEnumerator IPlaySFX(SFX_Instance SFX, Vector3 position, Transform followTransform, SFX_Settings overrideSettings, float volumeMultiplier, bool loop, SoundEffectHandle handle)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		SFX_Source source = GetAvailibleSource();
		AudioClip clip = SFX.GetClip();
		if ((Object)(object)clip == (Object)null)
		{
			yield break;
		}
		SFX_Settings settings = SFX.settings;
		if (overrideSettings != null)
		{
			settings = overrideSettings;
		}
		float c = 0f;
		float t = clip.length;
		source.source.clip = clip;
		((Component)source.source).transform.position = position;
		source.source.volume = settings.volume * Random.Range(1f - settings.volume_Variation, 1f) * volumeMultiplier;
		source.source.pitch = settings.pitch + Random.Range((0f - settings.pitch_Variation) * 0.5f, settings.pitch_Variation * 0.5f);
		source.source.maxDistance = settings.range;
		source.source.spatialBlend = settings.spatialBlend;
		source.source.dopplerLevel = settings.dopplerLevel;
		source.source.loop = loop;
		source.source.outputAudioMixerGroup = defaultMixerGroup;
		Vector3 relativePos = Vector3.zero;
		if (Object.op_Implicit((Object)(object)followTransform))
		{
			relativePos = followTransform.InverseTransformPoint(position);
		}
		source.StartPlaying(handle);
		while ((c < t) | loop)
		{
			c += Time.deltaTime * settings.pitch;
			if (Object.op_Implicit((Object)(object)followTransform))
			{
				((Component)source.source).transform.position = followTransform.TransformPoint(relativePos);
			}
			yield return null;
		}
		source.StopPlaying();
	}

	private SFX_Source GetAvailibleSource()
	{
		for (int i = 0; i < sources.Count; i++)
		{
			if (!sources[i].isPlaying)
			{
				return sources[i];
			}
		}
		return CreateNewSource();
	}

	private SFX_Source CreateNewSource()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		SFX_Source sFX_Source = new SFX_Source();
		GameObject val = Object.Instantiate<GameObject>(defaultSource, ((Component)this).transform.position, ((Component)this).transform.rotation, ((Component)this).transform);
		sFX_Source.source = val.GetComponent<AudioSource>();
		sFX_Source.player = this;
		sources.Add(sFX_Source);
		return sFX_Source;
	}

	private void OnPlayed(SoundEffectHandle handle)
	{
		nrOfSoundsPlayed++;
		currentlyPlayed.Add(handle);
	}

	private void OnStopped(SoundEffectHandle handle)
	{
		nrOfSoundsPlayed--;
		currentlyPlayed.Remove(handle);
	}

	public static void StopPlaying(SoundEffectHandle handle, float fadeTime = 0f)
	{
		SFX_Source sFXSourceFromHandle = GetSFXSourceFromHandle(handle);
		if (sFXSourceFromHandle != null)
		{
			if (fadeTime == 0f)
			{
				sFXSourceFromHandle.StopPlaying();
			}
			else
			{
				((MonoBehaviour)instance).StartCoroutine(FadeOut(sFXSourceFromHandle, fadeTime));
			}
		}
	}

	private static IEnumerator FadeOut(SFX_Source source, float fadeTime)
	{
		float c = 0f;
		float startVolume = source.source.volume;
		while (c < fadeTime)
		{
			c += Time.deltaTime;
			source.source.volume = Mathf.Lerp(startVolume, 0f, c / fadeTime);
			yield return null;
		}
		source.StopPlaying();
	}

	private static SFX_Source GetSFXSourceFromHandle(SoundEffectHandle handle)
	{
		foreach (SFX_Source source in instance.sources)
		{
			if (source.handle == handle)
			{
				return source;
			}
		}
		return null;
	}
}
