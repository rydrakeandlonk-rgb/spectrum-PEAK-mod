using System;
using UnityEngine;

[Serializable]
public class FeedData
{
	public int giverID;

	public int receiverID;

	public ushort itemID;

	public float totalItemTime;

	public void PrintDescription()
	{
		Debug.Log((object)GetDescription());
	}

	public string GetDescription()
	{
		bool characterWithPhotonID = Character.GetCharacterWithPhotonID(giverID, out var characterResult);
		Character.GetCharacterWithPhotonID(receiverID, out var _);
		bool flag = ItemDatabase.TryGetItem(itemID, out var item);
		string text = (characterWithPhotonID ? characterResult.characterName : "An unknown scout");
		string text2 = (characterWithPhotonID ? characterResult.characterName : "an unknown scout");
		string text3 = (flag ? item.GetItemName() : "an unknown item");
		return text + " is feeding " + text2 + " a " + text3 + "...";
	}
}
