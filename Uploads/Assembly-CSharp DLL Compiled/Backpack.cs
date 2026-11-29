using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Photon.Pun;
using UnityEngine;
using UnityEngine.Rendering;
using Zorro.Core;
using Zorro.Core.CLI;

public class Backpack : Item
{
	public Transform[] backpackSlots;

	public float openRadialMenuTime = 0.25f;

	public GameObject groundMesh;

	public GameObject heldMesh;

	public int slotCount = 4;

	public BackpackSlot.BackpackType backpackType;

	public bool holdOnFinish => false;

	protected override void AddPhysics()
	{
		base.AddPhysics();
		rig.sleepThreshold = 0f;
	}

	public override void Interact(Character interactor)
	{
		GUIManager.instance.OpenBackpackWheel(BackpackReference.GetFromBackpackItem(this), slotCount, backpackType);
	}

	protected override void Update()
	{
		if (backpackType != BackpackSlot.BackpackType.Rocketpack)
		{
			groundMesh.gameObject.SetActive(itemState == ItemState.Ground);
			heldMesh.gameObject.SetActive(itemState != ItemState.Ground);
		}
		base.Update();
	}

	public void ReleaseInteract(Character interactor)
	{
	}

	public void Wear(Character interactor)
	{
		base.Interact(interactor);
	}

	private void DisableVisuals()
	{
		mainRenderer.shadowCastingMode = (ShadowCastingMode)3;
	}

	private void EnableVisuals()
	{
		mainRenderer.shadowCastingMode = (ShadowCastingMode)1;
	}

	public float GetFuel()
	{
		return GetData<FloatItemData>(DataEntryKey.Fuel).Value / 100f;
	}

	public void AddFuel(Character interactor)
	{
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		if (!Object.op_Implicit((Object)(object)interactor.data.currentItem))
		{
			return;
		}
		CharacterItems items = interactor.refs.items;
		if (items.currentSelectedSlot.IsNone)
		{
			return;
		}
		ItemSlot itemSlot = interactor.player.GetItemSlot(items.currentSelectedSlot.Value);
		if (itemSlot == null || itemSlot.IsEmpty())
		{
			return;
		}
		int num = 25;
		if (Object.op_Implicit((Object)(object)interactor.data.currentItem))
		{
			RopeSpool ropeSpool = default;
			if (((Component)interactor.data.currentItem).TryGetComponent<RopeSpool>(ref ropeSpool))
			{
				num = Mathf.CeilToInt(ropeSpool.RopeFuel);
			}
			else if (interactor.data.currentItem.HasData(DataEntryKey.Fuel))
			{
				num = interactor.data.currentItem.overrideJetpackFuelAmount + Mathf.RoundToInt(interactor.data.currentItem.GetData<FloatItemData>(DataEntryKey.Fuel).Value * interactor.data.currentItem.overrideJetpackFuelPerFuelMult);
			}
			else if (interactor.data.currentItem is Backpack)
			{
				num = interactor.data.currentItem.overrideJetpackFuelAmount;
			}
			else if (interactor.data.currentItem.overrideJetpackFuel)
			{
				num = ((!interactor.data.currentItem.HasData(DataEntryKey.ItemUses)) ? interactor.data.currentItem.overrideJetpackFuelAmount : (interactor.data.currentItem.overrideJetpackFuelAmount + interactor.data.currentItem.GetData<OptionableIntItemData>(DataEntryKey.ItemUses).Value * interactor.data.currentItem.overrideJetpackFuelPerUse));
			}
		}
		interactor.player.EmptySlot(items.currentSelectedSlot);
		if (items.currentSelectedSlot.IsSome && items.currentSelectedSlot.Value == 250)
		{
			((MonoBehaviourPun)interactor).photonView.RPC("DestroyHeldItemRpc", (RpcTarget)0, Array.Empty<object>());
		}
		else
		{
			items.EquipSlot(Optionable<byte>.None);
		}
		((Component)this).GetComponent<JetpackItem>().AddFuel(num);
	}

