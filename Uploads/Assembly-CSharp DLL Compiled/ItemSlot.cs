using System;
using System.Collections.Generic;
using Peak;
using Photon.Pun;
using UnityEngine;

[Serializable]
public class ItemSlot
{
	private Item _prefab;

	public Player player;

	public byte itemSlotID;

	public List<ItemPocketBehaviorInstanceBase> pocketBehaviors = new List<ItemPocketBehaviorInstanceBase>();

	public Item prefab
	{
		get
		{
			return _prefab;
		}
		protected set
		{
			_prefab = value;
		}
	}

	public ItemInstanceData data { get; protected set; }

	public ItemSlot(byte slotID)
	{
		itemSlotID = slotID;
	}

	public ItemSlot(byte slotID, Player p)
	{
		itemSlotID = slotID;
		player = p;
	}

	public virtual bool IsEmpty()
	{
		return (Object)(object)prefab == (Object)null;
	}

	public void SetItem(Item itemPrefab, ItemInstanceData itemData)
	{
		if ((Object)(object)itemPrefab == (Object)null)
		{
			EmptyOut();
			return;
		}
		data = itemData;
		prefab = itemPrefab;
		ClearPocketBehaviors();
		IItemPocketBehavior[] components = ((Component)prefab).GetComponents<IItemPocketBehavior>();
		foreach (IItemPocketBehavior pocketBehavior in components)
		{
			AddPocketBehaviorInstance(pocketBehavior);
		}
	}

	public ItemPocketBehaviorInstanceBase AddPocketBehaviorInstance(IItemPocketBehavior pocketBehavior)
	{
		Character c = null;
		if (Object.op_Implicit((Object)(object)player))
		{
			c = player.character;
		}
		ItemPocketBehaviorInstanceBase itemPocketBehaviorInstanceBase = pocketBehavior.CreateInstance();
		pocketBehaviors.Add(itemPocketBehaviorInstanceBase);
		itemPocketBehaviorInstanceBase.OnAdded(c, data, this);
		return itemPocketBehaviorInstanceBase;
	}

	public void ClearPocketBehaviors()
	{
		if (Object.op_Implicit((Object)(object)player))
		{
			_ = player.character;
		}
		foreach (ItemPocketBehaviorInstanceBase pocketBehavior in pocketBehaviors)
		{
			pocketBehavior.OnRemoved();
		}
		pocketBehaviors.Clear();
	}

	public void UpdatePocketBehaviors(bool inBackpack)
	{
		Character character = null;
		if (Object.op_Implicit((Object)(object)player))
		{
			character = player.character;
		}
		foreach (ItemPocketBehaviorInstanceBase pocketBehavior in pocketBehaviors)
		{
			if (pocketBehavior == null || (inBackpack && !pocketBehavior.worksInBackpack))
			{
				continue;
			}
			if (Object.op_Implicit((Object)(object)character))
			{
				if (!((MonoBehaviourPun)character).photonView.IsMine)
				{
					continue;
				}
			}
			else if (!PhotonNetwork.IsMasterClient || pocketBehavior.needsHolderCharacter)
			{
				continue;
			}
			pocketBehavior.OnUpdate();
		}
	}

	public void RefreshPocketBehaviors()
	{
		Character newOwner = null;
		if (Object.op_Implicit((Object)(object)player))
		{
			newOwner = player.character;
		}
		foreach (ItemPocketBehaviorInstanceBase pocketBehavior in pocketBehaviors)
		{
			pocketBehavior?.RefreshOwner(newOwner);
		}
	}

	public virtual void EmptyOut()
	{
		prefab = null;
		ClearPocketBehaviors();
	}

	public override string ToString()
	{
		string arg = (((Object)(object)prefab == (Object)null) ? "null" : ((Object)prefab).name);
		return $"Slot ({itemSlotID}): {arg}";
	}

	public virtual string GetPrefabName()
	{
		if ((Object)(object)prefab == (Object)null)
		{
			return "";
		}
		return ((Object)((Component)prefab).gameObject).name;
	}
}
