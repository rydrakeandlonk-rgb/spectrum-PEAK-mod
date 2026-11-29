using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class Beehive : ItemComponent
{
	public bool spawnBees = true;

	public BeeSwarm beeSwarmPrefab;

	public BeeSwarm currentBees;

	public int instanceID;

	private static int currentMaxInstanceID = 1;

	public static List<Beehive> ALL_BEEHIVES = new List<Beehive>();

	private bool initialized;

	public override void OnJoinedRoom()
	{
		Init();
	}

	public void Start()
	{
		if (PhotonNetwork.InRoom)
		{
			Init();
		}
	}

	private void Init()
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		if (initialized)
		{
			return;
		}
		initialized = true;
		if (PhotonNetwork.IsMasterClient)
		{
			if (!HasData(DataEntryKey.InstanceID))
			{
				instanceID = currentMaxInstanceID;
				currentMaxInstanceID++;
				((MonoBehaviourPun)this).photonView.RPC("SetInstanceIDRPC", (RpcTarget)0, new object[2] { instanceID, currentMaxInstanceID });
			}
			if (!HasData(DataEntryKey.SpawnedBees) && spawnBees)
			{
				currentBees = PhotonNetwork.Instantiate(((Object)((Component)beeSwarmPrefab).gameObject).name, ((Component)this).transform.position, Quaternion.identity, (byte)0, (object[])null).GetComponent<BeeSwarm>();
				currentBees.SetBeehive(this);
				GetData<BoolItemData>(DataEntryKey.SpawnedBees).Value = true;
			}
		}
	}

	public override void OnInstanceDataSet()
	{
		instanceID = GetData<IntItemData>(DataEntryKey.InstanceID).Value;
	}

	[PunRPC]
	public void SetInstanceIDRPC(int instanceID, int maxInstanceID)
	{
		GetData<IntItemData>(DataEntryKey.InstanceID).Value = instanceID;
		currentMaxInstanceID = maxInstanceID;
	}

	public override void OnEnable()
	{
		((MonoBehaviourPunCallbacks)this).OnEnable();
		ALL_BEEHIVES.Add(this);
	}

	public override void OnDisable()
	{
		((MonoBehaviourPunCallbacks)this).OnDisable();
		ALL_BEEHIVES.Remove(this);
	}

	public static Beehive GetBeehive(int instanceID)
	{
		for (int i = 0; i < ALL_BEEHIVES.Count; i++)
		{
			if ((Object)(object)ALL_BEEHIVES[i] != (Object)null && ALL_BEEHIVES[i].instanceID == instanceID)
			{
				return ALL_BEEHIVES[i];
			}
		}
		return null;
	}

	private void OnDestroy()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (PhotonNetwork.IsMasterClient && (Object)(object)currentBees != (Object)null)
		{
			currentBees.HiveDestroyed(item.Center());
		}
	}
}
