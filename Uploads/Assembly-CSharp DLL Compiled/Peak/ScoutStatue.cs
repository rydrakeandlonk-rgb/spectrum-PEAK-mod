using System.Collections;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Photon.Pun;
using UnityEngine;

namespace Peak;

public class ScoutStatue : MonoBehaviour, IPunObservable, IInteractibleConstant, IInteractible
{
	private int[] hasAmulets = new int[4] { -1, -1, -1, -1 };

	public GameObject[] amuletObjects;

	public Transform gemSpot;

	public string nameIndex;

	public string interactIndex;

	public float interactTime;

	public GameObject gemPrefab;

	public GameObject scoutsHonorPrefab;

	public GameObject scoutsHonorActivateFX;

	public GameObject scoutsHonorImbueFX;

	public Light imbueLight;

	private GameObject spawnedGem_master;

	public GameObject sfxInfuse;

	private PhotonView photonView;

	private bool spawnedInitialGem;

	public float shakeIntensity = 1f;

	public int shakeVibrato = 10;

	public bool holdOnFinish { get; }

	private void Awake()
	{
		photonView = ((Component)this).GetComponent<PhotonView>();
	}

	private void Update()
	{
		if (PhotonNetwork.InRoom && PhotonNetwork.IsMasterClient && !spawnedInitialGem)
		{
			SpawnGem_Master();
			spawnedInitialGem = true;
		}
	}

	private void Start()
	{
		OnAmuletsChanged();
	}

