using Photon.Pun;
using UnityEngine;

namespace Peak;

public class LavaSphere : Lava
{
	public float radius = 1f;

	public Transform onlyAboveTransform;

	protected override bool OutsideBounds(Vector3 pos)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (Vector3.Distance(pos, ((Component)this).transform.position) > radius)
		{
			return true;
		}
		if (Object.op_Implicit((Object)(object)onlyAboveTransform) && pos.y < onlyAboveTransform.position.y)
		{
			return true;
		}
		return false;
	}

	private void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(((Component)this).transform.position, radius);
	}

	protected override bool ValidIdolSacrifice(Item item)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (!isKiln || !((MonoBehaviourPun)item).photonView.IsMine || OutsideBounds(item.Center()) || !item.itemTags.HasFlag(Item.ItemTags.GoldenIdol))
		{
			return false;
		}
		return true;
	}
}
