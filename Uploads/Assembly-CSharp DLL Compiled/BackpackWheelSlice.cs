using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BackpackWheelSlice : UIWheelSlice, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public struct SliceData : IEquatable<SliceData>
	{
		public bool isBackpackWear;

		public bool isStashSlice;

		public bool isJetpackFuelSlice;

		public BackpackReference backpackReference;

		public byte slotID;

		public bool Equals(SliceData other)
		{
			if (isBackpackWear == other.isBackpackWear)
			{
				return slotID == other.slotID;
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (obj is SliceData other)
			{
				return Equals(other);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return HashCode.Combine(isBackpackWear, backpackReference, slotID);
		}
	}

	private BackpackWheel backpackWheel;

	private BackpackReference backpack;

	private BackpackData backpackData;

	private ItemSlot itemSlot;

	public RawImage image;

	public bool stashSlice;

	public bool jetpackFuelSlice;

	private int cookedAmount;

	private bool hasItem;

	public byte backpackSlot { get; private set; }

	private bool canInteract
	{
		get
		{
			if (isBackpackWear)
			{
				return true;
			}
			if (stashSlice)
			{
				return true;
			}
			if (jetpackFuelSlice)
			{
				return true;
			}
			if (!hasItem)
			{
				if ((Object)(object)Character.localCharacter.data.currentItem != (Object)null)
				{
					return Character.localCharacter.data.currentItem.UIData.canBackpack;
				}
				return false;
			}
			return true;
		}
	}

	public bool isBackpackWear => backpackSlot == byte.MaxValue;

	private void UpdateInteractable()
	{
		((Selectable)button).interactable = canInteract;
	}

	public void InitItemSlot((BackpackReference, byte slotID) slot, BackpackWheel wheel)
	{
		SharedInit(slot.Item1, wheel);
		backpackSlot = slot.slotID;
		backpackData = backpack.GetData();
		Item item = null;
		itemSlot = backpackData.itemSlots[backpackSlot];
		item = itemSlot.prefab;
		SetItemIcon(item, itemSlot.data);
		UpdateInteractable();
	}

	public void InitPickupBackpack(BackpackReference backpack, BackpackWheel wheel)
	{
		backpackSlot = byte.MaxValue;
		SharedInit(backpack, wheel);
		UpdateInteractable();
	}

	public void InitStashSlot(BackpackReference bpRef, BackpackWheel wheel)
	{
		backpack = bpRef;
		backpackWheel = wheel;
		SetItemIcon(Character.localCharacter.data.currentItem, ((Object)(object)Character.localCharacter.data.currentItem != (Object)null) ? Character.localCharacter.data.currentItem.data : null);
		UpdateInteractable();
	}

	public void InitJetpackSlot(BackpackReference bpRef, BackpackWheel wheel)
	{
		backpack = bpRef;
		backpackWheel = wheel;
		UpdateInteractable();
	}

	private void SharedInit(BackpackReference bpRef, BackpackWheel wheel)
	{
		backpack = bpRef;
		backpackWheel = wheel;
		if (bpRef.type == BackpackReference.BackpackType.Item)
		{
			Backpack component = Resources.Load<GameObject>("0_Items/" + wheel.backpackType).GetComponent<Backpack>();
			if (backpackSlot == byte.MaxValue)
			{
				((Component)this).gameObject.SetActive(true);
			}
			SetItemIcon(component, null);
		}
		else
		{
			SetItemIcon(null, null);
			if (backpackSlot == byte.MaxValue)
			{
				((Component)this).gameObject.SetActive(false);
			}
		}
	}

	private void SetItemIcon(Item iconHolder, ItemInstanceData itemInstanceData)
	{
		if ((Object)(object)iconHolder == (Object)null)
		{
			((Behaviour)image).enabled = false;
			hasItem = false;
		}
		else
		{
			((Behaviour)image).enabled = true;
			image.texture = (Texture)(object)iconHolder.UIData.GetIcon();
			hasItem = true;
		}
		UpdateCookedAmount(iconHolder, itemInstanceData);
	}

	private void UpdateCookedAmount(Item item, ItemInstanceData itemInstanceData)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		IntItemData value;
		if ((Object)(object)item == (Object)null || itemInstanceData == null)
		{
			cookedAmount = 0;
			((Graphic)image).color = Color.white;
		}
		else if (itemInstanceData.TryGetDataEntry<IntItemData>(DataEntryKey.CookedAmount, out value) && cookedAmount != value.Value)
		{
			((Graphic)image).color = Color.white;
			((Graphic)image).color = ItemCooking.GetCookColor(value.Value);
			cookedAmount = value.Value;
		}
	}

	public void Hover()
	{
		if (canInteract)
		{
			SliceData sliceData = new SliceData
			{
				isBackpackWear = isBackpackWear,
				isStashSlice = stashSlice,
				isJetpackFuelSlice = jetpackFuelSlice,
				backpackReference = backpack,
				slotID = backpackSlot
			};
			backpackWheel.Hover(sliceData);
		}
	}

	public void Dehover()
	{
		SliceData sliceData = new SliceData
		{
			isBackpackWear = (backpackSlot == byte.MaxValue),
			isStashSlice = stashSlice,
			isJetpackFuelSlice = jetpackFuelSlice,
			backpackReference = backpack,
			slotID = backpackSlot
		};
		backpackWheel.Dehover(sliceData);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		Hover();
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		Dehover();
	}
}
