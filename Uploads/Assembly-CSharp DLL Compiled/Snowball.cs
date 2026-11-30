using System;
using Photon.Pun;
using UnityEngine;
using UnityEngine.Serialization;

public class Snowball : ItemComponent
{
	private enum ContactType
	{
		Unknown,
		RegularGround,
		SnowyGround,
		Snowball
	}

	private const float k_StartGracePeriod = 0.2f;

	private const float k_HardBrakeFriction = 1000f;

	private const string k_SnowName = "snow";

	private const string k_IceName = "ice";

	private const string k_StoneTag = "Stone1";

	private const string k_SnowballTag = "Snowball";

	private bool _isInitialized;

	private PhysicsMaterial _defaultPhysicsMaterial;

	private float _originalScaleMagnitude;

	private Nullable _previousPosition;

	private Vector3 _leftHandPosition;

	private Vector3 _rightHandPosition;

	private float _startTime;

	private float _timeLastCollided;

	private float _timeBrakingStarted;

	private float _timeLastTouchedScout;

	public float scaleRate;

	private ItemScaleSyncer scaleSyncer;

	[SerializeField]
	[Range(0f, 10f)]
	public float minimumSpeedToGrow = 0.1f;

	private const float k_MinTimeOnGroundBeforeGrow = 1f;

	private const string k_SettingsName = "Settings";

	[FormerlySerializedAs("_density")]
	[SerializeField]
	[Range(0.01f, 10f)]
	private float Density = 1f;

	[FormerlySerializedAs("timeBeforeHardBrake")]
	[SerializeField]
	[Range(0f, 10f)]
	private float timeBeforeFullStop = 2f;

	[SerializeField]
	private float maxScaleToPickUp = 3f;

	[SerializeField]
	private float maxCarriedScale = 3f;

	private float defaultAngularDrag;

	[FormerlySerializedAs("brakingDrag")]
	[SerializeField]
	private float BrakingAngularDrag = 100f;

	private const string k_ReferencesName = "References";

	[SerializeField]
	private Transform LeftHand;

	[SerializeField]
	private Transform RightHand;

	[SerializeField]
	private SphereCollider physicalCollider;

	[SerializeField]
	private PhysicsMaterial HardBrakeMaterial;

	[SerializeField]
	private Collider flatCollider;

	[SerializeField]
	private GameObject snowballParticles;

	private int terrainLayer;

	private int characterLayer;

	private Collision _unprocessedContact;

	private ContactType _lastContactType;

	private Collider _lastCollision;

	private bool _couldGrowLastFrame;

	private float ScaledAngularDrag => defaultAngularDrag;

