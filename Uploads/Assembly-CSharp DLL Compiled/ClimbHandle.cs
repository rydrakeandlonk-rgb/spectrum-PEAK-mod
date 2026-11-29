using System;
using Photon.Pun;
using UnityEngine;

public class ClimbHandle : MonoBehaviour, IInteractible
{
	public Character hanger;

	internal PhotonView view;

	public bool isPickaxe;

	public Action<Character> onHangStart;

	public Action onHangStop;

	private void Start()
	{
		view = ((Component)this).GetComponent<PhotonView>();
	}

	public Vector3 Center()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((Component)this).transform.position;
	}

	public string GetInteractionText()
	{
		return LocalizedText.GetText("GRAB");
	}

	public string GetName()
	{
		if (isPickaxe)
		{
			return LocalizedText.GetText("PICKAXE");
		}
		return LocalizedText.GetText("PITONPROMPT");
	}

	public Transform GetTransform()
	{
		return ((Component)this).transform;
	}

	public void HoverEnter()
	{
	}

	public void HoverExit()
	{
	}

	public void Interact(Character interactor)
	{
		if (!Object.op_Implicit((Object)(object)hanger))
		{
			if (interactor.IsLocal)
			{
				interactor.refs.climbing.StopAnyClimbing();
			}
			if (interactor.refs.climbing.canInteractWithPiton)
			{
				view.RPC("RPCA_Hang", (RpcTarget)0, new object[1] { ((MonoBehaviourPun)interactor).photonView });
			}
		}
	}

	[PunRPC]
	public void RPCA_Hang(PhotonView view)
	{
		if (!((Object)(object)view == (Object)null))
		{
			Character component = ((Component)view).GetComponent<Character>();
			if (!((Object)(object)component == (Object)null))
			{
				hanger = component;
				component.refs.climbing.StartHang(this);
				onHangStart?.Invoke(component);
			}
		}
	}

	[PunRPC]
	public void RPCA_UnHang(PhotonView view)
	{
		hanger = null;
		if (!((Object)(object)view == (Object)null))
		{
			Character component = ((Component)view).GetComponent<Character>();
			if (!((Object)(object)component == (Object)null))
			{
				component.data.currentClimbHandle = null;
				onHangStop?.Invoke();
			}
		}
	}

	public bool IsInteractible(Character interactor)
	{
		return (Object)(object)hanger == (Object)null;
	}

	internal void Break()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)hanger != (Object)null)
		{
			hanger.refs.climbing.CancelHandle();
		}
		foreach (Transform item in ((Component)this).transform)
		{
			((Component)item).gameObject.SetActive(false);
		}
	}
}
