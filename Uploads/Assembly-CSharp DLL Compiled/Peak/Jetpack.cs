using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace Peak;

public class Jetpack : MonoBehaviour
{
	public ParticleSystem jetpackParticles;

	public ParticleSystem jetpackParticles2;

	private float _jetpackTime;

	private float _maxJetpackTime = 0.5f;

	public AudioSource jetpackLoop;

	private bool _active;

	public void ActivateJetpack()
	{
		if (!_active)
		{
			_active = true;
			jetpackParticles.Play();
			jetpackParticles2.Play();
			jetpackLoop.Play();
		}
		jetpackLoop.volume = 1f;
		_jetpackTime = _maxJetpackTime;
	}

	private void Update()
	{
		if (_active)
		{
			_jetpackTime -= Time.deltaTime;
			if (_jetpackTime <= 0f)
			{
				ForceStopJetpack();
			}
		}
	}

	public void ForceStopJetpack()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		if (!_active)
		{
			return;
		}
		jetpackParticles.Stop(true, (ParticleSystemStopBehavior)1);
		jetpackParticles2.Stop(true, (ParticleSystemStopBehavior)1);
		_active = false;
		TweenSettingsExtensions.OnComplete<TweenerCore<float, float, FloatOptions>>(DOTweenModuleAudio.DOFade(jetpackLoop, 0f, 0.25f), (TweenCallback)(() =>
		{
			if (!_active)
			{
				jetpackLoop.Stop();
			}
		}));
		_jetpackTime = 0f;
	}
}
