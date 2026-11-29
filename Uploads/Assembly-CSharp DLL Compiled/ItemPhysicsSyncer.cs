using Photon.Pun;
using Unity.Mathematics;
using UnityEngine;
using Zorro.Core;

public class ItemPhysicsSyncer : PhotonBinaryStreamSerializer<ItemPhysicsSyncData>
{
	private Item m_item;

	private PhotonView m_photonView;

	private Optionable<Vector3> m_lastPos;

	public bool debug;

	[SerializeField]
	internal bool shouldSync = true;

	private float fixedDeltaTimes06;

	private double timeBetweenPackages;

	private int forceSyncFrames;

	private float m_fixedMaxAngleChangePerSecond;

	[SerializeField]
	private Vector3 lastRecievedLinearVelocity;

	[SerializeField]
	private Vector3 lastRecievedAngularVelocity;

	[SerializeField]
	private Vector3 lastRecievedPosition;

	protected virtual float maxAngleChangePerSecond => 90f;

	protected override void Awake()
	{
		base.Awake();
		m_photonView = ((Component)this).GetComponent<PhotonView>();
		m_item = ((Component)this).GetComponent<Item>();
		fixedDeltaTimes06 = Time.fixedDeltaTime * 0.6f;
		timeBetweenPackages = 1f / (float)PhotonNetwork.SerializationRate;
		m_fixedMaxAngleChangePerSecond = maxAngleChangePerSecond * Time.fixedDeltaTime;
	}

	public void ForceSyncForFrames(int frames = 10)
	{
		forceSyncFrames = frames;
	}

	private void FixedUpdate()
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		Rigidbody rig = m_item.rig;
		if (!((Object)(object)rig == (Object)null) && PhotonNetwork.InRoom && !m_photonView.IsMine && !RemoteValue.IsNone && shouldSync && m_item.itemState == ItemState.Ground && !m_lastPos.IsNone)
		{
			sinceLastPackage += fixedDeltaTimes06;
			float num = (float)((double)sinceLastPackage / timeBetweenPackages);
			ItemPhysicsSyncData value = RemoteValue.Value;
			Vector3 val = float3.op_Implicit(value.position);
			Vector3 val2 = Vector3.Lerp(m_lastPos.Value, val, num);
			Vector3 val3 = val2 - rig.position;
			lastRecievedPosition = val2;
			rig.MovePosition(rig.position + val3 * 0.5f);
			rig.MoveRotation(Quaternion.RotateTowards(rig.rotation, value.rotation, m_fixedMaxAngleChangePerSecond));
		}
	}

	public void ResetRecievedData()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		lastRecievedPosition = ((Component)this).transform.position;
		RemoteValue = Optionable<ItemPhysicsSyncData>.None;
	}

	public override ItemPhysicsSyncData GetDataToWrite()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		ItemPhysicsSyncData result = default;
		Rigidbody rig = m_item.rig;
		if ((Object)(object)rig != (Object)null)
		{
			result.linearVelocity = float3.op_Implicit(rig.linearVelocity);
			result.angularVelocity = float3.op_Implicit(rig.angularVelocity);
			result.position = float3.op_Implicit(rig.position);
			result.rotation = rig.rotation;
		}
		return result;
	}

	public override bool ShouldSendData()
	{
		if (forceSyncFrames > 0 && m_item.itemState == ItemState.Ground)
		{
			forceSyncFrames--;
			return true;
		}
		if (!shouldSync)
		{
			return false;
		}
		if (!m_item.rig.isKinematic && !m_item.rig.IsSleeping())
		{
			return m_item.itemState == ItemState.Ground;
		}
		return false;
	}

	public override void OnDataReceived(ItemPhysicsSyncData data)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		if (debug)
		{
			Debug.Log((object)"RECIEVED DATA 1");
		}
		base.OnDataReceived(data);
		Rigidbody rig = m_item.rig;
		if ((Object)(object)rig == (Object)null || m_item.itemState != ItemState.Ground)
		{
			return;
		}
		if (!shouldSync)
		{
			if (debug)
			{
				Debug.Log((object)"SHOULDSYNC OFF");
			}
		}
		else if (!rig.isKinematic)
		{
			if (debug)
			{
				Debug.Log((object)"RECIEVED DATA 2");
			}
			m_lastPos = Optionable<Vector3>.Some(rig.position);
			rig.linearVelocity = float3.op_Implicit(data.linearVelocity);
			rig.angularVelocity = float3.op_Implicit(data.angularVelocity);
			lastRecievedLinearVelocity = float3.op_Implicit(data.linearVelocity);
			lastRecievedAngularVelocity = float3.op_Implicit(data.angularVelocity);
		}
	}
}
