using System;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using Zorro.Core;

public class CharacterItems : MonoBehaviourPunCallbacks
{
	public SFX_Instance cookSfx;

	public float holdForce;

	public float holdTorque;

	public float throwChargeTime;

	public float minThrowForce;

	public float maxThrowForce;

	public float delayBeforeThrowCharge;

	[NonSerialized]
	public Optionable<byte> currentSelectedSlot;

	[NonSerialized]
	public Optionable<byte> lastSelectedSlot;

	private Character character;

	private PhotonView photonView;

	public float lastEquippedSlotTime;

	public List<PhotonView> droppedItems = new List<PhotonView>();

	[HideInInspector]
	public float throwChargeLevel;

	public bool isChargingThrow;

	private float lastPressedDrop;

	private bool pressedDrop;

	public Action onSlotEquipped;

	public const int MAX_SLOT = 3;

	private float lastSwitched;

	private int timesSwitchedRecently;

	private float climbingSpikeTick;

	private bool readyToSpike = true;

	private bool spikingWithPrimary;

	private bool spikingWithSecondary;

	private ItemSlot currentClimbingSpikeItemSlot;

	private ClimbingSpikeComponent currentClimbingSpikeComponent;

	private GameObject currentClimbingSpikePreview;

	private RaycastHit climbingSpikeHit;

	private float equippedSlotCooldown
	{
		get
		{
			if (timesSwitchedRecently >= 3)
			{
				return 0.25f;
			}
			return 0.1f;
		}
	}

	private bool lockedFromSwitching => lastEquippedSlotTime + equippedSlotCooldown > Time.time;

	public float climbingSpikeCastProgress
	{
		get
		{
			if (currentClimbingSpikeItemSlot == null)
			{
				return 0f;
			}
			if ((Object)(object)currentClimbingSpikeItemSlot.prefab == (Object)null)
			{
				return 0f;
			}
			return climbingSpikeTick / currentClimbingSpikeItemSlot.prefab.usingTimePrimary;
		}
	}

	private bool climbingSpikeSelected
	{
		get
		{
			if (currentClimbingSpikeItemSlot != null && currentSelectedSlot.IsSome)
			{
				return currentSelectedSlot.Value == currentClimbingSpikeItemSlot.itemSlotID;
			}
			return false;
		}
	}

	private IEnumerator SubscribeRoutine(bool subscribe)
	{
		while (!Object.op_Implicit((Object)(object)character.player))
		{
			yield return null;
		}
		if (subscribe)
		{
			Player player = character.player;
			player.itemsChangedAction = (Action<ItemSlot[]>)Delegate.Combine(player.itemsChangedAction, new Action<ItemSlot[]>(UpdateClimbingSpikeCount));
		}
		else
		{
			Player player2 = character.player;
			player2.itemsChangedAction = (Action<ItemSlot[]>)Delegate.Remove(player2.itemsChangedAction, new Action<ItemSlot[]>(UpdateClimbingSpikeCount));
		}
		if (subscribe)
		{
			Player player3 = character.player;
			player3.itemsChangedAction = (Action<ItemSlot[]>)Delegate.Combine(player3.itemsChangedAction, new Action<ItemSlot[]>(UpdateBalloonCount));
		}
		else
		{
			Player player4 = character.player;
			player4.itemsChangedAction = (Action<ItemSlot[]>)Delegate.Remove(player4.itemsChangedAction, new Action<ItemSlot[]>(UpdateBalloonCount));
		}
	}

