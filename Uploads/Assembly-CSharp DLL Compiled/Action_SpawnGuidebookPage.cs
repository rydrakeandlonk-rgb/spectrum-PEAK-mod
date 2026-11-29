using System.Collections;
using Peak;
using UnityEngine;
using Zorro.Core;

public class Action_SpawnGuidebookPage : ItemAction
{
	public override void RunAction()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)character))
		{
			((MonoBehaviour)item).StartCoroutine(item.ConsumeDelayed());
			if (SingletonAsset<GuidebookPageCollection>.Instance.TryPickPageToSpawn(((Component)this).transform.position, out var result))
			{
				((MonoBehaviour)character).StartCoroutine(SpawnPageDelayed(result));
			}
		}
	}

	public IEnumerator SpawnPageDelayed(GameObject itemToSpawn)
	{
		Item itemToGrab = itemToSpawn.GetComponent<Item>();
		Character c = character;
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
		GuidebookData.GUIDEBOOKPAGEFLAGS flag = GuidebookData.GUIDEBOOKPAGEFLAGS.None;
		Guidebook guidebook = default;
		if (((Component)itemToGrab).TryGetComponent<Guidebook>(ref guidebook))
		{
			flag = guidebook.pageFlag;
		}
		Singleton<AchievementManager>.Instance.TriggerSeenGuidebookPage(flag);
		GameUtils.instance.InstantiateAndGrab(itemToGrab, c);
	}
}
