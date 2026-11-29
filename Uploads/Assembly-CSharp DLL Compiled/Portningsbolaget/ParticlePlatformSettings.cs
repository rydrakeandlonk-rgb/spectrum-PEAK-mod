using System;
using UnityEngine;

namespace Portningsbolaget;

[RequireComponent(typeof(ParticleSystem))]
public class ParticlePlatformSettings : MonoBehaviour
{
	[Serializable]
	public class ParticleSettings
	{
		public bool DisableParticles;

		public float DurationMultiplier = 1f;

		public float StartLifetimeMultiplier = 1f;

		public float StartSpeedMultiplier = 1f;

		public float StartSizeMultiplier = 1f;

		public float EmissionRateMultiplier = 1f;

		public float MaxParticlesMultiplier = 1f;

		public float VelocityOverLifetimeMultiplier = 1f;

		public ParticleSystemNoiseQuality NoiseQuality = (ParticleSystemNoiseQuality)1;

		public ParticleSettings()
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		}
	}

	private bool DisableParticles => false;

	private float DurationMultiplier => 1f;

	private float StartLifetimeMultiplier => 1f;

	private float StartSpeedMultiplier => 1f;

	private float StartSizeMultiplier => 1f;

	private float EmissionRateMultiplier => 1f;

	private float MaxParticlesMultiplier => 1f;

	private float VelocityOverLifetimeMultiplier => 1f;

	private ParticleSystemNoiseQuality NoiseQuality => (ParticleSystemNoiseQuality)1;

	private void Awake()
	{
	}

	private MinMaxCurve GetCurve(MinMaxCurve curve, float multiplier)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected I4, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		ParticleSystemCurveMode mode = curve.mode;
		switch ((int)mode)
		{
		case 0:
			curve.constant *= multiplier;
			break;
		case 3:
			curve.constantMin *= multiplier;
			curve.constantMax *= multiplier;
			break;
		case 1:
		case 2:
			curve.curveMultiplier *= multiplier;
			break;
		}
		return curve;
	}
}