	private bool CanGrow
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			Vector3 linearVelocity = item.rig.linearVelocity;
			return linearVelocity.magnitude > minimumSpeedToGrow;
		}
	}

	private float TimeSpentBraking => Time.time - _timeBrakingStarted;

	public override void Awake()
	{
		base.Awake();
	}

	private void Start()
	{
		Init();
	}

	private void Init()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (!_isInitialized)
		{
			_isInitialized = true;
			_defaultPhysicsMaterial = ((Collider)physicalCollider).sharedMaterial;
			defaultAngularDrag = item.rig.angularDamping;
			_leftHandPosition = ((Component)LeftHand).transform.localPosition;
			_rightHandPosition = ((Component)RightHand).transform.localPosition;
			_startTime = Time.time;
			_timeLastTouchedScout = Time.time + 0.2f;
			_timeLastCollided = Time.time + 0.2f;
			_timeBrakingStarted = Time.time + 0.2f;
			_previousPosition = null;
			scaleSyncer = ((Component)this).GetComponent<ItemScaleSyncer>();
			scaleSyncer.InitScale();
			terrainLayer = LayerMask.NameToLayer("Terrain");
			characterLayer = LayerMask.NameToLayer("Character");
		}
	}

	public override void OnEnable()
	{
		((MonoBehaviourPunCallbacks)this).OnEnable();
		Item item = base.item;
		item.OnStateChange = (Action<ItemState>)Delegate.Combine(item.OnStateChange, new Action<ItemState>(HandleStateChange));
	}

	public override void OnDisable()
	{
		((MonoBehaviourPunCallbacks)this).OnDisable();
	}

	private void Update()
	{
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		if (Time.time - _startTime < 0.2f)
		{
			return;
		}
		if (item.itemState != ItemState.Ground)
		{
			_timeLastTouchedScout = Time.time;
			_timeBrakingStarted = Time.time;
			_previousPosition = null;
			return;
		}
		ProcessLastCollision();
		bool flag = scaleSyncer.currentScale < maxScaleToPickUp;
		item.blockInteraction = !flag;
		if (item.itemState != ItemState.Ground || !(Time.time - _timeLastCollided <= 1f))
		{
			item.rig.angularDamping = ScaledAngularDrag;
			((Collider)physicalCollider).material.dynamicFriction = _defaultPhysicsMaterial.dynamicFriction;
		}
		else
		{
			if (item.rig.isKinematic)
			{
				return;
			}
			Vector3 linearVelocity = item.rig.linearVelocity;
			if (linearVelocity.magnitude >= minimumSpeedToGrow)
			{
				_timeBrakingStarted = Time.time;
			}
			float num = Time.time - _timeBrakingStarted;
			float num2 = Mathf.Clamp01(num / timeBeforeFullStop);
			((Collider)physicalCollider).material.dynamicFriction = Mathf.Lerp(_defaultPhysicsMaterial.dynamicFriction, 1000f, num2);
			item.rig.angularDamping = Mathf.Lerp(ScaledAngularDrag, BrakingAngularDrag, num2);
			if (num > timeBeforeFullStop)
			{
				linearVelocity = item.rig.linearVelocity;
				if (linearVelocity.sqrMagnitude < 0.5f)
				{
					item.rig.linearVelocity = Vector3.zero;
					item.rig.angularVelocity = Vector3.zero;
					item.SetKinematic(scaleSyncer.currentScale > 2f);
				}
			}
		}
	}

	private void FixedUpdate()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (!(Time.time - _startTime < 0.2f))
		{
			if (flatCollider.enabled)
			{
				((Component)flatCollider).transform.parent.rotation = Quaternion.identity;
			}
			_ = item.rig.isKinematic;
		}
	}

	private void OnCollisionEnter(Collision other)
	{
		if (other.gameObject.layer == characterLayer)
		{
			_timeLastTouchedScout = Time.time;
			item.SetKinematic(value: false);
		}
	}

	private void OnCollisionStay(Collision other)
	{
		if (other.gameObject.layer != characterLayer)
		{
			_unprocessedContact = other;
			return;
		}
		_timeLastTouchedScout = Time.time;
		item.SetKinematic(value: false);
	}

	private void HandleStateChange(ItemState state)
	{
		Init();
		if (state == ItemState.Held)
		{
			UpdateForBeingHeld();
		}
		else
		{
			UpdateMass();
		}
		Item item = base.item;
		item.OnStateChange = (Action<ItemState>)Delegate.Remove(item.OnStateChange, new Action<ItemState>(HandleStateChange));
	}

	private void UpdateForBeingHeld()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		flatCollider.enabled = false;
		float currentScale = scaleSyncer.currentScale;
		float num = Mathf.Min(maxCarriedScale, currentScale);
		((Component)LeftHand).transform.localPosition = _leftHandPosition * num;
		((Component)RightHand).transform.localPosition = _rightHandPosition * num;
		((Component)physicalCollider).transform.parent.localScale = ((currentScale > maxCarriedScale) ? (maxCarriedScale / currentScale * Vector3.one) : Vector3.one);
		UpdateMass();
	}

	private void UpdateMass()
	{
		float num = scaleSyncer.currentScale * physicalCollider.radius;
		item.rig.mass = 4.1887903f * num * num * num * Density;
		item.rig.angularDamping = ScaledAngularDrag;
	}

	private void ProcessLastCollision()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (_unprocessedContact == null)
		{
			return;
		}
		_lastCollision = _unprocessedContact.collider;
		ContactType contactType = ClassifyCurrentContact();
		switch (contactType)
		{
		case ContactType.SnowyGround:
			if (CanGrow)
			{
				Scale();
			}
			_previousPosition = ((Component)this).transform.position;
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case ContactType.Unknown:
		case ContactType.RegularGround:
		case ContactType.Snowball:
			break;
		}
		_timeLastCollided = Time.time;
		_lastContactType = contactType;
		_unprocessedContact = null;
	}

	private void Scale(float modifier = 1f)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (_previousPosition.HasValue)
		{
			Vector3 val = ((Component)this).transform.position - _previousPosition.Value;
			val = Vector3.ProjectOnPlane(val, _unprocessedContact.contacts[0].normal);
			float num = Mathf.Clamp(modifier * scaleRate * val.magnitude, 0f, 0.1f);
			scaleSyncer.currentScale += num / scaleSyncer.currentScale;
			UpdateMass();
		}
	}

	private ContactType ClassifyCurrentContact()
	{
		GameObject gameObject = _unprocessedContact.gameObject;
		Renderer val = default;
		if ((gameObject.layer == terrainLayer || gameObject.CompareTag("Stone1")) && gameObject.TryGetComponent<Renderer>(ref val))
		{
			string text = ((Object)val.sharedMaterial).name.ToLowerInvariant();
			if (!text.Contains("ice") && !text.Contains("snow"))
			{
				return ContactType.RegularGround;
			}
			return ContactType.SnowyGround;
		}
		if (!gameObject.CompareTag("Snowball"))
		{
			return ContactType.Unknown;
		}
		return ContactType.Snowball;
	}

	public override void OnInstanceDataSet()
	{
	}
}
