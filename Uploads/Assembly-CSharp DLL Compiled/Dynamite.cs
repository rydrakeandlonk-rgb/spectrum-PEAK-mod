using System;
using Photon.Pun;
using Portningsbolaget;
using UnityEngine;
using Zorro.Core;
using Zorro.Settings;

public class Dynamite : ItemComponent
{
	private bool _hasExploded;

	private TrackableNetworkObject trackable;

	public TrackNetworkedObject smokeVFXPrefab;

	public GameObject explosionPrefab;

	public float startingFuseTime;

	public float lightFuseRadius;

	[SerializeField]
	private float fuseTime;

	public Transform sparks;

	public Transform sparksPhotosensitive;

	private PhotosensitiveSetting setting;

	public bool DEBUG_PauseOnExplode;

	private Vector3 dynamitePosition;

	private HashGridObject hashGridObject;

	public override void Awake()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		base.Awake();
		hashGridObject = ((Component)this).GetComponent<HashGridObject>();
		trackable = ((Component)this).GetComponent<TrackableNetworkObject>();
		item.UIData.canPocket = false;
		lightFuseRadius *= lightFuseRadius;
		dynamitePosition = ((Component)this).transform.position;
	}

	private void Start()
	{
		setting = GameHandler.Instance.SettingsHandler.GetSetting<PhotosensitiveSetting>();
	}

	public override void OnInstanceDataSet()
	{
		fuseTime = GetData(DataEntryKey.Fuel, SetupDefaultFuel).Value;
	}

	private void Update()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		if (!GetData<BoolItemData>(DataEntryKey.FlareActive).Value)
		{
			TestLightWick();
			return;
		}
		if (!trackable.hasTracker)
		{
			EnableFlareVisuals();
		}
		if ((int)((EnumSetting<OffOnMode>)(object)setting).Value != 1)
		{
			((Component)sparks).gameObject.SetActive(true);
		}
		else
		{
			((Component)sparksPhotosensitive).gameObject.SetActive(true);
		}
		fuseTime = GetData(DataEntryKey.Fuel, SetupDefaultFuel).Value;
		item.SetUseRemainingPercentage(fuseTime / startingFuseTime);
		if (!((MonoBehaviourPun)this).photonView.IsMine)
		{
			return;
		}
		fuseTime -= Time.deltaTime;
		if (fuseTime <= 0f)
		{
			_ = _hasExploded;
			if ((Object)(object)Character.localCharacter.data.currentItem == (Object)(object)item)
			{
				Character.localCharacter.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Injury, 0.25f);
				Player.localPlayer.EmptySlot(Character.localCharacter.refs.items.currentSelectedSlot);
				Character.localCharacter.refs.afflictions.UpdateWeight();
			}
			((MonoBehaviourPun)this).photonView.RPC("RPC_Explode", (RpcTarget)0, Array.Empty<object>());
			PhotonNetwork.Destroy(((Component)this).gameObject);
			item.ClearDataFromBackpack();
			fuseTime = 0f;
		}
		GetData(DataEntryKey.Fuel, SetupDefaultFuel).Value = fuseTime;
	}

	[PunRPC]
	private void RPC_Explode()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (DEBUG_PauseOnExplode)
		{
			Debug.Break();
		}
		Object.Instantiate<GameObject>(explosionPrefab, ((Component)this).transform.position, ((Component)this).transform.rotation);
		((Component)this).gameObject.SetActive(false);
		_hasExploded = true;
	}

	private void TestLightWick()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (!GetData<BoolItemData>(DataEntryKey.FlareActive).Value && Vector3.SqrMagnitude(Character.localCharacter.Center - dynamitePosition) < lightFuseRadius)
		{
			LightFlare();
		}
	}

	private FloatItemData SetupDefaultFuel()
	{
		return new FloatItemData
		{
			Value = startingFuseTime
		};
	}

	[PunRPC]
	public void TriggerHelicopter()
	{
		Singleton<PeakHandler>.Instance.SummonHelicopter();
	}

	public void LightFlare()
	{
		((Component)this).GetComponent<PhotonView>().RPC("SetFlareLitRPC", (RpcTarget)0, Array.Empty<object>());
	}

	[PunRPC]
	public void SetFlareLitRPC()
	{
		hashGridObject.RemoveFromGrid();
		GetData<BoolItemData>(DataEntryKey.FlareActive).Value = true;
	}

	public void EnableFlareVisuals()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		((Component)Object.Instantiate<TrackNetworkedObject>(smokeVFXPrefab, ((Component)this).transform.position, ((Component)this).transform.rotation)).GetComponent<TrackNetworkedObject>().SetObject(trackable);
	}
}