	private void Awake()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		character = ((Component)this).GetComponent<Character>();
		photonView = ((Component)this).GetComponent<PhotonView>();
		currentSelectedSlot = Optionable<byte>.None;
		lastSelectedSlot = Optionable<byte>.Some((byte)0);
		((MonoBehaviour)this).StartCoroutine(SubscribeRoutine(subscribe: true));
	}

	private void OnDestroy()
	{
		if (Object.op_Implicit((Object)(object)character.player))
		{
			Player player = character.player;
			player.itemsChangedAction = (Action<ItemSlot[]>)Delegate.Remove(player.itemsChangedAction, new Action<ItemSlot[]>(UpdateClimbingSpikeCount));
			Player player2 = character.player;
			player2.itemsChangedAction = (Action<ItemSlot[]>)Delegate.Remove(player2.itemsChangedAction, new Action<ItemSlot[]>(UpdateBalloonCount));
		}
	}

	private void FixedUpdate()
	{
		if (Object.op_Implicit((Object)(object)character.data.currentItem))
		{
			HoldItem(character.data.currentItem);
		}
	}

	private void HoldItem(Item item)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = GetItemHoldPos(item) - item.transform.position;
		item.rig.AddForce(val * holdForce, (ForceMode)5);
		Vector3 itemHoldForward = GetItemHoldForward(item);
		Vector3 itemHoldUp = GetItemHoldUp(item);
		Vector3 val2 = Vector3.Cross(item.transform.forward, itemHoldForward);
		Vector3 val3 = val2.normalized * Vector3.Angle(item.transform.forward, itemHoldForward);
		Vector3 val4 = val3;
		val2 = Vector3.Cross(item.transform.up, itemHoldUp);
		val3 = val4 + val2.normalized * Vector3.Angle(item.transform.up, itemHoldUp);
		item.rig.AddTorque(val3 * holdTorque, (ForceMode)5);
	}

	private void Update()
	{
		if (!character.refs.afflictions.isStruggling)
		{
			DoSwitching();
			DoDropping();
			DoUsing();
			UpdateClimbingSpikeUse();
			UpdatePocketBehaviors();
			if (character.IsLocal)
			{
				isChargingThrow = throwChargeLevel > 0f;
			}
		}
	}

	private void DoUsing()
	{
		if (Object.op_Implicit((Object)(object)character.data.currentItem) && !character.data.passedOut && !character.data.fullyPassedOut)
		{
			if (character.input.usePrimaryWasPressed && character.data.currentItem.CanUsePrimary())
			{
				character.data.currentItem.StartUsePrimary();
			}
			if (character.input.usePrimaryIsPressed && character.data.currentItem.CanUsePrimary())
			{
				character.data.currentItem.ContinueUsePrimary();
			}
			if (character.input.usePrimaryWasReleased || (character.data.currentItem.isUsingPrimary && !character.data.currentItem.CanUsePrimary()))
			{
				character.data.currentItem.CancelUsePrimary();
			}
			if (!character.CanDoInput())
			{
				character.data.currentItem.CancelUsePrimary();
			}
			if (character.input.useSecondaryIsPressed && character.data.currentItem.CanUseSecondary())
			{
				character.data.currentItem.StartUseSecondary();
			}
			if (character.input.useSecondaryIsPressed && character.data.currentItem.CanUseSecondary())
			{
				character.data.currentItem.ContinueUseSecondary();
			}
			if (character.input.useSecondaryWasReleased || (character.data.currentItem.isUsingSecondary && !character.data.currentItem.CanUseSecondary()))
			{
				character.data.currentItem.CancelUseSecondary();
			}
			if (character.input.scrollBackwardWasPressed)
			{
				character.data.currentItem.ScrollButtonBackwardPressed();
			}
			if (character.input.scrollForwardWasPressed)
			{
				character.data.currentItem.ScrollButtonForwardPressed();
			}
			if (character.input.scrollBackwardIsPressed)
			{
				character.data.currentItem.ScrollButtonBackwardHeld();
			}
			if (character.input.scrollForwardIsPressed)
			{
				character.data.currentItem.ScrollButtonForwardHeld();
			}
			if (character.input.scrollInput != 0f)
			{
				character.data.currentItem.Scroll(character.input.scrollInput);
			}
		}
	}

	private void DoDropping()
	{
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)character.data.currentItem != (Object)null && character.data.currentItem.progress > 0f)
		{
			throwChargeLevel = 0f;
			return;
		}
		if (character.input.dropWasPressed && Object.op_Implicit((Object)(object)character.data.currentItem) && character.data.currentItem.UIData.canDrop)
		{
			lastPressedDrop = Time.time;
			pressedDrop = true;
		}
		if (pressedDrop && character.input.dropWasReleased && Object.op_Implicit((Object)(object)character.data.currentItem) && currentSelectedSlot.IsSome)
		{
			Vector3 val = character.data.currentItem.transform.position;
			Vector3 val2 = character.data.currentItem.rig.linearVelocity;
			if (character.data.currentItem is Backpack)
			{
				val2 = Vector3.zero;
				val += 0.25f * Vector3.up;
			}
			bool flag = false;
			if ((Object)(object)character.data.currentItem != (Object)null)
			{
				StickyItemComponent currentStickyItem = character.data.currentStickyItem;
				if (Object.op_Implicit((Object)(object)currentStickyItem) && throwChargeLevel < currentStickyItem.throwChargeRequirement)
				{
					flag = true;
				}
			}
			if (((throwChargeLevel > 0.1f) | flag) && Object.op_Implicit((Object)(object)character.refs.animations))
			{
				character.refs.animations.throwTime = 0.125f;
			}
			if (flag)
			{
				return;
			}
			ItemSlot itemSlot = character.player.GetItemSlot(currentSelectedSlot.Value);
			if (itemSlot == null)
			{
				return;
			}
			photonView.RPC("DropItemRpc", (RpcTarget)0, new object[7]
			{
				throwChargeLevel,
				currentSelectedSlot.Value,
				val,
				val2,
				character.data.currentItem.transform.rotation,
				itemSlot.data,
				false
			});
			throwChargeLevel = 0f;
			EquipSlot(Optionable<byte>.None);
		}
		if (pressedDrop && character.input.dropIsPressed && Time.time - lastPressedDrop > delayBeforeThrowCharge)
		{
			throwChargeLevel = Mathf.Min(throwChargeLevel + 1f / throwChargeTime * Time.deltaTime, 1f);
		}
		else
		{
			throwChargeLevel = 0f;
		}
	}

	internal void DropAllItems(bool includeBackpack)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		if (!character.IsLocal)
		{
			return;
		}
		Transform transform = character.GetBodypart(BodypartType.Hip).transform;
		Vector3 val = transform.forward;
		if (Vector3.Dot(val, Vector3.up) < 0f)
		{
			val = -val;
		}
		Vector3 val2 = transform.position + val * 0.6f;
		if (currentSelectedSlot.IsSome && Object.op_Implicit((Object)(object)character.data.currentItem))
		{
			ItemSlot itemSlot = character.player.GetItemSlot(currentSelectedSlot.Value);
			if (itemSlot != null && (!((Object)(object)itemSlot.prefab != (Object)null) || itemSlot.prefab.UIData.canDrop))
			{
				photonView.RPC("DropItemRpc", (RpcTarget)0, new object[7]
				{
					throwChargeLevel,
					currentSelectedSlot.Value,
					character.data.currentItem.transform.position,
					Vector3.zero,
					character.data.currentItem.transform.rotation,
					itemSlot.data,
					true
				});
				val2 += Vector3.up * 0.5f;
			}
		}
		for (int num = (includeBackpack ? 3 : 2); num >= 0; num--)
		{
			ItemSlot itemSlot2 = character.player.GetItemSlot((byte)num);
			if (!((Object)(object)itemSlot2.prefab != (Object)null) || itemSlot2.prefab.UIData.canDrop)
			{
				photonView.RPC("DropItemFromSlotRPC", (RpcTarget)0, new object[2]
				{
					(byte)num,
					val2
				});
				val2 += Vector3.up * 0.5f;
			}
		}
	}

	public void DeleteMyBackpack()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		character.player.EmptySlot(Optionable<byte>.Some((byte)3));
		character.refs.afflictions.UpdateWeight();
	}

	[PunRPC]
	internal void DropItemFromSlotRPC(byte slotID, Vector3 spawnPosition)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		ItemSlot itemSlot = character.player.GetItemSlot(slotID);
		if (itemSlot == null)
		{
			return;
		}
		if (!itemSlot.IsEmpty())
		{
			if (PhotonNetwork.IsMasterClient)
			{
				PhotonView component = PhotonNetwork.InstantiateItemRoom(itemSlot.GetPrefabName(), spawnPosition, Quaternion.identity, true).GetComponent<PhotonView>();
				component.RPC("SetItemInstanceDataRPC", (RpcTarget)0, new object[1] { itemSlot.data });
				component.RPC("SetKinematicRPC", (RpcTarget)0, new object[3]
				{
					false,
					((Component)component).transform.position,
					((Component)component).transform.rotation
				});
				droppedItems.Add(component);
			}
			character.player.EmptySlot(Optionable<byte>.Some(slotID));
		}
		character.refs.afflictions.UpdateWeight();
	}

	[PunRPC]
	public void DestroyHeldItemRpc()
	{
		Item currentItem = character.data.currentItem;
		if (!((Object)(object)currentItem == (Object)null))
		{
			UnAttachEquippedItem();
			if (((MonoBehaviourPun)currentItem).photonView.IsMine || (((MonoBehaviourPun)currentItem).photonView.Controller.IsMasterClient && PhotonNetwork.IsMasterClient))
			{
				PhotonNetwork.Destroy(((Component)currentItem).gameObject);
			}
		}
	}

	[PunRPC]
	public void DropItemRpc(float throwCharge, byte slotID, Vector3 spawnPos, Vector3 velocity, Quaternion rotation, ItemInstanceData itemInstanceData, bool cacheToDroppedItems)
	{
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		if (!Object.op_Implicit((Object)(object)character.data.currentItem))
		{
			return;
		}
		float num = 0f;
		if (throwCharge > 0f)
		{
			num = minThrowForce + (maxThrowForce - minThrowForce) * throwCharge;
		}
		Item currentItem = character.data.currentItem;
		UnAttachEquippedItem();
		if (((MonoBehaviourPun)currentItem).photonView.IsMine || (((MonoBehaviourPun)currentItem).photonView.Controller.IsMasterClient && PhotonNetwork.IsMasterClient))
		{
			PhotonNetwork.Destroy(((Component)currentItem).gameObject);
		}
		ItemSlot itemSlot = character.player.GetItemSlot(slotID);
		if (itemSlot == null)
		{
			return;
		}
		if (PhotonNetwork.IsMasterClient)
		{
			string prefabName = itemSlot.GetPrefabName();
			if (string.IsNullOrEmpty(prefabName))
			{
				return;
			}
			Vector3 val = HelperFunctions.LookToDirection(Vector2.op_Implicit(character.data.lookValues), Vector3.forward);
			Vector3 normalized = val.normalized;
			PhotonView component = PhotonNetwork.InstantiateItemRoom(prefabName, spawnPos, rotation, true).GetComponent<PhotonView>();
			GameUtils.instance.IgnoreCollisions(((Component)character).gameObject, ((Component)component).gameObject, 0.5f);
			Rigidbody component2 = ((Component)component).GetComponent<Rigidbody>();
			component.RPC("SetKinematicRPC", (RpcTarget)3, new object[3]
			{
				false,
				((Component)component).transform.position,
				((Component)component).transform.rotation
			});
			if (cacheToDroppedItems)
			{
				droppedItems.Add(component);
			}
			Item component3 = ((Component)component).GetComponent<Item>();
			if (Object.op_Implicit((Object)(object)component3))
			{
				((MonoBehaviourPun)component3).photonView.RPC("RPC_SetThrownData", (RpcTarget)0, new object[2]
				{
					((MonoBehaviourPun)character).photonView.ViewID,
					throwCharge
				});
			}
			component2.linearVelocity = velocity + normalized * num * 0.5f * component3.throwForceMultiplier;
			if (!component3.itemTags.HasFlag(Item.ItemTags.ThrowWithoutTorque))
			{
				component2.angularVelocity = Vector3.Cross(normalized, Vector3.up) * num * 0.5f;
			}
			component.RPC("SetItemInstanceDataRPC", (RpcTarget)0, new object[1] { itemInstanceData });
		}
		character.player.EmptySlot(Optionable<byte>.Some(slotID), ((MonoBehaviourPun)character).photonView.IsMine);
		pressedDrop = false;
		character.refs.afflictions.UpdateWeight();
	}

	[PunRPC]
	public void OnPickupAccepted(byte slotID)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (slotID != 3)
		{
			if (character.data.isClimbingAnything)
			{
				if (slotID == 250)
				{
					Transform transform = character.GetBodypart(BodypartType.Hip).transform;
					Vector3 forward = transform.forward;
					Vector3 val = transform.position - forward * 0.6f;
					photonView.RPC("DropItemFromSlotRPC", (RpcTarget)0, new object[2] { slotID, val });
				}
			}
			else
			{
				character.refs.items.EquipSlot(Optionable<byte>.Some(slotID));
			}
		}
		else if ((Object)(object)character.data.carriedPlayer != (Object)null)
		{
			character.refs.carriying.Drop(character.data.carriedPlayer);
		}
		RefreshAllCharacterCarryWeight();
	}

	public void RefreshAllCharacterCarryWeight()
	{
		photonView.RPC("RefreshAllCharacterCarryWeightRPC", (RpcTarget)0, Array.Empty<object>());
	}

	[PunRPC]
	public void RefreshAllCharacterCarryWeightRPC()
	{
		List<Character> allPlayerCharacters = PlayerHandler.GetAllPlayerCharacters();
		for (int i = 0; i < allPlayerCharacters.Count; i++)
		{
			allPlayerCharacters[i].refs.afflictions.UpdateWeight();
		}
	}

	public void EquipSlot(Optionable<byte> slotID)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		if (slotID.IsSome && slotID.Value == 3 && (character.refs.movement.rocketActive || character.refs.movement.rocketLit))
		{
			return;
		}
		lastEquippedSlotTime = Time.time;
		bool waitForFrames = false;
		if (slotID.IsSome)
		{
			lastSelectedSlot = slotID;
		}
		if (photonView.IsMine && (Object)(object)character.data.currentItem != (Object)null)
		{
			character.data.currentItem.CancelUsePrimary();
			character.data.currentItem.CancelUseSecondary();
			if (!character.data.currentItem.UIData.canPocket || (currentSelectedSlot.IsSome && currentSelectedSlot.Value == 250 && !character.player.GetItemSlot(currentSelectedSlot.Value).IsEmpty()))
			{
				Vector3 val = character.data.currentItem.transform.position + Vector3.down * 0.2f;
				Vector3 linearVelocity = character.data.currentItem.rig.linearVelocity;
				waitForFrames = true;
				ItemSlot itemSlot = character.player.GetItemSlot(currentSelectedSlot.Value);
				photonView.RPC("DropItemRpc", (RpcTarget)0, new object[7]
				{
					throwChargeLevel,
					currentSelectedSlot.Value,
					val,
					linearVelocity,
					character.data.currentItem.transform.rotation,
					itemSlot.data,
					false
				});
			}
		}
		((MonoBehaviour)this).StartCoroutine(TheRest());
		IEnumerator TheRest()
		{
			if (waitForFrames)
			{
				yield return (object)new WaitForSecondsRealtime(0.15f);
			}
			currentSelectedSlot = slotID;
			if (photonView.IsMine)
			{
				int num = -1;
				if (slotID.IsSome)
				{
					ItemSlot itemSlot2 = character.player.GetItemSlot(slotID.Value);
					if (!itemSlot2.IsEmpty())
					{
						Transform transform = character.GetBodypart(BodypartType.Torso).transform;
						Vector3 val2 = 0.6f * transform.forward;
						RaycastHit val3 = default;
						if (Physics.Raycast(transform.position, transform.forward, ref val3, 0.6f, LayerMask.GetMask(new string[2] { "Terrain", "Map" })))
						{
							val2 = Mathf.Max(val3.distance - 0.4f, 0.1f) * transform.forward;
						}
						Vector3 val4 = transform.position + val2;
						PhotonView component = PhotonNetwork.Instantiate("0_Items/" + itemSlot2.GetPrefabName(), val4, Quaternion.identity, (byte)0, (object[])null).GetComponent<PhotonView>();
						component.RPC("SetItemInstanceDataRPC", (RpcTarget)0, new object[1] { itemSlot2.data });
						num = component.ViewID;
					}
					photonView.RPC("EquipSlotRpc", (RpcTarget)0, new object[2]
					{
						(int)slotID.Value,
						num
					});
				}
				else
				{
					photonView.RPC("EquipSlotRpc", (RpcTarget)0, new object[2] { -1, num });
				}
				character.refs.afflictions.UpdateWeight();
			}
		}
	}

	[PunRPC]
	public void EquipSlotRpc(int slotID, int objectViewID)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (!photonView.IsMine)
		{
			if (slotID == -1)
			{
				if (currentSelectedSlot.IsSome)
				{
					lastSelectedSlot = currentSelectedSlot;
				}
				currentSelectedSlot = Optionable<byte>.None;
			}
			else
			{
				currentSelectedSlot = Optionable<byte>.Some((byte)slotID);
			}
		}
		PhotonView val = null;
		if (objectViewID != -1)
		{
			val = PhotonNetwork.GetPhotonView(objectViewID);
		}
		Item item = null;
		item = ((!((Object)(object)val != (Object)null)) ? Equip(null) : Equip(((Component)val).GetComponent<Item>()));
		if (photonView.IsMine && (Object)(object)item != (Object)null)
		{
			item.OnStash();
			PhotonNetwork.Destroy(((Component)item).GetComponent<PhotonView>());
		}
		if (character.player.itemsChangedAction != null)
		{
			character.player.itemsChangedAction(character.player.itemSlots);
		}
		onSlotEquipped?.Invoke();
	}

	public Item Equip(Item item)
	{
		Item currentItem = character.data.currentItem;
		pressedDrop = false;
		if (Object.op_Implicit((Object)(object)character.data.currentItem))
		{
			UnAttachEquippedItem();
		}
		if ((Object)(object)item == (Object)null)
		{
			return currentItem;
		}
		character.data.currentItem = item;
		item.holderCharacter = character;
		item.SetState(ItemState.Held, character);
		((MonoBehaviour)this).StartCoroutine(IWait());
		return currentItem;
		IEnumerator IWait()
		{
			while ((Object)(object)character.refs.hip == (Object)null)
			{
				yield return (object)new WaitForFixedUpdate();
			}
			item.Move(GetItemHoldPos(item), GetItemHoldRotation(item));
			character.refs.ragdoll.FixedUpdate();
			character.refs.ragdoll.SnapToAnimation();
			int c = 0;
			Collider[] colliders = item.colliders;
			for (int i = 0; i < colliders.Length; i++)
			{
				colliders[i].enabled = false;
			}
			while (c < 3 && Object.op_Implicit((Object)(object)item))
			{
				c++;
				character.data.sinceItemAttach = 0f;
				item.Move(GetItemHoldPos(item, pushOffTerrain: true), GetItemHoldRotation(item));
				character.refs.ragdoll.FixedUpdate();
				character.refs.ragdoll.SnapToAnimation();
				Rigidbody rig = item.rig;
				rig.angularVelocity *= 0f;
				Rigidbody rig2 = item.rig;
				rig2.linearVelocity *= 0f;
				yield return (object)new WaitForFixedUpdate();
			}
			yield return (object)new WaitForFixedUpdate();
			colliders = item.colliders;
			foreach (Collider val in colliders)
			{
				if ((Object)(object)val != (Object)null)
				{
					val.enabled = true;
				}
			}
			if (Object.op_Implicit((Object)(object)item))
			{
				AttachItem(item);
			}
		}
	}

	private void AttachItem(Item item)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		((Component)character.GetBodypartRig(BodypartType.Hand_R)).transform.position = GetItemPosRightWorld(item);
		((Component)character.GetBodypartRig(BodypartType.Hand_L)).transform.position = GetItemPosLeftWorld(item);
		((Component)character.GetBodypartRig(BodypartType.Hand_R)).transform.rotation = GetItemRotRightWorld(item);
		((Component)character.GetBodypartRig(BodypartType.Hand_L)).transform.rotation = GetItemRotLeftWorld(item);
		((Joint)((Component)character.GetBodypartRig(BodypartType.Hand_R)).gameObject.AddComponent<FixedJoint>()).connectedBody = item.rig;
		if (!item.rightHandOnly)
		{
			((Joint)((Component)character.GetBodypartRig(BodypartType.Hand_L)).gameObject.AddComponent<FixedJoint>()).connectedBody = item.rig;
		}
	}

	public void UpdateAttachedItem()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)character.data.currentItem))
		{
			((Component)character.GetBodypartRig(BodypartType.Hand_R)).transform.position = GetItemPosRightWorld(character.data.currentItem);
			((Component)character.GetBodypartRig(BodypartType.Hand_L)).transform.position = GetItemPosLeftWorld(character.data.currentItem);
			((Component)character.GetBodypartRig(BodypartType.Hand_R)).transform.rotation = GetItemRotRightWorld(character.data.currentItem);
			((Component)character.GetBodypartRig(BodypartType.Hand_L)).transform.rotation = GetItemRotLeftWorld(character.data.currentItem);
		}
	}

	private void UnAttachItem()
	{
		if (TryDestroyJoint(BodypartType.Hand_L))
		{
			TryDestroyJoint(BodypartType.Hand_R);
		}
		bool TryDestroyJoint(BodypartType bodyPart)
		{
			if (character == null)
			{
				return false;
			}
			Rigidbody bodypartRig = character.GetBodypartRig(bodyPart);
			if (bodypartRig == null)
			{
				return false;
			}
			FixedJoint val = default;
			if (!((Component)bodypartRig).gameObject.TryGetComponent<FixedJoint>(ref val))
			{
				return false;
			}
			Object.Destroy((Object)(object)val);
			return true;
		}
	}

	private Quaternion GetItemHoldRotation(Item item)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		return Quaternion.LookRotation(GetItemHoldForward(item), GetItemHoldUp(item));
	}

	private Vector3 GetItemHoldUp(Item item)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return character.data.lookDirection_Up;
	}

	private Vector3 GetItemHoldForward(Item item)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return character.data.lookDirection;
	}

	public Vector3 GetItemHoldPos(Item item, bool pushOffTerrain = false)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		Transform animationHipTransform = character.refs.animationHipTransform;
		Vector3 val = character.refs.animationItemTransform.position - animationHipTransform.position;
		Vector3 normalized = val.normalized;
		RaycastHit val2 = default;
		if (pushOffTerrain && Physics.Raycast(character.refs.hip.transform.position - 0.2f * normalized, normalized, ref val2, val.magnitude + 0.2f, LayerMask.GetMask(new string[2] { "Terrain", "Map" })))
		{
			val = (Mathf.Max(val2.distance, 0.2f) - 0.4f) * normalized;
		}
		return character.refs.hip.transform.position + val;
	}

	public void UnAttachEquippedItem()
	{
		UnAttachItem();
		character.data.currentItem = null;
	}

	public void LockFromSwitching(float time)
	{
		lastEquippedSlotTime = Time.time + time;
	}

	private void DoSwitching()
	{
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		if (timesSwitchedRecently > 0 && lastSwitched + 0.4f < Time.time)
		{
			timesSwitchedRecently = 0;
		}
		if (((Object)(object)character.data.currentItem != (Object)null && (character.data.currentItem.progress > 0f || character.data.currentItem.lastFinishedCast + 0.1f > Time.time)) || !character.data.fullyConscious || !character.IsLocal || !character.CanDoInput() || lockedFromSwitching || character.data.isClimbing || character.data.isRopeClimbing)
		{
			return;
		}
		if (character.input.selectSlotForwardWasPressed)
		{
			if (Object.op_Implicit((Object)(object)character.data.currentStickyItem))
			{
				character.refs.animations.throwTime = 0.125f;
				return;
			}
			character.player.GetItemSlot(3).IsEmpty();
			byte b = decimal.ToByte(lastSelectedSlot.Value + 1);
			if (b > character.player.itemSlots.Length)
			{
				b = 0;
			}
			lastSwitched = Time.time;
			timesSwitchedRecently++;
			EquipSlot(Optionable<byte>.Some(b));
		}
		else if (character.input.selectSlotBackwardWasPressed)
		{
			if (Object.op_Implicit((Object)(object)character.data.currentStickyItem))
			{
				character.refs.animations.throwTime = 0.125f;
				return;
			}
			int num = ((lastSelectedSlot.Value == 250) ? (-1) : (lastSelectedSlot.Value - 1));
			if (num < 0)
			{
				num = decimal.ToByte(3m);
			}
			lastSwitched = Time.time;
			timesSwitchedRecently++;
			EquipSlot(Optionable<byte>.Some(decimal.ToByte(num)));
		}
		else if (character.input.unselectSlotWasPressed && !lockedFromSwitching)
		{
			if (Object.op_Implicit((Object)(object)character.data.currentStickyItem))
			{
				character.refs.animations.throwTime = 0.125f;
				return;
			}
			if (currentSelectedSlot.IsSome)
			{
				lastSwitched = Time.time;
				timesSwitchedRecently++;
				EquipSlot(Optionable<byte>.None);
			}
			else
			{
				lastSwitched = Time.time;
				timesSwitchedRecently++;
				EquipSlot(lastSelectedSlot);
			}
		}
		for (byte b2 = 0; b2 <= 3; b2++)
		{
			if (character.input.SelectSlotWasPressed(b2))
			{
				if (Object.op_Implicit((Object)(object)character.data.currentStickyItem))
				{
					character.refs.animations.throwTime = 0.125f;
					break;
				}
				if (!ArrayExtensions.WithinRange<ItemSlot>(character.player.itemSlots, (int)b2) && b2 != 3)
				{
					lastSwitched = Time.time;
					timesSwitchedRecently++;
					EquipSlot(Optionable<byte>.None);
				}
				else
				{
					if (currentSelectedSlot.IsSome && currentSelectedSlot.Value == b2)
					{
						lastSwitched = Time.time;
						timesSwitchedRecently++;
						EquipSlot(Optionable<byte>.None);
					}
					else
					{
						lastSwitched = Time.time;
						timesSwitchedRecently++;
						EquipSlot(Optionable<byte>.Some(b2));
					}
					if (b2 == 3 && (Object)(object)character.data.carriedPlayer != (Object)null)
					{
						character.refs.carriying.Drop(character.data.carriedPlayer);
					}
				}
			}
		}
	}

	internal void AddGravity(Vector3 gravity)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		character.data.currentItem.rig.AddForce(gravity, (ForceMode)5);
	}

	internal void AddMovementForce(float movementForce)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		character.data.currentItem.rig.AddForce(movementForce * character.data.worldMovementInput_Grounded, (ForceMode)5);
	}

	internal void AddDrag(float drag, float factor = 1f)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (factor != 1f)
		{
			drag = Mathf.Lerp(1f, drag, factor);
		}
		Rigidbody rig = character.data.currentItem.rig;
		rig.linearVelocity *= drag;
		Rigidbody rig2 = character.data.currentItem.rig;
		rig2.angularVelocity *= drag;
	}

	internal void AddParasolDrag(float drag, float xzDrag, float factor = 1f)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		drag = Mathf.Lerp(1f, drag, factor);
		if (character.data.currentItem.rig.linearVelocity.y < 0f)
		{
			character.data.currentItem.rig.linearVelocity = new Vector3(character.data.currentItem.rig.linearVelocity.x * xzDrag, character.data.currentItem.rig.linearVelocity.y * drag, character.data.currentItem.rig.linearVelocity.z * xzDrag);
		}
	}

	internal Vector3 GetItemPosRightWorld(Item item)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		return item.transform.Find("Hand_R").position;
	}

	internal Vector3 GetItemPosLeftWorld(Item item)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		return item.transform.Find("Hand_L").position;
	}

	internal Quaternion GetItemRotRightWorld(Item item)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		return item.transform.Find("Hand_R").rotation;
	}

	internal Quaternion GetItemRotLeftWorld(Item item)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		return item.transform.Find("Hand_L").rotation;
	}

	internal Vector3 GetItemPosRight(Item item)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Vector3 localPosition = item.transform.Find("Hand_R").localPosition;
		return character.refs.animationItemTransform.TransformPoint(localPosition);
	}

	internal Quaternion GetItemRotRight(Item item)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		Transform val = item.transform.Find("Hand_R");
		Vector3 val2 = item.transform.InverseTransformDirection(val.forward);
		Vector3 val3 = item.transform.InverseTransformDirection(val.up);
		Vector3 val4 = character.refs.animationItemTransform.TransformDirection(val2);
		Vector3 val5 = character.refs.animationItemTransform.TransformDirection(val3);
		return Quaternion.LookRotation(val4, val5);
	}

	internal Quaternion GetItemRotLeft(Item item)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		Transform val = item.transform.Find("Hand_L");
		Vector3 val2 = item.transform.InverseTransformDirection(val.forward);
		Vector3 val3 = item.transform.InverseTransformDirection(val.up);
		Vector3 val4 = character.refs.animationItemTransform.TransformDirection(val2);
		Vector3 val5 = character.refs.animationItemTransform.TransformDirection(val3);
		return Quaternion.LookRotation(val4, val5);
	}

	internal Vector3 GetItemPosLeft(Item item)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = HelperFunctions.MultiplyVectors(item.transform.Find("Hand_L").localPosition, item.transform.lossyScale);
		return character.refs.animationItemTransform.TransformPoint(val);
	}

	public override void OnPlayerEnteredRoom(Player newPlayer)
	{
		((MonoBehaviourPunCallbacks)this).OnPlayerEnteredRoom(newPlayer);
		if (PhotonNetwork.IsMasterClient && (Object)(object)character.data.currentItem != (Object)null)
		{
			photonView.RPC("RPC_InitHoldingItem", newPlayer, new object[1] { ((Component)character.data.currentItem).GetComponent<PhotonView>() });
		}
	}

	[PunRPC]
	public void RPC_InitHoldingItem(PhotonView item)
	{
		Equip(((Component)item).GetComponent<Item>());
	}

	public void UpdateClimbingSpikeCount(ItemSlot[] slots)
	{
		int num = 0;
		currentClimbingSpikeComponent = null;
		currentClimbingSpikeItemSlot = null;
		foreach (ItemSlot itemSlot in slots)
		{
			if (itemSlot == null || !((Object)(object)itemSlot.prefab != (Object)null))
			{
				continue;
			}
			ClimbingSpikeComponent component = ((Component)itemSlot.prefab).GetComponent<ClimbingSpikeComponent>();
			if ((Object)(object)component != (Object)null && (!itemSlot.data.TryGetDataEntry<IntItemData>(DataEntryKey.CookedAmount, out var value) || value.Value <= 0))
			{
				num++;
				if ((Object)(object)currentClimbingSpikeComponent == (Object)null)
				{
					currentClimbingSpikeComponent = component;
					currentClimbingSpikeItemSlot = itemSlot;
				}
			}
		}
		character.data.climbingSpikeCount = num;
	}

	public void UpdateBalloonCount(ItemSlot[] slots)
	{
		if (character.refs.items.currentSelectedSlot.IsSome)
		{
			ItemSlot itemSlot = character.player.GetItemSlot(character.refs.items.currentSelectedSlot.Value);
			if (!itemSlot.IsEmpty() && character.refs.items.currentSelectedSlot.Value != 3 && character.refs.items.currentSelectedSlot.IsSome && Object.op_Implicit((Object)(object)((Component)itemSlot.prefab).GetComponent<Balloon>()))
			{
				character.refs.balloons.heldBalloonCount = 1;
			}
			else
			{
				character.refs.balloons.heldBalloonCount = 0;
			}
		}
		else
		{
			character.refs.balloons.heldBalloonCount = 0;
		}
	}

	private bool WithinClimbingSpikePreviewRange()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)currentClimbingSpikePreview))
		{
			float num = (character.data.isClimbingAnything ? currentClimbingSpikeComponent.climbingSpikePreviewDisableDistance : currentClimbingSpikeComponent.climbingSpikePreviewDisableDistanceGrounded);
			return Vector3.Distance(((Component)MainCamera.instance).transform.position, currentClimbingSpikePreview.transform.position) <= num;
		}
		return false;
	}

	private void UpdateClimbingSpikeUse()
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		if (character.data.climbingSpikeCount <= 0 || currentClimbingSpikeItemSlot == null)
		{
			CancelClimbingSpike();
		}
		else if (climbingSpikeTick > 0f)
		{
			if (!WithinClimbingSpikePreviewRange())
			{
				CancelClimbingSpike();
				return;
			}
			if ((spikingWithPrimary && !character.input.usePrimaryIsPressed) || (spikingWithSecondary && !character.input.useSecondaryIsPressed))
			{
				CancelClimbingSpike();
				return;
			}
			climbingSpikeTick += Time.deltaTime;
			if (climbingSpikeTick >= currentClimbingSpikeItemSlot.prefab.usingTimePrimary)
			{
				HammerClimbingSpike(climbingSpikeHit);
				CancelClimbingSpike();
			}
		}
		else if (!RaycastClimbingSpikeStart())
		{
			climbingSpikeTick = 0f;
		}
		else if (climbingSpikeTick == 0f)
		{
			if (character.input.usePrimaryIsPressed && !character.data.isClimbingAnything && climbingSpikeSelected)
			{
				spikingWithPrimary = true;
				spikingWithSecondary = false;
				climbingSpikeTick += Time.deltaTime;
				InstantiateClimbingSpikePreview(climbingSpikeHit);
			}
			else if (character.input.useSecondaryIsPressed && (climbingSpikeSelected || character.data.isClimbingAnything))
			{
				spikingWithPrimary = false;
				spikingWithSecondary = true;
				climbingSpikeTick += Time.deltaTime;
				InstantiateClimbingSpikePreview(climbingSpikeHit);
			}
		}
	}

	private void UpdatePocketBehaviors()
	{
		if ((Object)(object)character?.player == (Object)null)
		{
			return;
		}
		ItemSlot[] itemSlots = character.player.itemSlots;
		if (itemSlots == null || itemSlots.Length == 0)
		{
			return;
		}
		ItemSlot[] array = itemSlots;
		foreach (ItemSlot itemSlot in array)
		{
			if (!itemSlot.IsEmpty())
			{
				itemSlot.UpdatePocketBehaviors(inBackpack: false);
			}
		}
	}

	private void CancelClimbingSpike()
	{
		if (Object.op_Implicit((Object)(object)currentClimbingSpikePreview))
		{
			Object.Destroy((Object)(object)currentClimbingSpikePreview);
		}
		climbingSpikeTick = 0f;
	}

	private void InstantiateClimbingSpikePreview(RaycastHit hit)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (!Object.op_Implicit((Object)(object)currentClimbingSpikePreview) && (Object)(object)currentClimbingSpikeComponent != (Object)null)
		{
			currentClimbingSpikePreview = Object.Instantiate<GameObject>(currentClimbingSpikeComponent.climbingSpikePreviewPrefab);
		}
		if (Object.op_Implicit((Object)(object)currentClimbingSpikePreview))
		{
			currentClimbingSpikePreview.transform.position = climbingSpikeHit.point;
			currentClimbingSpikePreview.transform.rotation = Quaternion.LookRotation(-climbingSpikeHit.normal, Vector3.up);
		}
	}

	public bool RaycastClimbingSpikeStart()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		float num = (character.data.isClimbingAnything ? currentClimbingSpikeComponent.climbingSpikeStartDistance : currentClimbingSpikeComponent.climbingSpikeStartDistanceGrounded);
		return Physics.Raycast(((Component)MainCamera.instance).transform.position, ((Component)MainCamera.instance).transform.forward, ref climbingSpikeHit, num, LayerMask.op_Implicit(HelperFunctions.GetMask(HelperFunctions.LayerType.TerrainMap)));
	}

	private void HammerClimbingSpike(RaycastHit hit)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)currentClimbingSpikeComponent != (Object)null) || !((Object)(object)PhotonNetwork.InstantiateItemRoom(((Object)currentClimbingSpikeComponent.hammeredVersionPrefab.gameObject).name, hit.point, Quaternion.LookRotation(-hit.normal, Vector3.up), false) != (Object)null))
		{
			return;
		}
		if (currentClimbingSpikeItemSlot != null)
		{
			ItemSlot itemSlot = currentClimbingSpikeItemSlot;
			currentClimbingSpikeItemSlot = null;
			currentClimbingSpikeComponent = null;
			character.player.EmptySlot(Optionable<byte>.Some(itemSlot.itemSlotID));
			if ((Object)(object)character.data.currentItem != (Object)null)
			{
				EquipSlot(Optionable<byte>.None);
			}
			UpdateClimbingSpikeCount(character.player.itemSlots);
			character.data.lastConsumedItem = Time.time;
		}
		character.refs.afflictions.UpdateWeight();
		Singleton<AchievementManager>.Instance.IncrementSteamStat(STEAMSTATTYPE.PitonsPlaced, 1);
		GameUtils.instance.IncrementPermanentItemsPlaced();
	}

	internal void SpawnItemInHand(string objName)
	{
		photonView.RPC("RPC_SpawnItemInHandMaster", (RpcTarget)2, new object[1] { objName });
	}

	[PunRPC]
	private void RPC_SpawnItemInHandMaster(string objName)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = character.GetBodypart(BodypartType.Torso).transform.TransformVector(1f * Vector3.forward);
		PhotonNetwork.Instantiate("0_Items/" + objName, character.Center + val, Quaternion.identity, (byte)0, (object[])null).GetComponent<Item>().Interact(character);
	}
}
