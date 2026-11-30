using System.Collections;
using System.Collections.Generic;
using Photon.Realtime;
using UnityEngine;

public class MushroomManager : LevelGenStep
{
	public static MushroomManager instance;

	public const int MAX_MUSHROOM_EFFECTS = 10;

	public int[] mushroomEffects = new int[10];

	public int[] mushroomStamAmt = new int[10];

	public int minGoodEffects = 1;

	public int minBadEffects = 1;

	public void Awake()
	{
		instance = this;
	}

	private void GenerateEffectList()
	{
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		List<int> list3 = new List<int>();
		List<int> list4 = new List<int>();
		List<int> list5 = new List<int>();
		int num = minGoodEffects;
		int num2 = minBadEffects;
		for (int i = 0; i < 10; i++)
		{
			list.Add(i);
			if (Extensions.Contains(Action_RandomMushroomEffect.GoodEffects, i))
			{
				list2.Add(i);
			}
			if (Extensions.Contains(Action_RandomMushroomEffect.BadEffects, i))
			{
				list3.Add(i);
			}
		}
		while (list.Count > 0)
		{
			int item;
			if (num > 0)
			{
				int index = Random.Range(0, list2.Count);
				item = list2[index];
				num--;
			}
			else if (num2 > 0)
			{
				int index = Random.Range(0, list3.Count);
				item = list3[index];
				num2--;
			}
			else
			{
				int index = Random.Range(0, list.Count);
				item = list[index];
			}
			list4.Add(item);
			list5.Add(Random.Range(0, 4));
			list.Remove(item);
			list2.Remove(item);
			list3.Remove(item);
		}
		mushroomEffects = list4.ToArray();
		mushroomStamAmt = list5.ToArray();
	}

	public override void ExecuteImmediately()
	{
		GenerateEffectList();
	}

	public override IEnumerator Execute()
	{
		GenerateEffectList();
		yield break;
	}

	public override void Clear()
	{
	}
}
