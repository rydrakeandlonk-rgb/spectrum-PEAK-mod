using System;
using System.Collections.Generic;
using UnityEngine;
using Zorro.Core;

public class Customization : Singleton<Customization>
{
	public enum Type
	{
		Skin = 0,
		Accessory = 10,
		Eyes = 20,
		Mouth = 30,
		Fit = 40,
		Hat = 50,
		Sash = 60,
		Medal = 70
	}

	public CustomizationOption[] skins;

	public CustomizationOption[] accessories;

	public CustomizationOption[] eyes;

	public CustomizationOption[] mouths;

	public CustomizationOption[] fits;

	public CustomizationOption[] hats;

	public CustomizationOption[] sashes;

	public CustomizationOption[] medals;

	public CustomizationOption goatHat;

	public CustomizationOption crownHat;

	public CustomizationOption ascendantMedal;

	public List<CustomizationOption> TryGetUnlockedCosmetics(BadgeData badge)
	{
		bool flag = false;
		List<CustomizationOption> list = new List<CustomizationOption>();
		foreach (Type value in Enum.GetValues(typeof(Type)))
		{
			CustomizationOption[] list2 = GetList(value);
			foreach (CustomizationOption customizationOption in list2)
			{
				if ((Object)(object)customizationOption == (Object)null || customizationOption.requiredAchievement == ACHIEVEMENTTYPE.NONE || customizationOption.requiredAchievement != badge.linkedAchievement)
				{
					continue;
				}
				if (customizationOption.type == Type.Fit)
				{
					if (flag)
					{
						continue;
					}
					flag = true;
				}
				list.Add(customizationOption);
			}
		}
		return list;
	}

	public CustomizationOption[] GetList(Type type)
	{
		return type switch
		{
			Type.Skin => skins, 
			Type.Accessory => accessories, 
			Type.Eyes => eyes, 
			Type.Mouth => mouths, 
			Type.Fit => fits, 
			Type.Hat => hats, 
			Type.Sash => sashes, 
			Type.Medal => medals, 
			_ => skins, 
		};
	}

	public int GetRandomUnlockedIndex(Type type)
	{
		CustomizationOption[] list = GetList(type);
		List<int> list2 = new List<int>();
		for (int i = 0; i < list.Length; i++)
		{
			if (!list[i].IsLocked)
			{
				list2.Add(i);
			}
		}
		if (list2.Count <= 0)
		{
			return 0;
		}
		return list2[Random.Range(0, list2.Count)];
	}
}
