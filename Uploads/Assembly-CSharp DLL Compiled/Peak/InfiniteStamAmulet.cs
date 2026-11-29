using Peak.Afflictions;
using Photon.Pun;
using UnityEngine;

namespace Peak;

public class InfiniteStamAmulet : AmuletBase, IItemPocketBehavior
{
	private class DoubleJumpAmuletBehaviorInstance : ItemPocketBehaviorInstanceBase
	{
		private float tick;

		public float radius;

		public int petrifyPerSecond;

		public override void OnAddedToCharacter(Character newOwner)
		{
			tick = 0f;
		}

		public override void OnUpdate()
		{
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			if (!behaviorEnabled || !Object.op_Implicit((Object)(object)character))
			{
				return;
			}
			tick -= Time.deltaTime;
			if (tick <= 0f)
			{
				InfiniteStamAmulet infiniteStamAmulet = default;
				if ((Object)(object)character != (Object)null && itemSlot != null && (Object)(object)itemSlot.prefab != (Object)null && ((Component)itemSlot.prefab).TryGetComponent<InfiniteStamAmulet>(ref infiniteStamAmulet))
				{
					GameUtils.instance.photonView.RPC("AddMassAffliction", (RpcTarget)0, new object[3] { character.Center, radius, 1 });
					character.refs.afflictions.AddPetrify(petrifyPerSecond / 2);
				}
				tick = 0.5f;
			}
		}
	}

	[SerializeReference]
	public Affliction stamAffliction;

	public float radius;

	public int petrifyPerSecond = 2;

	[PunRPC]
	public void TryAddAfflictionToLocalCharacter(Vector3 origin)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (Vector3.Distance(Character.localCharacter.Center, origin) <= radius)
		{
			Character.localCharacter.refs.afflictions.AddAffliction(stamAffliction);
		}
	}

	public ItemPocketBehaviorInstanceBase CreateInstance()
	{
		return new DoubleJumpAmuletBehaviorInstance
		{
			radius = radius,
			petrifyPerSecond = petrifyPerSecond
		};
	}
}
