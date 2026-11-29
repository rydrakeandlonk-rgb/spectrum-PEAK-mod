using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
using Zorro.Core;

public abstract class BackpackVisuals : MonoBehaviour
{
	public Transform[] backpackSlots;

	private Dictionary<byte, (GameObject, ushort)> visualItems = new Dictionary<byte, (GameObject, ushort)>();

	public Dictionary<byte, Item> spawnedVisualItems = new Dictionary<byte, Item>();

	[SerializeField]
	private Backpack backpack;

	protected bool m_shuttingDown;

	public float litRocketTime;

	[SerializeField]
	private BackpackData backpackData;

	public abstract BackpackData GetBackpackData();

	private void Update()
	{
		UpdatePocketBehaviors();
	}

	public virtual Character GetCharacter()
	{
		if (Object.op_Implicit((Object)(object)backpack))
		{
			return backpack.holderCharacter;
		}
		return null;
	}

	private void OnDestroy()
	{
		foreach (var value in visualItems.Values)
		{
			PhotonNetwork.Destroy(value.Item1);
		}
	}

	public void RefreshVisuals()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		if (!PhotonNetwork.IsMasterClient)
		{
			return;
		}
		backpackData = GetBackpackData();
		if (backpackData == null)
		{
			return;
		}
		litRocketTime = backpackData.litRocketData;
		if (litRocketTime > 0f && litRocketTime < 1f)
		{
			litRocketTime = 1f;
		}
		for (byte b = 0; b < 4; b++)
		{
			ItemSlot itemSlot = backpackData.itemSlots[b];
			Optionable<ushort> val = (itemSlot.IsEmpty() ? Optionable<ushort>.None : Optionable<ushort>.Some(itemSlot.prefab.itemID));
			Optionable<ushort> val2 = (visualItems.TryGetValue(b, out var value) ? Optionable<ushort>.Some(value.Item2) : Optionable<ushort>.None);
			if (val != val2)
			{
				if (!val.IsSome || !val2.IsSome)
				{
					if (val.IsSome && val2.IsNone)
					{
						GameObject val3 = PhotonNetwork.Instantiate("0_Items/" + itemSlot.GetPrefabName(), new Vector3(0f, -500f, 0f), Quaternion.identity, (byte)0, (object[])null);
						PutItemInBackpack(val3, b);
						val3.GetComponent<PhotonView>().RPC("SetItemInstanceDataRPC", (RpcTarget)0, new object[1] { itemSlot.data });
						visualItems.Add(b, (val3, val.Value));
					}
					else if (val.IsNone || val2.IsSome)
					{
						visualItems.TryGetValue(b, out var value2);
						PhotonNetwork.Destroy(value2.Item1.GetComponent<PhotonView>());
						visualItems.Remove(b);
					}
				}
			}
			else
			{
				_ = val.IsNone;
			}
		}
	}

	protected abstract void PutItemInBackpack(GameObject visual, byte slotID);

	private void TryAddPocketBehavior(GameObject newGameObject)
	{
	}

	private void TryRemovePocketBehavior(GameObject gameObject)
	{
	}

	private void OnApplicationQuit()
	{
		m_shuttingDown = true;
	}

	public void RemoveVisuals()
	{
		if (m_shuttingDown)
		{
			return;
		}
		foreach (var value in visualItems.Values)
		{
			GameObject item = value.Item1;
			if (PhotonNetwork.IsMasterClient)
			{
				PhotonNetwork.Destroy(item);
			}
			else
			{
				item.gameObject.SetActive(false);
			}
		}
		if (PhotonNetwork.IsMasterClient)
		{
			visualItems.Clear();
		}
	}

	public bool TryGetSpawnedItem(byte slotID, out Item item)
	{
		if (!spawnedVisualItems.TryGetValue(slotID, out item))
		{
			return false;
		}
		return (Object)(object)item != (Object)null;
	}

	public void SetSpawnedBackpackItem(byte slotID, Item item)
	{
		spawnedVisualItems[slotID] = item;
	}

	public bool ContainsParachute(out Item spawnedParachute)
	{
		foreach (KeyValuePair<byte, Item> spawnedVisualItem in spawnedVisualItems)
		{
			if ((Object)(object)spawnedVisualItem.Value != (Object)null && ((Component)spawnedVisualItem.Value).CompareTag("Parachute"))
			{
				spawnedParachute = spawnedVisualItem.Value;
				return true;
			}
		}
		spawnedParachute = null;
		return false;
	}

	public void RefreshPocketBehaviors(Player holderPlayer)
	{
		backpackData = GetBackpackData();
		if (backpackData == null)
		{
			return;
		}
		ItemSlot[] itemSlots = backpackData.itemSlots;
		foreach (ItemSlot itemSlot in itemSlots)
		{
			itemSlot.player = holderPlayer;
			if (!itemSlot.IsEmpty())
			{
				itemSlot.RefreshPocketBehaviors();
			}
		}
	}

	private void UpdatePocketBehaviors()
	{
		if (backpackData == null)
		{
			backpackData = GetBackpackData();
		}
		if (backpackData == null)
		{
			return;
		}
		ItemSlot[] itemSlots = backpackData.itemSlots;
		foreach (ItemSlot itemSlot in itemSlots)
		{
			if (!itemSlot.IsEmpty())
			{
				itemSlot.UpdatePocketBehaviors(inBackpack: true);
			}
		}
	}
}
