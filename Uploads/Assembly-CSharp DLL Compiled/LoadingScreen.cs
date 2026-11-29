using System;
using System.Collections;
using Photon.Pun;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Audio;
using Zorro.Core;

public class LoadingScreen : MonoBehaviour
{
	public enum LoadingScreenType
	{
		Basic,
		Plane,
		White,
		WhiteInstant,
		PhotonDriven
	}

	public AnimationCurve FadeOutAudioCurve;

	public AnimationCurve FadeInAudioCurve;

	public AudioMixer Mixer;

	public CanvasGroup group;

	public Canvas canvas;

	private Animator anim;

	public float loadStartYieldTime = 1.5f;

	protected IEnumerator currentProcess;

	private bool runningProcess;

	private void Awake()
	{
		((Behaviour)canvas).enabled = false;
		anim = ((Component)this).GetComponent<Animator>();
		((Component)this).transform.SetParent((Transform)null, true);
		Object.DontDestroyOnLoad((Object)(object)((Component)this).gameObject);
	}

	public virtual IEnumerator LoadingRoutine(Action runAfter, IEnumerator[] processList)
	{
		((Behaviour)canvas).enabled = true;
		group.blocksRaycasts = true;
		float num = 0f;
		if (FadeOutAudioCurve != null && FadeOutAudioCurve.keys.Length != 0)
		{
			num = AnimationCurveExtensions.GetEndTime(FadeOutAudioCurve);
		}
		float extraLoadTime = loadStartYieldTime - num;
		if (FadeOutAudioCurve != null && FadeOutAudioCurve.keys.Length != 0)
		{
			yield return AnimationCurveExtensions.YieldForCurve(FadeOutAudioCurve, (Action<float>)((float f) =>
			{
				if ((Object)(object)Mixer != (Object)null)
				{
					Mixer.SetFloat("LoadingFade", math.remap(0f, 1f, -80f, 0f, f));
				}
			}), true, 1f);
		}
		if (extraLoadTime > 0f)
		{
			yield return (object)new WaitForSecondsRealtime(extraLoadTime);
		}
		for (int processIndex = 0; processIndex < processList.Length; processIndex++)
		{
			currentProcess = processList[processIndex];
			((MonoBehaviour)this).StartCoroutine(RunProcess(currentProcess));
			while (runningProcess)
			{
				yield return null;
			}
		}
		if (!PhotonNetwork.IsMessageQueueRunning)
		{
			PhotonNetwork.IsMessageQueueRunning = true;
		}
		runAfter?.Invoke();
		anim.SetTrigger("Finish");
		group.blocksRaycasts = false;
		if (FadeInAudioCurve != null && FadeInAudioCurve.keys.Length != 0)
		{
			yield return AnimationCurveExtensions.YieldForCurve(FadeInAudioCurve, (Action<float>)((float f) =>
			{
				if ((Object)(object)Mixer != (Object)null)
				{
					Mixer.SetFloat("LoadingFade", math.remap(0f, 1f, -80f, 0f, f));
				}
			}), true, 1f);
		}
		Object.Destroy((Object)(object)((Component)this).gameObject, 6f);
	}

	private IEnumerator RunProcess(IEnumerator process)
	{
		runningProcess = true;
		yield return ((MonoBehaviour)this).StartCoroutine(process);
		runningProcess = false;
	}
}
