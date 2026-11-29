using System;
using System.Collections;
using System.Collections.Generic;
using Peak;
using Photon.Pun;
using Photon.Realtime;
using Sirenix.Utilities;
using Unity.Collections;
using UnityEngine;
using WebSocketSharp;
using Zorro.ControllerSupport;
using Zorro.Core;
using Zorro.Core.Serizalization;
using Zorro.Settings;
using pworld.Scripts.Extensions;

public class Item : MonoBehaviourPunCallbacks, IInteractible
{
	[Flags]
	public enum ItemTags
	{
		None = 0,
		Mystical = 1,
		PackagedFood = 2,
		Berry = 4,
		Mushroom = 8,
		BingBong = 0x10,
		GourmandRequirement = 0x20,
		GoldenIdol = 0x40,
		Bird = 0x80,
		BookOfBones = 0x100,
		ScoutAmulet = 0x200,
		ThrowWithoutTorque = 0x400,
		NonCloneable = 0x800,
		CloneWithOffset = 0x1000
	}

	[Serializable]
	public class ItemUIData
	{
		public string itemName;

		public Texture2D icon;

		public bool hasAltIcon;

		public bool hasColorBlindIcon;

		public Texture2D altIcon;

		public bool hasMainInteract = true;

		public string mainInteractPrompt;

		public bool hasSecondInteract;

		public string secondaryInteractPrompt;

		public bool hideSecondInteract;

		public bool hasScrollingInteract;

		public string scrollInteractPrompt;

		public bool canDrop = true;

		public bool canPocket = true;

		public bool canBackpack = true;

		public bool canThrow = true;

		public bool isShootable;

		public bool hideFuel;

		public Vector3 iconPositionOffset;

		public Vector3 iconRotationOffset;

		public float iconScaleOffset = 1f;

