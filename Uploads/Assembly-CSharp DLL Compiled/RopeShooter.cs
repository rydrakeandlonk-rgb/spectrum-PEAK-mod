using System;
using Photon.Pun;
using UnityEngine;
using Zorro.Core;
using pworld.Scripts.Extensions;

public class RopeShooter : ItemComponent
{
	public ParticleSystem gunshotVFX;

	public ParticleSystem fumesVFX;

	public bool cantReFire;

	public Transform spawnPoint;

	public float length;

	public GameObject ropeAnchorWithRopePref;

	public float screenshakeIntensity = 30f;

	public int startAmmo = 1;

	public SFX_Instance[] shotSound;

	public SFX_Instance[] emptySound;

	public float maxLength = 30f;

	private int Ammo
	{
		get
		{
			return GetData(DataEntryKey.PetterItemUses, GetNew).Value;
		}
		set
		{
			GetData(DataEntryKey.PetterItemUses, GetNew).Value = value;
			item.SetUseRemainingPercentage((float)value / (float)startAmmo);
		}
	}

	public bool HasAmmo => Ammo >= 1;

	private IntItemData GetNew()
	{
		return new IntItemData
		{
			Value = startAmmo
		};
	}

	public override void Awake()
	{
		base.Awake();
		Item item = base.item;
		item.OnPrimaryFinishedCast = (Action)Delegate.Combine(item.OnPrimaryFinishedCast, new Action(OnPrimaryFinishedCast));
	}

	private void OnDestroy()
	{
		Item item = base.item;
		item.OnPrimaryFinishedCast = (Action)Delegate.Remove(item.OnPrimaryFinishedCast, new Action(OnPrimaryFinishedCast));
	}

	public void Update()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		item.overrideUsability = Optionable<bool>.Some(WillAttach(out var _));
	}

	private void OnPrimaryFinishedCast()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		if (!WillAttach(out var _))
		{
			return;
		}
		if (!HasAmmo)
		{
			fumesVFX.Play();
			for (int i = 0; i < emptySound.Length; i++)
			{
				emptySound[i].Play(((Component)this).transform.position);
			}
			return;
		}
		Transform transform = ((Component)MainCamera.instance).transform;
		RaycastHit val = default;
		if (PExt.Raycast(ExtCamera.ForwardRay<Transform>(transform), ref val, HelperFunctions.LayerType.TerrainMap.ToLayerMask(), 0f))
		{
			_ = Quaternion.identity;
			if (Vector3.Angle(val.normal, Vector3.up) < 45f)
			{
				ExtQuaternion.FromUpAndRightPrioUp(((Component)this).transform.forward, val.normal);
			}
			else
			{
				ExtQuaternion.FromUpAndRightPrioUp(Vector3.down, -transform.forward);
			}
			Quaternion val2 = ExtQuaternion.FromUpAndRightPrioUp(((Component)this).transform.forward, val.normal);
			if (Vector3.Dot(val.normal, Vector3.up) < 0.5f)
			{
				val2 *= Quaternion.Euler(0f, 180f, 0f);
			}
			GameObject val3 = PhotonNetwork.Instantiate(((Object)ropeAnchorWithRopePref).name, spawnPoint.position, val2, (byte)0, (object[])null);
			float num = Vector3.Distance(spawnPoint.position, val.point) * 0.01f;
			gunshotVFX.Play();
			for (int j = 0; j < shotSound.Length; j++)
			{
				shotSound[j].Play(((Component)this).transform.position);
			}
			GamefeelHandler.instance.AddPerlinShakeProximity(((Component)gunshotVFX).transform.position, screenshakeIntensity, 0.3f);
			Ammo--;
			val3.GetComponent<RopeAnchorProjectile>().photonView.RPC("GetShot", (RpcTarget)3, new object[4]
			{
				val.point,
				num,
				length,
				-((Component)Camera.main).transform.forward
			});
			if (((MonoBehaviourPun)this).photonView.IsMine)
			{
				Singleton<AchievementManager>.Instance.AddToRunBasedFloat(RUNBASEDVALUETYPE.RopePlaced, Rope.GetLengthInMeters(length));
				GameUtils.instance.IncrementPermanentItemsPlaced();
			}
		}
	}

	public bool WillAttach(out RaycastHit hit)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		hit = default;
		if (!Character.localCharacter.data.isGrounded)
		{
			return false;
		}
		if (!HasAmmo)
		{
			return false;
		}
		if (!Physics.Raycast(((Component)MainCamera.instance).transform.position, ((Component)MainCamera.instance).transform.forward, ref hit, maxLength, LayerMask.op_Implicit(HelperFunctions.LayerType.TerrainMap.ToLayerMask()), (QueryTriggerInteraction)0))
		{
			return false;
		}
		return true;
	}

	public override void OnInstanceDataSet()
	{
		item.SetUseRemainingPercentage((float)Ammo / (float)startAmmo);
	}
}
