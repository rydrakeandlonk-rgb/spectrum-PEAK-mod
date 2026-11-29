using Photon.Pun;
using UnityEngine;
using Zorro.Core.Serizalization;

public struct BackpackReference : IBinarySerializable
{
	public enum BackpackType : byte
	{
		Item,
		Equipped
	}

	public BackpackType type;

	public PhotonView view;

	public Transform locationTransform;

	public bool exists => (Object)(object)view != (Object)null;

	public static BackpackReference GetFromBackpackItem(Item item)
	{
		return new BackpackReference
		{
			type = BackpackType.Item,
			view = ((Component)item).GetComponent<PhotonView>(),
			locationTransform = item.transform
		};
	}

	public static BackpackReference GetFromEquippedBackpack(Character character)
	{
		return new BackpackReference
		{
			type = BackpackType.Equipped,
			view = ((Component)character).GetComponent<PhotonView>(),
			locationTransform = character.GetBodypart(BodypartType.Torso).transform
		};
	}

	public BackpackVisuals GetVisuals()
	{
		if (type == BackpackType.Item)
		{
			return ((Component)view).GetComponent<ItemBackpackVisuals>();
		}
		return ((Component)view).GetComponent<CharacterBackpackHandler>().activeBackpackVisuals;
	}

	public void Serialize(BinarySerializer serializer)
	{
		serializer.WriteByte((byte)type);
		serializer.WriteInt(view.ViewID);
	}

	public void Deserialize(BinaryDeserializer deserializer)
	{
		type = (BackpackType)deserializer.ReadByte();
		view = PhotonView.Find(deserializer.ReadInt());
	}

	public ItemInstanceData GetItemInstanceData()
	{
		if (type == BackpackType.Item)
		{
			return ((Component)view).GetComponent<Item>().data;
		}
		return ((Component)view).GetComponent<Character>().player.backpackSlot.data;
	}

	public BackpackData GetData()
	{
		if (type == BackpackType.Item)
		{
			return ((Component)view).GetComponent<Item>().GetData<BackpackData>(DataEntryKey.BackpackData);
		}
		if (!((Component)view).GetComponent<Character>().player.backpackSlot.data.TryGetDataEntry<BackpackData>(DataEntryKey.BackpackData, out var value))
		{
			return ((Component)view).GetComponent<Character>().player.backpackSlot.data.RegisterNewEntry<BackpackData>(DataEntryKey.BackpackData);
		}
		return value;
	}

	public bool IsOnMyBack()
	{
		if (type == BackpackType.Item)
		{
			return false;
		}
		return view.IsMine;
	}

	public bool TryGetBackpackItem(out Backpack backpack)
	{
		if (type == BackpackType.Item)
		{
			backpack = ((Component)view).GetComponent<Backpack>();
			return true;
		}
		backpack = null;
		return false;
	}
}
