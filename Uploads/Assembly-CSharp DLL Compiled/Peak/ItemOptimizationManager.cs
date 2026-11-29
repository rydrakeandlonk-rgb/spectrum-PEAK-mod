using System.Collections.Generic;
using UnityEngine;

namespace Peak;

public class ItemOptimizationManager : MonoBehaviour
{
	private class ItemOptimizationData
	{
		public Item item;

		public Breakable breakable;

		public bool hasBreakable;

		public ItemImpactSFX impactSFX;

		public bool hasImpactSFX;

		internal bool scriptsActive = true;

		public ItemOptimizationData(Item item)
		{
			this.item = item;
			hasBreakable = ((Component)item).TryGetComponent<Breakable>(ref breakable);
			hasImpactSFX = ((Component)item).TryGetComponent<ItemImpactSFX>(ref impactSFX);
			scriptsActive = true;
		}
	}

	private static Dictionary<Item, ItemOptimizationData> ITEM_DATA_LIST = new Dictionary<Item, ItemOptimizationData>();

	private static List<GenericOptimizer> GENERIC_LIST = new List<GenericOptimizer>();

	public static void ClearSceneData()
	{
		ITEM_DATA_LIST.Clear();
		GENERIC_LIST.Clear();
	}

	public static void RegisterItem(Item item)
	{
		ITEM_DATA_LIST.Add(item, new ItemOptimizationData(item));
	}

	public static void DeregisterItem(Item item)
	{
		ITEM_DATA_LIST.Remove(item);
	}

	public static void RegisterGeneric(GenericOptimizer optimizer)
	{
		GENERIC_LIST.Add(optimizer);
	}

	public static void DeregisterGeneric(GenericOptimizer optimizer)
	{
		GENERIC_LIST.Remove(optimizer);
	}

	public void Update()
	{
		foreach (KeyValuePair<Item, ItemOptimizationData> item in ITEM_DATA_LIST)
		{
			UpdateItemActivity(item.Value);
			UpdateItemScriptEnabled(item.Value);
		}
		foreach (GenericOptimizer item2 in GENERIC_LIST)
		{
			item2.UpdateOptimization();
		}
	}

	private void UpdateItemActivity(ItemOptimizationData itemData)
	{
		if (itemData.item.itemState == ItemState.Held)
		{
			itemData.item.WasActive();
		}
		else
		{
			itemData.item.UpdateEntryInActiveList();
		}
	}

	private void UpdateItemScriptEnabled(ItemOptimizationData itemData)
	{
		bool scriptsActive = itemData.scriptsActive;
		if (itemData.item.rig.isKinematic && itemData.item.itemState == ItemState.Ground)
		{
			itemData.scriptsActive = false;
		}
		else
		{
			itemData.scriptsActive = true;
		}
		if (scriptsActive != itemData.scriptsActive)
		{
			((Behaviour)itemData.item).enabled = itemData.scriptsActive;
			((Behaviour)itemData.item.physicsSyncer).enabled = itemData.scriptsActive;
			if (itemData.hasBreakable)
			{
				((Behaviour)itemData.breakable).enabled = itemData.scriptsActive;
			}
			if (itemData.hasImpactSFX)
			{
				((Behaviour)itemData.impactSFX).enabled = itemData.scriptsActive;
			}
		}
	}
}
