using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Zorro.Core;

public class BackpackWheel : UIWheel
{
	public BackpackWheelSlice[] slices;

	public BackpackWheelSlice jetpackSlice;

	public TextMeshProUGUI chosenItemText;

	public Optionable<BackpackWheelSlice.SliceData> chosenSlice;

	public BackpackReference backpack;

	public RawImage currentlyHeldItem;

	private int currentlyHeldItemCookedAmount;

	public BackpackSlot.BackpackType backpackType;

	public GameObject fuelGauge;

	public Transform fuelGaugeArrow;

	public void InitWheel(BackpackReference bp, int slotCount, BackpackSlot.BackpackType backpackType)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		backpack = bp;
		this.backpackType = backpackType;
		chosenSlice = Optionable<BackpackWheelSlice.SliceData>.None;
		((TMP_Text)chosenItemText).text = "";
		ItemSlot[] itemSlots = backpack.GetData().itemSlots;
		for (byte b = 0; b < itemSlots.Length; b++)
		{
			if (b < slotCount)
			{
				((Component)slices[b + 1]).gameObject.SetActive(true);
				slices[b + 1].InitItemSlot((bp, slotID: b), this);
			}
			else
			{
				((Component)slices[b + 1]).gameObject.SetActive(false);
			}
		}
		((Component)jetpackSlice).gameObject.SetActive(backpackType == BackpackSlot.BackpackType.Jetpack);
		fuelGauge.SetActive(backpackType == BackpackSlot.BackpackType.Jetpack);
		if (backpack.GetItemInstanceData().TryGetDataEntry<FloatItemData>(DataEntryKey.UseRemainingPercentage, out var value))
		{
			fuelGaugeArrow.localRotation = Quaternion.Euler(0f, 0f, 50f - value.Value * 100f);
		}
		if (backpackType == BackpackSlot.BackpackType.Jetpack)
		{
			jetpackSlice.InitJetpackSlot(bp, this);
		}
		((Component)this).gameObject.SetActive(true);
		slices[0].InitPickupBackpack(bp, this);
		if (Object.op_Implicit((Object)(object)Character.localCharacter.data.currentItem))
		{
			currentlyHeldItem.texture = (Texture)(object)Character.localCharacter.data.currentItem.UIData.GetIcon();
			UpdateCookedAmount(Character.localCharacter.data.currentItem);
			((Behaviour)currentlyHeldItem).enabled = true;
		}
		else
		{
			UpdateCookedAmount(null);
			((Behaviour)currentlyHeldItem).enabled = false;
		}
	}

	private void UpdateCookedAmount(Item item)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		IntItemData value;
		if ((Object)(object)item == (Object)null || item.data == null)
		{
			currentlyHeldItemCookedAmount = 0;
			((Graphic)currentlyHeldItem).color = Color.white;
		}
		else if (item.data.TryGetDataEntry<IntItemData>(DataEntryKey.CookedAmount, out value) && currentlyHeldItemCookedAmount != value.Value)
		{
			((Graphic)currentlyHeldItem).color = Color.white;
			((Graphic)currentlyHeldItem).color = ItemCooking.GetCookColor(value.Value);
			currentlyHeldItemCookedAmount = value.Value;
		}
	}

	protected override void Update()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		if (!backpack.exists || (Object)(object)backpack.locationTransform == (Object)null)
		{
			GUIManager.instance.CloseBackpackWheel();
			return;
		}
		if (!Character.localCharacter.input.interactIsPressed)
		{
			Choose();
			GUIManager.instance.CloseBackpackWheel();
			return;
		}
		if ((Object)(object)backpack.locationTransform != (Object)null && Vector3.Distance(backpack.locationTransform.position, Character.localCharacter.Center) > 6f)
		{
			GUIManager.instance.CloseBackpackWheel();
			return;
		}
		if (chosenSlice.IsSome && chosenSlice.Value.isJetpackFuelSlice)
		{
			((Component)currentlyHeldItem).transform.position = Vector3.Lerp(((Component)currentlyHeldItem).transform.position, ((Component)jetpackSlice).transform.GetChild(0).GetChild(0).position, Time.deltaTime * 20f);
		}
		else if (chosenSlice.IsSome && !chosenSlice.Value.isBackpackWear && !((Behaviour)slices[chosenSlice.Value.slotID + 1].image).enabled)
		{
			((Component)currentlyHeldItem).transform.position = Vector3.Lerp(((Component)currentlyHeldItem).transform.position, ((Component)slices[chosenSlice.Value.slotID + 1]).transform.GetChild(0).GetChild(0).position, Time.deltaTime * 20f);
		}
		else
		{
			((Component)currentlyHeldItem).transform.localPosition = Vector3.Lerp(((Component)currentlyHeldItem).transform.localPosition, Vector3.zero, Time.deltaTime * 20f);
		}
		base.Update();
	}

	public void Choose()
	{
		if (!chosenSlice.IsSome || !chosenSlice.Value.backpackReference.exists)
		{
			return;
		}
		Item item;
		if (chosenSlice.Value.isBackpackWear)
		{
			if (chosenSlice.Value.backpackReference.TryGetBackpackItem(out var backpack) && !backpack.blockInteraction)
			{
				backpack.Wear(Character.localCharacter);
			}
		}
		else if (chosenSlice.Value.isStashSlice)
		{
			TryStash(chosenSlice.Value.slotID);
		}
		else if (chosenSlice.Value.isJetpackFuelSlice)
		{
			TryFuel();
		}
		else if (chosenSlice.Value.backpackReference.GetVisuals().TryGetSpawnedItem(chosenSlice.Value.slotID, out item))
		{
			item.Interact(Character.localCharacter);
		}
		else if (Object.op_Implicit((Object)(object)Character.localCharacter.data.currentItem))
		{
			TryStash(chosenSlice.Value.slotID);
		}
	}

	private void TryFuel()
	{
		if (this.backpack.TryGetBackpackItem(out var backpack))
		{
			backpack.AddFuel(Character.localCharacter);
		}
		else
		{
			((Component)this.backpack.view).GetComponent<CharacterBackpackHandler>().AddFuelToJetpack(Character.localCharacter);
		}
	}

	private void TryStash(byte backpackSlotID)
	{
		if (this.backpack.TryGetBackpackItem(out var backpack))
		{
			backpack.Stash(Character.localCharacter, backpackSlotID);
		}
		else
		{
			((Component)this.backpack.view).GetComponent<CharacterBackpackHandler>().StashInBackpack(Character.localCharacter, backpackSlotID);
		}
	}

	public void Hover(BackpackWheelSlice.SliceData sliceData)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		if (sliceData.isBackpackWear)
		{
			if (sliceData.backpackReference.type != BackpackReference.BackpackType.Equipped)
			{
				((TMP_Text)chosenItemText).text = LocalizedText.GetText("WEAR").Replace("#", LocalizedText.GetText("NAME_" + backpackType.ToString().ToUpper()));
				chosenSlice = Optionable<BackpackWheelSlice.SliceData>.Some(sliceData);
			}
			return;
		}
		if (sliceData.isStashSlice)
		{
			Item currentItem = Character.localCharacter.data.currentItem;
			if ((Object)(object)currentItem != (Object)null)
			{
				((TMP_Text)chosenItemText).text = LocalizedText.GetText("STASHITEM").Replace("#", currentItem.GetItemName());
				chosenSlice = Optionable<BackpackWheelSlice.SliceData>.Some(sliceData);
			}
			else
			{
				((TMP_Text)chosenItemText).text = "";
				chosenSlice = Optionable<BackpackWheelSlice.SliceData>.None;
			}
			return;
		}
		if (sliceData.isJetpackFuelSlice)
		{
			Item currentItem2 = Character.localCharacter.data.currentItem;
			if ((Object)(object)currentItem2 != (Object)null)
			{
				((TMP_Text)chosenItemText).text = LocalizedText.GetText("CONVERTITEM").Replace("#", currentItem2.GetItemName());
				chosenSlice = Optionable<BackpackWheelSlice.SliceData>.Some(sliceData);
			}
			else
			{
				((TMP_Text)chosenItemText).text = LocalizedText.GetText("ADDFUEL_NOITEM");
				chosenSlice = Optionable<BackpackWheelSlice.SliceData>.None;
			}
			return;
		}
		ItemSlot itemSlot = backpack.GetData().itemSlots[sliceData.slotID];
		bool flag = false;
		if (itemSlot.IsEmpty() && Object.op_Implicit((Object)(object)Character.localCharacter.data.currentItem))
		{
			if (Object.op_Implicit((Object)(object)Character.localCharacter.data.currentItem))
			{
				((TMP_Text)chosenItemText).text = LocalizedText.GetText("STASHITEM").Replace("#", Character.localCharacter.data.currentItem.GetItemName());
				flag = true;
			}
		}
		else
		{
			Item prefab = itemSlot.prefab;
			if ((Object)(object)prefab != (Object)null)
			{
				((TMP_Text)chosenItemText).text = LocalizedText.GetText("TAKEITEM").Replace("#", prefab.GetItemName(itemSlot.data));
				flag = true;
			}
		}
		if (flag)
		{
			chosenSlice = Optionable<BackpackWheelSlice.SliceData>.Some(sliceData);
		}
	}

	public void Dehover(BackpackWheelSlice.SliceData sliceData)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (chosenSlice.IsSome && chosenSlice.Value.Equals(sliceData))
		{
			((TMP_Text)chosenItemText).text = "";
			chosenSlice = Optionable<BackpackWheelSlice.SliceData>.None;
		}
	}

	protected override void TestSelectSliceGamepad(Vector2 gamepadVector)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		float num = 0f;
		BackpackWheelSlice backpackWheelSlice = null;
		if (!(gamepadVector.sqrMagnitude < 0.5f))
		{
			for (int i = 0; i < slices.Length; i++)
			{
				float num2 = Vector3.Angle(Vector2.op_Implicit(gamepadVector), slices[i].GetUpVector());
				if (((Object)(object)backpackWheelSlice == (Object)null || num2 < num) && ((Component)slices[i]).gameObject.activeSelf)
				{
					backpackWheelSlice = slices[i];
					num = num2;
				}
			}
			float num3 = Vector3.Angle(Vector2.op_Implicit(gamepadVector), jetpackSlice.GetUpVector());
			if ((Object)(object)backpackWheelSlice == (Object)null || num3 < num)
			{
				backpackWheelSlice = jetpackSlice;
				num = num3;
			}
		}
		if ((Object)(object)backpackWheelSlice != (Object)null)
		{
			EventSystem.current.SetSelectedGameObject(((Component)backpackWheelSlice.button).gameObject);
			backpackWheelSlice.Hover();
		}
		else
		{
			EventSystem.current.SetSelectedGameObject((GameObject)null);
			Dehover(chosenSlice.Value);
		}
	}
}
