using UnityEngine;
using Zorro.Core;

public class GiantTreeAchievementZone : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (((Component)other).gameObject.layer == LayerMask.NameToLayer("Character") && ((Component)other).GetComponentInParent<Character>().IsLocal)
		{
			Singleton<AchievementManager>.Instance.ThrowAchievement(ACHIEVEMENTTYPE.ArboristBadge);
		}
	}
}
