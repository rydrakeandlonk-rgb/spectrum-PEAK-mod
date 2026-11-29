using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class MagicBean : ItemComponent
{
	private bool isPlanted;

	public float timeToPlant;

	public MagicBeanVine plantPrefab;

	public float snapToVerticalAngle = 15f;

	private List<Vector3> raycastSpotsTest = new List<Vector3>();

	private RaycastHit raycastResult;

	private Vector3 averageNormal;

	public void Update()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		if (!((MonoBehaviourPun)this).photonView.IsMine)
		{
			return;
		}
		if (item.itemState == ItemState.Held)
		{
			GetData<OptionableBoolItemData>(DataEntryKey.Used).HasData = true;
		}
		else if (PhotonNetwork.IsMasterClient && isPlanted)
		{
			timeToPlant -= Time.deltaTime;
			if (timeToPlant <= 0f)
			{
				float vineDistance = GetVineDistance(((Component)this).transform.position, averageNormal);
				Quaternion val = Quaternion.LookRotation(Vector3.Cross(averageNormal, Vector3.right), averageNormal);
				PhotonNetwork.InstantiateRoomObject(((Object)plantPrefab).name, ((Component)this).transform.position, val, (byte)0, (object[])null).GetComponent<PhotonView>().RPC("RPC_GrowVine", (RpcTarget)0, new object[2]
				{
					vineDistance,
					(float)PhotonNetwork.Time
				});
				PhotonNetwork.Destroy(((Component)this).gameObject);
			}
		}
	}

	private void DebugValue()
	{
		if (HasData(DataEntryKey.Used))
		{
			Debug.Log((object)GetData<BoolItemData>(DataEntryKey.Used).Value);
		}
		else
		{
			Debug.Log((object)"No data");
		}
	}

	public override void OnInstanceDataSet()
	{
	}

	private void OnCollisionEnter(Collision collision)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		if (((MonoBehaviourPun)this).photonView.IsMine && item.itemState == ItemState.Ground && GetData<OptionableBoolItemData>(DataEntryKey.Used).HasData && HelperFunctions.IsLayerInLayerMask(HelperFunctions.LayerType.TerrainMap, collision.gameObject.layer))
		{
			item.SetKinematicNetworked(value: true, item.transform.position, item.transform.rotation);
			DoNormalRaycasts(collision.contacts[0].point, collision.contacts[0].normal);
			isPlanted = true;
		}
	}

	private float GetVineDistance(Vector3 startPos, Vector3 direction)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		RaycastHit[] array = new RaycastHit[128];
		int num = HelperFunctions.LineCheckAll(startPos, startPos + direction * plantPrefab.maxLength, HelperFunctions.LayerType.TerrainMap, array, 0f, (QueryTriggerInteraction)1);
		float num2 = plantPrefab.maxLength;
		for (int i = 0; i < num; i++)
		{
			RaycastHit val = array[i];
			if (Object.op_Implicit((Object)(object)val.collider) && val.distance > 0.7f && val.distance < num2)
			{
				num2 = val.distance;
			}
		}
		return num2;
	}

	private void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.green;
		foreach (Vector3 item in raycastSpotsTest)
		{
			Gizmos.DrawSphere(item, 0.1f);
			Gizmos.DrawLine(((Component)this).transform.position, ((Component)this).transform.position + averageNormal);
		}
	}

	private void TestRaycast()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		DoNormalRaycasts(((Component)this).transform.position, Vector3.up);
	}

	private void DoNormalRaycasts(Vector3 centralHit, Vector3 centralNormal)
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		raycastSpotsTest.Clear();
		List<Vector3> list = new List<Vector3>();
		float num = 0.2f;
		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				if (i != 0 || j != 0)
				{
					Vector3 val = Vector3.ProjectOnPlane(new Vector3((float)i, 0f, (float)j), centralNormal);
					Vector3 val2 = val.normalized * num;
					Vector3 val3 = centralHit + val2 + centralNormal;
					raycastSpotsTest.Add(val3);
					raycastResult = HelperFunctions.LineCheck(val3, val3 - centralNormal * 2f, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
					if ((Object)(object)raycastResult.collider != (Object)null)
					{
						list.Add(raycastResult.normal);
					}
				}
			}
			Vector3 val4 = centralNormal;
			foreach (Vector3 item in list)
			{
				val4 += item;
			}
			averageNormal = val4.normalized;
			if (Vector3.Angle(averageNormal, Vector3.up) < snapToVerticalAngle)
			{
				averageNormal = Vector3.up;
			}
		}
	}
}
