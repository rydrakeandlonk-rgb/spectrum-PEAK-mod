using System.Collections.Generic;
using System.Linq;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.UI.Extensions;
using Zorro.Core.Serizalization;

public class FakeItemManager : MonoBehaviourPunCallbacks
{
	public struct FakeItemData : IBinarySerializable
	{
		public List<int> hiddenItems;

		public void Serialize(BinarySerializer serializer)
		{
			serializer.WriteInt(hiddenItems.Count);
			for (int i = 0; i < hiddenItems.Count; i++)
			{
				serializer.WriteInt(hiddenItems[i]);
			}
		}

		public void Deserialize(BinaryDeserializer deserializer)
		{
			int num = deserializer.ReadInt();
			hiddenItems = new List<int>();
			for (int i = 0; i < num; i++)
			{
				hiddenItems.Add(deserializer.ReadInt());
			}
		}
	}

	private static FakeItemManager _instance;

	internal FakeItemData fakeItemData;

	[SerializeField]
	[ReadOnly]
	private List<FakeItem> allFakeItems = new List<FakeItem>();

	public static FakeItemManager Instance
	{
		get
		{
			if ((Object)(object)_instance == (Object)null)
			{
				_instance = Object.FindFirstObjectByType<FakeItemManager>();
				if ((Object)(object)_instance == (Object)null)
				{
					_instance = ((Component)GameUtils.instance).gameObject.AddComponent<FakeItemManager>();
				}
			}
			return _instance;
		}
		private set
		{
			_instance = value;
		}
	}

	public int ItemCount => allFakeItems.Count;

	private void Awake()
	{
		Instance = this;
		if (fakeItemData.hiddenItems == null)
		{
			fakeItemData.hiddenItems = new List<int>();
		}
	}

	public void CullNullItems()
	{
		for (int num = allFakeItems.Count - 1; num >= 0; num--)
		{
			if ((Object)(object)allFakeItems[num] == (Object)null)
			{
				allFakeItems.RemoveAt(num);
			}
		}
	}

	public int GetAvailableIndex()
	{
		for (int i = 0; i < 99999; i++)
		{
			bool flag = false;
			for (int j = 0; j < allFakeItems.Count; j++)
			{
				if ((Object)(object)allFakeItems[j] != (Object)null && allFakeItems[j].index == i)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				return i;
			}
		}
		return -1;
	}

	public bool TryGetFakeItem(int index, out FakeItem item)
	{
		for (int i = 0; i < allFakeItems.Count; i++)
		{
			if ((Object)(object)allFakeItems[i] != (Object)null && allFakeItems[i].index == index)
			{
				item = allFakeItems[i];
				return true;
			}
		}
		item = null;
		return false;
	}

	public void RefreshList()
	{
		allFakeItems = Object.FindObjectsByType<FakeItem>((FindObjectsInactive)1, (FindObjectsSortMode)0).ToList();
		for (int i = 0; i < allFakeItems.Count; i++)
		{
			allFakeItems[i].index = i;
		}
	}

	public void AddToList(FakeItem item)
	{
		if (!Application.isPlaying)
		{
			allFakeItems.Add(item);
		}
	}

	public void RemoveFromList(FakeItem item)
	{
		if (!Application.isPlaying)
		{
			allFakeItems.Remove(item);
		}
	}

	public bool Contains(FakeItem item)
	{
		return allFakeItems.Contains(item);
	}

	[PunRPC]
	public void RPC_RequestFakeItemPickup(PhotonView characterView, int fakeItemIndex)
	{
		Character component = ((Component)characterView).GetComponent<Character>();
		if (TryGetFakeItem(fakeItemIndex, out var item))
		{
			if (component.player.AddItem(item.realItemPrefab.itemID, null, out var slot) && !item.pickedUp)
			{
				component.refs.view.RPC("OnPickupAccepted", ((MonoBehaviourPun)component.player).photonView.Owner, new object[1] { slot.itemSlotID });
				((MonoBehaviourPun)this).photonView.RPC("RPC_FakeItemPickupSuccess", (RpcTarget)0, new object[1] { fakeItemIndex });
			}
			else
			{
				((MonoBehaviourPun)this).photonView.RPC("RPC_DenyFakeItemPickup", ((MonoBehaviourPun)component.player).photonView.Owner, new object[1] { item.index });
			}
		}
	}

	[PunRPC]
	internal void RPC_FakeItemPickupSuccess(int fakeItemIndex)
	{
		if (TryGetFakeItem(fakeItemIndex, out var item))
		{
			item.PickUpVisibly();
		}
	}

	[PunRPC]
	public void RPC_DenyFakeItemPickup(int fakeItemIndex)
	{
		if (TryGetFakeItem(fakeItemIndex, out var item))
		{
			item.UnPickUpVisibly();
		}
	}

	[PunRPC]
	public void RPC_RequestStickFakeItemToPlayer(int characterViewID, int fakeItemIndex, int bodyPartType, Vector3 offset)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (!PhotonNetwork.IsMasterClient)
		{
			return;
		}
		PhotonView photonView = PhotonNetwork.GetPhotonView(characterViewID);
		((Component)photonView).GetComponent<Character>().GetBodypart((BodypartType)bodyPartType);
		if (!TryGetFakeItem(fakeItemIndex, out var item))
		{
			return;
		}
		if (((Component)item).gameObject.activeInHierarchy)
		{
			StickyItemComponent stickyItemComponent = default;
			if (PhotonNetwork.InstantiateItemRoom(((Object)item.realItemPrefab).name, ((Component)item).transform.position, ((Component)item).transform.rotation, true).TryGetComponent<StickyItemComponent>(ref stickyItemComponent))
			{
				((MonoBehaviourPun)stickyItemComponent).photonView.RPC("RPC_StickToCharacterRemote", photonView.Owner, new object[3] { characterViewID, bodyPartType, offset });
			}
			((MonoBehaviourPun)this).photonView.RPC("RPC_FakeItemPickupSuccess", (RpcTarget)0, new object[1] { fakeItemIndex });
		}
		else
		{
			((MonoBehaviourPun)this).photonView.RPC("RPC_DenyFakeItemPickup", (RpcTarget)0, new object[1] { fakeItemIndex });
		}
	}

	public override void OnPlayerEnteredRoom(Player newPlayer)
	{
		if (PhotonNetwork.IsMasterClient)
		{
			byte[] array = IBinarySerializable.ToManagedArray<FakeItemData>(fakeItemData);
			((MonoBehaviourPun)this).photonView.RPC("RPC_SyncFakeItems", newPlayer, new object[1] { array });
		}
	}

	[PunRPC]
	public void RPC_SyncFakeItems(byte[] data)
	{
		fakeItemData = IBinarySerializable.GetFromManagedArray<FakeItemData>(data);
		for (int i = 0; i < fakeItemData.hiddenItems.Count; i++)
		{
			int index = fakeItemData.hiddenItems[i];
			if (TryGetFakeItem(index, out var item))
			{
				((Component)item).gameObject.SetActive(false);
				item.pickedUp = true;
			}
		}
	}
}
