using Photon.Pun;
using UnityEngine;
using pworld.Scripts.Extensions;

public class RopeSpool : ItemComponent
{
	public float segments;

	public float minSegments = 3.5f;

	public float ropeStartFuel = 60f;

	private float ropeFuel = 60f;

	public GameObject ropePrefab;

	public Transform ropeBase;

	public Transform ropeStart;

	public Transform ropeSpoolTf;

	public GameObject ropeInstance;

	public Rigidbody rig;

	public Rope rope;

	private float scroll;

	private float segsVel;

	private RopeTier ropeTier;

	public bool isAntiRope;

	public bool IsOutOfRope => ropeFuel <= 2f;

	public float RopeFuel
	{
		get
		{
			return GetData(DataEntryKey.Fuel, DefaultFuel).Value;
		}
		set
		{
			GetData(DataEntryKey.Fuel, DefaultFuel).Value = value;
			ropeFuel = value;
			if (ropeFuel <= 2f)
			{
				int num = (((Object)(object)item.holderCharacter == (Object)null) ? (-1) : ((MonoBehaviourPun)item.holderCharacter).photonView.ViewID);
				((MonoBehaviourPun)this).photonView.RPC("Consume", (RpcTarget)0, new object[1] { num });
			}
			item.SetUseRemainingPercentage(ropeFuel / ropeStartFuel);
		}
	}

	public float Segments
	{
		get
		{
			return segments;
		}
		set
		{
			segments = value;
		}
	}

	private FloatItemData DefaultFuel()
	{
		return new FloatItemData
		{
			Value = ropeStartFuel
		};
	}

	public override void Awake()
	{
		base.Awake();
		ropeTier = ((Component)this).GetComponent<RopeTier>();
		rig = ((Component)this).GetComponent<Rigidbody>();
	}

	private void OnDestroy()
	{
		if (item.itemState == ItemState.Held && ((MonoBehaviourPun)this).photonView.IsMine)
		{
			ClearRope();
		}
		if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			ropeFuel = RopeFuel;
			item.SetUseRemainingPercentage(ropeFuel / ropeStartFuel);
		}
	}

	private void Update()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (item.itemState == ItemState.Held && !IsOutOfRope && ((MonoBehaviourPun)this).photonView.IsMine)
		{
			if ((Object)(object)ropeInstance == (Object)null && !IsOutOfRope)
			{
				ropeInstance = PhotonNetwork.Instantiate(((Object)ropePrefab).name, ropeBase.position, ropeBase.rotation, (byte)0, (object[])null);
				rope = ropeInstance.GetComponent<Rope>();
				((MonoBehaviourPun)rope).photonView.RPC("AttachToSpool_Rpc", (RpcTarget)3, new object[1] { ((MonoBehaviourPun)this).photonView });
				Segments = 0f;
				segsVel = 0f;
				scroll = 0f;
				rope.Segments = Segments;
			}
			item.SetUseRemainingPercentage(ExtDataTypes.Clamp01((ropeFuel - rope.Segments) / ropeStartFuel));
			if (item.holderCharacter.input.scrollForwardIsPressed)
			{
				scroll = 0.4f;
			}
			else if (item.holderCharacter.input.scrollBackwardIsPressed)
			{
				scroll = -0.4f;
			}
			else
			{
				scroll = item.holderCharacter.input.scrollInput;
			}
			if (ropeTier.LookingToPlaceAnchor)
			{
				scroll = 0f;
				segsVel = 0f;
			}
		}
	}

	private void FixedUpdate()
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		segsVel = Mathf.Lerp(segsVel, scroll, Time.fixedDeltaTime * 4f);
		segsVel = Mathf.Clamp(segsVel, -1f, 5f);
		if (((MonoBehaviourPun)this).photonView.IsMine && (Object)(object)rope != (Object)null)
		{
			Segments += segsVel * Time.fixedDeltaTime * 25f;
			Segments = Mathf.Clamp(Segments, minSegments, Mathf.Min(ropeFuel, (float)Rope.MaxSegments));
			float num = Segments - rope.Segments;
			Transform transform = ((Component)ropeSpoolTf).transform;
			transform.localEulerAngles += new Vector3(0f, 0f, num * -50f);
			rope.Segments = Segments;
		}
	}

	public void ClearRope()
	{
		if ((Object)(object)ropeInstance != (Object)null)
		{
			PhotonNetwork.Destroy(((MonoBehaviourPun)rope).photonView);
		}
		rope = null;
	}

	public override void OnInstanceDataSet()
	{
		if (HasData(DataEntryKey.Fuel))
		{
			ropeFuel = GetData<FloatItemData>(DataEntryKey.Fuel).Value;
		}
	}
}
