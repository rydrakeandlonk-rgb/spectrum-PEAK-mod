using Photon.Pun;
using Steamworks;
using UnityEngine;

public class AirportInviteFriendsKiosk : MonoBehaviour, IInteractible
{
	private MaterialPropertyBlock mpb;

	private MeshRenderer[] _mr;

	private MeshRenderer[] meshRenderers
	{
		get
		{
			if (_mr == null)
			{
				_mr = ((Component)this).GetComponentsInChildren<MeshRenderer>();
				MonoBehaviour.print((object)_mr.Length);
			}
			return _mr;
		}
		set
		{
			_mr = value;
		}
	}

	public bool IsInteractible(Character interactor)
	{
		return !PhotonNetwork.OfflineMode;
	}

	public void Awake()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		mpb = new MaterialPropertyBlock();
		((Component)this).gameObject.SetActive(!PhotonNetwork.OfflineMode);
	}

	public void Interact(Character interactor)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (GameHandler.GetService<SteamLobbyHandler>().InSteamLobby(out var lobbyID))
		{
			SteamFriends.ActivateGameOverlayInviteDialog(lobbyID);
		}
		if (PhotonNetwork.InRoom)
		{
			_ = PhotonNetwork.CurrentRoom;
		}
	}

	public void HoverEnter()
	{
		if (mpb == null)
		{
			return;
		}
		mpb.SetFloat(Item.PROPERTY_INTERACTABLE, 1f);
		for (int i = 0; i < meshRenderers.Length; i++)
		{
			if ((Object)(object)meshRenderers[i] != (Object)null)
			{
				((Renderer)meshRenderers[i]).SetPropertyBlock(mpb);
			}
		}
	}

	public void HoverExit()
	{
		if (mpb != null)
		{
			mpb.SetFloat(Item.PROPERTY_INTERACTABLE, 0f);
			for (int i = 0; i < meshRenderers.Length; i++)
			{
				((Renderer)meshRenderers[i]).SetPropertyBlock(mpb);
			}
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
		return LocalizedText.GetText("INVITEFRIENDS");
	}

	public string GetName()
	{
		return LocalizedText.GetText("INVITEKIOSK");
	}
}
