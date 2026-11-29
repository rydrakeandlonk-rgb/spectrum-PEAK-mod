using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Peak.Network;
using Photon.Pun;
using Sirenix.Utilities;
using Unity.Collections;
using UnityEngine;
using Zorro.Core.Serizalization;

namespace Peak;

public class SpawnedItemTracker : MonoBehaviour
{
	[Serializable]
	public struct SpawnRecord
	{
		[SerializeField]
		public ushort itemId;

		[SerializeField]
		public Vector3 position;

		[SerializeField]
		public Quaternion rotation;

		[SerializeField]
		public byte[] instanceData;

		internal SpawnRecord(Item spawnedItem, BinarySerializer dataSerializer)
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			itemId = spawnedItem.itemID;
			position = spawnedItem.transform.position;
			rotation = spawnedItem.transform.rotation;
			if (spawnedItem.data == null)
			{
				instanceData = Array.Empty<byte>();
			}
			else
			{
				instanceData = dataSerializer.SerializeOneShot((IBinarySerializable)(object)spawnedItem.data);
			}
		}

		public PhotonView Spawn(Vector3 spawnOffset)
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Expected Obj, but got Unknown
			if (!ItemDatabase.TryGetItem(itemId, out var item))
			{
				return null;
			}
			GameObject val = PhotonNetwork.InstantiateItemRoom(((Object)item).name, position + spawnOffset, rotation, true);
			PhotonView photonView = PunExtensions.GetPhotonView(val);
			if (!LinqExtensions.IsNullOrEmpty<byte>((IList<byte>)instanceData))
			{
				BinaryDeserializer val2 = new BinaryDeserializer(instanceData, (Allocator)2);
				ItemInstanceData itemInstanceData = IBinarySerializable.DeserializeClass<ItemInstanceData>(val2);
				itemInstanceData.guid = Guid.NewGuid();
				ItemInstanceDataHandler.AddInstanceData(itemInstanceData);
				val.GetComponent<Item>().SetItemInstanceDataRPC(itemInstanceData);
				val2.Dispose();
			}
			return photonView;
		}
	}

	private List<SpawnRecord> _historyFromSave;

	private List<PhotonView> _spawnedItems;

	public IEnumerable<Item> SpawnedItems => from view in _spawnedItems
		where (Object)(object)view != (Object)null
		select ((Component)view).GetComponent<Item>() into item
		where (Object)(object)item != (Object)null
		select item;

	public Hash128 SpawnerId
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public bool HasSpawnHistory { get; private set; }

	private string PathInSceneHierarchy => string.Join("/", from t in ((IEnumerable<Transform>)((Component)this).gameObject.GetComponentsInParent<Transform>()).Reverse()
		select ((Object)t).name);

	private Hash128 ComputeId()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		Hash128 result = Hash128.Compute(PathInSceneHierarchy);
		Matrix4x4 localToWorldMatrix = ((Component)this).transform.localToWorldMatrix;
		for (int i = 0; i < 16; i++)
		{
			result.Append(localToWorldMatrix[i]);
		}
		return result;
	}

	public void Init()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		SpawnerId = ComputeId();
		_spawnedItems = new List<PhotonView>();
	}

	public void PopulateHistory(List<SpawnRecord> history)
	{
		_historyFromSave = history;
		HasSpawnHistory = true;
	}

	public void TrackSpawnedItems(List<PhotonView> spawnedItems)
	{
		HasSpawnHistory = true;
		int count = _spawnedItems.Count;
		Item item = default;
		foreach (PhotonView spawnedItem in spawnedItems)
		{
			if (((Component)spawnedItem).TryGetComponent<Item>(ref item))
			{
				_spawnedItems.Add(spawnedItem);
			}
		}
		_ = _spawnedItems.Count - count;
		_ = 0;
	}

	public List<PhotonView> SpawnAndTrackFromItemHistory()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (!NetCode.Session.IsHost)
		{
			return null;
		}
		if (!HasSpawnHistory || _historyFromSave == null)
		{
			return null;
		}
		List<PhotonView> list = new List<PhotonView>();
		foreach (SpawnRecord item in _historyFromSave)
		{
			PhotonView val = item.Spawn(Vector3.zero);
			if (Object.op_Implicit((Object)(object)val))
			{
				list.Add(val);
			}
		}
		TrackSpawnedItems(list);
		return list;
	}
}
