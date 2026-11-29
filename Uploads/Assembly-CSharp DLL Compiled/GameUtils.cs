using System;
using System.Collections;
using System.Collections.Generic;
using Peak.Afflictions;
using Peak.Network;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zorro.Core;
using Zorro.Core.Serizalization;

public class GameUtils : MonoBehaviourPunCallbacks
{
	private class IgnoredCollidersEntry
	{
		public Collider colliderA;

		public Collider colliderB;

		public float time;

		public IgnoredCollidersEntry(Collider A, Collider B, float time)
		{
			colliderA = A;
			colliderB = B;
			this.time = time;
		}
	}

	public static GameUtils instance;

	[SerializeField]
	public List<FeedData> feedData = new List<FeedData>();

	public Action OnUpdatedFeedData;

	internal PhotonView photonView;

	internal bool m_inAirport;

	public const string AIRPORT_SCENE_NAME = "Airport";

	public const string DEFAULT_ISLAND_NAME = "WilIsland";

	private List<IgnoredCollidersEntry> ignoredCollidersCache = new List<IgnoredCollidersEntry>();

	public override void OnEnable()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		((MonoBehaviourPunCallbacks)this).OnEnable();
		Scene scene = ((Component)this).gameObject.scene;
		m_inAirport = scene.name == "Airport";
	}

	private void Awake()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		instance = this;
		photonView = ((Component)this).GetComponent<PhotonView>();
		PhotonNetwork.IsMessageQueueRunning = true;
		Scene scene = ((Component)this).gameObject.scene;
		m_inAirport = scene.name == "Airport";
	}

	public static float GetTimeScale()
	{
		if (!Object.op_Implicit((Object)(object)instance))
		{
			return 1f;
		}
		if (instance.m_inAirport)
		{
			return 1f;
		}
		if (RunSettings.GetValue(RunSettings.SETTINGTYPE.TimeScale) == 1)
		{
			return 2f;
		}
		return 1f;
	}

	private IEnumerator Start()
	{
		while (!RunSettings.initialized)
		{
			yield return null;
		}
		Time.timeScale = GetTimeScale();
	}

	public void StartFeed(int giverID, int receiverID, ushort itemID, float totalItemTime)
	{
		feedData.Add(new FeedData
		{
			giverID = giverID,
			receiverID = receiverID,
			itemID = itemID,
			totalItemTime = totalItemTime
		});
		OnUpdatedFeedData?.Invoke();
	}

	public List<FeedData> GetFeedDataForReceiver(int receiverID)
	{
		return feedData.FindAll((FeedData x) => x.receiverID == receiverID);
	}

	public void EndFeed(int giverID)
	{
		for (int num = feedData.Count - 1; num >= 0; num--)
		{
			if (feedData[num].giverID == giverID)
			{
				feedData.RemoveAt(num);
			}
		}
		OnUpdatedFeedData?.Invoke();
	}

	private void FixedUpdate()
	{
		UpdateCollisionIgnores();
	}

	private void UpdateCollisionIgnores()
	{
		for (int num = ignoredCollidersCache.Count - 1; num >= 0; num--)
		{
			ignoredCollidersCache[num].time -= Time.fixedDeltaTime;
			if (ignoredCollidersCache[num].time <= 0f)
			{
				if ((Object)(object)ignoredCollidersCache[num].colliderA != (Object)null && (Object)(object)ignoredCollidersCache[num].colliderB != (Object)null)
				{
					Physics.IgnoreCollision(ignoredCollidersCache[num].colliderA, ignoredCollidersCache[num].colliderB, false);
				}
				ignoredCollidersCache.RemoveAt(num);
			}
		}
	}

	public void IgnoreCollisions(GameObject object1, GameObject object2, float time)
	{
		Collider[] componentsInChildren = object1.GetComponentsInChildren<Collider>();
		Collider[] componentsInChildren2 = object2.GetComponentsInChildren<Collider>();
		IgnoreCollisions(componentsInChildren, componentsInChildren2, time);
	}

	public void IgnoreCollisions(Character c, Item item, float time)
	{
		Collider[] componentsInChildren = ((Component)item).GetComponentsInChildren<Collider>();
		foreach (Collider val in componentsInChildren)
		{
			foreach (Collider collider in c.refs.ragdoll.colliderList)
			{
				Physics.IgnoreCollision(collider, val);
				ignoredCollidersCache.Add(new IgnoredCollidersEntry(collider, val, time));
			}
		}
	}

	public void IgnoreCollisions(Collider[] collidersA, Collider[] collidersB, float time)
	{
		foreach (Collider val in collidersA)
		{
			foreach (Collider val2 in collidersB)
			{
				Physics.IgnoreCollision(val, val2);
				ignoredCollidersCache.Add(new IgnoredCollidersEntry(val, val2, time));
			}
		}
	}

	public override void OnPlayerEnteredRoom(Player newPlayer)
	{
		((MonoBehaviourPunCallbacks)this).OnPlayerEnteredRoom(newPlayer);
		if (NetCode.Session.IsHost)
		{
			GameHandler.GetService<PersistentPlayerDataService>().SyncToPlayer(newPlayer);
			photonView.RPC("RPC_SyncAscent", newPlayer, new object[1] { Ascents.currentAscent });
			RunSettings.PushRunSettings(newPlayer);
		}
		GlobalEvents.TriggerPlayerConnected(newPlayer);
	}

	public override void OnPlayerLeftRoom(Player newPlayer)
	{
		((MonoBehaviourPunCallbacks)this).OnPlayerLeftRoom(newPlayer);
		GlobalEvents.TriggerPlayerDisconnected(newPlayer);
	}

	internal void SyncAscentAll(int ascent)
	{
		if (PhotonNetwork.IsMasterClient)
		{
			photonView.RPC("RPC_SyncAscent", (RpcTarget)0, new object[1] { ascent });
		}
	}

	[PunRPC]
	internal void RPC_SyncAscent(int ascent)
	{
		Ascents.currentAscent = ascent;
	}

	[PunRPC]
	internal void RPC_WarpToSegment(int segment)
	{
	}

	internal void ThrowBingBongAchievement()
	{
		photonView.RPC("RPC_ThrowOrIncrementGenericAchievement", (RpcTarget)0, new object[2] { 5, 1 });
	}

	internal void ThrowSacrificeAchievement()
	{
		photonView.RPC("RPC_ThrowOrIncrementGenericAchievement", (RpcTarget)0, new object[2] { 4, 1 });
	}

	internal void IncrementPermanentItemsPlaced()
	{
		photonView.RPC("RPC_ThrowOrIncrementGenericAchievement", (RpcTarget)0, new object[2] { 3, 1 });
	}

	internal void IncrementFriendHealing(int amt, Player target)
	{
		photonView.RPC("RPC_ThrowOrIncrementGenericAchievement", target, new object[2] { 2, amt });
	}

	internal void IncrementFriendPoisonHealing(int amt, Player target)
	{
		photonView.RPC("RPC_ThrowOrIncrementGenericAchievement", target, new object[2] { 1, amt });
	}

	internal void ThrowEmergencyPreparednessAchievement(Player target)
	{
		photonView.RPC("RPC_ThrowOrIncrementGenericAchievement", target, new object[2] { 0, 0 });
	}

	[PunRPC]
	private void RPC_ThrowOrIncrementGenericAchievement(int index, int value)
	{
		switch (index)
		{
		case 0:
			Singleton<AchievementManager>.Instance.ThrowAchievement(ACHIEVEMENTTYPE.EmergencyPreparednessBadge);
			break;
		case 1:
			Singleton<AchievementManager>.Instance.IncrementSteamStat(STEAMSTATTYPE.PoisonHealed, value);
			break;
		case 2:
			Singleton<AchievementManager>.Instance.AddToRunBasedInt(RUNBASEDVALUETYPE.FriendsHealedAmount, value);
			break;
		case 3:
			Singleton<AchievementManager>.Instance.AddToRunBasedInt(RUNBASEDVALUETYPE.PermanentItemsPlaced, 1);
			break;
		case 4:
			Singleton<AchievementManager>.Instance.ThrowAchievement(ACHIEVEMENTTYPE.TwentyFourKaratBadge);
			break;
		case 5:
			Singleton<AchievementManager>.Instance.ThrowAchievement(ACHIEVEMENTTYPE.BingBongBadge);
			break;
		}
	}

	[PunRPC]
	private void InstantiateAndGrabRPC(string itemPrefabName, PhotonView characterView, int cookedAmount)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (PhotonNetwork.IsMasterClient)
		{
			Character component = ((Component)characterView).GetComponent<Character>();
			component.refs.items.lastEquippedSlotTime = 0f;
			Bodypart bodypart = component.GetBodypart(BodypartType.Hip);
			PhotonNetwork.InstantiateItemRoom(itemPrefabName, bodypart.transform.position + bodypart.transform.forward * 0.5f, Quaternion.identity, true).GetComponent<Item>().Interact(component);
		}
	}

	public void InstantiateAndGrab(Item item, Character character, int cookedAmount = 0)
	{
		photonView.RPC("InstantiateAndGrabRPC", (RpcTarget)2, new object[3]
		{
			((Object)((Component)item).gameObject).name,
			((MonoBehaviourPun)character).photonView,
			cookedAmount
		});
	}

	[ContextMenu("Debug All Items")]
	private void DebugAllItems()
	{
		string text = "";
		foreach (KeyValuePair<ushort, Item> item in SingletonAsset<ItemDatabase>.Instance.itemLookup)
		{
			text = text + item.Value.UIData.itemName + "\n";
		}
		Debug.Log((object)text);
		text = "";
		foreach (KeyValuePair<ushort, Item> item2 in SingletonAsset<ItemDatabase>.Instance.itemLookup)
		{
			text = text + ((Object)((Component)item2.Value).gameObject).name + "\n";
		}
		Debug.Log((object)text);
	}

	public void SpawnResourceAtPositionNetworked(string resourcePath, Vector3 position, RpcTarget target)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		photonView.RPC("RPC_SpawnResourceAtPosition", target, new object[2] { resourcePath, position });
	}

	[PunRPC]
	public void RPC_SpawnResourceAtPosition(string resourcePath, Vector3 pos)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Object val = Resources.Load(resourcePath);
		Object obj = ((val is GameObject) ? val : null);
		if (obj == (Object)null)
		{
			Debug.Log((object)"OBJECT WAS NULL");
		}
		Object.Instantiate<GameObject>((GameObject)(object)obj, pos, Quaternion.identity);
	}

	private static RunSettingSyncData DeserializeStatusArray(in byte[] data)
	{
		return IBinarySerializable.GetFromManagedArray<RunSettingSyncData>(data);
	}

	[PunRPC]
	public void RPC_SyncRunSettings(byte[] stream)
	{
		ApplySerializedRunSettings(stream);
	}

	public static void ApplySerializedRunSettings(byte[] stream)
	{
		RunSettings.SetDataFromSyncData(DeserializeStatusArray(in stream));
	}

	[PunRPC]
	public void AddMassAffliction(Vector3 origin, float radius, int type)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Affliction affliction = null;
		if (type == 1)
		{
			affliction = new Affliction_InfiniteStamina(1f);
		}
		if (Vector3.Distance(Character.localCharacter.Center, origin) <= radius)
		{
			Character.localCharacter.refs.afflictions.AddAffliction(affliction);
		}
	}
}
