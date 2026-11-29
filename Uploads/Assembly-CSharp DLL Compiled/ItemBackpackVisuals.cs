using Photon.Pun;
using UnityEngine;

public class ItemBackpackVisuals : BackpackVisuals
{
	private Item item;

	private void Awake()
	{
		item = ((Component)this).GetComponent<Item>();
	}

	public override BackpackData GetBackpackData()
	{
		if ((Object)(object)item == (Object)null)
		{
			return ((Component)this).GetComponent<Item>().GetData<BackpackData>(DataEntryKey.BackpackData);
		}
		return item.GetData<BackpackData>(DataEntryKey.BackpackData);
	}

	protected override void PutItemInBackpack(GameObject visual, byte slotID)
	{
		visual.GetComponent<PhotonView>().RPC("PutInBackpackRPC", (RpcTarget)0, new object[2]
		{
			slotID,
			BackpackReference.GetFromBackpackItem(item)
		});
	}
}
