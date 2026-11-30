using Peak.Afflictions;
using Photon.Pun;
using UnityEngine;
using UnityEngine.Serialization;
using Zorro.Core;

public class WindChillZone : MonoBehaviour
{
	public static WindChillZone instance;

	[Range(0f, 1f)]
	public float StormProgress;

	[Range(0f, 1f)]
	public float timeUntilStorm;

	public float grabStaminaMultiplierDuringWind = 1f;

	public Vector2 windTimeRangeOn;

	public Vector2 windTimeRangeOff;

	[Range(0f, 1f)]
	public float lightVolumeSampleThreshold_lower;

	[Range(0f, 1f)]
	public float lightVolumeSampleThreshold_margin;

	public CharacterAfflictions.STATUSTYPE statusType;

	public Bounds windZoneBounds;

	internal Vector3 currentWindDirection;

	private Color gizmoColor = new Color(0f, 0f, 1f, 0.5f);

	private float timeUntilNextWind;

	public float forceRadius = 2f;

	public float delayBeforeForce = 2f;

	public float ragdolledWindForceMult = 0.5f;

	public bool windMovesItems;

	private float untilSwitch;

	[FormerlySerializedAs("windChillPerSecond")]
	public float statusApplicationPerSecond = 0.01f;

	public float windForce = 15f;

	internal float hasBeenActiveFor;

	private PhotonView view;

	public bool setSlippy;

	[FormerlySerializedAs("characterInsideBounds")]
	public bool localCharacterInsideBounds;

	[FormerlySerializedAs("characterInsideBounds")]
	public bool observedCharacterInsideBounds;

	public bool windActive;

	public float windPlayerFactor;

	public bool debubEnable;

	public float windItemFactor = 1f;

	[Header("Curve")]
	public float windIntensity;

	public AnimationCurve windIntensityCurve;

	public bool useIntensityCurve;

	public bool useRaycast;

	public float maxRaycastDistance;

	public float minRaycastDistance;

	public RunSettings.SETTINGTYPE disableIfSettingDisabled;

	private float currentForceMult = 1f;

	private RaycastHit hitInfo;

	private float timeSpentWaiting => timeUntilNextWind - untilSwitch;

