using Photon.Pun;
using UnityEngine;
using UnityEngine.UI.Extensions;
using Zorro.Core;

[ExecuteAlways]
public class FakeItem : MonoBehaviour, IInteractible
{
	public string itemName;

	public Item realItemPrefab;

	[ReadOnly]
	public bool pickedUp;

	[ReadOnly]
	public int index;

	private MaterialPropertyBlock mpb;

	public Renderer mainRenderer;

	private double lastCulledItems;

	private void Awake()
	{
		if (Application.isPlaying)
		{
			AddPropertyBlock();
		}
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

	public void HoverEnter()
	{
		if (mpb != null && (Object)(object)mainRenderer != (Object)null)
		{
			mpb.SetFloat(Item.PROPERTY_INTERACTABLE, 1f);
			mainRenderer.SetPropertyBlock(mpb);
		}
		else
		{
			_ = mpb;
		}
	}

	public void HoverExit()
	{
		if (mpb != null && (Object)(object)mainRenderer != (Object)null)
		{
			mpb.SetFloat(Item.PROPERTY_INTERACTABLE, 0f);
			mainRenderer.SetPropertyBlock(mpb);
		}
		else
		{
			_ = mpb;
		}
	}

	public bool IsInteractible(Character interactor)
	{
		return true;
	}

	public void Interact(Character interactor)
	{
		if (interactor.player.HasEmptySlot(realItemPrefab.itemID))
		{
			((Component)this).gameObject.SetActive(false);
			if (realItemPrefab.itemTags.HasFlag(Item.ItemTags.Mystical))
			{
				Singleton<AchievementManager>.Instance.ThrowAchievement(ACHIEVEMENTTYPE.EsotericaBadge);
			}
			((MonoBehaviourPun)FakeItemManager.Instance).photonView.RPC("RPC_RequestFakeItemPickup", (RpcTarget)2, new object[2]
			{
				((Component)interactor).GetComponent<PhotonView>(),
				index
			});
		}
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
		return LocalizedText.GetText("PICKUP");
	}

	public string GetName()
	{
		return LocalizedText.GetText(LocalizedText.GetNameIndex(itemName));
	}

	public virtual void PickUpVisibly()
	{
		((Component)this).gameObject.SetActive(false);
		FakeItemManager.Instance.fakeItemData.hiddenItems.Add(index);
		pickedUp = true;
	}

	public virtual void UnPickUpVisibly()
	{
		((Component)this).gameObject.SetActive(true);
		FakeItemManager.Instance.fakeItemData.hiddenItems.Remove(index);
		pickedUp = false;
	}
}
