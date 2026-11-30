using System.Collections;
using UnityEngine;
using Zorro.Core;

public class MushroomBounceBadgeTracker : MonoBehaviour, ICollisionModifierEvent
{
	public const float HEIGHT_REQUIREMENT_IN_METERS = 40f;

	private bool checkingPlayerHeight;

	public void OnBouncedCharacter(Character character)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (character.IsLocal && !checkingPlayerHeight)
		{
			checkingPlayerHeight = true;
			((MonoBehaviour)GameUtils.instance).StartCoroutine(TestAchievementRoutine(character, character.Center.y));
		}
	}

	private IEnumerator TestAchievementRoutine(Character character, float startingHeight)
	{
		_ = Time.time;
		yield return (object)new WaitForSeconds(0.6f);
		float timeout = 1f;
		while (Object.op_Implicit((Object)(object)character) && character.data.isGrounded && character.data.avarageVelocity.y <= 0f)
		{
			timeout -= Time.deltaTime;
			if (timeout <= 0f)
			{
				checkingPlayerHeight = false;
				yield break;
			}
			yield return null;
		}
		float highestHeight = 0f;
		while ((Object)(object)character != (Object)null && !character.data.isGrounded && character.data.avarageVelocity.y >= 0f)
		{
			yield return null;
			float num = (character.Center.y - startingHeight) * CharacterStats.unitsToMeters;
			highestHeight = Mathf.Max(num, highestHeight);
			if (num >= 40f)
			{
				Singleton<AchievementManager>.Instance.ThrowAchievement(ACHIEVEMENTTYPE.MycoacrobaticsBadge);
				checkingPlayerHeight = false;
				yield break;
			}
		}
		if (Object.op_Implicit((Object)(object)character))
		{
			_ = highestHeight;
			_ = 40f;
		}
		checkingPlayerHeight = false;
	}
}
