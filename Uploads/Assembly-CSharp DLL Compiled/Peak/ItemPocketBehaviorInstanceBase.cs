using System;
using UnityEngine;

namespace Peak;

[Serializable]
public class ItemPocketBehaviorInstanceBase
{
	protected Character character;

	protected ItemInstanceData data;

	protected ItemSlot itemSlot;

	public virtual bool worksInBackpack => true;

	public virtual bool needsHolderCharacter => true;

	public bool behaviorEnabled
	{
		get
		{
			if (data.TryGetDataEntry<BoolItemData>(DataEntryKey.PowerEnabled, out var value))
			{
				return value.Value;
			}
			return false;
		}
	}

	public void OnAdded(Character c, ItemInstanceData data, ItemSlot slot)
	{
		this.data = data;
		itemSlot = slot;
		RefreshOwner(c);
		OnCreated();
	}

	public void OnRemoved()
	{
		RefreshOwner(null);
		OnDestroyed();
	}

	public virtual void OnCreated()
	{
	}

	public virtual void OnDestroyed()
	{
	}

	public virtual void OnAddedToCharacter(Character newOwner)
	{
	}

	public virtual void OnRemovedFromCharacter(Character oldOwner)
	{
	}

	public void RefreshOwner(Character newOwner)
	{
		Character character = this.character;
		this.character = newOwner;
		if ((Object)(object)newOwner != (Object)(object)character)
		{
			if ((Object)(object)character != (Object)null)
			{
				OnRemovedFromCharacter(character);
			}
			if ((Object)(object)newOwner != (Object)null && behaviorEnabled)
			{
				OnAddedToCharacter(newOwner);
			}
		}
	}

	public virtual void OnUpdate()
	{
	}
}
