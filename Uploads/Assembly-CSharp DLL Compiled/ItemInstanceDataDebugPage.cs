using System;
using System.Collections.Generic;
using UnityEngine.UIElements;
using Zorro.Core.CLI;

public class ItemInstanceDataDebugPage : DebugPage
{
	private Dictionary<Guid, ItemInstanceDataUICell> m_spawnedCells = new Dictionary<Guid, ItemInstanceDataUICell>();

	private ScrollView ScrollView;

	public ItemInstanceDataDebugPage()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		ScrollView = new ScrollView();
		((VisualElement)this).Add((VisualElement)(object)ScrollView);
	}

	public override void Update()
	{
		((DebugPage)this).Update();
		List<ItemInstanceData> list = new List<ItemInstanceData>();
		foreach (Player allPlayer in PlayerHandler.GetAllPlayers())
		{
			ItemSlot[] itemSlots = allPlayer.itemSlots;
			foreach (ItemSlot itemSlot in itemSlots)
			{
				if (!itemSlot.IsEmpty())
				{
					list.Add(itemSlot.data);
				}
			}
		}
		foreach (ItemInstanceData item in list)
		{
			if (!m_spawnedCells.ContainsKey(item.guid) && (item.data.Count != 1 || !item.data.TryGetValue(DataEntryKey.ItemUses, out var value) || !(value is OptionableIntItemData { HasData: false })))
			{
				ItemInstanceDataUICell itemInstanceDataUICell = new ItemInstanceDataUICell(item);
				((VisualElement)ScrollView).Add((VisualElement)(object)itemInstanceDataUICell);
				m_spawnedCells.Add(item.guid, itemInstanceDataUICell);
			}
		}
		foreach (KeyValuePair<Guid, ItemInstanceDataUICell> spawnedCell in m_spawnedCells)
		{
			spawnedCell.Value.Update();
		}
	}
}
