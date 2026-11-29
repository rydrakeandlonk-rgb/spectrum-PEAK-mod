using System.Collections.Generic;
using System.Linq;
using Photon.Pun;
using UnityEngine;
using Zorro.Core;
using Zorro.Core.CLI;

[ConsoleClassCustomizer("Item")]
[CreateAssetMenu(fileName = "ItemDatabase", menuName = "Scouts/ItemDatabase")]
public class ItemDatabase : ObjectDatabaseAsset<ItemDatabase, Item>
{
	public Dictionary<ushort, Item> itemLookup = new Dictionary<ushort, Item>();

	public override void OnLoaded()
	{
		((SingletonAsset<ItemDatabase>)(object)this).OnLoaded();
	}

	public void LoadItems()
	{
	}

	[ContextMenu("Reload entire database")]
	public void ReloadAllItems()
	{
	}

	private ushort GetAvailableID()
	{
		for (ushort num = 0; num < ushort.MaxValue; num++)
		{
			if (!itemLookup.ContainsKey(num))
			{
				return num;
			}
		}
		return 0;
	}

	private bool ItemExistsInDatabase(Item item, out ushort itemID)
	{
		foreach (ushort key in itemLookup.Keys)
		{
			if (((object)itemLookup[key]).Equals((object?)item))
			{
				itemID = key;
				return true;
			}
		}
		itemID = 0;
		return false;
	}

	[ConsoleCommand]
	public static void Add(Item item)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)MainCamera.instance == (Object)null) && PhotonNetwork.IsConnected)
		{
			Transform transform = ((Component)MainCamera.instance).transform;
			RaycastHit val = default;
			if (!Physics.Raycast(transform.position, transform.forward, ref val))
			{
				val = default;
			}
			Add(item, val.point + val.normal);
		}
	}

	public static void Add(Item item, Vector3 point)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (PhotonNetwork.IsConnected)
		{
			Debug.Log((object)$"Spawn item: {item} at {point}");
			PhotonNetwork.Instantiate("0_Items/" + ((Object)item).name, point, Quaternion.identity, (byte)0, (object[])null).GetComponent<Item>().RequestPickup(((Component)Character.localCharacter).GetComponent<PhotonView>());
		}
	}

	public static bool TryGetItem(ushort itemID, out Item item)
	{
		return SingletonAsset<ItemDatabase>.Instance.itemLookup.TryGetValue(itemID, out item);
	}

	public static bool TryGetItem(string itemNameOnFile, out Item item)
	{
		item = null;
		foreach (KeyValuePair<ushort, Item> item2 in SingletonAsset<ItemDatabase>.Instance.itemLookup)
		{
			if (((Object)((Component)item2.Value).gameObject).name == itemNameOnFile)
			{
				item = item2.Value;
			}
		}
		return (Object)(object)item != (Object)null;
	}

	public void AddAllNamesToCSV()
	{
		for (int i = 0; i < ((DatabaseAsset<ItemDatabase, Item>)(object)this).Objects.Count; i++)
		{
			((DatabaseAsset<ItemDatabase, Item>)(object)this).Objects[i].AddNameToCSV();
		}
	}

	public void PrintComparedLists()
	{
		string text = "";
		List<Item> list = new List<Item>(itemLookup.Values).OrderBy((Item i) => ((Object)i).name).ToList();
		List<Item> list2 = new List<Item>(((DatabaseAsset<ItemDatabase, Item>)(object)this).Objects).OrderBy((Item i) => ((Object)i).name).ToList();
		for (int num = 0; num < list.Count || num < list2.Count; num++)
		{
			string text2 = "NULL";
			string text3 = "NULL";
			int num2 = -1;
			if (num < list.Count && (Object)(object)list[num] != (Object)null)
			{
				text2 = ((Object)list[num]).name;
				num2 = list[num].itemID;
			}
			if (num < list2.Count && (Object)(object)list2[num] != (Object)null)
			{
				text3 = ((Object)list2[num]).name;
				if (num2 == -1)
				{
					num2 = list2[num].itemID;
				}
			}
			string text4 = "OK";
			if (text2 != text3)
			{
				text4 = "MISMATCH";
			}
			text += string.Format("index: {0} ID {1}: {2} vs {3} : {4}\n", new object[5] { num, num2, text2, text3, text4 });
		}
		Debug.Log((object)text);
	}

	public void AddAllPromptsToCSV()
	{
		List<string> list = new List<string>();
		for (int i = 0; i < ((DatabaseAsset<ItemDatabase, Item>)(object)this).Objects.Count; i++)
		{
			List<string> collection = ((DatabaseAsset<ItemDatabase, Item>)(object)this).Objects[i].AddPromptToCSV(list);
			list.AddRange(collection);
		}
	}
}
