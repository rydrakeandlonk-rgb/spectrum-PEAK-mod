using Photon.Pun;
using UnityEngine;

[RequireComponent(typeof(PhotonView))]
public class Parasol : MonoBehaviour
{
	public Item item;

	public float extraYDrag = 0.8f;

	public float extraXZDrag = 0.8f;

	public float sinceGroundedOnClose = 2f;

	public GameObject openParasol;

	public GameObject closedParasol;

	public Animator anim;

	public bool isOpen;

	internal void ToggleOpen()
	{
		if (((MonoBehaviourPun)item).photonView.IsMine)
		{
			((MonoBehaviourPun)item).photonView.RPC("ToggleOpenRPC", (RpcTarget)0, new object[1] { !isOpen });
		}
	}

	private void FixedUpdate()
	{
		if (Object.op_Implicit((Object)(object)item.holderCharacter) && !item.holderCharacter.data.isGrounded && isOpen)
		{
			item.holderCharacter.refs.movement.ApplyParasolDrag(extraYDrag, extraXZDrag);
		}
	}

	private void OnDisable()
	{
		if (isOpen)
		{
			OnClose();
		}
	}

	private void OnClose()
	{
		if (Object.op_Implicit((Object)(object)item.holderCharacter))
		{
			item.holderCharacter.data.sinceGrounded = sinceGroundedOnClose;
		}
	}

	[PunRPC]
	private void ToggleOpenRPC(bool open)
	{
		isOpen = open;
		anim.SetBool("Open", open);
		if (!isOpen)
		{
			OnClose();
		}
	}
}
