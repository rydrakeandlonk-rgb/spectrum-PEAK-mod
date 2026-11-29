using Photon.Pun;
using UnityEngine;
using Zorro.Core;

public class Constructable : ItemComponent
{
	public ConstructablePreview previewPrefab;

	public GameObject constructedPrefab;

	public float maxPreviewDistance;

	public float maxConstructDistance;

	public float maxConstructVerticalAngle;

	public bool angleToNormal;

	[SerializeField]
	public ConstructablePreview currentPreview;

	public float angleOffset;

	public bool isAngleable;

	protected RaycastHit currentConstructHit;

	protected bool constructing;

	private RaycastHit[] hitCache;

	private bool valid;

	public override void OnInstanceDataSet()
	{
	}

	public override void Awake()
	{
		base.Awake();
		hitCache = new RaycastHit[64];
	}

	protected virtual void Update()
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)item.holderCharacter) && item.holderCharacter.IsLocal)
		{
			if (!constructing)
			{
				TryUpdatePreview();
			}
			else if (constructing && Vector3.Distance(((Component)MainCamera.instance).transform.position, currentConstructHit.point) > maxConstructDistance)
			{
				DestroyPreview();
				item.CancelUsePrimary();
			}
		}
		else
		{
			DestroyPreview();
		}
		if (!valid)
		{
			item.overrideUsability = Optionable<bool>.Some(false);
		}
		else
		{
			item.overrideUsability = Optionable<bool>.None;
		}
	}

	private void OnDestroy()
	{
		DestroyPreview();
	}

	public virtual void TryUpdatePreview()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = ((Component)MainCamera.instance).transform.position;
		Vector3 position2 = ((Component)MainCamera.instance).transform.position;
		Vector3 forward = ((Component)MainCamera.instance).transform.forward;
		RaycastHit val = (currentConstructHit = HelperFunctions.LineCheckIgnoreItem(position, position2 + forward.normalized * maxConstructDistance, HelperFunctions.LayerType.TerrainMap, hitCache, item));
		valid = CurrentHitIsValid();
		if ((Object)(object)val.collider == (Object)null)
		{
			DestroyPreview();
		}
		else
		{
			CreateOrMovePreview();
		}
	}

	private void OnDrawGizmosSelected()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)currentConstructHit.collider != (Object)null)
		{
			Gizmos.color = Color.green;
			Gizmos.DrawSphere(currentConstructHit.point, 0.5f);
		}
	}

	private void CreateOrMovePreview()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)currentPreview == (Object)null)
		{
			currentPreview = Object.Instantiate<ConstructablePreview>(previewPrefab);
			if (isAngleable)
			{
				UpdateAngle();
			}
		}
		((Component)currentPreview).transform.position = currentConstructHit.point;
		Vector3 val;
		if (angleToNormal)
		{
			val = Vector3.ProjectOnPlane(((Component)MainCamera.instance).transform.forward, currentConstructHit.normal);
			Vector3 normalized = val.normalized;
			((Component)currentPreview).transform.rotation = Quaternion.LookRotation(normalized, currentConstructHit.normal);
		}
		else
		{
			val = Vector3.ProjectOnPlane(((Component)MainCamera.instance).transform.forward, Vector3.up);
			Vector3 normalized2 = val.normalized;
			((Component)currentPreview).transform.rotation = Quaternion.LookRotation(normalized2, Vector3.up);
		}
		if (!currentPreview.CollisionValid())
		{
			valid = false;
		}
		currentPreview.SetValid(valid);
	}

	internal void DestroyPreview()
	{
		constructing = false;
		if ((Object)(object)currentPreview != (Object)null)
		{
			Object.Destroy((Object)(object)((Component)currentPreview).gameObject);
		}
	}

	private bool CurrentHitIsValid()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (currentConstructHit.distance > maxConstructDistance)
		{
			return false;
		}
		if (maxConstructVerticalAngle > 0f && Vector3.Angle(Vector3.up, currentConstructHit.normal) > maxConstructVerticalAngle)
		{
			return false;
		}
		return true;
	}

	public virtual void StartConstruction()
	{
		if (valid)
		{
			constructing = true;
		}
	}

	public virtual GameObject FinishConstruction()
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		if (!constructing)
		{
			return null;
		}
		if ((Object)(object)currentPreview == (Object)null)
		{
			return null;
		}
		GameObject val = null;
		if ((Object)(object)constructedPrefab.GetComponent<PhotonView>() == (Object)null)
		{
			((MonoBehaviourPun)this).photonView.RPC("CreatePrefabRPC", (RpcTarget)3, new object[2]
			{
				((Component)currentPreview).transform.position,
				((Component)currentPreview).transform.rotation
			});
		}
		else
		{
			val = PhotonNetwork.Instantiate(((Object)constructedPrefab).name, ((Component)currentPreview).transform.position, ((Component)currentPreview).transform.rotation, (byte)0, (object[])null);
			if (isAngleable)
			{
				((MonoBehaviourPun)this).photonView.RPC("AngleIt", (RpcTarget)3, new object[2]
				{
					val.GetComponent<PhotonView>(),
					angleOffset
				});
			}
		}
		if (item.holderCharacter.IsLocal)
		{
			GameUtils.instance.IncrementPermanentItemsPlaced();
		}
		if ((Object)(object)Character.localCharacter.data.currentItem == (Object)(object)item)
		{
			Player.localPlayer.EmptySlot(Character.localCharacter.refs.items.currentSelectedSlot);
			Character.localCharacter.refs.afflictions.UpdateWeight();
		}
		PhotonNetwork.Destroy(((Component)this).gameObject);
		return val;
	}

	public void UpdateAngle()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)currentPreview != (Object)null)
		{
			((Component)currentPreview).transform.GetChild(0).GetChild(0).localEulerAngles = new Vector3(-45f + angleOffset, 0f, 0f);
		}
	}

	[PunRPC]
	protected void CreatePrefabRPC(Vector3 position, Quaternion rotation)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Object.Instantiate<GameObject>(constructedPrefab, position, rotation);
	}

	[PunRPC]
	protected void AngleIt(PhotonView view, float angle)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		((Component)((Component)view).transform.GetChild(0)).transform.localEulerAngles = new Vector3(-45f + angle, 0f, 0f);
	}
}
