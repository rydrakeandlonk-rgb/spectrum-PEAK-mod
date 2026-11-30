using UnityEngine;
using Zorro.Core;

[ExecuteAlways]
public class ScoutCannonAchievementZone : MonoBehaviour
{
	public Bounds bounds;

	private bool playerWasLaunched;

	private void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireCube(bounds.center, bounds.size);
	}

	private void Update()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		bounds.center = ((Component)this).transform.position;
		bounds.size = ((Component)this).transform.localScale;
	}

	private void FixedUpdate()
	{
		if (Application.isPlaying)
		{
			DetectPlayerWasLaunched();
			TestAchievement();
		}
	}

	private void DetectPlayerWasLaunched()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)Character.localCharacter) && bounds.Contains(Character.localCharacter.Center) && Character.localCharacter.data.launchedByCannon && Character.localCharacter.Center.z < bounds.center.z + bounds.extents.z)
		{
			playerWasLaunched = true;
		}
	}

	private void TestAchievement()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (playerWasLaunched && Character.localCharacter.data.fallSeconds <= 0f && Character.localCharacter.data.isGrounded)
		{
			playerWasLaunched = false;
			if (Character.localCharacter.Center.z >= bounds.center.z + bounds.extents.z)
			{
				Singleton<AchievementManager>.Instance.ThrowAchievement(ACHIEVEMENTTYPE.DaredevilBadge);
			}
		}
	}
}
