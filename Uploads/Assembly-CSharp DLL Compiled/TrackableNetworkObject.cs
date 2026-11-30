using System;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

[RequireComponent(typeof(PhotonView))]
public class TrackableNetworkObject : ItemComponent
{
	public static List<TrackableNetworkObject> ALL_TRACKABLES = new List<TrackableNetworkObject>();

	public int instanceID;

	private static int currentMaxInstanceID = 1;

	public TrackNetworkedObject currentTracker;

	public static Action<int> OnTrackableObjectCreated;

	public static Action<int> OnTrackableObjectConsumed;

	public bool autoSpawnTracker;

	public TrackNetworkedObject trackerToSpawn;

	public PhotonView photonView { get; private set; }

	public bool hasTracker => (Object)(object)currentTracker != (Object)null;

	public override void Awake()
	{
		base.Awake();
		photonView = ((Component)this).GetComponent<PhotonView>();
	}

	private void OnEnable()
	{
		ALL_TRACKABLES.Add(this);
		GlobalEvents.OnItemConsumed = (Action<Item, Character>)Delegate.Combine(GlobalEvents.OnItemConsumed, new Action<Item, Character>(TestItemConsumed));
	}

	public void OnDisable()
	{
		ALL_TRACKABLES.Remove(this);
		GlobalEvents.OnItemConsumed = (Action<Item, Character>)Delegate.Remove(GlobalEvents.OnItemConsumed, new Action<Item, Character>(TestItemConsumed));
	}

	private void TestItemConsumed(Item consumedItem, Character consumer)
	{
		if ((Object)(object)consumedItem == (Object)(object)item && OnTrackableObjectConsumed != null)
		{
			OnTrackableObjectConsumed(instanceID);
		}
	}

	private IEnumerator Start()
	{
		while (!PhotonNetwork.InRoom)
		{
			yield return null;
		}
		TryInitIfMaster();
	}

	public override void OnJoinedRoom()
	{
		((MonoBehaviourPunCallbacks)this).OnJoinedRoom();
		TryInitIfMaster();
	}

	private void TryInitIfMaster()
	{
		if (PhotonNetwork.IsMasterClient)
		{
			Init();
		}
		if (OnTrackableObjectCreated != null)
		{
			OnTrackableObjectCreated(instanceID);
		}
	}

	public static TrackableNetworkObject GetTrackableObject(int instanceID)
	{
		for (int i = 0; i < ALL_TRACKABLES.Count; i++)
		{
			if ((Object)(object)ALL_TRACKABLES[i] != (Object)null && ALL_TRACKABLES[i].instanceID == instanceID)
			{
				return ALL_TRACKABLES[i];
			}
		}
		return null;
	}

	private void Init()
	{
		if (PhotonNetwork.InRoom && PhotonNetwork.IsMasterClient && GetData<IntItemData>(DataEntryKey.InstanceID).Value == 0)
		{
			instanceID = currentMaxInstanceID;
			currentMaxInstanceID++;
			photonView.RPC("SetInstanceIDRPC", (RpcTarget)0, new object[3] { instanceID, currentMaxInstanceID, autoSpawnTracker });
		}
	}

	public override void OnInstanceDataSet()
	{
		instanceID = GetData<IntItemData>(DataEntryKey.InstanceID).Value;
	}

	[PunRPC]
	public void SetInstanceIDRPC(int instanceID, int maxInstanceID, bool autoSpawnTracker)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		GetData<IntItemData>(DataEntryKey.InstanceID).Value = instanceID;
		this.instanceID = instanceID;
		currentMaxInstanceID = maxInstanceID;
		if (autoSpawnTracker)
		{
			Object.Instantiate<TrackNetworkedObject>(trackerToSpawn, ((Component)this).transform.position, ((Component)this).transform.rotation).SetObject(this);
		}
	}
}
