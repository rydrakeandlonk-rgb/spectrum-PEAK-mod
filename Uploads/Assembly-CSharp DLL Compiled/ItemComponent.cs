using System;
using Photon.Pun;
using UnityEngine;

public abstract class ItemComponent : MonoBehaviourPunCallbacks
{
	[NonSerialized]
	public Item item;

	public Character holderCharacter
	{
		get
		{
			if (!Object.op_Implicit((Object)(object)item))
			{
				return null;
			}
			return item.holderCharacter;
		}
	}

	public virtual void Awake()
	{
		item = ((Component)this).GetComponent<Item>();
	}

	public T GetData<T>(DataEntryKey key) where T : DataEntryValue, new()
	{
		return item.GetData<T>(key);
	}

	public T GetData<T>(DataEntryKey key, Func<T> getNew) where T : DataEntryValue, new()
	{
		return item.GetData(key, getNew);
	}

	public bool HasData(DataEntryKey key)
	{
		if (item.data == null)
		{
			return false;
		}
		return item.data.HasData(key);
	}

	public abstract void OnInstanceDataSet();

	public void ForceSync()
	{
		if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			((MonoBehaviourPun)this).photonView.RPC("SetItemInstanceDataRPC", (RpcTarget)1, new object[1] { item.data });
		}
	}
}
