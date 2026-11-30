using System;
using Photon.Pun;
using UnityEngine;
using Zorro.Core;
using pworld.Scripts.Extensions;

public class VineShooter : ItemComponent
{
	public GameObject vinePrefab;

	public GameObject disableOnFire;

	public float maxLength = 40f;

	private Action_ReduceUses actionReduceUses;

	public override void Awake()
	{
		actionReduceUses = ((Component)this).GetComponent<Action_ReduceUses>();
		base.Awake();
		Item item = base.item;
		item.OnPrimaryFinishedCast = (Action)Delegate.Combine(item.OnPrimaryFinishedCast, new Action(OnPrimaryFinishedCast));
	}

	private void OnDestroy()
	{
		Item item = base.item;
		item.OnPrimaryFinishedCast = (Action)Delegate.Remove(item.OnPrimaryFinishedCast, new Action(OnPrimaryFinishedCast));
	}

	public void Update()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		item.overrideUsability = Optionable<bool>.Some(WillAttach(out var _));
	}

	private void OnPrimaryFinishedCast()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		if (!WillAttach(out var hit))
		{
			return;
		}
		if ((Object)(object)disableOnFire != (Object)null)
		{
			disableOnFire.SetActive(false);
		}
		JungleVine component = vinePrefab.GetComponent<JungleVine>();
		Vector2 val = new Vector2(component.minDown, component.maxDown);
		int num = 10;
		RaycastHit val4 = default;
		for (int i = 0; i < num; i++)
		{
			float num2 = 0f - ExtDataTypes.PRndRange(Vector2.Lerp(val, Vector2.zero, (float)i / ((float)num - 1f)));
			Transform transform = ((Component)MainCamera.instance).transform;
			Vector3 val2 = transform.position + transform.forward;
			Vector3 val3 = transform.position - Vector3.up * 0.2f;
			if (Physics.Raycast(val2, Vector3.down, ref val4, 4f, LayerMask.op_Implicit(HelperFunctions.LayerType.TerrainMap.ToLayerMask()), (QueryTriggerInteraction)0))
			{
				val3 = val4.point + Vector3.up * 1.5f;
			}
			if (JungleVine.CheckVinePath(val3, hit.point, num2, out var mid))
			{
				PhotonNetwork.Instantiate(((Object)vinePrefab).name, val3, Quaternion.identity, (byte)0, (object[])null).GetComponent<JungleVine>().photonView.RPC("ForceBuildVine_RPC", (RpcTarget)3, new object[4] { val3, hit.point, num2, mid });
				actionReduceUses.RunAction();
				Debug.DrawLine(val3, hit.point, Color.green, 5f);
				GameUtils.instance.IncrementPermanentItemsPlaced();
				break;
			}
			Debug.DrawLine(val3, hit.point, Color.red, 5f);
		}
	}

	public bool WillAttach(out RaycastHit hit)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		hit = default;
		if (!Character.localCharacter.data.isGrounded)
		{
			return false;
		}
		if (!Physics.Raycast(((Component)MainCamera.instance).transform.position, ((Component)MainCamera.instance).transform.forward, ref hit, maxLength, LayerMask.op_Implicit(HelperFunctions.LayerType.TerrainMap.ToLayerMask()), (QueryTriggerInteraction)0))
		{
			return false;
		}
		Vector3 up = Vector3.up;
		Vector3 val = hit.point - ((Component)MainCamera.instance).transform.position;
		float num = Vector3.Dot(up, val.normalized);
		if (num > 0.6f || num < -0.7f)
		{
			return false;
		}
		Vector3 up2 = Vector3.up;
		val = hit.point - ((Component)MainCamera.instance).transform.position;
		if (Vector3.Dot(up2, val.normalized) > 0.5f)
		{
			return false;
		}
		return true;
	}

	public override void OnInstanceDataSet()
	{
	}
}
