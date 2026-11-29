using System;
using Photon.Pun;
using UnityEngine;

[Serializable]
public class CookingBehavior_ReplaceItem : AdditionalCookingBehavior
{
	public Item replaceWithItem;

	public bool cookNewItem = true;

	protected override void TriggerBehaviour(int cookedAmount)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		Character holderCharacter = itemCooking.item.holderCharacter;
		Vector3 position = ((Component)itemCooking).transform.position;
		if (((MonoBehaviourPun)itemCooking).photonView.IsMine)
		{
			itemCooking.item.ClearDataFromBackpack();
			PhotonNetwork.Destroy(((Component)itemCooking).gameObject);
			if (Object.op_Implicit((Object)(object)holderCharacter))
			{
				holderCharacter.player.EmptySlot(holderCharacter.refs.items.currentSelectedSlot);
			}
		}
		if (PhotonNetwork.IsMasterClient)
		{
			GameObject val = PhotonNetwork.InstantiateItemRoom(((Object)((Component)replaceWithItem).gameObject).name, position, Quaternion.identity, true);
			if (cookNewItem)
			{
				val.GetComponent<Item>().cooking.FinishCooking();
			}
		}
	}
}