	private void Awake()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		instance = this;
		windZoneBounds.center = ((Component)this).transform.position;
	}

	private void OnDrawGizmosSelected()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		windZoneBounds.center = ((Component)this).transform.position;
		Gizmos.color = gizmoColor;
		Gizmos.DrawCube(windZoneBounds.center, windZoneBounds.extents * 2f);
	}

	private void Start()
	{
		view = ((Component)this).GetComponent<PhotonView>();
		if (RunSettings.IsCustomRun && RunSettings.GetValue(disableIfSettingDisabled) == 0)
		{
			((Component)this).gameObject.SetActive(false);
		}
	}

	private void Update()
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)Character.localCharacter == (Object)null))
		{
			HandleTime();
			if (windActive)
			{
				hasBeenActiveFor += Time.deltaTime;
				StormProgress = Mathf.Clamp01(1f - untilSwitch / timeUntilNextWind);
				timeUntilStorm = 0f;
				windIntensity = windIntensityCurve.Evaluate(StormProgress);
			}
			else
			{
				timeUntilStorm = Mathf.Clamp01(1f - untilSwitch / timeUntilNextWind);
				StormProgress = 0f;
				hasBeenActiveFor = 0f;
			}
			localCharacterInsideBounds = windZoneBounds.Contains(Character.localCharacter.Center);
			observedCharacterInsideBounds = (Object)(object)Character.observedCharacter != (Object)null && windZoneBounds.Contains(Character.observedCharacter.Center);
			if (localCharacterInsideBounds && windActive)
			{
				ApplyStatus(Character.localCharacter);
			}
			else
			{
				windPlayerFactor = 0f;
			}
		}
	}

	private void OnDisable()
	{
		windActive = false;
	}

	private void HandleTime()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		untilSwitch -= Time.deltaTime;
		_ = Vector3.zero;
		if (untilSwitch < 0f && PhotonNetwork.IsMasterClient)
		{
			untilSwitch = GetNextWindTime(!windActive);
			view.RPC("RPCA_ToggleWind", (RpcTarget)0, new object[3]
			{
				!windActive,
				RandomWindDirection(),
				untilSwitch
			});
		}
	}

	private void FixedUpdate()
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)Character.localCharacter == (Object)null)
		{
			return;
		}
		currentForceMult = Mathf.MoveTowards(currentForceMult, (float)(windActive ? 1 : 0), Time.fixedDeltaTime);
		if (timeSpentWaiting >= delayBeforeForce)
		{
			if (localCharacterInsideBounds && windActive)
			{
				AddWindForceToCharacter(Character.localCharacter, currentForceMult);
			}
			float mult = 0.6f * currentForceMult;
			foreach (Character allBotCharacter in Character.AllBotCharacters)
			{
				if (windZoneBounds.Contains(allBotCharacter.Center))
				{
					AddWindForceToCharacter(allBotCharacter, mult);
				}
			}
		}
		if (!windMovesItems)
		{
			return;
		}
		for (int i = 0; i < Item.ALL_ACTIVE_ITEMS.Count; i++)
		{
			Item item = Item.ALL_ACTIVE_ITEMS[i];
			if (ClassExtensionsMethods.UnityObjectExists<Item>(item) && item.itemState == ItemState.Ground && windZoneBounds.Contains(item.Center()))
			{
				AddWindForceToItem(item);
			}
		}
	}

	private void ApplyStatus(Character character)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		windPlayerFactor = GetWindIntensityAtPoint(character.Center, lightVolumeSampleThreshold_lower, lightVolumeSampleThreshold_margin);
		float climbingStamMinimumMultiplier = Mathf.Max(grabStaminaMultiplierDuringWind * windPlayerFactor * currentForceMult, 1f);
		character.refs.climbing.climbingStamMinimumMultiplier = climbingStamMinimumMultiplier;
		if (statusApplicationPerSecond > 0f)
		{
			character.refs.afflictions.AddStatus(statusType, windPlayerFactor * statusApplicationPerSecond * Time.deltaTime * Mathf.Clamp01(hasBeenActiveFor * 0.2f));
		}
		if (setSlippy)
		{
			character.data.slippy = Mathf.Clamp01(Mathf.Max(character.data.slippy, windPlayerFactor * 10f));
		}
	}

	private void AddWindForceToCharacter(Character character, float mult = 1f)
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		if (!((MonoBehaviourPun)character).photonView.IsMine || (Object)(object)character.data.currentClimbHandle != (Object)null)
		{
			return;
		}
		float num = (useIntensityCurve ? (Mathf.Clamp01(windIntensity - 0.5f) * 2f) : 1f);
		bool flag = false;
		Parasol parasol = default;
		if (Object.op_Implicit((Object)(object)character.data.currentItem) && ((Component)character.data.currentItem).TryGetComponent<Parasol>(ref parasol) && parasol.isOpen)
		{
			num *= 10f;
			flag = true;
		}
		if (character.refs.balloons.currentBalloonCount > 0)
		{
			int num2 = 2;
			if (flag)
			{
				num2 = 0;
			}
			num *= (float)(num2 + character.refs.balloons.currentBalloonCount);
		}
		if (character.refs.afflictions.HasAfflictionType(Affliction.AfflictionType.LowGravity, out var _))
		{
			num = 0f;
		}
		if (useRaycast && Physics.Raycast(character.Center, -currentWindDirection, ref hitInfo, maxRaycastDistance, LayerMask.op_Implicit(HelperFunctions.GetMask(HelperFunctions.LayerType.TerrainMap))))
		{
			float num3 = Mathf.InverseLerp(minRaycastDistance, maxRaycastDistance, hitInfo.distance);
			float num4 = Mathf.Clamp01(Vector3.Dot(hitInfo.normal, currentWindDirection));
			num3 += 1f - num4;
			num *= Mathf.Clamp01(num3);
		}
		num *= ((character.data.fallSeconds >= 0.01f) ? ragdolledWindForceMult : 1f);
		num *= mult;
		character.AddForceAtPosition(currentWindDirection * (windForce * windPlayerFactor * num), character.Center, forceRadius);
	}

	private void AddWindForceToItem(Item item)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		float num = (useIntensityCurve ? (Mathf.Clamp01(windIntensity - 0.5f) * 2f) : 1f);
		item.rig.AddForce(currentWindDirection * windForce * windItemFactor * num, (ForceMode)5);
	}

	private Vector3 RandomWindDirection()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = Vector3.Lerp(Vector3.right * ((Random.value > 0.5f) ? 1f : (-1f)), Vector3.forward, 0.2f);
		return val.normalized;
	}

	internal static float GetWindIntensityAtPoint(Vector3 point, float thresholdLower, float thresholdMargin)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		float num = 0f;
		float num2 = LightVolume.Instance().SamplePositionAlpha(point, false);
		if (num2 > thresholdLower + thresholdMargin)
		{
			return 1f;
		}
		if (num2 < thresholdLower)
		{
			return 0f;
		}
		return Util.RangeLerp(0f, 1f, thresholdLower, thresholdLower + thresholdMargin, num2);
	}

	[PunRPC]
	private void RPCA_ToggleWind(bool set, Vector3 windDir, float untilSwitch)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		windActive = set;
		this.untilSwitch = untilSwitch;
		timeUntilNextWind = untilSwitch;
		if (windActive)
		{
			currentWindDirection = windDir;
		}
	}

	private float GetNextWindTime(bool windActive)
	{
		if (windActive)
		{
			return Random.Range(windTimeRangeOn.x, windTimeRangeOn.y);
		}
		if (debubEnable)
		{
			return 0f;
		}
		return Random.Range(windTimeRangeOff.x, windTimeRangeOff.y);
	}

	public WindChillZone()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
	}
}
