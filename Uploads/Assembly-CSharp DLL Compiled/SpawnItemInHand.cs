using System.Collections;
using UnityEngine;

public class SpawnItemInHand : MonoBehaviour
{
	public Item item;

	public bool blockItemSwapUntilSpawned;

	private IEnumerator Start()
	{
		while (!Object.op_Implicit((Object)(object)Character.localCharacter))
		{
			yield return null;
		}
		if (blockItemSwapUntilSpawned)
		{
			Character.localCharacter.input.itemSwitchBlocked = true;
		}
		yield return null;
		yield return null;
		yield return null;
		yield return (object)new WaitForSeconds(1.5f);
		Character.localCharacter.refs.items.SpawnItemInHand(((Object)((Component)item).gameObject).name);
		while ((Object)(object)Character.localCharacter.data.currentItem == (Object)null)
		{
			yield return null;
		}
		Character.localCharacter.input.itemSwitchBlocked = false;
	}
}
