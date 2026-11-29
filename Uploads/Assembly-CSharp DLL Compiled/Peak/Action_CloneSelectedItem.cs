using System;
using DG.Tweening;
using Photon.Pun;
using UnityEngine;
using pworld.Scripts.Extensions;

namespace Peak;

public class Action_CloneSelectedItem : ItemAction
{
	public GameObject particle;

	public GameObject particleFail;

	public LineRenderer lr;

	public int petrify;

	public int petrifyMystical;

	public float range;

	public override void RunAction()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		Vector3 val = Vector3.zero;
		if (Object.op_Implicit((Object)(object)base.item.holderCharacter) && base.item.holderCharacter.IsLocal)
		{
			Interaction.instance.DoInteractableRaycasts(out var interactableResult, range);
			if (interactableResult != null)
			{
				Item item = interactableResult as Item;
				if ((Object)(object)item != (Object)null)
				{
					if (item.itemTags.HasFlag(Item.ItemTags.ScoutAmulet) || item.itemTags.HasFlag(Item.ItemTags.NonCloneable))
					{
						return;
					}
					int num = (item.itemTags.HasFlag(Item.ItemTags.Mystical) ? petrifyMystical : petrify);
					((MonoBehaviourPun)item).photonView.RPC("RPC_Clone", (RpcTarget)2, Array.Empty<object>());
					base.item.holderCharacter.refs.afflictions.AddPetrify(num);
					flag = true;
					val = item.rig.worldCenterOfMass - ((Component)MainCamera.instance).transform.forward * 0.5f;
				}
			}
		}
		if (!flag)
		{
			Transform transform = ((Component)MainCamera.instance).transform;
			RaycastHit val2 = default;
			if (PExt.Raycast(ExtCamera.ForwardRay<Transform>(transform), ref val2, HelperFunctions.LayerType.AllPhysicalExceptDefault.ToLayerMask(), 0f))
			{
				val = ((!(Vector3.Distance(val2.point, transform.position) < 4f)) ? (transform.position + transform.forward * 4f) : val2.point);
			}
			else
			{
				val = transform.position + transform.forward * 4f;
			}
		}
		((MonoBehaviourPun)base.item).photonView.RPC("RPCA_Shoot", (RpcTarget)0, new object[2] { val, flag });
	}

	[PunRPC]
	private void RPCA_Shoot(Vector3 endPoint, bool success)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected Obj, but got Unknown
		Object.Destroy((Object)(object)Object.Instantiate<GameObject>(success ? particle : particleFail, endPoint, Quaternion.identity), 1f);
		((Renderer)lr).enabled = true;
		Vector3[] positions = new Vector3[2]
		{
			((Component)this).transform.position,
			endPoint
		};
		lr.SetPositions(positions);
		Color2 val = new Color2(Color.white, Color.white);
		Color2 val2 = new Color2(Color.black, Color.black);
		GamefeelHandler.instance.AddPerlinShakeProximity(((Component)this).transform.position, 10f);
		TweenSettingsExtensions.OnComplete<Tweener>(ShortcutExtensions.DOColor(lr, val, val2, 0.5f), (TweenCallback)(() =>
		{
			((Renderer)lr).enabled = false;
		}));
	}
}
