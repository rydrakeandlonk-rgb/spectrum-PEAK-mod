using System.Collections.Generic;
using UnityEngine;

public class VariantObjectSelector : MonoBehaviour, IGenConfigStep
{
	public void RunStep()
	{
		SelectVariations();
	}

	public void SelectVariations()
	{
		VariantObject[] componentsInChildren = ((Component)this).GetComponentsInChildren<VariantObject>(true);
		List<VariantObject> list = new List<VariantObject>();
		List<VariantObject> list2 = new List<VariantObject>();
		List<VariantObject> list3 = new List<VariantObject>();
		List<VariantObject> list4 = new List<VariantObject>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			switch (componentsInChildren[i].group)
			{
			case VariantObject.Group.Default:
				if (componentsInChildren[i].spawnChance > 0f)
				{
					list.Add(componentsInChildren[i]);
				}
				break;
			case VariantObject.Group.One:
				if (componentsInChildren[i].spawnChance > 0f)
				{
					list2.Add(componentsInChildren[i]);
				}
				break;
			case VariantObject.Group.Two:
				if (componentsInChildren[i].spawnChance > 0f)
				{
					list3.Add(componentsInChildren[i]);
				}
				break;
			case VariantObject.Group.Three:
				if (componentsInChildren[i].spawnChance > 0f)
				{
					list4.Add(componentsInChildren[i]);
				}
				break;
			}
		}
		new List<VariantObject>().AddRange(componentsInChildren);
		List<VariantObject> list5 = new List<VariantObject>();
		if (list.Count > 0)
		{
			VariantObject randomVariant = GetRandomVariant(list);
			list5.Add(randomVariant);
			list.Remove(randomVariant);
		}
		if (list2.Count > 0)
		{
			VariantObject randomVariant2 = GetRandomVariant(list2);
			list5.Add(randomVariant2);
			list2.Remove(randomVariant2);
		}
		if (list3.Count > 0)
		{
			VariantObject randomVariant3 = GetRandomVariant(list3);
			list5.Add(randomVariant3);
			list3.Remove(randomVariant3);
		}
		if (list4.Count > 0)
		{
			VariantObject randomVariant4 = GetRandomVariant(list4);
			list5.Add(randomVariant4);
			list4.Remove(randomVariant4);
		}
		VariantObject[] array = componentsInChildren;
		for (int j = 0; j < array.Length; j++)
		{
			((Component)array[j]).gameObject.SetActive(false);
		}
		foreach (VariantObject item in list5)
		{
			((Component)item).gameObject.SetActive(true);
		}
	}

	private VariantObject GetRandomVariant(List<VariantObject> unPicked)
	{
		float num = 0f;
		foreach (VariantObject item in unPicked)
		{
			num += item.spawnChance;
		}
		float num2 = Random.Range(0f, num);
		foreach (VariantObject item2 in unPicked)
		{
			num2 -= item2.spawnChance;
			if (num2 <= 0f)
			{
				return item2;
			}
		}
		return null;
	}
}
