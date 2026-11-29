using Peak.Afflictions;
using Photon.Pun;
using UnityEngine;
using Zorro.Core;

namespace Peak;

public class RitualDaggerFeedBehavior : ItemComponent, IExtraFeedBehavior
{
	public float bonusStamina = 0.5f;

	public float infiniteStaminaTime = 10f;

	public void FeedeeAction(Character fedCharacter, Character feeder)
	{
	}

	public void FeederAction(Character feeder, Character fedCharacter)
	{
		((MonoBehaviourPun)this).photonView.RPC("RPC_RitualDaggerBuff", (RpcTarget)0, new object[1] { ((MonoBehaviourPun)fedCharacter).photonView.ViewID });
		((MonoBehaviour)item).StartCoroutine(item.ConsumeDelayed());
	}

	[PunRPC]
	private void RPC_RitualDaggerBuff(int excludeID)
	{
		Character localCharacter = Character.localCharacter;
		if (!localCharacter.data.dead && ((MonoBehaviourPun)localCharacter).photonView.ViewID != excludeID)
		{
			if (localCharacter.refs.afflictions.GetCurableStatusSum(curseIsCurable: false) >= 0.75f)
			{
				Singleton<AchievementManager>.Instance.ThrowAchievement(ACHIEVEMENTTYPE.LastResortBadge);
			}
			localCharacter.refs.afflictions.ClearAllStatus();
			localCharacter.AddExtraStamina(bonusStamina);
			if (infiniteStaminaTime > 0f)
			{
				localCharacter.refs.afflictions.AddAffliction(new Affliction_InfiniteStamina(infiniteStaminaTime));
			}
		}
	}

	public override void OnInstanceDataSet()
	{
	}
}
