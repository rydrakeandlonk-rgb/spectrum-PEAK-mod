using System;
using System.Collections.Generic;
using UnityEngine;

public class ItemInstanceDataHandler : RetrievableSingleton<ItemInstanceDataHandler>
{
	private Dictionary<Guid, ItemInstanceData> m_instanceData = new Dictionary<Guid, ItemInstanceData>();

	public IEnumerable<ItemInstanceData> GetAllItemInstances()
	{
		return m_instanceData.Values;
	}

	protected override void OnCreated()
	{
		base.OnCreated();
		Object.DontDestroyOnLoad((Object)(object)((Component)this).gameObject);
	}

	public static void AddInstanceData(ItemInstanceData instanceData)
	{
		if (!RetrievableSingleton<ItemInstanceDataHandler>.Instance.m_instanceData.TryAdd(instanceData.guid, instanceData))
		{
			throw new Exception($"Adding item instance with duplicate guid: {instanceData.guid}");
		}
	}

	public static bool TryGetInstanceData(Guid guid, out ItemInstanceData o)
	{
		if (RetrievableSingleton<ItemInstanceDataHandler>.Instance.m_instanceData.TryGetValue(guid, out var value))
		{
			o = value;
			return true;
		}
		o = null;
		return false;
	}
}
