using System.Collections.Generic;
using UnityEngine;

public class BingBongMouth : MonoBehaviour
{
	public AudioSource audioSource;

	public Animator animator;

	public string animValue;

	public AnimationCurve curveMap;

	public float maxMouthOpen;

	public bool isPlaying;

	public bool canPlay;

	public Action_AskBingBong action;

	public float timeOffset = 0.25f;

	private float maxTime;

	private float time;

	private float lerpedMouthVal;

	public float timeMultiplier = 1.5f;

	private void Start()
	{
		action.OnAsk += SampleAudioClip;
	}

	public void SampleAudioClip(AudioClip clip)
	{
		float[] array = new float[clip.samples * clip.channels];
		clip.GetData(array, 0);
		List<float> list = new List<float>();
		int num = clip.frequency / 30;
		for (int i = 0; i < array.Length; i += num)
		{
			float num2 = 0f;
			for (int j = 0; j < num && i + j < array.Length; j++)
			{
				num2 += Mathf.Abs(array[i + j]);
			}
			list.Add(num2 / (float)num);
		}
		CreateCurveMap(list);
	}

	public void CreateCurveMap(List<float> samples)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		curveMap = new AnimationCurve();
		for (int i = 0; i < samples.Count; i++)
		{
			float num = (float)i / 30f;
			float num2 = samples[i];
			curveMap.AddKey(num, num2);
		}
		maxTime = (float)(samples.Count - 1) / 30f;
		canPlay = true;
		time = timeOffset;
	}

	private void Update()
	{
		if (canPlay)
		{
			time += Time.deltaTime * timeMultiplier * audioSource.pitch;
			float num = curveMap.Evaluate(time) * maxMouthOpen;
			lerpedMouthVal = Mathf.Lerp(lerpedMouthVal, num, Time.deltaTime * 25f);
			animator.SetFloat(animValue, lerpedMouthVal);
			if (time > maxTime)
			{
				canPlay = false;
				time = timeOffset;
				lerpedMouthVal = 0f;
			}
		}
	}
}
