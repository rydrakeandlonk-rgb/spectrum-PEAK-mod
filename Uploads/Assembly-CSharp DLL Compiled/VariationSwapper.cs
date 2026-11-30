using System;
using System.Linq;
using UnityEngine;

public class VariationSwapper : MonoBehaviour, IGenConfigStep
{
	[Serializable]
	public class Variation
	{
		public GameObject parent;

		public float chance = 1f;
	}

	public Variation[] Variations;

	public void EnableRandom()
	{
		float num = Variations.Sum((Variation variation2) => variation2.chance);
		float num2 = Random.Range(0f, num);
		GameObject parent = Variations.First().parent;
		float num3 = 0f;
		Variation[] variations = Variations;
		foreach (Variation variation in variations)
		{
			num3 += variation.chance;
			if (num2 < num3)
			{
				parent = variation.parent;
				break;
			}
		}
		if ((Object)(object)parent != (Object)null)
		{
			variations = Variations;
			for (int num4 = 0; num4 < variations.Length; num4++)
			{
				variations[num4].parent.SetActive(false);
			}
			parent.SetActive(true);
		}
	}

	public void RunStep()
	{
		EnableRandom();
	}
}
