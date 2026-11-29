using System;
using Zorro.Core.Serizalization;

[Serializable]
public class BackpackData : DataEntryValue
{
	public const int slots = 4;

	public ItemSlot[] itemSlots = new ItemSlot[4];

	public float litRocketData = -1f;

	public override void Init()
	{
		base.Init();
		for (byte b = 0; b < itemSlots.Length; b++)
		{
			itemSlots[b] = new ItemSlot(b);
		}
	}

	public override void SerializeValue(BinarySerializer serializer)
	{
		new InventorySyncData(itemSlots, new BackpackSlot(4), new TemporaryItemSlot(250)).Serialize(serializer);
	}

	public override void DeserializeValue(BinaryDeserializer deserializer)
	{
		InventorySyncData inventorySyncData = default;
		inventorySyncData.Deserialize(deserializer);
		for (byte b = 0; b < 4; b++)
		{
			if (itemSlots[b] == null)
			{
				itemSlots[b] = new ItemSlot(b);
			}
			itemSlots[b].SetItem(ItemDatabase.TryGetItem(inventorySyncData.slots[b].ItemID, out var item) ? item : null, inventorySyncData.slots[b].Data);
		}
	}

	public void LightRocket(float time)
	{
		litRocketData = time;
	}

	public void AddItem(Item prefab, ItemInstanceData data, byte backpackSlotID)
	{
		if (data == null)
		{
			data = new ItemInstanceData(Guid.NewGuid());
			ItemInstanceDataHandler.AddInstanceData(data);
		}
		if (backpackSlotID < itemSlots.Length && itemSlots[backpackSlotID].IsEmpty())
		{
			itemSlots[backpackSlotID].SetItem(prefab, data);
		}
	}

	public bool HasFreeSlot()
	{
		for (int i = 0; i < itemSlots.Length; i++)
		{
			if (itemSlots[i].IsEmpty())
			{
				return true;
			}
		}
		return false;
	}

	public int FilledSlotCount()
	{
		int num = itemSlots.Length;
		for (int i = 0; i < itemSlots.Length; i++)
		{
			if (itemSlots[i].IsEmpty())
			{
				num--;
			}
		}
		return num;
	}

	public override string ToString()
	{
		string text = "Backpack: ";
		ItemSlot[] array = itemSlots;
		foreach (ItemSlot itemSlot in array)
		{
			if (itemSlot != null)
			{
				text = text + itemSlot.ToString() + ", " + Environment.NewLine;
			}
		}
		return text;
	}
}
