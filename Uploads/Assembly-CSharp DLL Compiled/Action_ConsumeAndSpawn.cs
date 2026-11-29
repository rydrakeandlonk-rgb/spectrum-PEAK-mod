using System.Collections;
using UnityEngine;

public class Action_ConsumeAndSpawn : ItemAction
{
	public Item itemToSpawn;

	public override void RunAction()
	{
		if (Object.op_Implicit((Object)(object)character))
		{
			int cookedAmount = 0;
			if (item.data.TryGetDataEntry<IntItemData>(DataEntryKey.CookedAmount, out var value))
			{
				cookedAmount = value.Value;
			}
			((MonoBehaviour)item).StartCoroutine(item.ConsumeDelayed());
			((MonoBehaviour)character).StartCoroutine(SpawnItemDelayed(cookedAmount));
		}
	}

	public IEnumerator SpawnItemDelayed(int cookedAmount)
	{
		Character c = character;
		Item item = itemToSpawn;
		float timeout = 2f;
		while ((Object)(object)this != (Object)null)
		{
			timeout -= Time.deltaTime;
			if (timeout <= 0f)
			{
				yield break;
			}
			yield return null;
		}
		GameUtils.instance.InstantiateAndGrab(item, c, cookedAmount);
	}
}