	public void Stash(Character interactor, byte backpackSlotID)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		if (!Object.op_Implicit((Object)(object)interactor.data.currentItem) || !HasSpace())
		{
			return;
		}
		CharacterItems items = interactor.refs.items;
		if (items.currentSelectedSlot.IsNone)
		{
			return;
		}
		ItemSlot itemSlot = interactor.player.GetItemSlot(items.currentSelectedSlot.Value);
		if (itemSlot != null && !itemSlot.IsEmpty())
		{
			view.RPC("RPCAddItemToBackpack", (RpcTarget)0, new object[3]
			{
				((Component)interactor.player).GetComponent<PhotonView>(),
				items.currentSelectedSlot.Value,
				backpackSlotID
			});
			interactor.player.EmptySlot(items.currentSelectedSlot);
			if (items.currentSelectedSlot.IsSome)
			{
				((MonoBehaviourPun)interactor).photonView.RPC("DestroyHeldItemRpc", (RpcTarget)0, Array.Empty<object>());
				interactor.refs.afflictions.UpdateWeight();
			}
			else
			{
				items.EquipSlot(Optionable<byte>.None);
			}
		}
	}

	[PunRPC]
	public void RPCAddItemToBackpack(PhotonView playerView, byte slotID, byte backpackSlotID)
	{
		BackpackData backpackData = GetData<BackpackData>(DataEntryKey.BackpackData);
		ItemSlot itemSlot = ((Component)playerView).GetComponent<Player>().GetItemSlot(slotID);
		if (itemSlot != null)
		{
			backpackData.AddItem(itemSlot.prefab, itemSlot.data, backpackSlotID);
			UpdateBackpackVisuals();
		}
	}

	public void DebugBackpackData()
	{
		string text = "";
		ItemSlot[] itemSlots = GetData<BackpackData>(DataEntryKey.BackpackData).itemSlots;
		foreach (ItemSlot itemSlot in itemSlots)
		{
			if (itemSlot.IsEmpty())
			{
				text += $"Slot {itemSlot.itemSlotID} is empty.\n";
				continue;
			}
			text += $"Slot {itemSlot.itemSlotID} contains {((Object)((Component)itemSlot.prefab).gameObject).name}. Keys:\n";
			foreach (KeyValuePair<DataEntryKey, DataEntryValue> datum in itemSlot.data.data)
			{
				text += $"     {datum.Key} : {datum.Value}\n";
			}
		}
	}

	private void UpdateBackpackVisuals()
	{
		BackpackVisuals component = ((Component)this).GetComponent<BackpackVisuals>();
		if (PhotonNetwork.IsMasterClient)
		{
			component.RefreshVisuals();
		}
		component.RefreshPocketBehaviors(Object.op_Implicit((Object)(object)holderCharacter) ? holderCharacter.player : null);
	}

	[PunRPC]
	public void RPCLightRocket()
	{
		BackpackData backpackData = GetData<BackpackData>(DataEntryKey.BackpackData);
		((MonoBehaviour)this).StartCoroutine(LightRocketRoutine());
		if (PhotonNetwork.IsMasterClient)
		{
			((Component)this).GetComponent<BackpackVisuals>().RefreshVisuals();
		}
		IEnumerator LightRocketRoutine()
		{
			float time = 3f;
			while (time > 0f)
			{
				backpackData.LightRocket(time);
				time -= Time.deltaTime;
				yield return null;
			}
			backpackData.LightRocket(-1f);
		}
	}

	private void OnDestroy()
	{
		((Component)this).GetComponent<BackpackVisuals>().RemoveVisuals();
	}

	private bool HasSpace()
	{
		return GetData<BackpackData>(DataEntryKey.BackpackData).HasFreeSlot();
	}

	public int FilledSlotCount()
	{
		return GetData<BackpackData>(DataEntryKey.BackpackData).FilledSlotCount();
	}

	public override string GetInteractionText()
	{
		return LocalizedText.GetText("open");
	}

	public override void OnInstanceDataRecieved()
	{
		base.OnInstanceDataRecieved();
		((Component)this).GetComponent<BackpackVisuals>().RefreshVisuals();
	}

	protected override void Start()
	{
		base.Start();
		((Component)this).GetComponent<BackpackVisuals>().RefreshPocketBehaviors(Object.op_Implicit((Object)(object)holderCharacter) ? holderCharacter.player : null);
	}

	[ConsoleCommand]
	public static void PrintBackpacks()
	{
		Backpack[] array = Object.FindObjectsByType<Backpack>((FindObjectsInactive)0, (FindObjectsSortMode)1);
		foreach (Backpack backpack in array)
		{
			List<ItemSlot> list = backpack.GetData<BackpackData>(DataEntryKey.BackpackData).itemSlots.Where((ItemSlot slot) => !slot.IsEmpty()).ToList();
			Debug.Log((object)$"Backpack: {((Object)backpack).GetInstanceID()}, Full Slots: {list.Count}");
			foreach (ItemSlot item in list)
			{
				Debug.Log((object)$"Slot: {item.GetPrefabName()}, data entries: {item.data.data.Count}");
			}
		}
	}

	public bool IsConstantlyInteractable(Character interactor)
	{
		return false;
	}

	public float GetInteractTime(Character interactor)
	{
		return openRadialMenuTime;
	}

	public void Interact_CastFinished(Character interactor)
	{
	}

	public void CancelCast(Character interactor)
	{
	}
}
