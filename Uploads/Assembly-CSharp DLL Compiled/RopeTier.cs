using System;
using Photon.Pun;
using UnityEngine;
using Zorro.Core;

public class RopeTier : ItemComponent
{
	public GameObject anchorPreview;

	public GameObject anchorPrefab;

	public float maxAnchorGhostDistance = 10f;

	public float maxAnchorDistance = 5f;

	public float castTime;

	public GameObject sfx;

	private Nullable goodAnchorPlace;

	public float timeWithGoodAnchor;

	private RopeSpool spool;

	public RopeAnchor ropeAnchor;

	private bool releaseCheck;

	public bool LookingToPlaceAnchor => (Object)(object)ropeAnchor != (Object)null;

	public override void Awake()
	{
		base.Awake();
		spool = ((Component)this).GetComponent<RopeSpool>();
	}

	private void Start()
	{
		if (Object.op_Implicit((Object)(object)sfx))
		{
			sfx.SetActive(Object.op_Implicit((Object)(object)item) && item.itemState != ItemState.InBackpack);
		}
	}

	public override void OnInstanceDataSet()
	{
	}

	private void OnDestroy()
	{
		if (Object.op_Implicit((Object)(object)ropeAnchor))
		{
			Object.DestroyImmediate((Object)(object)((Component)ropeAnchor).gameObject);
		}
	}

	public void Update()
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		if (!((MonoBehaviourPun)this).photonView.IsMine || item.itemState != ItemState.Held)
		{
			return;
		}
		if (releaseCheck)
		{
			if (Character.localCharacter.input.usePrimaryWasReleased)
			{
				releaseCheck = false;
			}
			return;
		}
		if (!Character.localCharacter.input.usePrimaryIsPressed)
		{
			item.overrideProgress = 0f;
			item.overrideForceProgress = false;
			if ((Object)(object)ropeAnchor != (Object)null)
			{
				Object.DestroyImmediate((Object)(object)((Component)ropeAnchor).gameObject);
			}
			return;
		}
		if ((Object)(object)ropeAnchor != (Object)null && goodAnchorPlace.HasValue)
		{
			RaycastHit value = goodAnchorPlace.Value;
			if (Vector3.Distance(value.point, ((Component)this).transform.position) > maxAnchorGhostDistance)
			{
				item.overrideProgress = 0f;
				item.overrideForceProgress = false;
				Object.DestroyImmediate((Object)(object)((Component)ropeAnchor).gameObject);
				return;
			}
		}
		if ((Object)(object)ropeAnchor == (Object)null)
		{
			ropeAnchor = Object.Instantiate<GameObject>(anchorPreview).GetComponent<RopeAnchor>();
			((Component)ropeAnchor.anchorPoint).gameObject.SetActive(false);
			goodAnchorPlace = null;
			timeWithGoodAnchor = 0f;
		}
		if (!goodAnchorPlace.HasValue)
		{
			Transform transform = ((Component)MainCamera.instance).transform;
			Vector3 position = transform.position;
			RaycastHit value2 = HelperFunctions.LineCheck(position, position + transform.forward * maxAnchorGhostDistance, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
			Debug.DrawLine(position, value2.point, Color.red);
			if (!((Object)(object)value2.collider == (Object)null))
			{
				float num = Vector3.Distance(value2.point, item.holderCharacter.Center);
				ropeAnchor.Ghost = true;
				((Component)ropeAnchor).transform.position = value2.point;
				((Component)ropeAnchor).transform.forward = Vector3.Cross(transform.right, value2.normal);
				((Component)ropeAnchor).transform.up = value2.normal;
				if (num < maxAnchorDistance)
				{
					goodAnchorPlace = value2;
					ropeAnchor.Ghost = false;
				}
			}
			return;
		}
		item.overrideForceProgress = false;
		if (goodAnchorPlace.HasValue)
		{
			timeWithGoodAnchor += Time.deltaTime;
			item.overrideForceProgress = true;
			item.overrideProgress = timeWithGoodAnchor / castTime;
			if (!(timeWithGoodAnchor < castTime))
			{
				item.overrideForceProgress = false;
				item.overrideProgress = 0f;
				float lengthInMeters = spool.rope.GetLengthInMeters();
				Singleton<AchievementManager>.Instance.AddToRunBasedFloat(RUNBASEDVALUETYPE.RopePlaced, lengthInMeters);
				SpawnRope(((Component)ropeAnchor).transform.position, ((Component)ropeAnchor).transform.rotation);
				Object.DestroyImmediate((Object)(object)((Component)ropeAnchor).gameObject);
				releaseCheck = true;
				ropeAnchor = null;
			}
		}
	}

	private void SpawnRope(Vector3 pos, Quaternion rot)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = PhotonNetwork.Instantiate(((Object)anchorPrefab).name, pos, rot, (byte)0, (object[])null);
		GameUtils.instance.IncrementPermanentItemsPlaced();
		((MonoBehaviourPun)spool.rope).photonView.RPC("AttachToAnchor_Rpc", (RpcTarget)3, new object[2]
		{
			val.GetComponent<PhotonView>(),
			spool.rope.Segments
		});
	}

	public override void OnDisable()
	{
		if (Object.op_Implicit((Object)(object)item))
		{
			item.overrideForceProgress = false;
			item.overrideProgress = 0f;
		}
		((MonoBehaviourPunCallbacks)this).OnDisable();
	}
}
