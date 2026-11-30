using UnityEngine;

[CreateAssetMenu(fileName = "SoundEffectInstance", menuName = "Landfall/SoundEffectInstance")]
public class SFX_Instance : ScriptableObject
{
	public AudioClip[] clips;

	public SFX_Settings settings;

	internal float lastTimePlayed;

	public AudioClip GetClip()
	{
		return clips[Random.Range(0, clips.Length)];
	}

	public void Play(Vector3 pos = default(Vector3))
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SFX_Player.instance.PlaySFX(this, pos);
	}

	public void Play(Vector3 position, Transform follow)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SFX_Player.instance.PlaySFX(this, position, follow);
	}

	public void PlayFromSource(Vector3 position, AudioSource source)
	{
		if (source.isPlaying)
		{
			source.Stop();
		}
		source.clip = GetClip();
		source.volume = GetVolume();
		source.volume = GetPitch();
		source.spatialBlend = settings.spatialBlend;
		source.dopplerLevel = settings.dopplerLevel;
		source.Play();
	}

	internal void OnPlayed()
	{
		lastTimePlayed = Time.unscaledTime;
	}

	internal bool ReadyToPlay()
	{
		if (lastTimePlayed > Time.unscaledTime + settings.cooldown)
		{
			return true;
		}
		return lastTimePlayed + settings.cooldown < Time.unscaledTime;
	}

	private float GetVolume()
	{
		return settings.volume * (1f - Random.Range(0f, settings.volume_Variation));
	}

	private float GetPitch()
	{
		return settings.pitch + Random.Range((0f - settings.pitch_Variation) * 0.5f, settings.pitch_Variation * 0.5f);
	}
}
