using System;
using UnityEngine;

[Serializable]
public class CookingBehavior_MessUpAudio : AdditionalCookingBehavior
{
	public AudioSource source;

	public float pitchReductionPerCooking;

	public float volumeReductionPerCooking;

	public int max;

	protected override void TriggerBehaviour(int cookedAmount)
	{
		if (cookedAmount <= max)
		{
			AudioSource val = source;
			val.pitch -= pitchReductionPerCooking;
			AudioSource val2 = source;
			val2.volume -= volumeReductionPerCooking;
		}
	}
}
