using Photon.Pun;
using UnityEngine;

public class TempleEntranceRope : RopeAnchorWithRope
{
	public float baseScoutWeight;

	public float weightPerSegment;

	public float currentWeight;

	[Header("Weight at which the door will lock open.")]
	public float lockWeight;

	public Rigidbody doorRb;

	public float doorHeightPerWeight;

	public float maxDoorHeight;

	public float doorLerpSpeedUp;

	public float maxDoorMoveSpeedUp;

	public float doorMoveSpeedDown;

	private Vector3 doorStartingPosition;

	private Vector3 currentDoorTarget;

	private bool lockedOpen;

	public override void Awake()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		base.Awake();
		doorStartingPosition = ((Component)doorRb).transform.position;
	}

	public void Update()
	{
		if (PhotonNetwork.InRoom)
		{
			UpdateWeight();
		}
	}

	public void FixedUpdate()
	{
		UpdateDoorOpen();
	}

	private void SetWeightRPC(float weight)
	{
		currentWeight = weight;
		if (currentWeight > lockWeight)
		{
			lockedOpen = true;
		}
	}

	private void UpdateDescent()
	{
		_ = currentWeight / weightPerSegment;
	}

	private void UpdateDoorOpen()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		float num = Mathf.Min(doorHeightPerWeight * currentWeight, maxDoorHeight);
		currentDoorTarget = doorStartingPosition + Vector3.up * num;
		Vector3 val = currentDoorTarget - ((Component)doorRb).transform.position;
		if (val.y > 0f)
		{
			Vector3 val2 = Vector3.ClampMagnitude(Vector3.Lerp(doorRb.position, currentDoorTarget, doorLerpSpeedUp * Time.fixedDeltaTime) - doorRb.position, maxDoorMoveSpeedUp * Time.fixedDeltaTime);
			doorRb.MovePosition(doorRb.position + val2);
		}
		else if (val.y < 0f)
		{
			doorRb.MovePosition(Vector3.MoveTowards(doorRb.position, currentDoorTarget, doorMoveSpeedDown * Time.fixedDeltaTime));
		}
	}

	public override void OnJoinedRoom()
	{
		base.OnJoinedRoom();
		if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			((MonoBehaviourPun)this).photonView.RPC("SetWeightRPC", (RpcTarget)0, new object[1] { currentWeight });
		}
	}

	private void UpdateWeight()
	{
		if (!((MonoBehaviourPun)this).photonView.IsMine || !Object.op_Implicit((Object)(object)rope))
		{
			return;
		}
		float num = 0f;
		foreach (Character item in rope.charactersClimbing)
		{
			num += baseScoutWeight;
			num += item.refs.afflictions.GetCurrentStatus(CharacterAfflictions.STATUSTYPE.Weight);
		}
		if ((!lockedOpen || num > currentWeight) && currentWeight != num)
		{
			((MonoBehaviourPun)this).photonView.RPC("SetWeightRPC", (RpcTarget)0, new object[1] { num });
		}
	}
}