	private bool AllAmuletsFilled()
	{
		int[] array = hasAmulets;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == -1)
			{
				return false;
			}
		}
		return true;
	}

	private void SpawnGem_Master()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (PhotonNetwork.IsMasterClient && (Object)(object)spawnedGem_master == (Object)null)
		{
			spawnedGem_master = PhotonNetwork.Instantiate("0_Items/" + ((Object)gemPrefab).name, gemSpot.position, gemSpot.rotation, (byte)0, (object[])null);
			spawnedGem_master.GetComponent<Item>().SetKinematicNetworked(value: true);
			if (AllAmuletsFilled())
			{
				SpawnScoutsHonor();
			}
		}
	}

	private void SpawnScoutsHonor()
	{
		if (PhotonNetwork.IsMasterClient)
		{
			photonView.RPC("RPC_InsertAmulet", (RpcTarget)0, new object[1] { -1 });
		}
	}

	private void OnAmuletsChanged()
	{
		for (int i = 0; i < hasAmulets.Length; i++)
		{
			int num = hasAmulets[i];
			if (num != -1)
			{
				amuletObjects[num].SetActive(true);
			}
		}
		if (PhotonNetwork.IsMasterClient && AllAmuletsFilled() && Object.op_Implicit((Object)(object)spawnedGem_master))
		{
			SpawnScoutsHonor();
		}
	}

	private IEnumerator ActivateScoutsHonorFXRoutine()
	{
		if (Object.op_Implicit((Object)(object)spawnedGem_master))
		{
			spawnedGem_master.GetComponent<Item>().blockInteraction = true;
		}
		yield return (object)new WaitForSeconds(0.5f);
		sfxInfuse.SetActive(true);
		yield return (object)new WaitForSeconds(0.5f);
		scoutsHonorImbueFX.SetActive(true);
		((Behaviour)imbueLight).enabled = true;
		TweenSettingsExtensions.SetEase<TweenerCore<float, float, FloatOptions>>(ShortcutExtensions.DOIntensity(imbueLight, 50f, 3f), (Ease)8);
		yield return (object)new WaitForSeconds(1f);
		Shake();
		yield return (object)new WaitForSeconds(2f);
		if (PhotonNetwork.IsMasterClient)
		{
			if (Object.op_Implicit((Object)(object)spawnedGem_master))
			{
				PhotonNetwork.Destroy(spawnedGem_master);
			}
			spawnedGem_master = PhotonNetwork.Instantiate("0_Items/" + ((Object)scoutsHonorPrefab).name, gemSpot.position, gemSpot.rotation, (byte)0, (object[])null);
			spawnedGem_master.GetComponent<Item>().SetKinematicNetworked(value: true);
			photonView.RPC("RPC_InsertAmulet", (RpcTarget)0, new object[1] { -2 });
		}
	}

	private void Shake()
	{
		if (Object.op_Implicit((Object)(object)spawnedGem_master))
		{
			TweenSettingsExtensions.SetEase<Tweener>(ShortcutExtensions.DOShakePosition(spawnedGem_master.transform, 2f, shakeIntensity, shakeVibrato, 90f, false, false, (ShakeRandomnessMode)0), (Ease)9);
		}
	}

	[PunRPC]
	private void RPC_InsertAmulet(int amuletType)
	{
		switch (amuletType)
		{
		case -1:
			((MonoBehaviour)this).StartCoroutine(ActivateScoutsHonorFXRoutine());
			return;
		case -2:
			scoutsHonorActivateFX.SetActive(true);
			ShortcutExtensions.DOIntensity(imbueLight, 0f, 1f);
			return;
		}
		if (!PhotonNetwork.IsMasterClient)
		{
			return;
		}
		if (amuletType == 99)
		{
			SpawnGem_Master();
			return;
		}
		if (amuletType < 0 || amuletType >= hasAmulets.Length)
		{
			return;
		}
		int freeSlot = GetFreeSlot();
		if (freeSlot != -1)
		{
			if (HasAmuletType(amuletType))
			{
				amuletType = GetFreeAmuletType();
			}
			hasAmulets[freeSlot] = amuletType;
			OnAmuletsChanged();
		}
	}

	private bool HasAmuletType(int type)
	{
		int[] array = hasAmulets;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == type)
			{
				return true;
			}
		}
		return false;
	}

	private int GetFreeAmuletType()
	{
		for (int i = 0; i < amuletObjects.Length; i++)
		{
			if (!HasAmuletType(i))
			{
				return i;
			}
		}
		return 0;
	}

	private int GetFreeSlot()
	{
		for (int i = 0; i < hasAmulets.Length; i++)
		{
			if (hasAmulets[i] == -1)
			{
				return i;
			}
		}
		return -1;
	}

	public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
		if (stream.IsWriting)
		{
			for (int i = 0; i < 4; i++)
			{
				stream.SendNext((object)hasAmulets[i]);
			}
			return;
		}
		bool flag = false;
		for (int j = 0; j < 4; j++)
		{
			int num = (int)stream.ReceiveNext();
			if (num != hasAmulets[j])
			{
				flag = true;
				hasAmulets[j] = num;
			}
		}
		if (flag)
		{
			OnAmuletsChanged();
		}
	}

	public bool IsInteractible(Character interactor)
	{
		return IsConstantlyInteractable(interactor);
	}

	public void Interact(Character interactor)
	{
	}

	public void HoverEnter()
	{
	}

	public void HoverExit()
	{
	}

	public Vector3 Center()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((Component)this).transform.position;
	}

	public Transform GetTransform()
	{
		return ((Component)this).transform;
	}

	public string GetInteractionText()
	{
		return LocalizedText.GetText(interactIndex);
	}

	public string GetName()
	{
		return LocalizedText.GetText(nameIndex);
	}

	public bool IsConstantlyInteractable(Character interactor)
	{
		if (Object.op_Implicit((Object)(object)interactor.data.currentItem))
		{
			return interactor.data.currentItem.itemTags.HasFlag(Item.ItemTags.ScoutAmulet);
		}
		return false;
	}

	public float GetInteractTime(Character interactor)
	{
		return interactTime;
	}

	public void Interact_CastFinished(Character interactor)
	{
		Item currentItem = interactor.data.currentItem;
		AmuletBase amuletBase = default;
		if (Object.op_Implicit((Object)(object)currentItem) && ((Component)currentItem).TryGetComponent<AmuletBase>(ref amuletBase) && (amuletBase.amuletIndex == 99 || (amuletBase.amuletIndex >= 0 && amuletBase.amuletIndex < hasAmulets.Length)))
		{
			photonView.RPC("RPC_InsertAmulet", (RpcTarget)2, new object[1] { amuletBase.amuletIndex });
			((MonoBehaviour)currentItem).StartCoroutine(currentItem.ConsumeDelayed());
		}
	}

	public void CancelCast(Character interactor)
	{
	}

	public void ReleaseInteract(Character interactor)
	{
	}
}
