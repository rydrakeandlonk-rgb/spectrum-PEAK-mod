using System;
using UnityEngine;

[Serializable]
public class SFX_Settings
{
	[Range(0f, 1f)]
	public float volume = 0.5f;

	[Range(0f, 1f)]
	[Tooltip("0.2 variation means random between 80% of specified volume and 100% of specified volume")]
	public float volume_Variation = 0.2f;

	public float pitch = 1f;

	[Range(0f, 1f)]
	[Tooltip("0.1 variation means random between 95% of specified volume and 105% of specified volume")]
	public float pitch_Variation = 0.1f;

	[Range(0f, 1f)]
	public float spatialBlend = 1f;

	[Range(0f, 1f)]
	public float dopplerLevel = 1f;

	public float range = 150f;

	public float cooldown = 0.02f;

	public int maxInstances_NOT_IMPLEMENTED = 5;
}