		public Texture2D GetIcon()
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Invalid comparison between Unknown and I4
			if (hasAltIcon && (int)((EnumSetting<OffOnMode>)(object)GameHandler.Instance.SettingsHandler.GetSetting<BugPhobiaSetting>()).Value == 1)
			{
				return altIcon;
			}
			if (hasColorBlindIcon && GUIManager.instance.colorblindness)
			{
				return altIcon;
			}
			return icon;
		}
	}

	private bool _hasUseFeedback;

	private ItemUseFeedback _useFeedback;

	public static readonly int PROPERTY_INTERACTABLE = Shader.PropertyToID("_Interactable");

	public static List<Item> ALL_ITEMS = new List<Item>();

	public static List<Item> ALL_ACTIVE_ITEMS = new List<Item>();

	private static Dictionary<Collider, Item> COLLIDER_TO_ITEM = new Dictionary<Collider, Item>();

	public Vector3 defaultPos;

	public Vector3 defaultForward = new Vector3(0f, 0f, 1f);

	public bool gliderHold;

	public bool rightHandOnly;

	public float mass = 5f;

	public float throwForceMultiplier = 1f;

	[SerializeField]
	private int carryWeight = 1;

	internal float lastThrownAmount;

	internal Character lastThrownCharacter;

	internal float lastThrownTime;

	public float usingTimePrimary;

	public bool showUseProgress = true;

	public Item isSecretlyOtherItemPrefab;

	public bool overrideJetpackFuel;

	public int overrideJetpackFuelAmount = 25;

	public int overrideJetpackFuelPerUse = 25;

	public float overrideJetpackFuelPerFuelMult = 1f;

	public Action OnPrimaryStarted;

	public Action OnPrimaryHeld;

	public Action OnPrimaryFinishedCast;

	public Action OnPrimaryReleased;

	public Action OnPrimaryCancelled;

	public Action OnConsumed;

	public Action OnSecondaryStarted;

	public Action OnSecondaryHeld;

	public Action OnSecondaryFinishedCast;

	public Action OnSecondaryCancelled;

	public Action<ItemState> OnStateChange;

	public Action<float> OnScrolled;

	public Action<float> OnScrolledMouseOnly;

	public Action OnScrollBackwardPressed;

	public Action OnScrollForwardPressed;

	public Action OnScrollBackwardHeld;

	public Action OnScrollForwardHeld;

	public ItemUIData UIData;

	[NonSerialized]
	public Transform backpackSlotTransform;

	public Optionable<(byte, BackpackReference)> backpackReference;

	private Optionable<RigidbodySyncData> m_lastState = Optionable<RigidbodySyncData>.None;

	protected PhotonView view;

	public int totalUses = -1;

	public ItemInstanceData data;

	[HideInInspector]
	public bool blocksSprint;

	public ItemTags itemTags;

	public Rigidbody rig;

	internal ItemActionBase[] itemActions;

	[HideInInspector]
	public Collider[] colliders;

	public ushort itemID;

	private MaterialPropertyBlock mpb;

	public Renderer mainRenderer;

	public Renderer[] addtlRenderers;

	private double timeSinceTick;

	private ItemComponent[] itemComponents;

	protected Color originalTint;

	internal ItemPhysicsSyncer physicsSyncer;

	[HideInInspector]
	public ItemParticles particles;

	private int packLayer;

	private bool hasAwoken;

	public bool offsetLuggageSpawn;

	public Vector3 offsetLuggagePosition;

	public Vector3 offsetLuggageRotation;

	private float destroyTick;

	[HideInInspector]
	public bool forceScale = true;

	private bool _tfIsCached;

	private Transform _tfCached;

	[HideInInspector]
	public bool blockInteraction;

	public Vector3 centerOfMass;

	private Character lastHolderCharacter;

	[ReadOnly]
	public Character wearerCharacter;

	[SerializeField]
	[ReadOnly]
	private Character _holderCharacter;

	[ReadOnly]
	public Character overrideHolderCharacter;

	public bool canUseOnFriend;

	public bool mustUseOnFriend = true;

	public bool overrideFeedAngle;

	public Vector2 overrideFeedAngleMinMax;

	[HideInInspector]
	public bool finishedCast;

	[HideInInspector]
	public float lastFinishedCast;

	internal float overrideProgress;

	internal Optionable<bool> overrideUsability;

	public Action onStashAction;

	internal bool overrideForceProgress;

	public float timeSinceWasActive;

	private Antigrav _antiGrav;

	public ItemState itemState { get; set; }

	public int CarryWeight
	{
		get
		{
			int itemWeightModifier = Ascents.itemWeightModifier;
			if (itemWeightModifier == -1)
			{
				return 0;
			}
			return carryWeight + itemWeightModifier;
		}
	}

	public bool isUsingPrimary { get; set; }

	private bool HasInstanceData => data != null;

	public ItemCooking cooking { get; private set; }

	public Transform transform
	{
		get
		{
			if (!_tfIsCached)
			{
				_tfCached = ((Component)this).transform;
				_tfIsCached = true;
			}
			return _tfCached;
		}
	}

	public Character holderCharacter
	{
		get
		{
			if (Object.op_Implicit((Object)(object)overrideHolderCharacter))
			{
				return overrideHolderCharacter;
			}
			return _holderCharacter;
		}
		set
		{
			if ((Object)(object)value != (Object)null)
			{
				lastHolderCharacter = value;
			}
			_holderCharacter = value;
		}
	}

	public Character trueHolderCharacter => _holderCharacter;

	public bool isUsingSecondary { get; private set; }

	public float castProgress { get; private set; }

	public float progress => Mathf.Max(overrideProgress, castProgress);

	public bool shouldShowCastProgress
	{
		get
		{
			if (!showUseProgress || !(castProgress > 0f) || finishedCast)
			{
				return overrideForceProgress;
			}
			return true;
		}
	}

	public bool raycastingCharacter { get; set; }

	public float totalSecondaryUsingTime
	{
		get
		{
			if (!canUseOnFriend)
			{
				return usingTimePrimary;
			}
			return usingTimePrimary * 0.7f;
		}
	}

	public bool consuming { get; private set; }

	public bool inActiveList { get; private set; }

	public Antigrav antigrav
	{
		get
		{
			return _antiGrav;
		}
		set
		{
			_antiGrav = value;
		}
	}

	public override void OnEnable()
	{
		((MonoBehaviourPunCallbacks)this).OnEnable();
		if (!rig.isKinematic)
		{
			WasActive();
		}
	}

	public override void OnDisable()
	{
		((MonoBehaviourPunCallbacks)this).OnDisable();
		RemoveFromActiveList();
	}

	protected virtual void Awake()
	{
		hasAwoken = true;
		view = ((Component)this).GetComponent<PhotonView>();
		cooking = ExtGameObject.GetOrAddComponent<ItemCooking>(((Component)this).gameObject);
		_hasUseFeedback = ((Component)this).TryGetComponent<ItemUseFeedback>(ref _useFeedback);
		AddPhysics();
		GetItemActions();
		AddPropertyBlock();
		particles = ((Component)this).GetComponent<ItemParticles>();
		if (!Object.op_Implicit((Object)(object)particles))
		{
			particles = ((Component)this).gameObject.AddComponent<ItemParticles>();
		}
		itemComponents = ((Component)this).GetComponents<ItemComponent>();
		physicsSyncer = ((Component)this).GetComponent<ItemPhysicsSyncer>();
		RegisterItem();
		((MonoBehaviour)this).StartCoroutine(DefaultPosRoutine());
		IEnumerator DefaultPosRoutine()
		{
			Vector3 cachedDefaultPos = defaultPos;
			Vector3 startingDefaultPos = new Vector3(defaultPos.x, defaultPos.y, 0.7f);
			float t = 0f;
			while (t < 1f)
			{
				t += Time.fixedDeltaTime * 5f;
				defaultPos = Vector3.Lerp(startingDefaultPos, cachedDefaultPos, t);
				yield return (object)new WaitForFixedUpdate();
			}
			defaultPos = cachedDefaultPos;
		}
	}

	private void RegisterItem()
	{
		ALL_ITEMS.Add(this);
		Collider[] array = colliders;
		foreach (Collider key in array)
		{
			COLLIDER_TO_ITEM.Add(key, this);
		}
	}

	private void DeregisterItem()
	{
		ALL_ITEMS.Remove(this);
		Collider[] array = colliders;
		foreach (Collider key in array)
		{
			COLLIDER_TO_ITEM.Remove(key);
		}
	}

	protected virtual void Start()
	{
		if (!HasData(DataEntryKey.ItemUses))
		{
			OptionableIntItemData optionableIntItemData = GetData<OptionableIntItemData>(DataEntryKey.ItemUses);
			optionableIntItemData.HasData = totalUses != -1;
			optionableIntItemData.Value = totalUses;
			if (totalUses > 0)
			{
				SetUseRemainingPercentage(1f);
			}
		}
		if (!rig.isKinematic)
		{
			WasActive();
		}
		packLayer = 1 << LayerMask.NameToLayer("Exclude Collisions");
	}

	public static bool TryGetItemFromCollider(Collider collider, out Item result)
	{
		return COLLIDER_TO_ITEM.TryGetValue(collider, out result);
	}

	public string GetItemName(ItemInstanceData data = null)
	{
		int num = 0;
		IntItemData value;
		if (data == null)
		{
			num = GetData<IntItemData>(DataEntryKey.CookedAmount).Value;
		}
		else if (data.TryGetDataEntry<IntItemData>(DataEntryKey.CookedAmount, out value))
		{
			num = value.Value;
		}
		if (num < 4)
		{
			return num switch
			{
				3 => LocalizedText.GetText("COOKED_BURNT").Replace("#", GetName()), 
				2 => LocalizedText.GetText("COOKED_WELLDONE").Replace("#", GetName()), 
				1 => LocalizedText.GetText("COOKED_COOKED").Replace("#", GetName()), 
				_ => GetName(), 
			};
		}
		return LocalizedText.GetText("COOKED_INCINERATED").Replace("#", GetName());
	}

	private void AddPropertyBlock()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		mpb = new MaterialPropertyBlock();
		mainRenderer = (Renderer)(object)((Component)this).GetComponentInChildren<MeshRenderer>();
		if (!Object.op_Implicit((Object)(object)mainRenderer))
		{
			mainRenderer = (Renderer)(object)((Component)this).GetComponentInChildren<SkinnedMeshRenderer>();
		}
		mainRenderer.GetPropertyBlock(mpb);
	}

	private void GetItemActions()
	{
		itemActions = ((Component)this).GetComponentsInChildren<ItemActionBase>();
	}

	protected virtual void AddPhysics()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		rig = ExtGameObject.GetOrAddComponent<Rigidbody>(((Component)this).gameObject);
		rig.mass = mass;
		centerOfMass = rig.centerOfMass;
		rig.interpolation = (RigidbodyInterpolation)1;
		rig.collisionDetectionMode = (CollisionDetectionMode)2;
		colliders = ((Component)this).GetComponentsInChildren<Collider>();
	}

	protected virtual void Update()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (itemState == ItemState.InBackpack)
		{
			if ((Object)(object)backpackSlotTransform == (Object)null || !ClassExtensionsMethods.UnityObjectExists<Transform>(backpackSlotTransform))
			{
				transform.position = new Vector3(0f, -500f, 0f);
			}
			else
			{
				Quaternion rotation = backpackSlotTransform.rotation;
				transform.SetPositionAndRotation(backpackSlotTransform.position - rotation * centerOfMass * 0.5f, rotation);
			}
		}
		else if (itemState == ItemState.Ground && ((MonoBehaviourPun)this).photonView.IsMine)
		{
			float y = transform.position.y;
			if (y < -2000f || y > 4000f)
			{
				destroyTick += Time.deltaTime;
				if (destroyTick > 2f)
				{
					PhotonNetwork.Destroy(((Component)this).gameObject);
				}
			}
			else
			{
				destroyTick = 0f;
			}
		}
		UpdateCollisionDetectionMode();
	}

	private void UpdateCollisionDetectionMode()
	{
		if (itemState == ItemState.Ground)
		{
			rig.collisionDetectionMode = (CollisionDetectionMode)2;
		}
		else
		{
			rig.collisionDetectionMode = (CollisionDetectionMode)0;
		}
	}

	public virtual void Interact(Character interactor)
	{
		if (!interactor.player.HasEmptySlot(itemID) || interactor.refs.items.lastEquippedSlotTime + 0.25f > Time.time)
		{
			return;
		}
		if (interactor.data.isClimbing && !UIData.canPocket)
		{
			SetKinematicNetworked(value: false);
			return;
		}
		GlobalEvents.TriggerItemRequested(this, interactor);
		((Component)this).gameObject.SetActive(false);
		view.RPC("RequestPickup", (RpcTarget)2, new object[1] { ((Component)interactor).GetComponent<PhotonView>() });
		ItemBackpackVisuals itemBackpackVisuals = default;
		if (((Component)this).TryGetComponent<ItemBackpackVisuals>(ref itemBackpackVisuals))
		{
			itemBackpackVisuals.RemoveVisuals();
		}
	}

	[PunRPC]
	public void DenyPickupRPC()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).gameObject.SetActive(true);
		SetKinematicNetworked(value: false, transform.position, transform.rotation);
	}

	[PunRPC]
	public void RequestPickup(PhotonView characterView)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		Character component = ((Component)characterView).GetComponent<Character>();
		if (Object.op_Implicit((Object)(object)isSecretlyOtherItemPrefab) && !isSecretlyOtherItemPrefab.UIData.canPocket && component.data.isClimbing)
		{
			PhotonNetwork.Instantiate("0_Items/" + ((Object)((Component)isSecretlyOtherItemPrefab).gameObject).name, transform.position, transform.rotation, (byte)0, (object[])null);
			PhotonNetwork.Destroy(((Component)this).gameObject);
			return;
		}
		ushort num = (Object.op_Implicit((Object)(object)isSecretlyOtherItemPrefab) ? isSecretlyOtherItemPrefab.itemID : itemID);
		bool flag = component.player.AddItem(num, data, out var slot);
		if (itemState != ItemState.InBackpack)
		{
			if (flag)
			{
				component.refs.view.RPC("OnPickupAccepted", ((MonoBehaviourPun)component.player).photonView.Owner, new object[1] { slot.itemSlotID });
				PhotonNetwork.Destroy(((Component)this).gameObject);
			}
			else
			{
				view.RPC("DenyPickupRPC", ((MonoBehaviourPun)component.player).photonView.Owner, Array.Empty<object>());
			}
		}
		else if (backpackReference.IsSome)
		{
			if (flag)
			{
				ClearDataFromBackpack();
				component.refs.view.RPC("OnPickupAccepted", ((MonoBehaviourPun)component.player).photonView.Owner, new object[1] { slot.itemSlotID });
			}
			else
			{
				view.RPC("DenyPickupRPC", ((MonoBehaviourPun)component.player).photonView.Owner, Array.Empty<object>());
			}
		}
	}

	public void ClearDataFromBackpack()
	{
		if (!this.backpackReference.IsNone)
		{
			var (b, backpackReference) = this.backpackReference.Value;
			backpackReference.GetData().itemSlots[b].EmptyOut();
			if (backpackReference.type == BackpackReference.BackpackType.Item)
			{
				backpackReference.view.RPC("SetItemInstanceDataRPC", (RpcTarget)1, new object[1] { backpackReference.GetItemInstanceData() });
			}
			else
			{
				Character component = ((Component)backpackReference.view).GetComponent<Character>();
				ItemSlot[] itemSlots = component.player.itemSlots;
				BackpackSlot backpackSlot = component.player.backpackSlot;
				byte[] array = IBinarySerializable.ToManagedArray<InventorySyncData>(new InventorySyncData(itemSlots, backpackSlot, component.player.tempFullSlot));
				((MonoBehaviourPun)component.player).photonView.RPC("SyncInventoryRPC", (RpcTarget)1, new object[2] { array, false });
			}
			backpackReference.GetVisuals().RefreshVisuals();
		}
	}

	public Vector3 Center()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (!ClassExtensionsMethods.UnityObjectExists<Renderer>(mainRenderer))
		{
			return transform.position;
		}
		Bounds bounds = mainRenderer.bounds;
		return bounds.center;
	}

	public Transform GetTransform()
	{
		return transform;
	}

	public virtual string GetInteractionText()
	{
		return LocalizedText.GetText("PICKUP");
	}

	public string GetName()
	{
		return LocalizedText.GetText(LocalizedText.GetNameIndex(UIData.itemName));
	}

	public virtual bool IsInteractible(Character interactor)
	{
		if (blockInteraction)
		{
			return false;
		}
		if (itemState == ItemState.Held)
		{
			return false;
		}
		if (itemState == ItemState.InBackpack)
		{
			return false;
		}
		return true;
	}

	internal void Move(Vector3 position, Quaternion rotation)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		transform.position = position;
		transform.rotation = rotation;
		rig.position = position;
		rig.rotation = rotation;
		Rigidbody val = rig;
		val.linearVelocity *= 0f;
		Rigidbody val2 = rig;
		val2.angularVelocity *= 0f;
	}

	private void SetColliders(bool enabled, bool isTrigger, bool excludeLayer = false)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < colliders.Length; i++)
		{
			colliders[i].enabled = enabled;
			colliders[i].isTrigger = isTrigger;
		}
		if (excludeLayer)
		{
			rig.excludeLayers = LayerMask.op_Implicit(1 << LayerMask.NameToLayer("Default"));
		}
		else
		{
			rig.excludeLayers = LayerMask.op_Implicit(0);
		}
	}

	internal void SetState(ItemState setState, Character character = null)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		itemState = setState;
		OnStateChange?.Invoke(setState);
		switch (setState)
		{
		case ItemState.InBackpack:
			holderCharacter = null;
			rig.useGravity = false;
			SetKinematic(value: true);
			rig.interpolation = (RigidbodyInterpolation)0;
			SetColliders(enabled: false, isTrigger: true);
			if (forceScale)
			{
				transform.localScale = Vector3.one * 0.5f;
			}
			break;
		case ItemState.Ground:
			holderCharacter = null;
			rig.useGravity = true;
			SetKinematic(value: false);
			rig.interpolation = (RigidbodyInterpolation)1;
			centerOfMass = rig.centerOfMass;
			if (this is Backpack)
			{
				wearerCharacter = null;
			}
			SetColliders(enabled: true, isTrigger: false);
			if (forceScale)
			{
				transform.localScale = Vector3.one;
			}
			break;
		case ItemState.Held:
			holderCharacter = character;
			rig.useGravity = false;
			SetKinematic(value: false);
			rig.interpolation = (RigidbodyInterpolation)1;
			if (this is Backpack)
			{
				wearerCharacter = null;
			}
			if (PhotonNetwork.IsMasterClient && !((Object)(object)character == (Object)null))
			{
				((MonoBehaviourPun)this).photonView.TransferOwnership(((Component)character).GetComponent<PhotonView>().Owner);
			}
			SetColliders(enabled: true, isTrigger: false, excludeLayer: true);
			if (forceScale)
			{
				transform.localScale = Vector3.one;
			}
			break;
		}
	}

	private void HideRenderers()
	{
		LinqExtensions.ForEach<Renderer>((IEnumerable<Renderer>)((Component)this).GetComponentsInChildren<Renderer>(), (Action<Renderer>)((Renderer meshRenderer) =>
		{
			meshRenderer.enabled = false;
		}));
	}

	public virtual bool CanUsePrimary()
	{
		if (!overrideUsability.IsNone)
		{
			return overrideUsability.Value;
		}
		if (!UIData.hasMainInteract)
		{
			return false;
		}
		OptionableIntItemData optionableIntItemData = GetData<OptionableIntItemData>(DataEntryKey.ItemUses);
		if (!optionableIntItemData.HasData)
		{
			return true;
		}
		if (optionableIntItemData.Value != -1)
		{
			return optionableIntItemData.Value > 0;
		}
		return true;
	}

	public virtual bool CanUseSecondary()
	{
		bool flag = true;
		OptionableIntItemData optionableIntItemData = GetData<OptionableIntItemData>(DataEntryKey.ItemUses);
		if (optionableIntItemData.HasData)
		{
			flag = optionableIntItemData.Value == -1 || optionableIntItemData.Value > 0;
		}
		if (!flag)
		{
			return false;
		}
		if (canUseOnFriend)
		{
			if (!mustUseOnFriend)
			{
				return UIData.hasSecondInteract;
			}
			if (Interaction.instance.hasValidTargetCharacter)
			{
				return true;
			}
		}
		else if (UIData.hasSecondInteract)
		{
			return true;
		}
		return false;
	}

	public void StartUsePrimary()
	{
		if (isUsingSecondary)
		{
			CancelUseSecondary();
		}
		isUsingPrimary = true;
		castProgress = 0f;
		finishedCast = false;
		if (OnPrimaryStarted != null)
		{
			OnPrimaryStarted();
		}
	}

	public void ContinueUsePrimary()
	{
		if (isUsingSecondary)
		{
			CancelUseSecondary();
		}
		if (!isUsingPrimary)
		{
			return;
		}
		if (usingTimePrimary > 0f)
		{
			castProgress += 1f / usingTimePrimary * Time.deltaTime;
			if (castProgress >= 1f)
			{
				if (OnPrimaryHeld != null)
				{
					OnPrimaryHeld();
				}
				if (!finishedCast)
				{
					FinishCastPrimary();
				}
			}
		}
		else
		{
			if (!finishedCast)
			{
				FinishCastPrimary();
			}
			if (OnPrimaryHeld != null)
			{
				OnPrimaryHeld();
			}
		}
	}

	protected virtual void FinishCastPrimary()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (_hasUseFeedback)
		{
			holderCharacter.refs.animator.SetBool(_useFeedback.useAnimation, false);
			_useFeedback.sfxUsed?.Play(transform.position, _holderCharacter.refs.carryPosRef);
		}
		finishedCast = true;
		lastFinishedCast = Time.time;
		castProgress = 0f;
		if (OnPrimaryFinishedCast != null)
		{
			OnPrimaryFinishedCast();
		}
	}

	public void CancelUsePrimary()
	{
		if (OnPrimaryCancelled != null && isUsingPrimary)
		{
			OnPrimaryCancelled();
		}
		isUsingPrimary = false;
		castProgress = 0f;
		finishedCast = false;
		if (!((Object)(object)Player.localPlayer == (Object)null) && !((Object)(object)Player.localPlayer.character == (Object)null) && Player.localPlayer.character.refs != null && !((Object)(object)Player.localPlayer.character.refs.animations == (Object)null))
		{
			Player.localPlayer.character.refs.animations.PlaySpecificAnimation("Movement");
		}
	}

	public void ScrollButtonBackwardPressed()
	{
		if (OnScrollBackwardPressed != null)
		{
			OnScrollBackwardPressed();
		}
	}

	public void ScrollButtonForwardPressed()
	{
		if (OnScrollForwardPressed != null)
		{
			OnScrollForwardPressed();
		}
	}

	public void ScrollButtonBackwardHeld()
	{
		if (OnScrollBackwardHeld != null)
		{
			OnScrollBackwardHeld();
		}
	}

	public void ScrollButtonForwardHeld()
	{
		if (OnScrollForwardHeld != null)
		{
			OnScrollForwardHeld();
		}
	}

	public void Scroll(float value)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (OnScrolled != null)
		{
			OnScrolled(value);
		}
		if ((int)InputHandler.GetCurrentUsedInputScheme() == 0 && OnScrolledMouseOnly != null)
		{
			OnScrolledMouseOnly(value);
		}
	}

	public void StartUseSecondary()
	{
		if (!isUsingPrimary && !isUsingSecondary)
		{
			isUsingSecondary = true;
			castProgress = 0f;
			finishedCast = false;
			if (Object.op_Implicit((Object)(object)holderCharacter) && canUseOnFriend && Interaction.instance.hasValidTargetCharacter)
			{
				((MonoBehaviourPun)this).photonView.RPC("SendFeedDataRPC", (RpcTarget)0, new object[4]
				{
					((MonoBehaviourPun)holderCharacter).photonView.ViewID,
					((MonoBehaviourPun)Interaction.instance.bestCharacter.character).photonView.ViewID,
					(int)itemID,
					totalSecondaryUsingTime
				});
			}
			if (OnSecondaryStarted != null)
			{
				OnSecondaryStarted();
			}
		}
	}

	[PunRPC]
	internal void SendFeedDataRPC(int giverID, int recieverID, int itemID, float totalUsingTime)
	{
		GameUtils.instance.StartFeed(giverID, recieverID, (ushort)itemID, totalUsingTime);
	}

	[PunRPC]
	internal void RemoveFeedDataRPC(int giverID)
	{
		GameUtils.instance.EndFeed(giverID);
	}

	public void ContinueUseSecondary()
	{
		if (isUsingPrimary || !isUsingSecondary)
		{
			return;
		}
		if (usingTimePrimary > 0f)
		{
			castProgress += 1f / totalSecondaryUsingTime * Time.deltaTime;
			if (castProgress >= 1f)
			{
				if (OnSecondaryHeld != null)
				{
					OnSecondaryHeld();
				}
				if (!finishedCast)
				{
					FinishCastSecondary();
				}
			}
		}
		else if (OnSecondaryHeld != null)
		{
			OnSecondaryHeld();
		}
	}

	public void FinishCastSecondary()
	{
		finishedCast = true;
		lastFinishedCast = Time.time;
		castProgress = 0f;
		if (canUseOnFriend && Interaction.instance.hasValidTargetCharacter)
		{
			if (Object.op_Implicit((Object)(object)holderCharacter))
			{
				holderCharacter.data.lastConsumedItem = Time.time;
				((MonoBehaviourPun)this).photonView.RPC("RemoveFeedDataRPC", (RpcTarget)0, new object[1] { ((MonoBehaviourPun)holderCharacter).photonView.ViewID });
			}
			if (Object.op_Implicit((Object)(object)trueHolderCharacter))
			{
				trueHolderCharacter.reachBlockedUntilPress = true;
			}
			Interaction.instance.bestCharacter.character.FeedItem(this);
			IExtraFeedBehavior extraFeedBehavior = default;
			if (((Component)this).TryGetComponent<IExtraFeedBehavior>(ref extraFeedBehavior))
			{
				extraFeedBehavior.FeederAction(holderCharacter, Interaction.instance.bestCharacter.character);
			}
			((MonoBehaviourPun)this).photonView.RPC("RemoveFeedDataRPC", (RpcTarget)0, new object[1] { (int)itemID });
		}
		else if (OnSecondaryFinishedCast != null)
		{
			OnSecondaryFinishedCast();
		}
	}

	public void CancelUseSecondary()
	{
		isUsingSecondary = false;
		castProgress = 0f;
		finishedCast = false;
		if (OnSecondaryCancelled != null)
		{
			OnSecondaryCancelled();
		}
		Player.localPlayer.character.refs.animations.PlaySpecificAnimation("Movement");
		if (Object.op_Implicit((Object)(object)lastHolderCharacter))
		{
			((MonoBehaviourPun)this).photonView.RPC("RemoveFeedDataRPC", (RpcTarget)0, new object[1] { ((MonoBehaviourPun)lastHolderCharacter).photonView.ViewID });
		}
	}

	public IEnumerator ConsumeDelayed(bool ignoreActions = false)
	{
		int consumerID = -1;
		if (Object.op_Implicit((Object)(object)holderCharacter))
		{
			consumerID = ((MonoBehaviourPun)holderCharacter).photonView.ViewID;
		}
		consuming = true;
		if (!ignoreActions && OnConsumed != null)
		{
			OnConsumed();
		}
		yield return null;
		((MonoBehaviourPun)this).photonView.RPC("Consume", (RpcTarget)0, new object[1] { consumerID });
	}

	[PunRPC]
	public void Consume(int consumerID)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)holderCharacter))
		{
			PhotonView photonView = PhotonNetwork.GetPhotonView(consumerID);
			if (Object.op_Implicit((Object)(object)photonView))
			{
				Character component = ((Component)photonView).GetComponent<Character>();
				if (Object.op_Implicit((Object)(object)component))
				{
					GlobalEvents.TriggerItemConsumed(this, component);
				}
			}
			holderCharacter.data.lastConsumedItem = Time.time;
			if ((Object)(object)holderCharacter.data.currentItem == (Object)(object)this)
			{
				Optionable<byte> currentSelectedSlot = holderCharacter.refs.items.currentSelectedSlot;
				holderCharacter.refs.animator.SetBool("Consumed Item", true);
				if (holderCharacter.IsLocal && currentSelectedSlot.IsSome)
				{
					holderCharacter.player.EmptySlot(currentSelectedSlot);
					holderCharacter.refs.items.EquipSlot(currentSelectedSlot);
				}
			}
		}
		((Component)this).gameObject.SetActive(false);
	}

	public virtual void OnStash()
	{
		onStashAction?.Invoke();
		CancelUsePrimary();
		CancelUseSecondary();
	}

	[ContextMenu("Add Default Food Scripts")]
	public void AddDefaultFoodScripts()
	{
		usingTimePrimary = 1.2f;
		Action_PlayAnimation action_PlayAnimation = ((Component)this).gameObject.AddComponent<Action_PlayAnimation>();
		action_PlayAnimation.OnPressed = true;
		action_PlayAnimation.animationName = "PlayerEat";
		Action_ModifyStatus action_ModifyStatus = ((Component)this).gameObject.AddComponent<Action_ModifyStatus>();
		action_ModifyStatus.OnCastFinished = true;
		action_ModifyStatus.statusType = CharacterAfflictions.STATUSTYPE.Hunger;
		action_ModifyStatus.changeAmount = -0.1f;
		((Component)this).gameObject.AddComponent<Action_Consume>().OnCastFinished = true;
	}

	public void HoverEnter()
	{
		mpb.SetFloat(PROPERTY_INTERACTABLE, 1f);
		mainRenderer.SetPropertyBlock(mpb);
		for (int i = 0; i < addtlRenderers.Length; i++)
		{
			addtlRenderers[i].SetPropertyBlock(mpb);
		}
	}

	public void HoverExit()
	{
		mpb.SetFloat(PROPERTY_INTERACTABLE, 0f);
		mainRenderer.SetPropertyBlock(mpb);
		for (int i = 0; i < addtlRenderers.Length; i++)
		{
			addtlRenderers[i].SetPropertyBlock(mpb);
		}
	}

	public void SetKinematic(bool value)
	{
		rig.isKinematic = value;
		if (!value)
		{
			WasActive();
		}
	}

	public void SetKinematicNetworked(bool value)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		((MonoBehaviourPun)this).photonView.RPC("SetKinematicRPC", (RpcTarget)3, new object[3] { value, transform.position, transform.rotation });
	}

	public void SetKinematicNetworked(bool value, Vector3 position, Quaternion rotation)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		((MonoBehaviourPun)this).photonView.RPC("SetKinematicRPC", (RpcTarget)3, new object[3] { value, position, rotation });
	}

	[PunRPC]
	public void SetKinematicAndResetSyncData(bool value, Vector3 position, Quaternion rotation)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		SetKinematic(value);
		rig.position = position;
		rig.rotation = rotation;
		if (value)
		{
			rig.linearVelocity = Vector3.zero;
			rig.angularVelocity = Vector3.zero;
			physicsSyncer.ResetRecievedData();
		}
	}

	[PunRPC]
	public void SetKinematicRPC(bool value, Vector3 position, Quaternion rotation)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		SetKinematic(value);
		rig.position = position;
		rig.rotation = rotation;
	}

	[PunRPC]
	public void ApplyForceRPC(Vector3 force, Vector3 torque)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		rig.isKinematic = false;
		rig.AddForce(force, (ForceMode)5);
		rig.AddTorque(torque, (ForceMode)5);
	}

	public bool HasData(DataEntryKey key)
	{
		if (data == null)
		{
			return false;
		}
		return data.HasData(key);
	}

	public T GetData<T>(DataEntryKey key, Func<T> createDefault) where T : DataEntryValue, new()
	{
		if (data == null)
		{
			data = new ItemInstanceData(Guid.NewGuid());
			ItemInstanceDataHandler.AddInstanceData(data);
		}
		if (data.TryGetDataEntry<T>(key, out var value))
		{
			return value;
		}
		if (createDefault != null)
		{
			return data.RegisterEntry(key, createDefault());
		}
		return data.RegisterNewEntry<T>(key);
	}

	public T GetData<T>(DataEntryKey key) where T : DataEntryValue, new()
	{
		return GetData<T>(key, null);
	}

	internal void ForceSyncForFrames(int frames = 10)
	{
		if ((Object)(object)physicsSyncer != (Object)null)
		{
			physicsSyncer.ForceSyncForFrames(frames);
		}
	}

	[PunRPC]
	public void SetItemInstanceDataRPC(ItemInstanceData instanceData)
	{
		data = instanceData;
		if (data != null)
		{
			if (!hasAwoken)
			{
				Debug.Log((object)(((Object)this).name + " received instance data before it had a chance to initialize. Getting its itemComponents now"), (Object)(object)this);
				itemComponents = ((Component)this).GetComponents<ItemComponent>();
			}
			OnInstanceDataRecieved();
			if (LinqExtensions.IsNullOrEmpty<ItemComponent>((IList<ItemComponent>)itemComponents))
			{
				Debug.LogWarning((object)(((Object)this).name + " doesn't have any itemComponents assigned. It won't be able to apply " + $"instance data for guid {instanceData.guid}"), (Object)(object)this);
			}
			ItemComponent[] array = itemComponents;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].OnInstanceDataSet();
			}
		}
	}

	public virtual void OnInstanceDataRecieved()
	{
	}

	public override void OnPlayerEnteredRoom(Player newPlayer)
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		((MonoBehaviourPunCallbacks)this).OnPlayerEnteredRoom(newPlayer);
		if (PhotonNetwork.IsMasterClient)
		{
			ForceSyncForFrames();
			ItemState itemState = this.itemState;
			if ((itemState == ItemState.Ground || itemState == ItemState.Held || itemState == ItemState.InBackpack) && data != null)
			{
				view.RPC("SetItemInstanceDataRPC", newPlayer, new object[1] { data });
			}
			if (this.itemState == ItemState.InBackpack)
			{
				var (b, backpackReference) = this.backpackReference.Value;
				view.RPC("PutInBackpackRPC", newPlayer, new object[2] { b, backpackReference });
			}
			if (rig.isKinematic)
			{
				view.RPC("SetKinematicRPC", newPlayer, new object[3] { rig.isKinematic, rig.position, rig.rotation });
			}
		}
	}

	[PunRPC]
	public void PutInBackpackRPC(byte slotID, BackpackReference backpackReference)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Transform[] backpackSlots = backpackReference.GetVisuals().backpackSlots;
		this.backpackReference = Optionable<(byte, BackpackReference)>.Some((slotID, backpackReference));
		backpackSlotTransform = backpackSlots[slotID];
		SetState(ItemState.InBackpack);
		backpackReference.GetVisuals().SetSpawnedBackpackItem(slotID, this);
		if (backpackReference.IsOnMyBack())
		{
			HideRenderers();
		}
	}

	[PunRPC]
	public void SetCookedAmountRPC(int amount)
	{
		GetData<IntItemData>(DataEntryKey.CookedAmount).Value = amount;
		cooking.UpdateCookedBehavior();
	}

	public void SetUseRemainingPercentage(float percentage)
	{
		GetData<FloatItemData>(DataEntryKey.UseRemainingPercentage).Value = Mathf.Clamp01(percentage);
	}

	public void WasActive()
	{
		if (!inActiveList)
		{
			ALL_ACTIVE_ITEMS.Add(this);
		}
		inActiveList = true;
		timeSinceWasActive = 0f;
	}

	public void UpdateEntryInActiveList()
	{
		if (inActiveList)
		{
			timeSinceWasActive += Time.deltaTime;
			if (timeSinceWasActive > 30f)
			{
				RemoveFromActiveList();
			}
		}
	}

	private void RemoveFromActiveList()
	{
		if (inActiveList)
		{
			ALL_ACTIVE_ITEMS.Remove(this);
			inActiveList = false;
		}
	}

	private void OnDestroy()
	{
		RemoveFromActiveList();
		DeregisterItem();
	}

	[PunRPC]
	public void RPC_Clone()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (!PhotonNetwork.IsMasterClient || !SingletonAsset<ItemDatabase>.Instance.itemLookup.TryGetValue(itemID, out var value))
		{
			return;
		}
		Vector3 val = transform.position;
		if (value.itemTags.HasFlag(ItemTags.CloneWithOffset))
		{
			val += Vector3.up * 0.5f;
		}
		Item item = default;
		if (!PhotonNetwork.Instantiate("0_Items/" + ((Object)value).name, val, transform.rotation, (byte)0, (object[])null).TryGetComponent<Item>(ref item))
		{
			return;
		}
		item.SetKinematicNetworked(value: false);
		Backpack backpack = item as Backpack;
		if ((!((Object)(object)backpack != (Object)null) || (backpack.backpackType != BackpackSlot.BackpackType.Fannypack && backpack.backpackType != BackpackSlot.BackpackType.Backpack)) && data != null)
		{
			ItemInstanceData itemInstanceData = data.Copy();
			if (ItemInstanceDataHandler.TryGetInstanceData(itemInstanceData.guid, out var _))
			{
				Debug.LogError((object)("Uh oh! Our cloned item " + ((Object)this).name + " already had instance data for that guid. Did something go wrong??"));
				itemInstanceData.guid = Guid.NewGuid();
			}
			ItemInstanceDataHandler.AddInstanceData(itemInstanceData);
			((MonoBehaviourPun)item).photonView.RPC("SetItemInstanceDataRPC", (RpcTarget)0, new object[1] { itemInstanceData });
		}
	}

	public bool TryGetFeeder(out Character feeder)
	{
		if ((Object)(object)trueHolderCharacter != (Object)null && (Object)(object)trueHolderCharacter != (Object)(object)holderCharacter)
		{
			feeder = trueHolderCharacter;
			return true;
		}
		feeder = null;
		return false;
	}

	public bool IsValidToSpawn()
	{
		LootData component = ((Component)this).GetComponent<LootData>();
		if (!RunSettings.IsItemEnabled(((Object)(object)component != (Object)null && (Object)(object)component.useOtherItemForSpawningValidity != (Object)null) ? ((Object)component.useOtherItemForSpawningValidity.gameObject).name : ((Object)((Component)this).gameObject).name))
		{
			return false;
		}
		if (Object.op_Implicit((Object)(object)component))
		{
			return component.IsValidToSpawn();
		}
		return true;
	}

	public void AddNameToCSV()
	{
		LocalizedText.AppendCSVLine("NAME_" + UIData.itemName.ToUpperInvariant() + "," + UIData.itemName.ToUpperInvariant() + ",,,,,,,,,,,,,ENDLINE", "Localization/Unlocalized_Text", "Assets/Resources/Localization/Unlocalized_Text.csv");
	}

	public List<string> AddPromptToCSV(List<string> totalStrings)
	{
		List<string> list = new List<string>();
		if (!Ext.IsNullOrEmpty(UIData.mainInteractPrompt) && !totalStrings.Contains(UIData.mainInteractPrompt.ToUpperInvariant()))
		{
			LocalizedText.AppendCSVLine(UIData.mainInteractPrompt.ToUpperInvariant() + "," + UIData.mainInteractPrompt.ToLowerInvariant() + ",,,,,,,,,,,,,ENDLINE", "Localization/Unlocalized_Text", "Assets/Resources/Localization/Unlocalized_Text.csv");
			list.Add(UIData.mainInteractPrompt.ToUpperInvariant());
		}
		if (!Ext.IsNullOrEmpty(UIData.scrollInteractPrompt) && !totalStrings.Contains(UIData.scrollInteractPrompt.ToUpperInvariant()))
		{
			LocalizedText.AppendCSVLine(UIData.scrollInteractPrompt.ToUpperInvariant() + "," + UIData.scrollInteractPrompt.ToLowerInvariant() + ",,,,,,,,,,,,,ENDLINE", "Localization/Unlocalized_Text", "Assets/Resources/Localization/Unlocalized_Text.csv");
			list.Add(UIData.scrollInteractPrompt.ToUpperInvariant());
		}
		if (!Ext.IsNullOrEmpty(UIData.secondaryInteractPrompt) && !totalStrings.Contains(UIData.secondaryInteractPrompt.ToUpperInvariant()))
		{
			LocalizedText.AppendCSVLine(UIData.secondaryInteractPrompt.ToUpperInvariant() + "," + UIData.secondaryInteractPrompt.ToLowerInvariant() + ",,,,,,,,,,,,,ENDLINE", "Localization/Unlocalized_Text", "Assets/Resources/Localization/Unlocalized_Text.csv");
			list.Add(UIData.secondaryInteractPrompt.ToUpperInvariant());
		}
		return list;
	}

	[PunRPC]
	public void RPC_SetThrownData(int characterID, float thrownAmount)
	{
		PhotonView photonView = PhotonNetwork.GetPhotonView(characterID);
		if (Object.op_Implicit((Object)(object)photonView))
		{
			((Component)photonView).TryGetComponent<Character>(ref lastThrownCharacter);
		}
		lastThrownAmount = thrownAmount;
		lastThrownTime = Time.time;
		GlobalEvents.TriggerItemThrown(this);
	}

	public Item()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
	}
}
