using UnityEngine;

namespace Peak.SFX;

[RequireComponent(typeof(SFX_PlayOneShot))]
public class PlayOneShotRandomInterval : MonoBehaviour
{
	[SerializeField]
	[Min(0f)]
	private float minInterval;

	[SerializeField]
	private float maxInterval;

	[SerializeField]
	private AnimationCurve samplingCurve;

	private float _timeNextPlay;

	private SFX_PlayOneShot _sfx;

	private float RandomInterval => Mathf.Lerp(minInterval, maxInterval, samplingCurve.Evaluate(Random.value));

	private void OnValidate()
	{
		maxInterval = Mathf.Max(minInterval, maxInterval);
	}

	private void Start()
	{
		_timeNextPlay = Time.time + RandomInterval;
	}

	private void Update()
	{
		if (!(Time.time < _timeNextPlay))
		{
			_sfx.Play();
			_timeNextPlay = Time.time + RandomInterval;
		}
	}
}
