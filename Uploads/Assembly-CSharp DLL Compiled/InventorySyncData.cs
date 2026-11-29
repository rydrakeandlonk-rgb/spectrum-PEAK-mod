using System;
using UnityEngine;
using Zorro.Core.Serizalization;

public struct InventorySyncData : IBinarySerializable
{
	public struct SlotData : IBinarySerializable
	{
		public ushort ItemID;

		public ItemInstanceData Data;

		public void Serialize(BinarySerializer serializer)
		{
			serializer.WriteUshort(ItemID);
			if (ItemID != ushort.MaxValue)
			{
				serializer.WriteGuid(Data.guid);
				Data.Serialize(serializer);
			}
		}

		public void Deserialize(BinaryDeserializer deserializer)
		{
			ItemID = deserializer.ReadUShort();
			if (ItemID != ushort.MaxValue)
			{
				Guid guid = deserializer.ReadGuid();
				if (!ItemInstanceDataHandler.TryGetInstanceData(guid, out Data))
				{
					Data = new ItemInstanceData(guid);
					ItemInstanceDataHandler.AddInstanceData(Data);
				}
				Data.Deserialize(deserializer);
			}
		}
	}

	public byte slotCount;

	public SlotData[] slots;

	public SlotData tempSlot;

	public SlotData backpackSlot;

	public int backpackType;

	public ItemInstanceData backpackInstanceData;

	public InventorySyncData(ItemSlot[] itemSlots, BackpackSlot backpackSlot, ItemSlot tempSlot)
	{
		slotCount = (byte)itemSlots.Length;
		slots = new SlotData[itemSlots.Length];
		for (int i = 0; i < slotCount; i++)
		{
			ushort itemID = (((Object)(object)itemSlots[i].prefab == (Object)null) ? ushort.MaxValue : itemSlots[i].prefab.itemID);
			slots[i] = new SlotData
			{
				ItemID = itemID,
				Data = itemSlots[i].data
			};
		}
		this.tempSlot = new SlotData
		{
			ItemID = (((Object)(object)tempSlot.prefab == (Object)null) ? ushort.MaxValue : tempSlot.prefab.itemID),
			Data = tempSlot.data
		};
		this.backpackSlot = new SlotData
		{
			ItemID = (((Object)(object)backpackSlot.prefab == (Object)null) ? ushort.MaxValue : backpackSlot.prefab.itemID),
			Data = backpackSlot.data
		};
		backpackType = (int)backpackSlot.backpackType;
		backpackInstanceData = backpackSlot.data;
	}

	public void Serialize(BinarySerializer serializer)
	{
		serializer.WriteByte(slotCount);
		for (int i = 0; i < slotCount; i++)
		{
			slots[i].Serialize(serializer);
		}
		tempSlot.Serialize(serializer);
		backpackSlot.Serialize(serializer);
		serializer.WriteInt(backpackType);
		if (backpackType != 0)
		{
			if (backpackInstanceData == null)
			{
				backpackInstanceData = new ItemInstanceData(Guid.NewGuid());
				ItemInstanceDataHandler.AddInstanceData(backpackInstanceData);
			}
			serializer.WriteGuid(backpackInstanceData.guid);
			backpackInstanceData.Serialize(serializer);
		}
	}

	public void Deserialize(BinaryDeserializer deserializer)
	{
		slotCount = deserializer.ReadByte();
		slots = new SlotData[slotCount];
		tempSlot = default;
		backpackSlot = default;
		for (int i = 0; i < slotCount; i++)
		{
			SlotData slotData = default;
			slotData.Deserialize(deserializer);
			slots[i] = slotData;
		}
		tempSlot.Deserialize(deserializer);
		backpackSlot.Deserialize(deserializer);
		backpackType = deserializer.ReadInt();
		if (backpackType != 0)
		{
			Guid guid = deserializer.ReadGuid();
			if (!ItemInstanceDataHandler.TryGetInstanceData(guid, out backpackInstanceData))
			{
				backpackInstanceData = new ItemInstanceData(guid);
				ItemInstanceDataHandler.AddInstanceData(backpackInstanceData);
			}
			backpackInstanceData.Deserialize(deserializer);
		}
	}
}
