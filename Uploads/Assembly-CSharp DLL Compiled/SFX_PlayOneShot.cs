using System;
using System.Collections;
using UnityEngine;

public class SFX_PlayOneShot : MonoBehaviour
{
	public Action beforePlayAction;

	public Action afterPlayAction;

	public bool playOnStart;

	public bool playOnEnable;

	public bool followTransform = true;

	public bool stopOnDisable;

	public SFX_Instance sfx;

	public SFX_Instance[] sfxs;

	private SFX_Player.SoundEffectHandle handle;

	public void Start()
	{
		if (playOnStart)
		{
			Play();
		}
	}

	public void OnEnable()
	{
		if (playOnEnable)
		{
			((MonoBehaviour)this).StartCoroutine(PlayAfterAnim());
		}
		IEnumerator PlayAfterAnim()
		{
			yield return (object)new WaitForEndOfFrame();
			Play();
		}
	}

	public void OnDisable()
	{
		if (stopOnDisable && handle != null && handle.source != null)
		{
			handle.source.StopPlaying();
		}
	}

	public void Play()
	{
		PlayOneShot();
	}

	public void PlayOneShot()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		beforePlayAction?.Invoke();
		if ((Object)(object)sfx != (Object)null)
		{
			handle = SFX_Player.instance.PlaySFX(sfx, ((Component)this).transform.position, followTransform ? ((Component)this).transform : null);
		}
		for (int i = 0; i < sfxs.Length; i++)
		{
			SFX_Player.instance.PlaySFX(sfxs[i], ((Component)this).transform.position, followTransform ? ((Component)this).transform : null);
		}
		afterPlayAction?.Invoke();
	}
}
