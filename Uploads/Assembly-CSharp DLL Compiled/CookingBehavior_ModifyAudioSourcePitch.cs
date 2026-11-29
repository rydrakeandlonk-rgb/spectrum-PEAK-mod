using System;
using UnityEngine;

[Serializable]
public class CookingBehavior_ModifyAudioSourcePitch : AdditionalCookingBehavior
{
	public float changePerCooking;

	public AudioSource source;

	protected override void TriggerBehaviour(int cookedAmount)
	{
		for (int i = 0; i < cookedAmount; i++)
		{
			AudioSource val = source;
			val.pitch += changePerCooking;
		}
	}
}
